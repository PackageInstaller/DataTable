using System;
using CSnap.Client.Flows;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_UIClickAllowMulti))]
public class LobbyGuide_UIClickAllowMulti : LobbyGuideStepNodeBase
{
	private const int INDEX_X = 0;

	private const int INDEX_Y = 1;

	private const int INDEX_CUSTOM_BTN_X = 0;

	private const int INDEX_CUSTOM_BTN_Y = 1;

	private const int INDEX_CUSTOM_BTN_WIDTH = 2;

	private const int INDEX_CUSTOM_BTN_HEIGHT = 3;

	public string UIPath;

	public bool allowOtherEvent;

	public eMaskShape maskShape;

	public int delayTimeMs;

	public int delayCreateMaskTimeMs;

	public float MaskAlpha;

	public int LanguageId;

	public float X;

	public float Y;

	public bool Reverse;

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
		allowOtherEvent = tbData.BoolParam2;
		maskShape = (eMaskShape)tbData.IntParam1;
		delayTimeMs = tbData.IntParam2;
		delayCreateMaskTimeMs = tbData.IntParam3;
		MaskAlpha = tbData.FloatParam1;
		LanguageId = tbData.IntParam4;
		Reverse = tbData.BoolParam3;
		if (tbData.FloatArray1.Length >= 2)
		{
			float[] floatArray = tbData.FloatArray1;
			X = floatArray[0];
			Y = floatArray[1];
		}
		else
		{
			Error($"FloatArray1长度不匹配，期望[2]，实际[{tbData.FloatArray1.Length}]");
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
			forcePoint = false,
			allowOtherEvent = allowOtherEvent,
			maskShape = maskShape,
			delayTimeMs = delayTimeMs,
			delayCreateMaskTimeMs = delayCreateMaskTimeMs,
			LanguageId = LanguageId,
			LanguagePosX = X,
			LanguagePosY = Y,
			LanguagePosXReverse = ((!Reverse) ? 1 : (-1)),
			isLeafNode = true,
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
		Log($"监听路径点击，看看传的路径 {UIPath} uiname {UIName} guide:{GuideGroupId} step:{GuideStepId}");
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
		if (delayTimeMs <= 0 || DateTime.Now.Ticks / 10000 - triggerMilliseconds >= delayTimeMs)
		{
			if (clickTarget)
			{
				Log("[GuideFlow]点击成功，请点击路径 " + UIPath + " uiname " + UIName);
				triggerMilliseconds = 0L;
				OnSuccess();
			}
			else
			{
				Log("[GuideFlow]强制引导，请点击路径 " + UIPath + " uiname " + UIName);
			}
		}
	}

	protected void OnSuccess()
	{
		DoOutput("Out");
		Signals.Get<FlowGuideJumpCurrentClick>().Dispatch(arg1: true, GuideGroupId, GuideStepId);
	}
}
