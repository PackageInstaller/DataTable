using System;
using Azur.Gameplay;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageCommonCutIn")]
public class pageCommonCutIn : Page
{
	private enum EState
	{
		None,
		PreIn,
		Cutin,
		Loop,
		PreOut,
		Cutout
	}

	public const string NAME = "pageCommonCutIn";

	public const int TAG_None = 1;

	public const int TAG_UIMgr = 2;

	private TimerComponent m_timer;

	private Animation m_animation;

	private Transform extraChild;

	private float m_openStartTimestamp;

	private bool autoClose;

	private Action onOpenDelayEnd;

	private bool closeEnabled;

	private bool m_colsetype2;

	private static EState m_state;

	public static string pageName;

	public static int curTag;

	public int m_type;

	private LCutInAnimation curConfig;

	public bool isLowDevice => DeviceGradingManager.deviceGrade <= DeviceGradingManager.EDeviceGrade.Low;

	public bool CutinEnd
	{
		get
		{
			if (m_state == EState.PreIn)
			{
				return false;
			}
			return Time.time - m_openStartTimestamp >= ((curConfig != null) ? curConfig.OpenDelayTime : 0f);
		}
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		extraChild = bind.GetComponent<Transform>("extraChild");
		m_state = EState.None;
	}

	public override void OnPreOpen()
	{
		if (m_state == EState.PreIn)
		{
			m_openStartTimestamp = Time.time;
			if (options is pageCommonCutInUIOptions pageCommonCutInUIOptions2)
			{
				pageName = pageCommonCutInUIOptions2.name;
				autoClose = pageCommonCutInUIOptions2.autoClose;
				onOpenDelayEnd = pageCommonCutInUIOptions2.onOpenDelayEnd;
				_ = string.Empty;
				m_type = pageCommonCutInUIOptions2.type;
				LoadCutType(m_type);
			}
			if (curConfig == null)
			{
				throw new Exception("[pageCommonCutIn] LCutInAnimation 组件为空，无法播放动画, page:" + pageName);
			}
			m_animation = curConfig.gameObject.GetComponent<Animation>();
			if (m_animation == null)
			{
				throw new Exception("[pageCommonCutIn] Animation 组件为空，无法播放动画, page:" + pageName);
			}
			m_timer.ClearTimer();
			AnimationClip clip = m_animation.GetClip(curConfig.OpenAnimationName);
			if (!(clip != null))
			{
				throw new Exception("[pageCommonCutIn] 配置错误，未找到入场动画 page:" + pageName);
			}
			m_state = EState.Cutin;
			m_animation.Play(curConfig.OpenAnimationName);
			m_timer.AddTimerOnce("openAnimation", HandleOpenAnimationComplete, clip.length);
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Cutin);
			m_timer.AddTimerOnce("closeSafe", HandleCloseSafe, 30f);
			if (curConfig.CloseDelayTime > 0f)
			{
				closeEnabled = false;
				m_timer.AddTimerOnce("closeAnim", OnDelayCloseEnable, curConfig.CloseDelayTime);
			}
			else
			{
				closeEnabled = true;
			}
			if (onOpenDelayEnd != null)
			{
				m_timer.AddTimerOnce("openDelayEnd", OnOpenDelayEnd, curConfig.OpenDelayTime);
			}
		}
	}

	public override void OnShow()
	{
		TDInterfacetransition data = TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetData(m_type);
		if (data != null && data.openSfx != null && data.openSfx != "")
		{
			string text = (isLowDevice ? data.lowEndOpenSfx : data.openSfx);
			if (!string.IsNullOrEmpty(text))
			{
				GameAudioManager.PlaySound(text);
			}
		}
	}

	private void LoadCutType(int type)
	{
		m_colsetype2 = false;
		TDInterfacetransition data = TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetData(type);
		string text = (isLowDevice ? data.lowEndTransitionResource : data.transitionResource);
		if (string.IsNullOrEmpty(text))
		{
			text = (isLowDevice ? "UI/Pages/CutIn/pre_CutIn_Black_V2.prefab" : "UI/Pages/CutIn/pre_CutIn_Black.prefab");
		}
		GameObject gameObject = PrefabManager.Instance.Instantiate(text);
		if (!(gameObject == null))
		{
			curConfig = gameObject.GetComponentInChildren<LCutInAnimation>();
			if (!(curConfig == null))
			{
				extraChild.gameObject.SetActive(value: true);
				gameObject.transform.SetParent(extraChild, worldPositionStays: false);
			}
		}
	}

	private void HandleCloseSafe(float t)
	{
		if (m_state != EState.None)
		{
			MJLog.LogError("转场存在逻辑bug，兜底结束！page: {0}", pageName);
		}
		UIManager.Close(name);
	}

	private void HandleOpenAnimationComplete(float t)
	{
		if (m_state != EState.Cutin)
		{
			return;
		}
		if (autoClose)
		{
			m_state = EState.PreOut;
			PlayCloseAnimationAndWaitComplete();
			return;
		}
		m_state = EState.Loop;
		if (m_animation.GetClip(curConfig.LoopAnimationName) != null)
		{
			m_animation.Play(curConfig.LoopAnimationName);
		}
	}

	private void HandleCloseAnimationComplete(float t)
	{
		m_state = EState.None;
		pageName = string.Empty;
		UIManager.Close(name);
	}

	private void OnOpenDelayEnd(float t)
	{
		onOpenDelayEnd?.Invoke();
	}

	private void OnDelayCloseEnable(float t)
	{
		closeEnabled = true;
		PlayCloseAnimationAndWaitComplete();
	}

	public void PlayCloseAnimationAndWaitComplete()
	{
		if (!closeEnabled || m_state != EState.PreOut)
		{
			return;
		}
		m_state = EState.Cutout;
		AnimationClip clip = m_animation.GetClip(curConfig.CloseAnimationName);
		if (clip != null)
		{
			if (curConfig.CloseCrossFadeDuration > 0f)
			{
				m_animation.CrossFade(curConfig.CloseAnimationName, curConfig.CloseCrossFadeDuration);
			}
			else
			{
				m_animation.Play(curConfig.CloseAnimationName);
			}
			m_timer.AddTimerOnce("closeAnimationComplete", HandleCloseAnimationComplete, clip.length);
		}
		else
		{
			UIManager.Close(name);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		for (int i = 0; i < extraChild.childCount; i++)
		{
			PrefabManager.Instance.Destroy(extraChild.GetChild(i).gameObject);
		}
		m_state = EState.None;
		m_timer.ClearTimer();
		pageName = null;
		curConfig = null;
		curTag = 0;
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Cutin);
	}

	public override void Destroy()
	{
		base.Destroy();
		if (m_animation != null)
		{
			m_animation.Stop();
		}
		m_animation = null;
	}

	public void CloseCutin()
	{
		if (m_state != EState.Cutin && m_state != EState.Loop)
		{
			return;
		}
		m_state = EState.PreOut;
		PlayCloseAnimationAndWaitComplete();
		curTag = 0;
		TDInterfacetransition data = TDBaseTable<TDInterfacetransitionTable, TDInterfacetransition, int>.GetData(m_type);
		if (data != null)
		{
			string text = (isLowDevice ? data.lowEndCloseSfx : data.closeSfx);
			if (!string.IsNullOrEmpty(text))
			{
				GameAudioManager.PlaySound(text);
			}
		}
	}

	public static void PreCutin()
	{
		if (m_state == EState.None)
		{
			m_state = EState.PreIn;
		}
	}

	public static bool IsCutin()
	{
		return m_state != EState.None;
	}
}
