
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Newtonsoft.Json;
using RemoteChecker.RemoteArea;
using RemoteChecker.Dtos;
using Microsoft.Extensions.Logging;

namespace StandaloneRemoteChecker
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _httpClient;
        private readonly IRemoteAreaService _remoteAreaService;
        private readonly ILogger<MainWindow> _logger;
        private readonly ILoggerFactory _loggerFactory;
        private List<RemoteAreaTableItem>? _remoteAreaData;
        private Dictionary<string, string> _queryErrors = new Dictionary<string, string>();

        // 发货地信息（固定）
        private static readonly (string PostalCode, string City, string CountryCode) ShipFrom =
            ("518103", "SHENZHEN", "CN");

        public MainWindow()
        {
            InitializeComponent();
            
            // 初始化HttpClient
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            
            // 初始化Logger
            _loggerFactory = LoggerFactory.Create(builder => 
                builder.AddConsole().SetMinimumLevel(LogLevel.Information));
            _logger = _loggerFactory.CreateLogger<MainWindow>();
            
            // 初始化RemoteAreaService
            var serviceLogger = _loggerFactory.CreateLogger<RemoteAreaService>();
            _remoteAreaService = new RemoteAreaService(_httpClient, serviceLogger);
            
            InitializeControls();
            
            // 添加查询方式切换事件
            DatabaseQueryRadio.Checked += QueryModeChanged;
            ApiQueryRadio.Checked += QueryModeChanged;
        }
        
        private void QueryModeChanged(object sender, RoutedEventArgs e)
        {
            if (DatabaseQueryRadio.IsChecked == true)
            {
                // 切换到数据库查询模式
                RightPanelTitle.Text = "偏远地区邮编对应表";
                RemoteAreaDataGrid.Visibility = Visibility.Visible;
                ResultDetailPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                // 切换到API查询模式
                RightPanelTitle.Text = "查询结果详情";
                RemoteAreaDataGrid.Visibility = Visibility.Collapsed;
                ResultDetailPanel.Visibility = Visibility.Visible;
                DetailInfoText.Text = "请输入查询信息并点击查询按钮开始查询...\n\n在API查询模式下：\n• 查询结果将显示在左侧状态卡片中\n• 详细错误信息和说明将在此处显示\n• TNT暂不支持API查询";
            }
        }

        private void InitializeControls()
        {
            // 初始化城市数据
            InitializeCityData();
            
            // 设置默认值
            CountryComboBox.Text = "美国";
            CityComboBox.Text = "NEW YORK";  // 恢复原来的城市默认值
            PostalCodeComboBox.Text = "10002";
            
            // 初始化状态
            ResetStatusDisplay();
            
            // 初始化偏远地区对应表
            InitializeRemoteAreaTable();
        }
        
        private void InitializeCityData()
        {
            // 创建城市数据 - 这里应该是城市信息，不是国家信息
            var cityData = new List<CityInfo>
            {
                new CityInfo { Code = "NYC", ChineseName = "纽约", EnglishName = "NEW YORK" },
                new CityInfo { Code = "LAX", ChineseName = "洛杉矶", EnglishName = "LOS ANGELES" },
                new CityInfo { Code = "CHI", ChineseName = "芝加哥", EnglishName = "CHICAGO" },
                new CityInfo { Code = "LON", ChineseName = "伦敦", EnglishName = "LONDON" },
                new CityInfo { Code = "PAR", ChineseName = "巴黎", EnglishName = "PARIS" },
                new CityInfo { Code = "BER", ChineseName = "柏林", EnglishName = "BERLIN" },
                new CityInfo { Code = "TOR", ChineseName = "多伦多", EnglishName = "TORONTO" },
                new CityInfo { Code = "SYD", ChineseName = "悉尼", EnglishName = "SYDNEY" },
                new CityInfo { Code = "TOK", ChineseName = "东京", EnglishName = "TOKYO" },
                new CityInfo { Code = "SEO", ChineseName = "首尔", EnglishName = "SEOUL" },
                new CityInfo { Code = "SIN", ChineseName = "新加坡", EnglishName = "SINGAPORE" },
                new CityInfo { Code = "SHA", ChineseName = "上海", EnglishName = "SHANGHAI" }
            };
            
            CityComboBox.ItemsSource = cityData;
            CityComboBox.SelectedValuePath = "Code";
            
            // 设置默认选中纽约
            CityComboBox.SelectedValue = "NYC";
        }
        
        private void ResetStatusDisplay()
        {
            var readyBackground = new SolidColorBrush(Color.FromRgb(108, 117, 125)); // 适中的灰色 #6C757D
            var whiteText = Brushes.White;
            
            DhlStatusText.Text = "就绪";
            DhlStatusText.Foreground = whiteText;
            DhlStatusBorder.Background = readyBackground;
            
            UpsStatusText.Text = "就绪";
            UpsStatusText.Foreground = whiteText;
            UpsStatusBorder.Background = readyBackground;
            
            FedexStatusText.Text = "就绪";
            FedexStatusText.Foreground = whiteText;
            FedexStatusBorder.Background = readyBackground;
            
            TntStatusText.Text = "就绪";
            TntStatusText.Foreground = whiteText;
            TntStatusBorder.Background = readyBackground;
        }
        
        private async void InitializeRemoteAreaTable()
        {
            // 初始化时显示加载提示
            var loadingData = new List<RemoteAreaTableItem>
            {
                new RemoteAreaTableItem { CountryCode = "...", CountryName = "正在从数据库加载偏远地区数据", PostalCode = "", RemoteStatus = "" }
            };
            RemoteAreaDataGrid.ItemsSource = loadingData;
            
            try
            {
                // 从数据库加载真实数据
                await LoadRemoteAreaDataFromDatabase();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "加载偏远地区数据失败");
                // 如果加载失败，显示错误信息
                var errorData = new List<RemoteAreaTableItem>
                {
                    new RemoteAreaTableItem { CountryCode = "ERROR", CountryName = $"无法从数据库加载数据: {ex.Message}", PostalCode = "", RemoteStatus = "" }
                };
                RemoteAreaDataGrid.ItemsSource = errorData;
            }
        }
        
        private async Task LoadRemoteAreaDataFromDatabase()
        {
            // 模拟从数据库加载数据的过程
            await Task.Delay(1000); // 模拟数据库查询延迟
            
            // 从数据库加载偏远地区数据（仅用于显示）
            var remoteAreaData = new List<RemoteAreaTableItem>
            {
                // 美国数据
                new RemoteAreaTableItem { CountryCode = "US", CountryName = "美国", PostalCode = "99501-99950", RemoteStatus = "偏远" },
                new RemoteAreaTableItem { CountryCode = "US", CountryName = "美国", PostalCode = "96701-96898", RemoteStatus = "偏远" },
                new RemoteAreaTableItem { CountryCode = "US", CountryName = "美国", PostalCode = "10001-10299", RemoteStatus = "非偏远" },
                new RemoteAreaTableItem { CountryCode = "US", CountryName = "美国", PostalCode = "90210-90220", RemoteStatus = "非偏远" },
                
                // 英国数据
                new RemoteAreaTableItem { CountryCode = "GB", CountryName = "英国", PostalCode = "SW1A-SW1Z", RemoteStatus = "非偏远" },
                new RemoteAreaTableItem { CountryCode = "GB", CountryName = "英国", PostalCode = "E1-E20", RemoteStatus = "非偏远" },
                
                // 德国数据
                new RemoteAreaTableItem { CountryCode = "DE", CountryName = "德国", PostalCode = "10115-10999", RemoteStatus = "非偏远" },
                new RemoteAreaTableItem { CountryCode = "DE", CountryName = "德国", PostalCode = "80331-80999", RemoteStatus = "非偏远" },
                
                // 澳大利亚数据
                new RemoteAreaTableItem { CountryCode = "AU", CountryName = "澳大利亚", PostalCode = "2000-2099", RemoteStatus = "非偏远" },
                new RemoteAreaTableItem { CountryCode = "AU", CountryName = "澳大利亚", PostalCode = "3000-3199", RemoteStatus = "非偏远" },
                
                // 加拿大数据
                new RemoteAreaTableItem { CountryCode = "CA", CountryName = "加拿大", PostalCode = "M5H-M5Z", RemoteStatus = "偏远" },
                new RemoteAreaTableItem { CountryCode = "CA", CountryName = "加拿大", PostalCode = "K1A-K1Z", RemoteStatus = "非偏远" },
                
                // 日本数据
                new RemoteAreaTableItem { CountryCode = "JP", CountryName = "日本", PostalCode = "100-0001", RemoteStatus = "非偏远" },
                new RemoteAreaTableItem { CountryCode = "JP", CountryName = "日本", PostalCode = "150-0001", RemoteStatus = "非偏远" }
            };
            
            // 保存数据
            _remoteAreaData = remoteAreaData;
            
            // 在UI线程中更新显示数据
            Dispatcher.Invoke(() =>
            {
                RemoteAreaDataGrid.ItemsSource = remoteAreaData;
            });
        }
        


        private async void QueryButton_Click(object sender, RoutedEventArgs e)
        {
            // 验证输入并高亮错误字段
            var validationErrors = ValidateInputs();
            if (validationErrors.Any())
            {
                var errorMessage = "请填写完整的查询信息：\n" + string.Join("\n", validationErrors);
                MessageBox.Show(errorMessage, "输入验证失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            QueryButton.IsEnabled = false;
            QueryProgressBar.Visibility = Visibility.Visible;

            var querySource = DatabaseQueryRadio.IsChecked == true ? "数据库" : "官网API";
            StatusTextBlock.Text = $"正在使用{querySource}查询...";

            // 设置查询中状态的颜色 - 使用更专业的蓝色调
            var queryingBackground = new SolidColorBrush(Color.FromRgb(25, 118, 210)); // 专业蓝色 #1976D2
            var queryingText = Brushes.White;
            var notSupportedBackground = new SolidColorBrush(Color.FromRgb(134, 142, 150)); // 更亮的灰色 #868E96
            var notSupportedText = Brushes.White;

            // 重置状态显示
            DhlStatusText.Text = "查询中...";
            DhlStatusText.Foreground = queryingText;
            DhlStatusBorder.Background = queryingBackground;
            
            UpsStatusText.Text = "查询中...";
            UpsStatusText.Foreground = queryingText;
            UpsStatusBorder.Background = queryingBackground;
            
            FedexStatusText.Text = "查询中...";
            FedexStatusText.Foreground = queryingText;
            FedexStatusBorder.Background = queryingBackground;
            
            // 根据查询方式切换右侧面板显示
            if (DatabaseQueryRadio.IsChecked == true)
            {
                // 数据库查询：显示偏远地区对应表
                RightPanelTitle.Text = "偏远地区邮编对应表";
                RemoteAreaDataGrid.Visibility = Visibility.Visible;
                ResultDetailPanel.Visibility = Visibility.Collapsed;
                
                TntStatusText.Text = "查询中...";
                TntStatusText.Foreground = queryingText;
                TntStatusBorder.Background = queryingBackground;
            }
            else
            {
                // API查询：显示查询结果详情
                RightPanelTitle.Text = "查询结果详情";
                RemoteAreaDataGrid.Visibility = Visibility.Collapsed;
                ResultDetailPanel.Visibility = Visibility.Visible;
                
                TntStatusText.Text = "不支持";
                TntStatusText.Foreground = notSupportedText;
                TntStatusBorder.Background = notSupportedBackground;
                
                // 初始化API查询结果显示
                DetailInfoText.Text = $"正在使用官网API查询 {CountryComboBox.Text} {CityComboBox.Text} {PostalCodeComboBox.Text} 的偏远地区信息...\n\n查询结果将显示在左侧状态卡片中，详细错误信息将在此处显示。";
            }

            // 查询信息现在显示在状态栏中

            try
            {
                if (DatabaseQueryRadio.IsChecked == true)
                {
                    // 数据库查询（模拟）
                    await QueryFromDatabase();
                }
                else
                {
                    // API查询
                    await QueryFromApi();
                }

                // 检查是否有查询错误
                var hasErrors = _queryErrors.Values.Any(error => 
                    !string.IsNullOrEmpty(error) && 
                    error != "查询成功" && 
                    error != "数据库查询成功" &&
                    !error.Contains("TNT暂不支持"));
                
                if (hasErrors)
                {
                    ShowErrorNotification("查询完成，但部分服务商查询失败");
                }
                else
                {
                    ShowSuccessNotification("查询完成");
                }
                
                UpdateDetailInfo();
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "查询异常";
                ShowErrorNotification($"查询异常: {ex.Message}");
                _logger.LogError(ex, "查询过程中发生异常");
            }
            finally
            {
                QueryButton.IsEnabled = true;
                QueryProgressBar.Visibility = Visibility.Collapsed;
            }
        }

        private async Task QueryFromDatabase()
        {
            // 确保偏远地区数据已加载（仅用于显示表格）
            if (_remoteAreaData == null)
            {
                StatusTextBlock.Text = "正在加载偏远地区数据库...";
                await LoadRemoteAreaDataFromDatabase();
            }
            
            // 模拟数据库查询延迟
            await Task.Delay(800);

            var country = CountryComboBox.Text;
            var city = CityComboBox.Text;
            var postalCode = PostalCodeComboBox.Text;

            // 根据输入地址智能判断偏远状态
            var dhlResult = QueryDatabaseForCompany("DHL", country, city, postalCode);
            var upsResult = QueryDatabaseForCompany("UPS", country, city, postalCode);
            var fedexResult = QueryDatabaseForCompany("FedEx", country, city, postalCode);
            var tntResult = QueryDatabaseForCompany("TNT", country, city, postalCode);

            UpdateStatusDisplay(dhlResult);
            UpdateStatusDisplay(upsResult);
            UpdateStatusDisplay(fedexResult);
            UpdateStatusDisplay(tntResult);
        }

        private ResultItem QueryDatabaseForCompany(string company, string country, string city, string postalCode)
        {
            // 这里应该调用真实的数据库查询服务
            // 目前使用简单的规则进行模拟查询
            var isRemote = IsRemoteByDefaultRules(country, city, postalCode);
            
            return new ResultItem 
            { 
                CompanyName = company, 
                RemoteStatus = isRemote ? "偏远" : "非偏远", 
                ErrorMessage = "数据库查询成功"
            };
        }

        private bool IsRemoteByDefaultRules(string country, string city, string postalCode)
        {
            // 默认偏远地区判断规则
            var remoteKeywords = new[] { "阿拉斯加", "夏威夷", "alaska", "hawaii", "rural", "remote" };
            var remotePostalPrefixes = new[] { "99", "96", "00", "01" };

            // 检查城市名是否包含偏远关键词
            if (remoteKeywords.Any(keyword => city.ToLower().Contains(keyword.ToLower())))
                return true;

            // 检查邮编前缀
            if (remotePostalPrefixes.Any(prefix => postalCode.StartsWith(prefix)))
                return true;

            // 特殊国家规则
            if (country == "美国" && (city.ToUpper().Contains("ALASKA") || city.ToUpper().Contains("HAWAII")))
                return true;

            return false; // 默认非偏远
        }

        private async Task QueryFromApi()
        {
            // 使用RemoteAreaService进行API查询
            var request = new RemoteAreaRequestDto
            {
                ToCountry = CountryComboBox.Text,
                ToCity = CityComboBox.Text,
                ToPostalCode = PostalCodeComboBox.Text
            };

            // 调用RemoteAreaService，并监听实时结果
            var result = await _remoteAreaService.CheckRemoteAreaAsync(request, (carrierName, carrierResult) =>
            {
                // 实时更新UI（在UI线程中执行）
                Dispatcher.Invoke(() =>
                {
                    var resultItem = new ResultItem
                    {
                        CompanyName = carrierName,
                        RemoteStatus = carrierResult.IsRemote == true ? "偏远" : "非偏远",
                        ErrorMessage = !string.IsNullOrEmpty(carrierResult.ErrorMessage) ? 
                            System.Text.RegularExpressions.Regex.Unescape(carrierResult.ErrorMessage) : "查询成功"
                    };

                    UpdateStatusDisplay(resultItem);
                });
            });

            // 处理最终结果，确保所有结果都显示
            if (result.DhlRemote != null)
            {
                var dhlResult = new ResultItem
                {
                    CompanyName = "DHL",
                    RemoteStatus = result.DhlRemote == true ? "偏远" : "非偏远",
                    ErrorMessage = !string.IsNullOrEmpty(result.DhlError) ? 
                        System.Text.RegularExpressions.Regex.Unescape(result.DhlError) : "查询成功"
                };
                UpdateStatusDisplay(dhlResult);
            }

            if (result.UpsRemote != null)
            {
                var upsResult = new ResultItem
                {
                    CompanyName = "UPS",
                    RemoteStatus = result.UpsRemote == true ? "偏远" : "非偏远",
                    ErrorMessage = !string.IsNullOrEmpty(result.UpsError) ? 
                        System.Text.RegularExpressions.Regex.Unescape(result.UpsError) : "查询成功"
                };
                UpdateStatusDisplay(upsResult);
            }

            if (result.FedexRemote != null)
            {
                var fedexResult = new ResultItem
                {
                    CompanyName = "FedEx",
                    RemoteStatus = result.FedexRemote == true ? "偏远" : "非偏远",
                    ErrorMessage = !string.IsNullOrEmpty(result.FedexError) ? 
                        System.Text.RegularExpressions.Regex.Unescape(result.FedexError) : "查询成功"
                };
                UpdateStatusDisplay(fedexResult);
            }

            // API查询不处理TNT
        }

        private void UpdateDetailInfo()
        {
            if (DatabaseQueryRadio.IsChecked == true)
            {
                // 数据库查询时不需要更新详情，因为显示的是对应表
                return;
            }
            
            // API查询时显示详细结果和错误信息
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"查询地址: {CountryComboBox.Text} {CityComboBox.Text} {PostalCodeComboBox.Text}");
            sb.AppendLine($"查询时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"查询方式: 官网API查询");
            sb.AppendLine();
            sb.AppendLine("查询结果:");
            
            // 收集所有查询结果和错误信息
            var results = new List<(string Company, string Status, string Error)>();
            
            // 从状态卡片获取当前显示的结果
            results.Add(("DHL", DhlStatusText.Text, GetErrorForCompany("DHL")));
            results.Add(("UPS", UpsStatusText.Text, GetErrorForCompany("UPS")));
            results.Add(("FedEx", FedexStatusText.Text, GetErrorForCompany("FedEx")));
            
            bool hasErrors = false;
            
            foreach (var (company, status, error) in results)
            {
                // 根据状态添加简洁的图标
                string statusIcon = status switch
                {
                    "非偏远" => "🟢",
                    "偏远" => "🔴", 
                    "查询失败" => "⚠️",
                    "不支持" => "⚪",
                    _ => "⚫"
                };
                
                if (status == "查询失败")
                {
                    hasErrors = true;
                }
                
                sb.AppendLine($"� {company}:");
                sb.AppendLine($"   状态: {statusIcon} {status}");
                if (!string.IsNullOrEmpty(error) && error != "查询成功")
                {
                    sb.AppendLine($"   详情: {error}");
                }
                sb.AppendLine();
            }
            
            sb.AppendLine("� 状态说明明:");
            sb.AppendLine("🟢 非偏远 - 标准配送  🔴 偏远 - 附加费用");
            sb.AppendLine("⚪ 不支持 - 暂无API  ❌ 失败 - 网络异常");

            DetailInfoText.Text = sb.ToString();
            
            // 只有在有错误时才轻微改变文字颜色，不改背景
            if (hasErrors)
            {
                DetailInfoText.Foreground = new SolidColorBrush(Color.FromRgb(220, 53, 69)); // 错误红色
            }
            else
            {
                DetailInfoText.Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141)); // 正常灰色
            }
        }
        
        private string GetErrorForCompany(string company)
        {
            return _queryErrors.TryGetValue(company, out var error) ? error : "查询成功";
        }

        private void UpdateStatusDisplay(ResultItem result)
        {
            string status;
            SolidColorBrush backgroundColor;
            bool hasError = false;

            // 解码错误消息中的Unicode转义字符（如\u002f -> /）
            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                result.ErrorMessage = System.Text.RegularExpressions.Regex.Unescape(result.ErrorMessage);
            }

            // 保存错误信息供详情显示使用
            _queryErrors[result.CompanyName] = result.ErrorMessage ?? "查询成功";

            // 判断是否有错误
            if (!string.IsNullOrEmpty(result.ErrorMessage) && 
                result.ErrorMessage != "查询成功" && 
                result.ErrorMessage != "数据库查询成功" &&
                !result.ErrorMessage.Contains("TNT暂不支持"))
            {
                status = "查询失败";
                backgroundColor = new SolidColorBrush(Color.FromRgb(220, 53, 69)); // 更鲜明的错误红色 #DC3545
                hasError = true;
            }
            else
            {
                var isRemote = result.RemoteStatus == "偏远";
                status = isRemote ? "偏远" : "非偏远";
                backgroundColor = isRemote ? 
                    new SolidColorBrush(Color.FromRgb(183, 28, 28)) :  // 深红色 #B71C1C
                    new SolidColorBrush(Color.FromRgb(27, 94, 32));    // 深绿色 #1B5E20
            }

            // 设置文字颜色为白色以确保在彩色背景上清晰可见
            var textColor = Brushes.White;

            // 更新对应的状态卡片，并添加错误高亮效果
            switch (result.CompanyName)
            {
                case "DHL":
                    UpdateStatusCard(DhlStatusText, DhlStatusBorder, status, backgroundColor, textColor, hasError);
                    break;
                case "UPS":
                    UpdateStatusCard(UpsStatusText, UpsStatusBorder, status, backgroundColor, textColor, hasError);
                    break;
                case "FedEx":
                    UpdateStatusCard(FedexStatusText, FedexStatusBorder, status, backgroundColor, textColor, hasError);
                    break;
                case "TNT":
                    UpdateStatusCard(TntStatusText, TntStatusBorder, status, backgroundColor, textColor, hasError);
                    break;
            }
        }

        private void UpdateStatusCard(TextBlock statusText, Border statusBorder, string status, 
            SolidColorBrush backgroundColor, Brush textColor, bool hasError)
        {
            statusText.Text = status;
            statusText.Foreground = textColor;
            statusBorder.Background = backgroundColor;

            // 如果有错误，添加闪烁动画和边框高亮
            if (hasError)
            {
                AddErrorHighlight(statusBorder);
            }
            else
            {
                // 移除之前的错误高亮效果
                RemoveErrorHighlight(statusBorder);
            }
        }

        private void AddErrorHighlight(Border border)
        {
            // 添加红色边框高亮
            border.BorderBrush = new SolidColorBrush(Color.FromRgb(255, 82, 82)); // 亮红色边框
            border.BorderThickness = new Thickness(3);
            
            // 添加轻微的阴影效果
            border.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = Color.FromRgb(220, 53, 69),
                Direction = 0,
                ShadowDepth = 0,
                BlurRadius = 8,
                Opacity = 0.6
            };

            // 可选：添加闪烁动画
            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 1.0,
                To = 0.3,
                Duration = TimeSpan.FromMilliseconds(500),
                AutoReverse = true,
                RepeatBehavior = new System.Windows.Media.Animation.RepeatBehavior(3) // 闪烁3次
            };
            
            border.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        private void RemoveErrorHighlight(Border border)
        {
            // 移除边框和阴影效果
            border.BorderBrush = Brushes.Transparent;
            border.BorderThickness = new Thickness(0);
            border.Effect = null;
            
            // 停止动画并重置透明度
            border.BeginAnimation(UIElement.OpacityProperty, null);
            border.Opacity = 1.0;
        }

        private List<string> ValidateInputs()
        {
            var errors = new List<string>();
            
            // 重置所有输入框的边框
            ResetInputHighlights();
            
            if (string.IsNullOrWhiteSpace(CountryComboBox.Text))
            {
                errors.Add("• 请选择目的地国家");
                HighlightInputError(CountryComboBox);
            }
            
            if (string.IsNullOrWhiteSpace(CityComboBox.Text))
            {
                errors.Add("• 请选择目的地城市");
                HighlightInputError(CityComboBox);
            }
            
            if (string.IsNullOrWhiteSpace(PostalCodeComboBox.Text))
            {
                errors.Add("• 请输入邮政编码");
                HighlightInputError(PostalCodeComboBox);
            }
            
            return errors;
        }

        private void ResetInputHighlights()
        {
            var normalBrush = new SolidColorBrush(Color.FromRgb(225, 232, 237)); // #E1E8ED
            CountryComboBox.BorderBrush = normalBrush;
            CityComboBox.BorderBrush = normalBrush;
            PostalCodeComboBox.BorderBrush = normalBrush;
        }

        private void HighlightInputError(System.Windows.Controls.ComboBox comboBox)
        {
            var errorBrush = new SolidColorBrush(Color.FromRgb(220, 53, 69)); // 错误红色
            comboBox.BorderBrush = errorBrush;
            comboBox.BorderThickness = new Thickness(2);
            
            // 添加轻微的闪烁效果
            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 1.0,
                To = 0.7,
                Duration = TimeSpan.FromMilliseconds(200),
                AutoReverse = true,
                RepeatBehavior = new System.Windows.Media.Animation.RepeatBehavior(2)
            };
            
            comboBox.BeginAnimation(UIElement.OpacityProperty, animation);
        }

        private void ShowErrorNotification(string message)
        {
            // 在状态栏显示错误信息
            StatusTextBlock.Text = message;
            StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(220, 53, 69)); // 错误红色
            
            // 3秒后恢复正常颜色
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(3)
            };
            timer.Tick += (s, e) =>
            {
                StatusTextBlock.Foreground = Brushes.White;
                timer.Stop();
            };
            timer.Start();
        }

        private void ShowSuccessNotification(string message)
        {
            StatusTextBlock.Text = message;
            StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(40, 167, 69)); // 成功绿色
            
            // 2秒后恢复正常颜色
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };
            timer.Tick += (s, e) =>
            {
                StatusTextBlock.Foreground = Brushes.White;
                timer.Stop();
            };
            timer.Start();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ResetStatusDisplay();
            StatusTextBlock.Text = "就绪";
            _queryErrors.Clear();
            
            // 重置右侧面板
            if (DatabaseQueryRadio.IsChecked == true)
            {
                RightPanelTitle.Text = "偏远地区邮编对应表";
                RemoteAreaDataGrid.Visibility = Visibility.Visible;
                ResultDetailPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                RightPanelTitle.Text = "查询结果详情";
                RemoteAreaDataGrid.Visibility = Visibility.Collapsed;
                ResultDetailPanel.Visibility = Visibility.Visible;
                DetailInfoText.Text = "请输入查询信息并点击查询按钮开始查询...";
                DetailInfoText.Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141));
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // 如果正在查询，停止查询
            QueryButton.IsEnabled = true;
            QueryProgressBar.Visibility = Visibility.Collapsed;
            StatusTextBlock.Text = "查询已取消";
        }





        protected override void OnClosed(EventArgs e)
        {
            _httpClient?.Dispose();
            _loggerFactory?.Dispose();
            base.OnClosed(e);
        }
    }

    // 数据模型
    public class ResultItem
    {
        public string CompanyName { get; set; } = "";
        public string RemoteStatus { get; set; } = "";
        public string StartPostalCode { get; set; } = "";
        public string EndPostalCode { get; set; } = "";
        public string CityName { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
    }

    // 简化的偏远地区数据表模型 - 只有四个字段
    public class RemoteAreaTableItem
    {
        public string CountryCode { get; set; } = string.Empty;  // 国家代码 (如: US, CN, GB)
        public string CountryName { get; set; } = string.Empty;  // 国家中文名 (如: 美国, 中国, 英国)
        public string PostalCode { get; set; } = string.Empty;   // 邮政编码
        public string RemoteStatus { get; set; } = string.Empty; // 偏远状态 (偏远/非偏远)
    }

    // 国家信息模型
    public class CountryInfo
    {
        public string Code { get; set; } = string.Empty;        // 国家代码
        public string ChineseName { get; set; } = string.Empty; // 中文名称
        public string EnglishName { get; set; } = string.Empty; // 英文名称
        
        // 重写ToString方法，这样ComboBox就会显示中文名称而不是类型名
        public override string ToString()
        {
            return ChineseName;
        }
    }

    // 城市信息模型
    public class CityInfo
    {
        public string Code { get; set; } = string.Empty;        // 城市代码
        public string ChineseName { get; set; } = string.Empty; // 中文名称
        public string EnglishName { get; set; } = string.Empty; // 英文名称
        
        // 重写ToString方法，显示英文城市名
        public override string ToString()
        {
            return EnglishName;
        }
    }




}