using System.Collections.Generic;
using Azur.Gameplay.UI;
using Azur.Gameplay.UI.RewardPreview;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("打开叠叠乐玩法提交道具ui", 0)]
[Category("世界/通用/UI")]
[Description("打开叠叠乐玩法提交道具ui")]
public class OpenJengaCostUi : WorldFlowNode
{
	private Flow m_Flow;

	private bool m_IsStopping;

	private FlowOutput m_SuccessOutput;

	private FlowOutput m_LoadUiSuccOutput;

	private FlowOutput m_FailOutput;

	[Name("是否为活动叠叠乐", 0)]
	public BBParameter<int> m_IsActivity;

	private ValueInput<EntityHandle> m_CameraTarget;

	private ValueInput<EntityHandle> m_BaseEntity;

	private bool m_AnchorAuthoredCaptured;

	private Vector3 m_AnchorLocalPos;

	private Quaternion m_AnchorLocalRot = Quaternion.identity;

	private List<int> m_HiddenPlayerEntityIds = new List<int>();

	private bool m_IsListeningEntityBirth;

	protected override void RegisterPorts()
	{
		m_SuccessOutput = AddFlowOutput("Success");
		m_FailOutput = AddFlowOutput("Fail");
		m_LoadUiSuccOutput = AddFlowOutput("UI界面打开成功");
		AddFlowInput("In", OnFlowInput);
		m_CameraTarget = AddValueInput<EntityHandle>("ui相机挂接点对象");
		m_BaseEntity = AddValueInput<EntityHandle>("底座雕像");
	}

