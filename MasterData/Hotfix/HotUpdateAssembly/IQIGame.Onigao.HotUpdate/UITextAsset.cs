using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

public class UITextAsset : ScriptableObject
{
	public string Empty = string.Empty;

	public string OtherText = "";

	public string DownloadTxt = "总大小:{0}, 已下载:{1}%";

	public string SpeedTxt = "当前速度 {0}";

	public string TextButtonConform = "确定";

	public string TextButtonCancel = "取消";

	public string TextButtonRetry = "重试";

	public string TextButtonQuit = "退出";

	public string TextBtnRestart = "回放";

	public string TextBtnStop = "跳过";

	public string TextToggleMute = "静音";

	public string TextCarrierDataNetwork = "当前使用移动数据网络，继续下载会消耗{0}流量，是否继续？";

	public string ERR_SDK_INIT_FAIL = "SDK初始化失败, 请重试!";

	public string ERR_FILE_WRITE_FAIL = "无法写入文件, 请检查存储空间, 并退出重试!";

	public string Err_DownloadPatchFile = "资源下载失败, 请退出重试!";

	public string Err_DownloadPatchManifest = "下载PatchManifest失败, 请退出重试!";

	public string Err_DownloadPatchManifest_Net = "下载PatchManifest失败，网络错误。";

	public string Err_DownloadPatchManifest_Exception = "下载PatchManifest失败";

	public string Err_DownloadPatchManifest_Server = "下载PatchManifest失败，服务器返回：{0}, code: {1}。";

	public string Err_DownloadPatchManifest_Download = "下载PatchManifest失败，downloadResult：{0}。";

	public string Err_DownloadPatchManifest_Md5Gen = "下载PatchManifest失败，md5生成错误。";

	public string Err_DownloadPatchManifest_Md5Match = "下载PatchManifest失败，md5匹配错误。";

	public string Err_RequestVersion_Fail = "请求远程版本号失败。";

	public string Err_RequestVersion_Net = "请求远程版本号失败，网络连接失败。";

	public string Err_RequestVersion_Server = "请求远程版本号失败。服务器返回：{0}, code: {1}。";

	public string Err_RequestVersion_PackageVer = "游戏版本过低，请更新客户端!";

	public string Err_RequestVersion_Version_Higher = "版本验证失败, 本地客户端版本太高。";

	public string Info_ResPrepare = "正在校验资源";

	public string TextResourceIntegrity = "资源检查";

	public string Info_IntegrityRestart = "检查资源需要重启游戏并花费大量时间, 是否确定运行？";

	public string Info_IntegrityProgress = "正在检查资源 {0}/{1}，发现异常 {2}";

	public string Info_IntegrityComplete = "资源检查完成，已修复 {0} 个文件。";

	public string Err_IntegrityCheck = "资源检查未完成，无法读取部分文件。请退出后重试，检查请求已保留。";

	public string Err_LocalPatchMetadata = "本地更新记录读取失败，请检查存储空间与权限，并退出重试。";

	public string Info_RestartRequired = "更新已完成，请退出后重新打开游戏。";

	public string Info_ConfigLoad = "正在加载配置表";

	public string Info_FrameworkInit = "正在初始化框架";

	public string Info_ShaderCompile = "正在编译着色器";

	public string Info_SdkInit = "正在初始化SDK";
}
