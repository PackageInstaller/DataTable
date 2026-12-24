namespace RemoteFileExplorer
{
	public enum CommandType : uint
	{
		QueryPathInfoReq = 1u,
		QueryPathInfoRsp,
		QueryPathKeyInfoReq,
		QueryPathKeyInfoRsp,
		PullReq,
		PullRsp,
		TransferFileReq,
		TransferFileRsp,
		CreateDirectoryReq,
		CreateDirectoryRsp,
		DeleteReq,
		DeleteRsp,
		RenameReq,
		RenameRsp,
		QueryDeviceInfoReq,
		QueryDeviceInfoRsp,
		NewFolderReq,
		NewFolderRsp
	}
}
