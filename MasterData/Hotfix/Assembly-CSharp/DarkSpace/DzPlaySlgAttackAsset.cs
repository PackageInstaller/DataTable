using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/播放slg战斗Timeline")]
public class DzPlaySlgAttackAsset : DzPlayableAssetBase
{
	[SerializeField]
	private List<DzSkillEvent> _events;

	public override BFBFFFEOIMP UpdateType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string ClipName => "播放slg战斗timeline";

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		return JIIDFEPFEID.HKMIGCJLPHO<CIKPGOIOPMA>(this);
	}
}
