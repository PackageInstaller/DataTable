using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.World.WorldInteract;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("石柱激活测试_主模块", 0)]
[Category("世界/玩法")]
[Description("石柱激活玩法_主模块")]
public class PlayableTestPillarClickHideNode : BasePlayableFlowNode
{
	[Name("石柱解密顺序", 0)]
	public BBParameter<string> str_stone_sequence;

	[Name("当前尝试序号", 0)]
	public BBParameter<int> CurTryIdx;

	private ValueInput<float> m_InteractRange;

	private ValueInput<float> m_InteractAngle;

	private ValueInput<string> m_BtnName;

	private bool m_TryResult;

	private FlowOutput m_OnModuleStop;

	private FlowOutput m_OnModuleSuccess;

	private FlowOutput m_OnTryInteract;

	private PlayableObjectBase m_PillarObjBase;

	private PlayableObjectBase m_HideObjBase;

	private EntityHandle m_PillarEntityHandleNew;

	private bool m_PendingHideOnNewFramework;

	private List<PlayableObjectBase> list_stones = new List<PlayableObjectBase>();

	private List<PlayableObjectBase> list_effects_0 = new List<PlayableObjectBase>();

	private StringBuilder _stringBuilder = new StringBuilder();

	private int m_stepIdx;

	private List<string> stoneSequenceStr_Answer = AzurCollectionPool<List<string>, string>.Get();

	private List<string> stoneSequenceStr_Init = AzurCollectionPool<List<string>, string>.Get();

	private List<int> list_stoneInteractSID = new List<int>();

	private List<EntityHandle> list_stoneInteractHandle = new List<EntityHandle>();

	private bool m_isFail;

	private List<int> list_curActiveStoneIdx = new List<int>();

	private float m_duration;

	private float m_finEffectTime = 2f;

	private PlayableObjectBase effect_finish;

	private List<Renderer> list_stonesRender = new List<Renderer>();

	private static readonly Color _litColor = new Color(2.996f, 2.183f, 1.083f, 1f);

	private static readonly Color _darkColor = new Color(0.08f, 0.08f, 0.08f, 1f);

	private Dictionary<int, Material> m_dic_litMat = new Dictionary<int, Material>();

	private Dictionary<int, Material> m_dic_darkMat = new Dictionary<int, Material>();

	protected override void RegisterPorts()
	{
		m_OnModuleStop = AddFlowOutput("停止玩法时");
		m_OnModuleSuccess = AddFlowOutput("成功时");
		m_OnTryInteract = AddFlowOutput("尝试交互回调");
		m_InteractRange = AddValueInput<float>("交互半径");
		m_InteractAngle = AddValueInput<float>("角色交互角度");
		m_BtnName = AddValueInput<string>("交互按钮文案");
		AddValueOutput("尝试结果", () => m_TryResult);
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		AddFlowInput("玩法结束", OnGameEndInput);
	}

	private void OnInitInput(Flow flow)
	{
		list_stones.Clear();
		list_effects_0.Clear();
		list_stoneInteractSID.Clear();
		stoneSequenceStr_Init.Clear();
		list_stoneInteractHandle.Clear();
		list_curActiveStoneIdx.Clear();
		m_stepIdx = 0;
		CurTryIdx.value = 0;
		str_stone_sequence.value.ToListString(stoneSequenceStr_Answer);
		for (int i = 1; i <= 4; i++)
		{
			_stringBuilder.Clear();
			_stringBuilder.Append("stone");
			_stringBuilder.Append(i);
			stoneSequenceStr_Init.Add(_stringBuilder.ToString());
		}
	}

	private void InitMaterials()
	{
		Renderer renderer = null;
		Material material = null;
		for (int i = 0; i < list_stonesRender.Count; i++)
		{
			renderer = list_stonesRender.get_Item(i);
			if (renderer != null)
			{
				material = new Material(renderer.sharedMaterial);
				material.color = _litColor;
				m_dic_litMat.TryAdd(i, material);
				material = new Material(renderer.sharedMaterial);
				material.color = _darkColor;
				m_dic_darkMat.TryAdd(i, material);
			}
		}
	}

