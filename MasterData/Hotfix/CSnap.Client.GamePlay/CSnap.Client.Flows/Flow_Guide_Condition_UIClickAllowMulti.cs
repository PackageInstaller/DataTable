using System;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;
using cfg.common;

namespace CSnap.Client.Flows;

[Name("引导监听UI路径点击(弱引导！)", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_UIClickAllowMulti : Flow_Guide_Condition_UIBase
{
	[Header("点击UI的路径，这控件前身一般得跟着检查UI界面或者开启UI界面")]
	[GuideNodeField(E_GuideNodeFieldType.STRING_PARAM_1, "点击UI的路径，这控件前身一般得跟着检查UI界面或者开启UI界面")]
	public string UIPath;

	[Header("是否允许其他点击")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_2, "是否允许其他点击")]
	public bool allowOtherEvent;

	[Header("点击引导表现类型")]
	public eMaskShape maskShape;

	[Header("局内按钮 <color=cyan>局内操作UI点击需要开启这个开关</color>")]
	public bool IsBattleUI;

	[Header("局内按钮的<color=cyan>KeyCode</color> 不清楚可以问一下程序")]
	public EInputParam IsBattleUIKeyCode;

	[Header("局内按钮的<color=cyan>BtnIndex</color>和上面的类似，用于安卓平台")]
	public PlayerInputType IsBattleUIIndex;

	[Header("延迟触发点击时间，以防玩家点击过快把引导内容给直接跳过，单位毫秒")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_2, "延迟触发点击时间，以防玩家点击过快把引导内容给直接跳过，单位毫秒")]
	public int delayTimeMs;

	[Header("延迟绘制mask的时间，用于某些按钮会有layout等不可控因素")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_3, "延迟绘制mask的时间，用于某些按钮会有layout等不可控因素")]
	public int delayCreateMaskTimeMs;

	[Header("压暗遮罩alpha")]
	[GuideNodeField(E_GuideNodeFieldType.FLOAT_PARAM_1, "压暗遮罩alpha")]
	public float maskAlpha;

	[Header("多语言id")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_4, "多语言id")]
	public int LanguageId;

	[Header("多语言坐标X")]
	public float X;

	[Header("多语言坐标Y")]
	public float Y;

	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_3, "多语言是否反转")]
	[Header("多语言是否反转")]
	public bool Reverse;

	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_4, "是否开启自定义按钮")]
	[Header("是否开启自定义按钮")]
	public bool CustomBtn;

	[Header("自定义按钮坐标X")]
	public float CustomBtnX;

	[Header("自定义按钮坐标Y")]
	public float CustomBtnY;

	[Header("自定义按钮宽度")]
	public float CustomBtnWidth;

	[Header("自定义按钮高度")]
	public float CustomBtnHeight;

	private long triggerMilliseconds;

	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_1, "点击引导表现类型,0=None,1=Rectangle,2=Round")]
	public int maskShapeInt => (int)maskShape;

	[GuideNodeField(E_GuideNodeFieldType.FLOAT_ARRAY_1, "多语言位置参数数组，长度为2：[坐标X,坐标Y]")]
	public string LangParams => $"{X},{Y}";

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
			return $"监听界面点击(叶子节点)\n <color=#95ff00>界面:{UIName}\n 指定路径:{UIPath}</color>,\n是否强制点击:{false}" + text + GetJumpPoint();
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
			MaskAlpha = maskAlpha,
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

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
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
				base.OnSuccess();
				Signals.Get<FlowUIClickSignal>().RemoveListener(CallBack);
			}
			else
			{
				Log("[GuideFlow]强制引导，请点击路径 " + UIPath + " uiname " + UIName);
			}
		}
	}

	protected override void OnSuccess()
	{
		base.OnSuccess();
		Signals.Get<FlowGuideJumpCurrentClick>().Dispatch(arg1: true, GuideGroupId, GuideStepId);
	}
}
