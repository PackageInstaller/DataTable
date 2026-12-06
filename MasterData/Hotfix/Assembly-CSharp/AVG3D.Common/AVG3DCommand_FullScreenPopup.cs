using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_FullScreenPopup : AVG3DCommandBase
{
	[DLELPAOKBDO("标题ID")]
	public long titleAvgContentId;

	[DLELPAOKBDO("提示文本ID")]
	public long hintTextAvgContentId;

	[DLELPAOKBDO("内容文本ID")]
	public long contentTextAvgContentId;

	[NMGMFFGCAHB]
	public string avatarAssetPath = "";

	[DLELPAOKBDO("名字图片资源")]
	[NMGMFFGCAHB]
	public string nameImageAssetPath = "";

	public AVG3DCommand_FullScreenPopup()
	{
		type = CBIEFGFGEBK.FullScreenPopup;
	}
}
