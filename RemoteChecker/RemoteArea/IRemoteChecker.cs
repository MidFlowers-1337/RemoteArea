using System.Threading;
using System.Threading.Tasks;
using RemoteChecker.Dtos;

namespace RemoteChecker.RemoteArea
{
    /// <summary>
    /// 偏远地区检查器接口
    /// </summary>
    public interface IRemoteChecker
    {
        /// <summary>
        /// 快递公司名称
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 异步检查偏远地区
        /// </summary>
        Task<RemoteCheckResultItem> CheckAsync(RemoteAreaRequestDto request, CancellationToken cancellationToken);
    }
}