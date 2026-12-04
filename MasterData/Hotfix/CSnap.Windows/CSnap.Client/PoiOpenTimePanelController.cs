using System;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class PoiOpenTimePanelController : APanelController
{
	public GameObject LoopEffRoot;

	private MonoPoiOpenTimePanelController monoData;

	private bool mTips_60;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	private Animation mContentAnim;

	private float mContentAnimCount;

	private Action mContentAnimCallBack;

	private const string mContentAnim_CountDownLoop = "Ani_PoiOpenTimePanelController_TimeLoop";

	private const string mContentAnim_BtnShow = "Ani_PoiOpenTimePanelController_BlueShow";

	private const string mContentAnim_BtnLoop = "Ani_PoiOpenTimePanelController_BlueLoop";

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		AddUpdate();
		mTips_60 = false;
		InitBtn();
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
		PlayContentAnim_CountDownLoop();
	}

	protected override void OnHide()
	{
		ResetContentAnim();
		if (null != LoopEffRoot)
		{
			UIUtils.SetActive(LoopEffRoot, flag: false);
		}
		base.OnHide();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("PoiOpenTimePanelController");
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		UpdateTime();
	}

	private void InitBtn()
	{
		UIUtils.SetActive(monoData.btnButton.gameObject, flag: false);
		UIUtils.SetActive(monoData.txtCountdown.gameObject, flag: true);
		UIUtils.SetActive(monoData.txtTime.gameObject, flag: true);
		monoData.txtCountdownBtn.SetText(932uL);
		monoData.txtCountdown.SetText(930uL);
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
		Show();
		float num = (float)(world.CommandFrame - singletonComponent.LevelStageEnterFrame) * world.ConstantCommandFrameInterval;
		float num2 = singletonComponent.LevelStageTotalTime + singletonComponent.LevelStageTotalTimeExtend;
		float num3 = num2 - num;
		monoData.sliderPOICD.value = num3 / num2;
		monoData.txtTime.SetText(Util.TimeFormatParse((int)num3, ":", Util.TimeFormatEnum.MS, string.Empty));
		if (!mTips_60 && num3 < 60f)
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(801, 60);
			mTips_60 = true;
		}
	}

	private void OnBtnClick()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("PoiNormalSwitchVotePanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("PoiNormalSwitchVotePanelController");
		}
	}

	private void ResetContentAnim()
	{
		mContentAnim?.Stop();
		mContentAnimCallBack = null;
		mContentAnimCount = -1f;
		mContentAnim = null;
	}

	private void UpdateContentAnim()
	{
		if (!(mContentAnimCount < 0f) && mContentAnimCallBack != null && mContentAnim.isPlaying)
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

	private void PlayContentAnim_CountDownLoop()
	{
		if (TryGetContentAnim())
		{
			StopContentAnim();
			PlayContentAnim("Ani_PoiOpenTimePanelController_TimeLoop");
		}
	}

	private void PlayContentAnim_BtnShow()
	{
		if (TryGetContentAnim())
		{
			StopContentAnim();
			PlayContentAnim("Ani_PoiOpenTimePanelController_BlueShow");
			mContentAnimCallBack = PlayContentAnim_BtnLoop;
		}
	}

	private void PlayContentAnim_BtnLoop()
	{
		if (TryGetContentAnim())
		{
			StopContentAnim();
			PlayContentAnim("Ani_PoiOpenTimePanelController_BlueLoop");
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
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
			monoData = GetComponent<MonoPoiOpenTimePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
