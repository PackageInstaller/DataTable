using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/播放屏幕特效")]
public class DzScreenEffectAsset : DzPlayableAssetBase
{
	[SerializeField]
	private MPCOGOJOMCK _effectType;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string ClipName => "播放屏幕特效";

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		AHAJGKNAFOI aHAJGKNAFOI = JIIDFEPFEID.HKMIGCJLPHO<AHAJGKNAFOI>(this);
		aHAJGKNAFOI.OJCCLPHJJGB = _effectType;
		return aHAJGKNAFOI;
	}
}
