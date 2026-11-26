using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【玩法通用UI】Entity上显示飘字", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("Entity上显示飘字")]
public class PlayablePopupTextNode : BasePlayableFlowNode
{
	private EntityInput<EntityHandle> m_TargetEntity;

	[Name("世界坐标偏移", 0)]
	public BBParameter<Vector3> m_WorldPosOffset = new BBParameter<Vector3>(Vector3.zero);

	[Name("UI附加偏移", 0)]
	public BBParameter<Vector2> m_UIPosOffset = new BBParameter<Vector2>(Vector3.zero);

	private ValueInput<string> m_InputText;

	private ValueInput<bool> m_IsLangStr;

	private ValueInput<float> m_Duration;

	private ValueInput<EPlayablePopupTextType> m_PopupTextType;

	private FlowInput m_Input;

	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示飘字UI", OnShow);
		AddFlowInput("隐藏飘字UI", OnHide);
		AddFlowInput("弹出飘字", OnInput);
		m_TargetEntity = AddEntityInput<EntityHandle>("目标Entity");
		m_InputText = AddValueInput<string>("飘字内容");
		m_IsLangStr = AddValueInput<bool>("是否是语言字符串").SetDefaultAndSerializedValue(v: false);
		m_Duration = AddValueInput<float>("飘字显示时长").SetDefaultAndSerializedValue(1f);
		m_PopupTextType = AddValueInput<EPlayablePopupTextType>("跳字类型").SetDefaultAndSerializedValue(EPlayablePopupTextType.None);
		m_Output = AddFlowOutput("Out");
	}

	private void OnInput(Flow f)
	{
		WorldEntity worldEntity = m_TargetEntity.value?.GetEntity<WorldEntity>();
		if (worldEntity == null || !worldEntity.IsValid())
		{
			MJLog.LogError("【PlayablePopupTextNode】目标Entity为空", ELogModule.Playable);
			return;
		}
		Vector3 worldPosition = worldEntity.data.transform.worldPosition;
		worldPosition += m_WorldPosOffset.value;
		Vector3 screenPos = CameraManager.mainCamera.WorldToScreenPoint(worldPosition);
		if (screenPos.z > 0f)
		{
			Playable?.AddComponent<PlayablePopupTextComponent>().ShowPopupText(screenPos, m_UIPosOffset.value, m_InputText.value, m_IsLangStr.value, m_Duration.value, m_PopupTextType.value);
		}
		m_Output.Call(f);
	}

	private void OnShow(Flow f)
	{
		SetUIVisible(visible: true);
	}

	private void OnHide(Flow f)
	{
		SetUIVisible(visible: false);
	}

	private void SetUIVisible(bool visible)
	{
		Playable?.GetComponent<PlayablePopupTextComponent>()?.SetVisible(visible);
	}
}
