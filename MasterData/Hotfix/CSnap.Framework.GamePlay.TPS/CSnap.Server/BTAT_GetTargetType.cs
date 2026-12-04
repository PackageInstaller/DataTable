using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Server;

[Name("获得目标类型", 0)]
[Description("传入目标ID, 返回目标类型")]
[Category("行为树/目标")]
public class BTAT_GetTargetType : BT_ActionTask
{
	public BBParameter<int> Target;

	public BBParameter<AITargetType> Type;

	protected override void OnExecute()
	{
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)Target.value);
		if (entity == null)
		{
			EndAction(success: false);
			return;
		}
		if (entity.HasTag(1018))
		{
			Type.value = AITargetType.Turret;
		}
		else if (entity.HasTag(1001))
		{
			Type.value = AITargetType.Role;
		}
		else if (entity.HasTag(1003))
		{
			Type.value = AITargetType.Monster;
		}
		else
		{
			Type.value = AITargetType.None;
		}
		EndAction(success: true);
	}
}
