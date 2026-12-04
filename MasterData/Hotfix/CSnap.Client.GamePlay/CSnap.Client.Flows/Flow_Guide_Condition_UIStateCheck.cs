using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导配置局内UI显示链【仅限局内UI】", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_UIStateCheck : Flow_Guide_Condition_Base
{
	[Header("引导id对应展示界面，【完成|正在执行】的GuideId才会出现的界面，用[;]支持多界面同时展示")]
	public Dictionary<int, string> guideActiveUIConfigList = new Dictionary<int, string>();

	private Dictionary<int, List<string>> guideActiveUIList = new Dictionary<int, List<string>>();

	private bool UIIsReady;

	private List<int> _initCompleteGuideList = new List<int>();

	public override string name => "配置局内UI显示链总控";

	protected override void RegisterPorts()
	{
		mInput = AddFlowInput("INPUT", PointerIn, "In");
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		UIIsReady = false;
		InitConfig();
		Signals.Get<InGameAllPanelOpenSignal>().AddListener(UIReady);
		Signals.Get<FlowGuideGroupStepJump>().AddListener(NotifyUIShow);
		Signals.Get<FlowGuideCompleteSignal>().AddListener(NotifyUIShow);
		UIReady();
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<InGameAllPanelOpenSignal>().RemoveListener(UIReady);
		Signals.Get<FlowGuideGroupStepJump>().RemoveListener(NotifyUIShow);
		Signals.Get<FlowGuideCompleteSignal>().RemoveListener(NotifyUIShow);
	}

	private void InitConfig()
	{
		foreach (KeyValuePair<int, string> guideActiveUIConfig in guideActiveUIConfigList)
		{
			if (!string.IsNullOrEmpty(guideActiveUIConfig.Value))
			{
				string[] source = guideActiveUIConfig.Value.Split(";");
				guideActiveUIList.Add(guideActiveUIConfig.Key, Enumerable.ToList(source));
			}
		}
	}

	private void UIReady()
	{
		UIIsReady = InGameNewGuideUIProcessor.PanelAllOpen;
		if (!UIIsReady)
		{
			return;
		}
		List<string> needOperationUI = GetNeedOperationUI();
		if (MonoSingleton<UIViewManager>.Instance.GetWorld().IsStandalone)
		{
			AUIScreenController<WindowProperties> aUIScreenController = (AUIScreenController<WindowProperties>)MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId("InGameWindowController");
			if (!aUIScreenController)
			{
				return;
			}
			{
				foreach (APanelController childPanel in aUIScreenController.ChildPanels)
				{
					foreach (APanelController childPanel2 in childPanel.ChildPanels)
					{
						if (needOperationUI.Contains(childPanel2.ScreenId))
						{
							MonoSingleton<UIViewManager>.Instance.SetSingleNeedHidePanel(childPanel2.ScreenId, add: true, LockHideHUDFlag.GuideLock);
							childPanel2.Hide();
							Signals.Get<CloseSetUpInputServiceArea>().Dispatch(childPanel2.ScreenId, arg2: false);
						}
					}
				}
				return;
			}
		}
		Signals.Get<NotifySettingControlInGameWindowChildPanel>().Dispatch(GetNeedOperationUI(), arg2: false);
	}

	private List<string> GetNeedOperationUI()
	{
		List<string> list = new List<string>();
		if (_initCompleteGuideList.Count > 0)
		{
			foreach (KeyValuePair<int, List<string>> guideActiveUI in guideActiveUIList)
			{
				if (!_initCompleteGuideList.Contains(guideActiveUI.Key))
				{
					list.AddRange(guideActiveUI.Value);
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, List<string>> guideActiveUI2 in guideActiveUIList)
			{
				list.AddRange(guideActiveUI2.Value);
			}
		}
		return list;
	}

	private void NotifyUIShow(int currentGuideId, bool _)
	{
		NotifyUIShow(currentGuideId);
	}

	private void NotifyUIShow(int currentGuideId, int guideStepId)
	{
		NotifyUIShow(currentGuideId);
	}

	private void NotifyUIShow(int currentGuideId)
	{
		if (!guideActiveUIList.TryGetValue(currentGuideId, out var value) || value.Count == 0)
		{
			return;
		}
		foreach (string item in value)
		{
			MonoSingleton<UIViewManager>.Instance.SetSingleNeedHidePanel(item, add: false, LockHideHUDFlag.GuideLock);
		}
		if (MonoSingleton<UIViewManager>.Instance.GetWorld().IsStandalone)
		{
			AUIScreenController<WindowProperties> aUIScreenController = (AUIScreenController<WindowProperties>)MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId("InGameWindowController");
			if (!aUIScreenController)
			{
				return;
			}
			{
				foreach (APanelController childPanel in aUIScreenController.ChildPanels)
				{
					foreach (APanelController childPanel2 in childPanel.ChildPanels)
					{
						if (value.Contains(childPanel2.ScreenId) && MonoSingleton<UIViewManager>.Instance.CheckCanShow(childPanel2.ScreenId))
						{
							childPanel2.Show();
							Signals.Get<CloseSetUpInputServiceArea>().Dispatch(childPanel2.ScreenId, arg2: true);
						}
					}
				}
				return;
			}
		}
		Signals.Get<NotifySettingControlInGameWindowChildPanel>().Dispatch(value, arg2: true);
	}
}
