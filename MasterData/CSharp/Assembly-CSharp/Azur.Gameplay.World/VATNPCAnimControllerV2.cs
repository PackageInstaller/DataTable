using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using GPUSkinInstancing;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using ProximaWebSocketSharp;
using UnityEngine;

namespace Azur.Gameplay.World;

public class VATNPCAnimControllerV2 : MonoBehaviour
{
	public GPUSkinNPCController m_GPUAnimControl;

	public bool IsOffilineInited;

	public List<VATAnimStateRecyclable> animStates = new List<VATAnimStateRecyclable>();

	private Dictionary<string, int> m_StateName2ThisIndex = new Dictionary<string, int>();

	[SerializeField]
	[Tooltip("默认播放第一个, 默认为Idle")]
	private int m_CurrentUpdateIndex;

	private Action m_CachedOnAnimComplete;

	private string m_CurrentIdle;

	private Action<string> m_OnAnimComplete;

	public EventListHandler<string> onAnimStateExit;

	private string m_GoName;

	private int m_FakeMoveStateEnum;

	private string goName => m_GoName ?? (m_GoName = gameObject.name);

	public void Init()
	{
		if (!IsOffilineInited)
		{
			MJLog.LogError("VATAnimController: 没有离线初始化, Name: {0}", goName, ELogModule.WorldNpc);
			return;
		}
		m_OnAnimComplete = OnAnimComplete;
		InitAnimStates();
		onAnimStateExit = new EventListHandler<string>();
		m_GPUAnimControl.AddOnAnimGroupReplacedListener(OnAnimGroupReplaced);
		m_CurrentIdle = "story_idle";
		PlayAnim(m_CurrentIdle);
	}

	public void Dispose()
	{
		m_GPUAnimControl.RemoveOnAnimGroupReplacedListener(OnAnimGroupReplaced);
	}

	public void UpdateController(float dt)
	{
		if (animStates.Count != 0)
		{
			UpdateForMoving();
			animStates.get_Item(m_CurrentUpdateIndex).Update(dt);
		}
	}

	public void SetCurrentIdle(string idleAnimName)
	{
		m_CurrentIdle = idleAnimName;
	}

	public void Back2Idle()
	{
		PlayAnim(m_CurrentIdle);
	}

	public bool PlayAnim(string stateName, float crossFadeTime = 0.1f, float atNormalizedTime = 0f, Action completeCallback = null)
	{
		if (!IsOffilineInited)
		{
			MJLog.LogError("VATAnimController: 播放动画失败, 尚未离线初始化, Name: {0}", goName, ELogModule.WorldNpc);
			return false;
		}
		return PlayAnim_Internal(stateName, crossFadeTime, atNormalizedTime, completeCallback);
	}

	public void PauseAnim()
	{
		m_GPUAnimControl.Pause(isPause: true);
	}

	public void ResumeAnim()
	{
		m_GPUAnimControl.Pause(isPause: false);
	}

	public void GetCurrentAnimInfo(out string stateName, out float normalizedTime)
	{
		VATAnimStateRecyclable vATAnimStateRecyclable = animStates.get_Item(m_CurrentUpdateIndex);
		stateName = vATAnimStateRecyclable.StateName;
		normalizedTime = vATAnimStateRecyclable.CurrentNormalizedTime;
	}

	public bool TryGetAnimInfo(string animName, out float length)
	{
		length = 1f;
		if (!TryGetAnimState(animName, out var animState))
		{
			return false;
		}
		length = animState.AnimLength;
		return true;
	}

	public bool PlayAnimFading(string currentState, float currentNormalizeTime, string nextState, float nextNormalizeTime, float fadeTime, Action completeCallback = null)
	{
		m_CachedOnAnimComplete = completeCallback;
		if (!TryGetAnimIndex(currentState, out var index))
		{
			return PlayAnim_Internal(nextState, 0.1f, currentNormalizeTime);
		}
		if (!TryGetAnimIndex(nextState, out var index2))
		{
			return PlayAnim_Internal(index, 0.1f, nextNormalizeTime);
		}
		int animIndex = animStates.get_Item(index).AnimIndex;
		int animIndex2 = animStates.get_Item(index2).AnimIndex;
		return m_GPUAnimControl.PlayAnimationIdFading(animIndex, currentNormalizeTime, animIndex2, nextNormalizeTime, fadeTime);
	}

