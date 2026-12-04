#define LOG_PUBLISH
using System;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;
using UnityEngine;
using cfg.common;

namespace CSnap.Client.Flows;

[Name("引导监听UI路径点击", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_UIClick : Flow_Guide_Condition_UIBase
{
	[ParadoxNotion.Design.Header("点击UI的路径，这控件前身一般得跟着检查UI界面或者开启UI界面")]
	[GuideNodeField(E_GuideNodeFieldType.STRING_PARAM_1, "点击UI的路径，这控件前身一般得跟着检查UI界面或者开启UI界面")]
	public string UIPath;

	[ParadoxNotion.Design.Header("是否是强制执行")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_1, "是否是强制执行")]
	public bool forcePoint;

	[ParadoxNotion.Design.Header("是否允许其他点击")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_2, "是否允许其他点击")]
	public bool allowOtherEvent;

	[ParadoxNotion.Design.Header("点击引导表现类型")]
	public eMaskShape maskShape;

	[ParadoxNotion.Design.Header("局内按钮 <color=cyan>局内操作UI点击需要开启这个开关</color>")]
	public bool IsBattleUI;

	[ParadoxNotion.Design.Header("局内按钮的<color=cyan>KeyCode</color> 不清楚可以问一下程序")]
	public EInputParam IsBattleUIKeyCode;

	[ParadoxNotion.Design.Header("局内按钮的<color=cyan>BtnIndex</color>和上面的类似")]
	public PlayerInputType IsBattleUIIndex;

	[ParadoxNotion.Design.Header("局内按钮的<color=cyan>BtnIndex</color>常量是否只能Flow关闭")]
	public bool IsFlowCloseHighLight;

	[ParadoxNotion.Design.Header("延迟触发点击时间，以防玩家点击过快把引导内容给直接跳过，单位毫秒")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_2, "延迟触发点击时间，以防玩家点击过快把引导内容给直接跳过，单位毫秒")]
	public int delayTimeMs;

	[ParadoxNotion.Design.Header("延迟绘制mask的时间，用于某些按钮会有layout等不可控因素")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_3, "延迟绘制mask的时间，用于某些按钮会有layout等不可控因素")]
	public int delayCreateMaskTimeMs;

	[ParadoxNotion.Design.Header("压暗遮罩alpha")]
	[GuideNodeField(E_GuideNodeFieldType.FLOAT_PARAM_1, "压暗遮罩alpha")]
	public float MaskAlpha;

	[ParadoxNotion.Design.Header("多语言id")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_4, "多语言id")]
	public int LanguageId;

	[ParadoxNotion.Design.Header("多语言坐标X")]
	[HideIf("LanguageId", "0")]
	public float X;

	[ParadoxNotion.Design.Header("多语言坐标Y")]
	[HideIf("LanguageId", "0")]
	public float Y;

	[ParadoxNotion.Design.Header("多语言是否反转")]
	[HideIf("LanguageId", "0")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_3, "多语言是否反转")]
	public bool Reverse;

	[ParadoxNotion.Design.Header("多语言最小宽度")]
	[HideIf("LanguageId", "0")]
	public float MinWidth = 100f;

	[ParadoxNotion.Design.Header("多语言最大宽度")]
	[HideIf("LanguageId", "0")]
	public float MaxWidth = 300f;

	[ParadoxNotion.Design.Header("多语言最小高度")]
	[HideIf("LanguageId", "0")]
	public float MinHeight = 50f;

	[ParadoxNotion.Design.Header("多语言最大高度")]
	[HideIf("LanguageId", "0")]
	public float MaxHeight = 200f;

	[ParadoxNotion.Design.Header("多语言左侧留白")]
	[HideIf("LanguageId", "0")]
	public float LeftMargin = 10f;

	[ParadoxNotion.Design.Header("多语言右侧留白")]
	[HideIf("LanguageId", "0")]
	public float RightMargin = 10f;

	[ParadoxNotion.Design.Header("多语言顶部留白")]
	[HideIf("LanguageId", "0")]
	public float TopMargin = 5f;

	[ParadoxNotion.Design.Header("多语言底部留白")]
	[HideIf("LanguageId", "0")]
	public float BottomMargin = 5f;

	[ParadoxNotion.Design.Header("多语言字体大小")]
	[HideIf("LanguageId", "0")]
	public float CurrentFontSize = 24f;

	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_4, "是否开启自定义按钮")]
	[ParadoxNotion.Design.Header("是否开启自定义按钮")]
	public bool CustomBtn;

	[ParadoxNotion.Design.Header("自定义按钮坐标X")]
	[HideIf("CustomBtn", "0")]
	public float CustomBtnX;

	[ParadoxNotion.Design.Header("自定义按钮坐标Y")]
	[HideIf("CustomBtn", "0")]
	public float CustomBtnY;

	[ParadoxNotion.Design.Header("自定义按钮宽度")]
	[HideIf("CustomBtn", "0")]
	public float CustomBtnWidth;

	[ParadoxNotion.Design.Header("自定义按钮高度")]
	[HideIf("CustomBtn", "0")]
	public float CustomBtnHeight;

	private long triggerMilliseconds;

	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_1, "点击引导表现类型,0=None,1=Rectangle,2=Round")]
	public int maskShapeInt => (int)maskShape;

	[GuideNodeField(E_GuideNodeFieldType.FLOAT_ARRAY_1, "多语言位置参数数组，长度为11：[坐标X,坐标Y,最小宽度,最大宽度,最小高度,最大高度,左侧留白,右侧留白,顶部留白,底部留白,字体大小]")]
	public string LangParams => $"{X},{Y},{MinWidth},{MaxWidth},{MinHeight},{MaxHeight},{LeftMargin},{RightMargin},{TopMargin},{BottomMargin},{CurrentFontSize}";

	[GuideNodeField(E_GuideNodeFieldType.FLOAT_ARRAY_2, "自定义按钮位置参数，长度为4：[坐标X,坐标Y,宽度,高度]")]
	public string CustomBtnParams => $"{CustomBtnX},{CustomBtnY},{CustomBtnWidth},{CustomBtnHeight}";

	public override string name
	{
		get
		{
			string text = "";
			if (delayTimeMs > 0)
			{
				text += $"\n延迟<color=cyan>[{(float)delayTimeMs / 1000f}秒]</color>触发";
			}
			if (LanguageId > 0)
			{
				text += $"\n多语言id:{LanguageId}";
			}
			if (IsBattleUI)
			{
				text += $"\n局内UI:{IsBattleUIIndex}";
			}
			return $"监听界面点击\n <color=#95ff00>界面:{UIName}\n 指定路径:{UIPath}</color>,\n是否强制点击:{forcePoint}" + text + GetJumpPoint();
		}
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		triggerMilliseconds = DateTime.Now.Ticks / 10000;
		Signals.Get<FlowUIClickSignal>().AddListener(CallBack);
		GuideClickData guideClickData = new GuideClickData
		{
			guideGroupId = GuideGroupId,
			guideStepId = GuideStepId,
			uiName = UIName,
			uiPath = UIPath,
			isBattleUI = IsBattleUI,
			isBattleUIKeyCode = IsBattleUIKeyCode,
			isBattleUIIndex = IsBattleUIIndex,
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
			custiomBtnHeight = CustomBtnHeight,
			IsFlowCloseHighLight = IsFlowCloseHighLight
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
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
	}

	private void CallBack(bool clickTarget)
	{
		if (clickTarget)
		{
			CSnapLogInstance.Publish("[引导][Flow]点击成功!进入下一阶段");
			triggerMilliseconds = 0L;
			base.OnSuccess();
			Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
		}
	}

	protected override void OnSuccess()
	{
		base.OnSuccess();
		Signals.Get<FlowGuideJumpCurrentClick>().Dispatch(arg1: true, GuideGroupId, GuideStepId);
	}
}
