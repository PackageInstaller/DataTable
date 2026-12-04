using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using cfg.common;

namespace CSnap.Server;

[Name("检查属性值大于", 0)]
[Category("实用节点")]
public class BTCT_CheckProperty : BT_ConditionTask
{
	[Name("属性", 0)]
	public EPropertyEnum PropertyEnum;

	[Name("获取原始值", 0)]
	public BBParameter<bool> EnableOriginValue = false;

	[Name("保存到行为树", 0)]
	public BBParameter<float> Save;

	[Name("比较值", 0)]
	public BBParameter<float> Compare;

	protected override bool OnCheck()
	{
		float num = ((!EnableOriginValue.value) ? GamePlayStaticUtils.GetOriginPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, PropertyEnum) : GamePlayStaticUtils.GetOriginPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, PropertyEnum));
		Save.value = num;
		return num > Compare.value;
	}
}
