using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using cfg.common;

namespace CSnap.Server;

[Name("获取属性", 0)]
[Category("行为树/实用节点")]
public class BTAT_GetProperty : BT_ActionTask
{
	[Name("属性", 0)]
	public EPropertyEnum PropertyEnum;

	[Name("获取原始属性值（不受buff影响）", 0)]
	public BBParameter<bool> EnableOriginValue = false;

	[Name("保存到黑板", 0)]
	public BBParameter<float> Save;

	protected override void OnExecute()
	{
		base.OnExecute();
		float value = ((!EnableOriginValue.value) ? GamePlayStaticUtils.GetFinalPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, PropertyEnum) : GamePlayStaticUtils.GetOriginPropertyValue(Context.AttachedEntityWorld, Context.OwnerEntity.ID, PropertyEnum));
		if (Save != null)
		{
			Save.value = value;
		}
		EndAction(success: true);
	}
}
