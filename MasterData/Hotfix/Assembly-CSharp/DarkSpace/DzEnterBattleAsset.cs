using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace DarkSpace;

[DisplayName("暗区节点/进入战斗SlgTimeline")]
public class DzEnterBattleAsset : DzPlayableAssetBase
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

	public override string ClipName => "进入战斗SlgTimeline";

	public override JIIDFEPFEID LNBCJHKBOEF()
	{
		return JIIDFEPFEID.HKMIGCJLPHO<GABLKIFAEEI>(this);
	}
}