	private bool PlayAnim_Internal(string stateName, float crossFadeTime = 0.1f, float atNormalizedTime = 0f, Action onComplete = null)
	{
		if (!TryGetAnimIndex(stateName, out var index))
		{
			onComplete?.Invoke();
			OnAnimComplete(stateName);
			return false;
		}
		return PlayAnim_Internal(index, crossFadeTime, atNormalizedTime, onComplete);
	}

	private bool PlayAnim_Internal(int thisIndex, float crossFadeTime = 0.1f, float atNormalizedTime = 0f, Action onComplete = null)
	{
		if (m_CurrentUpdateIndex > 0 && m_CurrentUpdateIndex < animStates.Count)
		{
			animStates.get_Item(m_CurrentUpdateIndex).Stop();
		}
		m_CurrentUpdateIndex = thisIndex;
		animStates.get_Item(thisIndex).Start(atNormalizedTime);
		int animIndex = animStates.get_Item(thisIndex).AnimIndex;
		bool flag = m_GPUAnimControl.PlayAnimationId(animIndex, atNormalizedTime, crossFadeTime);
		if (!flag || animStates.get_Item(thisIndex).IsLoop)
		{
			if (onComplete != null)
			{
				onComplete();
				return flag;
			}
		}
		else
		{
			m_CachedOnAnimComplete = onComplete;
		}
		return flag;
	}

	private void OnAnimComplete(string animName)
	{
		if (AutoPlayNextAnim(animName))
		{
			onAnimStateExit.Invoke(animName);
		}
		m_CachedOnAnimComplete?.Invoke();
		m_CachedOnAnimComplete = null;
	}

	private bool AutoPlayNextAnim(string currentAnim)
	{
		if (!TryGetAnimState(currentAnim, out var animState))
		{
			return false;
		}
		string nextAnimName = animState.NextAnimName;
		if (nextAnimName.IsNullOrEmpty())
		{
			return false;
		}
		PlayAnim_Internal(nextAnimName);
		return true;
	}

	public bool HasAnimState(string stateName)
	{
		return m_StateName2ThisIndex.ContainsKey(stateName);
	}

	private bool TryGetAnimIndex(string stateName, out int index)
	{
		if (!m_StateName2ThisIndex.TryGetValue(stateName, out index))
		{
			index = 0;
			return true;
		}
		return true;
	}

	private bool TryGetAnimState(string stateName, out VATAnimStateRecyclable animState)
	{
		if (!TryGetAnimIndex(stateName, out var index))
		{
			animState = null;
			return false;
		}
		animState = animStates.get_Item(index);
		return true;
	}

	public bool IsLoopState(string stateName)
	{
		if (!TryGetAnimIndex(stateName, out var index))
		{
			return false;
		}
		return animStates.get_Item(index).IsLoop;
	}

	public void SetFakeMoveStateEnum(int stateEnum)
	{
		m_FakeMoveStateEnum = stateEnum;
	}

	private void UpdateForMoving()
	{
		if (m_CurrentUpdateIndex < 0 || m_CurrentUpdateIndex >= animStates.Count)
		{
			return;
		}
		if (m_FakeMoveStateEnum > 0)
		{
			if (animStates.get_Item(m_CurrentUpdateIndex).AnimName == "story_idle")
			{
				PlayAnim_Internal("Walk", 0.3f);
			}
		}
		else if (animStates.get_Item(m_CurrentUpdateIndex).AnimName == "story_walk")
		{
			PlayAnim_Internal("Idle", 0.3f);
		}
	}

	public bool ReplaceAnimGroup(GPUSkinAnimGroupInfo animGroup)
	{
		return m_GPUAnimControl.ReplaceAnimGroupAsset(animGroup);
	}

	private void OnAnimGroupReplaced()
	{
		InitAnimInfos();
		InitAnimStates();
	}

