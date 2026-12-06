using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;

public class UIPop_RogueSuitActive : UIBase
{
	public UILabel label_suitTip;

	public UILabel label_suit;

	public UILabel label_suitName;

	public UILabel label_suitDes;

	public UITexture texture_suitIcon;

	public UILabel label_suitLevel;

	public UIController uictrl_suitStage;

	private Action _closeAction;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEvent_SuitChanged>(CallBack_RefreshSuitData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEvent_SuitChanged>(CallBack_RefreshSuitData);
	}

	private void CallBack_RefreshSuitData(int suitId, Action action)
	{
		_closeAction = action;
		GameData_RoguePluginSuit data = Singleton<DataHub>.Get().GetData<GameData_RoguePluginSuit>(suitId);
		string text = Localization.Get("PluginName" + data.Type);
		int pluginSuitActivateNumDelta = Singleton<RogueManager>.Get().GetPluginSuitActivateNumDelta(data.Type);
		GLMisc.SetText(label_suitTip, Localization.Format("UI_Rogue_PluginSuit_Active_5", data.Num + pluginSuitActivateNumDelta, text));
		GLMisc.SetText(label_suit, Localization.Format("UI_Rogue_PluginSuit_Active_6", text));
		GLMisc.SetText(label_suitName, data.Name);
		GLMisc.SetText(label_suitDes, data.Desc.Replace("{", "").Replace("}", ""));
		GLMisc.SetUITexture(texture_suitIcon, GLMisc.LoadUITexture("plugin/" + data.Icon_activate, "Rogue"));
		int val = GetNextLevelNeedNum(data) + pluginSuitActivateNumDelta;
		val = Math.Max(0, val);
		int pluginNum = Singleton<RogueManager>.Get().GetPluginNum(data.Type);
		GLMisc.SetText(label_suitLevel, $"lv.{data.Level}  {pluginNum}/{val}");
		uictrl_suitStage.Switch(data.Level);
		PlayAnim("UIPop_RogueSuitActive_Appear", 1);
	}

	private int GetNextLevelNeedNum(GameData_RoguePluginSuit suitData)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RoguePluginSuit> dataList);
		for (int num = dataList.Count - 1; num >= 0; num--)
		{
			if (dataList.get_Item(num).Type == suitData.Type && dataList.get_Item(num).Level == suitData.Level + 1)
			{
				return dataList.get_Item(num).Num;
			}
		}
		return suitData.Num;
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		_closeAction?.Invoke();
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
