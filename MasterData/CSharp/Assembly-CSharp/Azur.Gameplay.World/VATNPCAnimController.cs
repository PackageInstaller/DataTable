using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using GPUSkinInstancing;
using Lens.Gameplay.Modules.BigWorld;
using ProximaWebSocketSharp;
using UnityEngine;

namespace Azur.Gameplay.World;

public class VATNPCAnimController : MonoBehaviour
{
	public GPUSkinInstancingPreview m_GPUAnimControl;

	public bool IsOffilineInited;

	public List<VATAnimState> animStates = new List<VATAnimState>();

	private Dictionary<string, int> m_StateName2ThisIndex;

	[SerializeField]
	[Tooltip("默认播放第一个, 默认为Idle")]
	private int m_CurrentUpdateIndex;

	private Action m_CachedOnAnimComplete;

	private string m_CurrentIdle;

	public EventListHandler<string> onAnimStateExit;

	private int m_FakeMoveStateEnum;

	public void Init()
	{
		if (!IsOffilineInited)
		{
			MJLog.LogError("VATAnimController: 没有离线初始化, Name: {0}", gameObject.name, ELogModule.WorldNpc);
			return;
		}
		m_StateName2ThisIndex = new Dictionary<string, int>();
		for (int i = 0; i < animStates.Count; i++)
		{
			VATAnimState vATAnimState = animStates.get_Item(i);
			vATAnimState.Init(OnAnimComplete);
			m_StateName2ThisIndex.set_Item(vATAnimState.StateName, i);
		}
		onAnimStateExit = new EventListHandler<string>();
		m_CurrentIdle = "story_idle";
		PlayAnim(m_CurrentIdle);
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
			MJLog.LogError("VATAnimController: 播放动画失败, 尚未离线初始化, Name: {0}", gameObject.name, ELogModule.WorldNpc);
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

	public void GetCurrentAnimInfo(out string animName, out float normalizedTime)
	{
		VATAnimState vATAnimState = animStates.get_Item(m_CurrentUpdateIndex);
		animName = vATAnimState.AnimName;
		normalizedTime = vATAnimState.CurrentNormalizedTime;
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
		animStates.get_Item(m_CurrentUpdateIndex).Stop();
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
		string text = (animState.IsReturnIdle ? m_CurrentIdle : animState.NextAnimName);
		if (text.IsNullOrEmpty())
		{
			return false;
		}
		PlayAnim_Internal(text);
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
			MJLog.LogError("VATAnimController: 找不到对应的Anim: stateName: {0}, goName: {1}", stateName, name, ELogModule.WorldNpc);
			return false;
		}
		return true;
	}

	private bool TryGetAnimState(string stateName, out VATAnimState animState)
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
		if (m_FakeMoveStateEnum > 0)
		{
			if (animStates.get_Item(m_CurrentUpdateIndex).AnimName == "story_idle")
			{
				PlayAnim_Internal("Walk");
			}
		}
		else if (animStates.get_Item(m_CurrentUpdateIndex).AnimName == "Walk")
		{
			PlayAnim_Internal("Idle");
		}
	}
}
