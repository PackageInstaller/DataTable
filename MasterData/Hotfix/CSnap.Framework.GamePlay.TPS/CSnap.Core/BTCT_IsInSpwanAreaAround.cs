using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("是否在出生点附近", 0)]
[Category("团竞/Bot")]
public class BTCT_IsInSpwanAreaAround : BT_ConditionTask
{
	public BBParameter<float> Radius;

	protected override bool OnCheck()
	{
		return RoleUtil.IsRoleInSpawnAround(Context.OwnerEntity, Radius.value);
	}
}
