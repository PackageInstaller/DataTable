using System;
using CSnap.Client.Flows;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_UIClick))]
public class LobbyGuide_UIClick : LobbyGuideStepNodeBase
{
	private const int INDEX_X = 0;

	private const int INDEX_Y = 1;

	private const int INDEX_MIN_WIDTH = 2;

	private const int INDEX_MAX_WIDTH = 3;

	private const int INDEX_MIN_HEIGHT = 4;

	private const int INDEX_MAX_HEIGHT = 5;

	private const int INDEX_LEFT_MARGIN = 6;

	private const int INDEX_RIGHT_MARGIN = 7;

	private const int INDEX_TOP_MARGIN = 8;

	private const int INDEX_BOTTOM_MARGIN = 9;

	private const int INDEX_FONT_SIZE = 10;

	private const int INDEX_CUSTOM_BTN_X = 0;

	private const int INDEX_CUSTOM_BTN_Y = 1;

	private const int INDEX_CUSTOM_BTN_WIDTH = 2;

	private const int INDEX_CUSTOM_BTN_HEIGHT = 3;

	public string UIPath;

	public bool forcePoint;

	public bool allowOtherEvent;

	public eMaskShape maskShape;

	public int delayTimeMs;

	public int delayCreateMaskTimeMs;

	public float MaskAlpha;

	public int LanguageId;

	public float X;

	public float Y;

	public bool Reverse;

	public float MinWidth = 100f;

	public float MaxWidth = 300f;

	public float MinHeight = 50f;

	public float MaxHeight = 200f;

	public float LeftMargin = 10f;

	public float RightMargin = 10f;

	public float TopMargin = 5f;

	public float BottomMargin = 5f;

	public float CurrentFontSize = 24f;

	public bool CustomBtn;

	public float CustomBtnX;

	public float CustomBtnY;

	public float CustomBtnWidth;

	public float CustomBtnHeight;

	private long triggerMilliseconds;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		UIPath = tbData.StringParam1;
		forcePoint = tbData.BoolParam1;
		allowOtherEvent = tbData.BoolParam2;
		maskShape = (eMaskShape)tbData.IntParam1;
		delayTimeMs = tbData.IntParam2;
		delayCreateMaskTimeMs = tbData.IntParam3;
		MaskAlpha = tbData.FloatParam1;
		LanguageId = tbData.IntParam4;
		Reverse = tbData.BoolParam3;
		if (tbData.FloatArray1.Length >= 11)
		{
			float[] floatArray = tbData.FloatArray1;
			X = floatArray[0];
			Y = floatArray[1];
			MinWidth = floatArray[2];
			MaxWidth = floatArray[3];
			MinHeight = floatArray[4];
			MaxHeight = floatArray[5];
			LeftMargin = floatArray[6];
			RightMargin = floatArray[7];
			TopMargin = floatArray[8];
			BottomMargin = floatArray[9];
			CurrentFontSize = floatArray[10];
		}
		else
		{
			Error($"FloatArray1长度不匹配，期望[11]，实际[{tbData.FloatArray1.Length}]");
		}
		CustomBtn = tbData.BoolParam4;
		if (tbData.FloatArray2.Length >= 4)
		{
			float[] floatArray2 = tbData.FloatArray2;
			CustomBtnX = floatArray2[0];
			CustomBtnY = floatArray2[1];
			CustomBtnWidth = floatArray2[2];
			CustomBtnHeight = floatArray2[3];
		}
		else
		{
			Error($"FloatArray1长度不匹配，期望[4]，实际[{tbData.FloatArray2.Length}]");
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		triggerMilliseconds = DateTime.Now.Ticks / 10000;
		GuideClickData guideClickData = new GuideClickData
		{
			guideGroupId = GuideGroupId,
			guideStepId = GuideStepId,
			uiName = UIName,
			uiPath = UIPath,
			isBattleUI = false,
			forcePoint = forcePoint,
			allowOtherEvent = allowOtherEvent,
			maskShape = maskShape,
			delayTimeMs = delayTimeMs,
			delayCreateMaskTimeMs = delayCreateMaskTimeMs,
			LanguageId = LanguageId,
			LanguagePosX = X,
			LanguagePosY = Y,
			LanguagePosXReverse = ((!Reverse) ? 1 : (-1)),
			LanguageMinWidth = MinWidth,
			LanguageMaxWidth = MaxWidth,
			LanguageMinHeight = MinHeight,
			LanguageMaxHeight = MaxHeight,
			LanguageLeftMargin = LeftMargin,
			LanguageRightMargin = RightMargin,
			LanguageTopMargin = TopMargin,
			LanguageBottomMargin = BottomMargin,
			LanguageCurrentFontSize = CurrentFontSize,
			MaskAlpha = MaskAlpha,
			customBtn = CustomBtn,
			custiomBtnPosX = CustomBtnX,
			custiomBtnPosY = CustomBtnY,
			custiomBtnWidth = CustomBtnWidth,
			custiomBtnHeight = CustomBtnHeight
		};
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("GuideTutorialPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("GuideTutorialPanelController", new UIGuideTutorialData(guideClickData));
		}
		else
		{
			Signals.Get<FlowUIClickStartListenSignal>().Dispatch(guideClickData);
		}
		if (forcePoint)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (LevelUtils.ChecKWorldValid(world))
			{
				(world.GetService<IInputService>(EServiceType.Input) as InputService_Mobile)?.SetIgnoreInputTime(Time.time + (float)delayTimeMs / 1000f);
			}
		}
		Log($"[引导]监听路径点击，看看传的路径 {UIPath} uiname {UIName} guide:{GuideGroupId} step:{GuideStepId}");
	}

	protected override void OnAddListeners()
	{
		base.OnAddListeners();
		Signals.Get<FlowUIClickSignal>().AddListener(CallBack);
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
		Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
	}

	private void CallBack(bool clickTarget)
	{
		if (clickTarget)
		{
			Log("[引导][Flow]点击成功!进入下一阶段");
			triggerMilliseconds = 0L;
			OnSuccess();
		}
		else
		{
			Log("[引导][Flow]强制引导，请点击路径 " + UIPath + " uiname " + UIName);
		}
	}

	private void OnSuccess()
	{
		DoOutput("Out");
		Signals.Get<FlowGuideJumpCurrentClick>().Dispatch(arg1: true, GuideGroupId, GuideStepId);
	}
}
