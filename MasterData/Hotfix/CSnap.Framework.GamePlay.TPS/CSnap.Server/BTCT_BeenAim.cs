using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("[TODO]被某个玩家瞄准", 0)]
public class BTCT_BeenAim : BT_ConditionTask
{
	public BBParameter<int> EntityId;

	protected override bool OnCheck()
	{
		return false;
	}
}
