using System;
using System.Threading.Tasks;
using RemoteChecker.Dtos;

namespace RemoteChecker.RemoteArea
{
    /// <summary>
    /// 偏远地区查询服务接口
    /// </summary>
    public interface IRemoteAreaService
    {
        /// <summary>
        /// 异步检查偏远地区
        /// </summary>
        /// <param name="request">查询请求</param>
        /// <param name="onResult">每个快递公司完成时的回调</param>
        /// <returns>查询结果</returns>
        Task<RemoteCheckResultDto> CheckRemoteAreaAsync(
            RemoteAreaRequestDto request,
            Action<string, RemoteCheckResultItem>? onResult = null);
    }
}