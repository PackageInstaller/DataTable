using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_RogueCollect : UIBase
{
	public DEffect_Toggle dEffect_Toggle;

	public UIController uictrl_panel;

	public UILabel label_coin;

	[Header("套装")]
	public NewCommonLoopScrollList loopScrollListPluginSuit;

	[Header("词条")]
	public NewCommonLoopScrollList loopScrollListPlugin;

	[Header("奇物")]
	public NewCommonLoopScrollList loopScrollListSupply;

	private List<int> _supplyIdList = new List<int>();

	private List<int> _pluginIdList = new List<int>();

	private List<List<GameData_RoguePluginSuit>> _suitDataList = new List<List<GameData_RoguePluginSuit>>();

	public override void Init()
	{
		base.Init();
		loopScrollListPluginSuit.refreshFunc = RefreshPluginSuitItem;
		loopScrollListPlugin.refreshFunc = RefreshPluginItem;
		loopScrollListSupply.refreshFunc = RefreshSupplyItem;
		InitRogueData();
		CB_ClickPluginSuit();
		GLMisc.SetText(label_coin, Singleton<RogueManager>.Get().GetChallengeBase()?.bag?.money.ToString());
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_RogueCollect", PrefabName);
	}

	private void InitRogueData()
	{
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (challengeBase == null && challengeBase.bag == null)
		{
			return;
		}
		_supplyIdList = new List<int>(challengeBase.bag.supply);
		_pluginIdList = new List<int>(challengeBase.bag.plugin);
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RoguePluginSuit> dataList);
		Dictionary<int, List<GameData_RoguePluginSuit>> dictionary = new Dictionary<int, List<GameData_RoguePluginSuit>>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		for (int i = 0; i < dataList.Count; i++)
		{
			int type = dataList.get_Item(i).Type;
			if (!dictionary2.TryGetValue(type, out var value))
			{
				value = Singleton<RogueManager>.Get().GetPluginNum(type);
				dictionary2.Add(type, value);
			}
			if (value != 0)
			{
				if (!dictionary.ContainsKey(type))
				{
					dictionary.Add(type, new List<GameData_RoguePluginSuit>());
				}
				dictionary.get_Item(type).Add(dataList.get_Item(i));
			}
		}
		foreach (KeyValuePair<int, List<GameData_RoguePluginSuit>> item in dictionary)
		{
			_suitDataList.Add(item.Value);
		}
		_suitDataList.Sort((List<GameData_RoguePluginSuit> a, List<GameData_RoguePluginSuit> b) =>
		{
			int pluginLevel = Singleton<RogueManager>.Get().GetPluginLevel(a.get_Item(0).Type);
			int pluginLevel2 = Singleton<RogueManager>.Get().GetPluginLevel(b.get_Item(0).Type);
			if (pluginLevel == pluginLevel2)
			{
				int pluginNum = Singleton<RogueManager>.Get().GetPluginNum(a.get_Item(0).Type);
				int pluginNum2 = Singleton<RogueManager>.Get().GetPluginNum(b.get_Item(0).Type);
				if (pluginNum == pluginNum2)
				{
					return a.get_Item(0).Type.CompareTo(b.get_Item(0).Type);
				}
				return pluginNum2.CompareTo(pluginNum);
			}
			return pluginLevel2.CompareTo(pluginLevel);
		});
	}

	private void RefreshPluginSuitItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _suitDataList.Count)
		{
			return;
		}
		UIComponent_RogueSuit component = trans.GetComponent<UIComponent_RogueSuit>();
		if (!(component == null))
		{
			List<GameData_RoguePluginSuit> list = _suitDataList.get_Item(dataIndex);
			if (list.Count != 0)
			{
				int pluginSuitLevel = Singleton<RogueManager>.Get().GetPluginSuitLevel(list.get_Item(0).Type);
				component.RefreshData(list, pluginSuitLevel);
			}
		}
	}

	private void RefreshPluginItem(int dataIndex, Transform trans)
	{
		if (dataIndex < _pluginIdList.Count)
		{
			UIComponent_RogueCollect component = trans.GetComponent<UIComponent_RogueCollect>();
			if (!(component == null))
			{
				int id = _pluginIdList.get_Item(dataIndex);
				GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(id);
				component.RefreshData(data);
			}
		}
	}

	private void RefreshSupplyItem(int dataIndex, Transform trans)
	{
		if (dataIndex < _supplyIdList.Count)
		{
			UIComponent_RogueCollect component = trans.GetComponent<UIComponent_RogueCollect>();
			if (!(component == null))
			{
				int id = _supplyIdList.get_Item(dataIndex);
				GameData_RogueSupply data = Singleton<DataHub>.Get().GetData<GameData_RogueSupply>(id);
				component.RefreshData(data, Singleton<RogueManager>.Get().GetSupplyInfo(data.ID)?.effectiveRelease ?? (-1));
			}
		}
	}

	public void CB_ClickPluginSuit()
	{
		int index = 0;
		dEffect_Toggle.SwitchTo(index, () =>
		{
			if (_pluginIdList.Count == 0)
			{
				uictrl_panel.Switch(3);
			}
			else
			{
				uictrl_panel.Switch(index);
				loopScrollListPluginSuit.RefreshList(_suitDataList.Count);
			}
		});
	}

	public void CB_ClickPlugin()
	{
		int index = 1;
		dEffect_Toggle.SwitchTo(index, () =>
		{
			if (_pluginIdList.Count == 0)
			{
				uictrl_panel.Switch(3);
			}
			else
			{
				uictrl_panel.Switch(index);
				loopScrollListPlugin.RefreshList(_pluginIdList.Count);
			}
		});
	}

	public void CB_ClickSupply()
	{
		int index = 2;
		dEffect_Toggle.SwitchTo(index, () =>
		{
			if (_supplyIdList.Count == 0)
			{
				uictrl_panel.Switch(3);
			}
			else
			{
				uictrl_panel.Switch(index);
				loopScrollListSupply.RefreshList(_supplyIdList.Count);
			}
		});
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
