using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/播放表演")]
public class DzPerformShowAsset : DzPlayableAssetBase
{
	[SerializeField]
	private EPJFMFAIHGJ _dzTimelinePerformType;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public EPJFMFAIHGJ DzTimelinePerformType => _dzTimelinePerformType;

	public override string ClipName => "播放表演";

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		return JIIDFEPFEID.HKMIGCJLPHO<BLFMAMMJAIN>(this);
	}
}