	private void InitObjects(string tagType, List<PlayableObjectBase> list)
	{
		list.Clear();
		_stringBuilder.Clear();
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			CallFail();
		}
		for (int i = 1; i <= 4; i++)
		{
			_stringBuilder.Append(tagType);
			_stringBuilder.Append(i);
			playableUnit.TryGetFirstPlayableObject(_stringBuilder.ToString(), out var target);
			list.Add(target);
			_stringBuilder.Clear();
		}
	}

	private void OnStartInput(Flow flow)
	{
		ResetRuntime();
		InitObjects("stone", list_stones);
		m_isFail = false;
		for (int i = 0; i < list_stones.Count; i++)
		{
			EntityHandle entityHandle = null;
			WorldInteractObject worldInteractObject = null;
			list_stones.get_Item(i).TryGetWorldEntity(out entityHandle);
			_stringBuilder.Clear();
			_stringBuilder.Append("stone");
			_stringBuilder.Append(i + 1);
			list_stoneInteractHandle.Add(entityHandle);
			worldInteractObject = AddInteract(entityHandle, i, _stringBuilder.ToString());
			list_stoneInteractSID.Add(worldInteractObject.GetSID());
		}
		StartUpdateRunning();
	}

	private void OnGameEndInput(Flow flow)
	{
		StopUpdateRunning();
	}

	private void CallFail()
	{
		if (m_OnModuleStop.isConnected)
		{
			m_OnModuleStop.Call(default);
		}
	}

	private void CallFinish()
	{
		if (m_OnModuleSuccess.isConnected)
		{
			m_OnModuleSuccess.Call(default);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_isFail)
		{
			StopUpdateRunning();
			CallFail();
		}
		if (m_stepIdx >= 4)
		{
			StopUpdateRunning();
			CallFinish();
		}
	}

	protected override void OnStop()
	{
		ResetRuntime();
		StopUpdateRunning();
	}

	private WorldInteractObject AddInteract(EntityHandle handle, int idx, string tagStr)
	{
		WorldInteractCustomData data = ClassManager.Get<WorldInteractCustomData>();
		data.interactId = 4100;
		data.btnName = (string.IsNullOrEmpty(m_BtnName.value) ? "调查石柱" : m_BtnName.value);
		data.range = m_InteractRange.value;
		data.playerAngle = m_InteractAngle.value;
		data.actionParam = tagStr;
		data.actionCb = () =>
		{
			int idxByTag = GetIdxByTag(data.actionParam);
			int tryStoneNum = GetTryStoneNum(data.actionParam);
			m_TryResult = CheckIsRightStep(m_stepIdx, data.actionParam);
			CurTryIdx.value = tryStoneNum;
			m_OnTryInteract?.Call(default);
			if (m_TryResult)
			{
				RemoveInteractByIdx(idxByTag);
				list_curActiveStoneIdx.Add(idxByTag);
				m_stepIdx++;
			}
		};
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(handle, data.interactId);
		if (worldInteractObject == null)
		{
			ClassManager.Free(data);
			return null;
		}
		worldInteractObject.InitCustomData(data);
		return worldInteractObject;
	}

	private void RemoveInteractByIdx(int idx)
	{
		if (idx >= 0 && idx < list_stoneInteractSID.Count)
		{
			AzurWorld.InteractMgr.RemoveInteractBySId(list_stoneInteractHandle.get_Item(idx), list_stoneInteractSID.get_Item(idx));
		}
	}

	private void RemoveAllInteract()
	{
		if (list_stoneInteractSID.Count > 0)
		{
			for (int i = 0; i < list_stoneInteractSID.Count; i++)
			{
				RemoveInteractByIdx(i);
			}
		}
	}

	private void DestroyAllSpawner()
	{
		DestroyList(list_effects_0);
	}

	private void DestroyList(List<PlayableObjectBase> list)
	{
		if (list == null || list.Count == 0)
		{
			return;
		}
		foreach (PlayableObjectBase item in list)
		{
			item?.DestroyInstance();
		}
	}

	private void ResetRuntime()
	{
		StopUpdateRunning();
		RemoveAllInteract();
	}

	private bool CheckIsRightStep(int curStep, string curTag)
	{
		if (curStep < 0 || curStep >= stoneSequenceStr_Answer.Count)
		{
			return false;
		}
		if (string.Equals(curTag, stoneSequenceStr_Answer.get_Item(curStep), StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}

	private int GetIdxByTag(string tag)
	{
		return stoneSequenceStr_Init.FindIndex((string x) => x == tag);
	}

	private int GetTryStoneNum(string tag)
	{
		int num = stoneSequenceStr_Init.FindIndex((string x) => string.Equals(x, tag, StringComparison.Ordinal));
		if (num < 0)
		{
			return 0;
		}
		return num + 1;
	}

	private Renderer GetParticleRenderer(PlayableObjectBase obj)
	{
		if (!obj.TryGetWorldEntity(out var entityHandle) || !entityHandle.IsValid())
		{
			return null;
		}
		Transform transform = entityHandle.entity?.transform?.GetRawTransform();
		if (transform == null)
		{
			return null;
		}
		ParticleSystem componentInChildren = transform.GetComponentInChildren<ParticleSystem>(includeInactive: true);
		if (!(componentInChildren != null))
		{
			return null;
		}
		return componentInChildren.GetComponent<Renderer>();
	}

	private void InitStonesEffectRender()
	{
		list_stonesRender.Clear();
		Renderer renderer = null;
		foreach (PlayableObjectBase item in list_effects_0)
		{
			renderer = GetParticleRenderer(item);
			if (renderer != null)
			{
				list_stonesRender.Add(renderer);
				renderer = null;
			}
		}
	}

	private bool ForceShowAndPlayEffect(int idx)
	{
		if (idx < 0 || idx >= list_effects_0.Count)
		{
			return false;
		}
		PlayableObjectBase playableObjectBase = list_effects_0.get_Item(idx);
		if (playableObjectBase == null)
		{
			return false;
		}
		playableObjectBase.SetVisible(visible: true, EEntityHideSource.PlayableRuntimeEdit);
		if (!playableObjectBase.TryGetWorldEntity(out var entityHandle) || !entityHandle.IsValid())
		{
			return false;
		}
		Transform transform = entityHandle.entity?.transform?.GetRawTransform();
		if (transform == null)
		{
			return false;
		}
		EffectControl componentInChildren = transform.GetComponentInChildren<EffectControl>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.playOnAwake = true;
			((IEffect)componentInChildren).Play();
		}
		return true;
	}
}
