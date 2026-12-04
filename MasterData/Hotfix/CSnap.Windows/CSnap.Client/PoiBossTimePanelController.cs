using System;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class PoiBossTimePanelController : APanelController
{
	private MonoPoiBossTimePanelController monoData;

	public GameObject LoopEffRoot;

	private bool mTips_60;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	private Animation mContentAnim;

	private float mContentAnimCount;

	private Action mContentAnimCallBack;

	private const string mContentAnim_FadeIn = "Ani_PoiBossTimePanelController_In";

	private const string mContentAnim_FadeOut = "Ani_PoiBossTimePanelController_Out";

	private const string mContentAnim_CountDownLoop = "Ani_PoiBossTimePanelController_Loop";

	protected override void OnOpen()
	{
		base.OnOpen();
		TryGetContentAnim();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		AddUpdate();
		mTips_60 = false;
		UpdateTime();
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		RemoveUpdate();
		base.OnClose();
	}

	protected override void OnShow()
	{
		base.OnShow();
		PlayContentAnim_FadeIn();
	}

	private void DoHide()
	{
		ResetContentAnim();
		Hide();
	}

	protected override void OnHide()
	{
		PlayContentAnim_FadeOut();
		base.OnHide();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("PoiBossTimePanelController");
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		UpdateTime();
	}

	private void UpdateTime()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			CloseSelf();
			return;
		}
		PVEGameFaceDataComponent singletonComponent = world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			CloseSelf();
			return;
		}
		if (singletonComponent.LevelStageTotalTime <= 0f)
		{
			Hide();
			return;
		}
		if (!LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress))
		{
			Hide();
			return;
		}
		if (!LevelUtils.CheckLevelState(world, LevelState.Playing))
		{
			Hide();
			return;
		}
		if (!IsShow)
		{
			Show();
			return;
		}
		UpdateContentAnim();
		float num = (float)(world.CommandFrame - singletonComponent.LevelStageEnterFrame) * world.ConstantCommandFrameInterval;
		float num2 = singletonComponent.LevelStageTotalTime + singletonComponent.LevelStageTotalTimeExtend - num;
		monoData.txtTime.SetText(Util.TimeFormatParse((int)num2, ":", Util.TimeFormatEnum.MS, string.Empty));
	}

	private void ResetContentAnim()
	{
		TryGetContentAnim();
		mContentAnim?.Stop();
		mContentAnimCallBack = null;
		mContentAnimCount = -1f;
		mContentAnim = null;
	}

	private void UpdateContentAnim()
	{
		if (TryGetContentAnim() && !(mContentAnimCount < 0f) && mContentAnimCallBack != null && mContentAnim.isPlaying)
		{
			mContentAnimCount -= Time.deltaTime;
			if (!(mContentAnimCount > 0f))
			{
				mContentAnimCallBack();
			}
		}
	}

	private bool TryGetContentAnim()
	{
		if (null == mContentAnim)
		{
			mContentAnim = monoData.animContent.GetComponent<Animation>();
		}
		return null != mContentAnim;
	}

	private void StopContentAnim()
	{
		TryGetContentAnim();
		if (!(null == mContentAnim))
		{
			mContentAnim.Stop();
			mContentAnimCount = -1f;
			mContentAnimCallBack = null;
		}
	}

	private void PlayContentAnim(string _name)
	{
		if (!(null == mContentAnim))
		{
			AnimationClip clip = mContentAnim.GetClip(_name);
			if (!(null == clip))
			{
				mContentAnimCount = mContentAnim.GetClip(_name).length;
				mContentAnim.Play(_name);
			}
		}
	}

	private void PlayContentAnim_FadeIn()
	{
		if (TryGetContentAnim())
		{
			StopContentAnim();
			PlayContentAnim("Ani_PoiBossTimePanelController_In");
			mContentAnimCallBack = PlayContentAnim_CountDownLoop;
		}
	}

	private void PlayContentAnim_FadeOut()
	{
		if (TryGetContentAnim())
		{
			StopContentAnim();
			PlayContentAnim("Ani_PoiBossTimePanelController_Out");
		}
	}

	private void PlayContentAnim_CountDownLoop()
	{
		if (TryGetContentAnim())
		{
			StopContentAnim();
			PlayContentAnim("Ani_PoiBossTimePanelController_Loop");
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			DoHide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPoiBossTimePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