	private void InitAnimInfos()
	{
		FreeOldAnimInfos();
		IReadOnlyList<AnimInfo> animInfos = m_GPUAnimControl.AnimInfos;
		for (int i = 0; i < animInfos.Count; i++)
		{
			m_GPUAnimControl.GetAnimClipInfo(i, out var animName, out var isLoop, out var animTimeLength);
			if (animName.IsNullOrEmpty())
			{
				MJLog.LogError("切换AnimGroup后初始化失败, Index: {0}, 无法获取该Index的动画信息", i, ELogModule.VAT);
				continue;
			}
			AnimInfo animInfo = animInfos.get_Item(i);
			int index = i;
			string animName2 = animInfo.animName;
			string nextStateName = string.Empty;
			AzurWorld.STPMgr?.TryGetNextStateName(animInfo.animName, out nextStateName);
			VATAnimStateRecyclable vATAnimStateRecyclable = ClassManager.Get<VATAnimStateRecyclable>();
			vATAnimStateRecyclable.Init(animName2, index, animInfo.animName, nextStateName, animTimeLength, isLoop);
			animStates.Add(vATAnimStateRecyclable);
			if (GetAnimAliasStateName(animName, out var aliasName))
			{
				VATAnimStateRecyclable vATAnimStateRecyclable2 = ClassManager.Get<VATAnimStateRecyclable>();
				vATAnimStateRecyclable2.Init(aliasName, index, animInfo.animName, nextStateName, animTimeLength, isLoop);
				animStates.Add(vATAnimStateRecyclable2);
			}
		}
	}

	private void InitAnimStates()
	{
		m_StateName2ThisIndex.Clear();
		for (int i = 0; i < animStates.Count; i++)
		{
			VATAnimStateRecyclable vATAnimStateRecyclable = animStates.get_Item(i);
			vATAnimStateRecyclable.Init(m_OnAnimComplete);
			m_StateName2ThisIndex.set_Item(vATAnimStateRecyclable.StateName, i);
		}
		PlayAnim_Internal("Idle", 0.2f);
	}

	private void FreeOldAnimInfos()
	{
		for (int i = 0; i < animStates.Count; i++)
		{
			VATAnimStateRecyclable vATAnimStateRecyclable = animStates.get_Item(i);
			if (vATAnimStateRecyclable != null && vATAnimStateRecyclable.objIndex != 0)
			{
				ClassManager.Free(vATAnimStateRecyclable);
			}
		}
		animStates.Clear();
	}

	private bool GetAnimAliasStateName(string animName, out string aliasName)
	{
		bool result = true;
		aliasName = animName;
		switch (animName)
		{
		case "story_idle":
			aliasName = "Idle";
			break;
		case "story_walk":
			aliasName = "Walk";
			break;
		case "story_run":
			aliasName = "Run";
			break;
		case "Idle":
			aliasName = "story_idle";
			break;
		case "Walk":
			aliasName = "story_walk";
			break;
		case "Run":
			aliasName = "story_run";
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	public void InitAnimOffline()
	{
		m_GPUAnimControl = GetComponent<GPUSkinNPCController>();
		if (!m_GPUAnimControl)
		{
			MJLog.LogError("VATAnimController: 找不到GPUSkinNPCController");
			return;
		}
		InitAnimInfosOffline();
		IsOffilineInited = true;
	}

	private void InitAnimInfosOffline()
	{
		animStates.Clear();
		IReadOnlyList<AnimInfo> animInfos = m_GPUAnimControl.AnimInfos;
		for (int i = 0; i < animInfos.Count; i++)
		{
			m_GPUAnimControl.GetAnimClipInfo(i, out var animName, out var isLoop, out var animTimeLength);
			if (animName.IsNullOrEmpty())
			{
				Debug.LogError($"初始化失败, Index: {i}, 无法获取该Index的动画信息");
				continue;
			}
			AnimInfo animInfo = animInfos.get_Item(i);
			int index = i;
			string animName2 = animInfo.animName;
			VATAnimStateRecyclable vATAnimStateRecyclable = new VATAnimStateRecyclable();
			vATAnimStateRecyclable.Init(animName2, index, animInfo.animName, null, animTimeLength, isLoop);
			animStates.Add(vATAnimStateRecyclable);
			if (GetAnimAliasStateName(animName, out var aliasName))
			{
				VATAnimStateRecyclable vATAnimStateRecyclable2 = new VATAnimStateRecyclable();
				vATAnimStateRecyclable2.Init(aliasName, index, animInfo.animName, null, animTimeLength, isLoop);
				animStates.Add(vATAnimStateRecyclable2);
			}
		}
	}
}
