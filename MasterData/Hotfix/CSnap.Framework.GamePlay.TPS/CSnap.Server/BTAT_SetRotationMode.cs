using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("设置旋转模式", 0)]
[Description("设置AI的旋转模式")]
[Category("行为树/设置参数和状态")]
public class BTAT_SetRotationMode : BT_ActionTask
{
	[Name("旋转模式设置", 0)]
	public AIRotationMode RotationMode;

	[Name("开启上半身旋转", 0)]
	public BBParameter<bool> EnableUpperBodyAim = false;

	[Name("焦点目标(废弃，勿用)", 0)]
	public BBParameter<GameObject> FocusGameObject;

	[Name("焦点EntityId", 0)]
	public BBParameter<int> FocusEntityId;

	[Name("使用焦点位置", 0)]
	public BBParameter<bool> UseFocusPosition = false;

	[Name("焦点位置", 0)]
	public BBParameter<Vector3> FocusPosition = AIUtility.InvalidLocation.ToVector3();

	[Name("如果不设置焦点，清理焦点", 0)]
	public BBParameter<bool> ClearFocusWhenNotSet = false;

	protected override void OnExecute()
	{
		base.OnExecute();
		Context.Controller.SetRotationMode(RotationMode);
		if (Context.Controller != null)
		{
			if (FocusEntityId.value > 0)
			{
				Context.ControllerExtend.SetFocus((uint)FocusEntityId.value);
			}
			else if (FocusGameObject.value != null)
			{
				Context.ControllerExtend.SetFocus(FocusGameObject.value);
			}
			else if (UseFocusPosition.value && AIUtility.IsValidLocation(FocusPosition.value.ToFloat3()))
			{
				Context.Controller.SetFocalPoint(FocusPosition.value.ToFloat3());
			}
			else if (ClearFocusWhenNotSet.value)
			{
				Context.Controller.ClearFocus();
			}
		}
		MonsterRotationDataComponent component = Context.OwnerEntity.GetComponent<MonsterRotationDataComponent>();
		if (component != null)
		{
			component.bEnableUpperBodyAim = EnableUpperBodyAim.value;
		}
		EndAction(success: true);
	}
}
