using Microsoft.AspNetCore.Mvc;
using RemoteChecker.Dtos;
using RemoteChecker.RemoteArea;

namespace RemoteChecker.Controllers
{
    /// <summary>
    /// 偏远地区查询控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RemoteAreaController : ControllerBase
    {
        private readonly IRemoteAreaService _remoteAreaService;
        private readonly ILogger<RemoteAreaController> _logger;

        public RemoteAreaController(IRemoteAreaService remoteAreaService, ILogger<RemoteAreaController> logger)
        {
            _remoteAreaService = remoteAreaService;
            _logger = logger;
        }

        /// <summary>
        /// 统一查询偏远地区状态（桌面应用使用的端点）
        /// </summary>
        /// <param name="request">查询请求</param>
        /// <returns>查询结果</returns>
        [HttpPost("unified-check")]
        public async Task<ActionResult<RemoteCheckResultDto>> UnifiedCheck([FromBody] RemoteAreaRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _remoteAreaService.CheckRemoteAreaAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询偏远地区时发生错误");
                return StatusCode(500, "服务器内部错误");
            }
        }

        /// <summary>
        /// 查询偏远地区状态
        /// </summary>
        /// <param name="request">查询请求</param>
        /// <returns>查询结果</returns>
        [HttpPost("check")]
        public async Task<ActionResult<RemoteCheckResultDto>> CheckRemoteArea([FromBody] RemoteAreaRequestDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _remoteAreaService.CheckRemoteAreaAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "查询偏远地区时发生错误");
                return StatusCode(500, "服务器内部错误");
            }
        }

        /// <summary>
        /// 健康检查
        /// </summary>
        /// <returns>服务状态</returns>
        [HttpGet("health")]
        public ActionResult<object> Health()
        {
            return Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow });
        }
    }
}