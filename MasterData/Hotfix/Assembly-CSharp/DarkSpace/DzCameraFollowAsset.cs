using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/相机跟随")]
public class DzCameraFollowAsset : DzPlayableAssetBase
{
	[SerializeField]
	private PBAMHJACCDI cameraControlType;

	[SerializeField]
	private bool isDistanceChange;

	[SerializeField]
	public float cameraDistance;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string ClipName => "相机跟随";

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		JDCPNAIDNIJ jDCPNAIDNIJ = JIIDFEPFEID.HKMIGCJLPHO<JDCPNAIDNIJ>(this);
		jDCPNAIDNIJ.IPAOLFCEGBI = cameraDistance;
		jDCPNAIDNIJ.KECJMKKCOHG = isDistanceChange;
		jDCPNAIDNIJ.COMKBFNLMBJ = cameraControlType;
		return jDCPNAIDNIJ;
	}
}