	private void OnFlowInput(Flow flow)
	{
		m_Flow = flow;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: false, "PuzzleJenga");
		SetOtherPlayerEntityVisiable(visiable: false);
		if (UIManager.GetPage(UIPageName.pagePlayableRewardPreview) != null)
		{
			return;
		}
		uint finishScore = playableUnit.GetFinishScore();
		string text = ((m_IsActivity.value == 1) ? "active" : "common");
		PagePlayableRewardPreviewOptions pagePlayableRewardPreviewOptions = ClassManager.Get<PagePlayableRewardPreviewOptions>();
		pagePlayableRewardPreviewOptions.lastScore = finishScore;
		pagePlayableRewardPreviewOptions.scoreThresholds = playableUnit.Config.playScore;
		pagePlayableRewardPreviewOptions.showRewardBox = GetShowRewardBox(playableUnit);
		pagePlayableRewardPreviewOptions.titleWordsKey = "puzzle_jenga_" + text + "_releasetotem";
		pagePlayableRewardPreviewOptions.descWordsKey = "puzzle_jenga_" + text + "_Introduction";
		pagePlayableRewardPreviewOptions.rewardCount = 3;
		pagePlayableRewardPreviewOptions.rewardDescWordsKeys = new List<string>
		{
			"puzzle_jenga_" + text + "_Introduction_gold",
			"puzzle_jenga_" + text + "_Introduction_metal",
			"puzzle_jenga_" + text + "_Introduction_wood"
		};
		pagePlayableRewardPreviewOptions.rewardIconPaths = new List<string> { "UI/Atlas/DieDieLe/tex_totemjenga_icon_03", "UI/Atlas/DieDieLe/tex_totemjenga_icon_02", "UI/Atlas/DieDieLe/tex_totemjenga_icon_01" };
		pagePlayableRewardPreviewOptions.onSubmitCallback = OnSubmitCallback;
		pagePlayableRewardPreviewOptions.onCloseCallback = OnCancelCallback;
		UIManager.Open(UIPageName.pagePlayableRewardPreview, pagePlayableRewardPreviewOptions, (bool flag) =>
		{
			if (flag)
			{
				m_LoadUiSuccOutput.Call(m_Flow);
				ChangeToCamera();
			}
		});
	}

	private bool GetShowRewardBox(PlayableUnit playableUnit)
	{
		IReadOnlyDictionary<string, bool> readOnlyDictionary = playableUnit?.node?.boolParams;
		if (readOnlyDictionary != null && readOnlyDictionary.TryGetValue("ShowRewardBox", out var value))
		{
			return value;
		}
		FlowScriptController flowScriptController = playableUnit?.node?.blueprint;
		if (flowScriptController == null)
		{
			return true;
		}
		IBlackboard blackboard = flowScriptController.blackboard;
		IBlackboard blackboard2 = ((flowScriptController.graph != null) ? flowScriptController.graph.blackboard : null);
		Variable variable = blackboard?.GetVariable("ShowRewardBox", typeof(bool));
		Variable variable2 = ((blackboard2 != null) ? blackboard2.GetVariable("ShowRewardBox", typeof(bool)) : null);
		if (variable != null || variable2 != null)
		{
			object obj = ((variable2 != null) ? variable2.value : variable.value);
			if (obj is bool)
			{
				return (bool)obj;
			}
			return true;
		}
		return true;
	}

	private void ChangeToCamera()
	{
		Transform rawTransform = m_CameraTarget.value.entity.data.transform.GetRawTransform();
		EntityHandle value = m_BaseEntity.value;
		Transform transform = ((value?.entity != null) ? value.entity.data.transform.GetRawTransform() : null);
		Transform target = rawTransform;
		Vector3 vector;
		Quaternion quaternion;
		if (transform != null)
		{
			if (!m_AnchorAuthoredCaptured)
			{
				m_AnchorLocalPos = transform.InverseTransformPoint(rawTransform.position);
				m_AnchorLocalRot = Quaternion.Inverse(transform.rotation) * rawTransform.rotation;
				m_AnchorAuthoredCaptured = true;
			}
			vector = transform.TransformPoint(m_AnchorLocalPos);
			quaternion = transform.rotation * m_AnchorLocalRot;
			Vector3 vector2 = transform.position;
			Vector3 vector3 = vector - vector2;
			vector3.y = 0f;
			Vector3 to = transform.rotation * Vector3.forward;
			to.y = 0f;
			if (vector3.sqrMagnitude > 0.0001f && to.sqrMagnitude > 0.0001f)
			{
				float num = Vector3.SignedAngle(vector3, to, Vector3.up);
				if (Mathf.Abs(num) > 0.01f)
				{
					Quaternion quaternion2 = Quaternion.AngleAxis(num, Vector3.up);
					vector = vector2 + quaternion2 * (vector - vector2);
					quaternion = quaternion2 * quaternion;
				}
			}
			target = transform;
		}
		else
		{
			vector = rawTransform.position;
			quaternion = rawTransform.rotation;
		}
		AzurWorld.WorldCameraMgr.ChangeToCamera(target, vector, quaternion, 1f);
	}

	private void OnSubmitCallback()
	{
		if (!m_IsStopping)
		{
			InputManager.SetInputmap(EInputMapType.MainPlayableInputMap, enableUI: true);
			InputManager.SetForceDisable(disable: true);
			AzurWorld.WorldCameraMgr.ExitCamera();
			EntityManager.entityBirthHandler.Remove(OnEntityBirthHideOtherPlayer);
			m_IsListeningEntityBirth = false;
			m_SuccessOutput.Call(m_Flow);
		}
	}

	private void OnCancelCallback()
	{
		if (!m_IsStopping)
		{
			AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: true, "PuzzleJenga");
			AzurWorld.WorldCameraMgr.ExitCamera();
			SetOtherPlayerEntityVisiable(visiable: true);
			m_FailOutput.Call(m_Flow);
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_IsStopping = true;
		SetOtherPlayerEntityVisiable(visiable: true);
	}

	private void SetOtherPlayerEntityVisiable(bool visiable)
	{
		if (!visiable)
		{
			RestoreHiddenPlayerEntities();
			EntityManager.entityBirthHandler.Remove(OnEntityBirthHideOtherPlayer);
			EntityManager.entityBirthHandler.Add(OnEntityBirthHideOtherPlayer);
			m_IsListeningEntityBirth = true;
			List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
			for (int i = 0; i < allAliveEntity.Count; i++)
			{
				TryHideOtherPlayerEntity(allAliveEntity.get_Item(i));
			}
		}
		else
		{
			if (m_IsListeningEntityBirth)
			{
				EntityManager.entityBirthHandler.Remove(OnEntityBirthHideOtherPlayer);
				m_IsListeningEntityBirth = false;
			}
			RestoreHiddenPlayerEntities();
		}
	}

	private void RestoreHiddenPlayerEntities()
	{
		for (int i = 0; i < m_HiddenPlayerEntityIds.Count; i++)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, m_HiddenPlayerEntityIds.get_Item(i), EEntityHideSource.PlayableBusinessLogic);
		}
		m_HiddenPlayerEntityIds.Clear();
	}

	private void OnEntityBirthHideOtherPlayer(EntityHandle handle)
	{
		if (m_IsListeningEntityBirth)
		{
			TryHideOtherPlayerEntity(handle);
		}
	}

	private void TryHideOtherPlayerEntity(EntityHandle handle)
	{
		if (handle?.entity is AliveEntity aliveEntity && (handle.GetEntity<HeroEntity>() != null || handle.GetEntity<PetEntity>() != null) && !aliveEntity.data.isMainControl)
		{
			int entityId = aliveEntity.data.entityId;
			if (!m_HiddenPlayerEntityIds.Contains(entityId))
			{
				m_HiddenPlayerEntityIds.Add(entityId);
				AzurWorld.visbleMgr.SetEntityVisible(show: false, entityId, EEntityHideSource.PlayableBusinessLogic);
			}
		}
	}
}
