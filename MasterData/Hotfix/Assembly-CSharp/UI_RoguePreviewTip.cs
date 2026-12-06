using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_RoguePreviewTip : UIBase
{
	public UILabel label_title;

	public UILabel label_desc;

	public UILabel label_name;

	[Header("战斗事件")]
	public Transform trans_battle;

	public GameObject[] arrObj_weak = new GameObject[5];

	public UIGrid grid_weak;

	public UINode_envDesc uiNode_instEnv;

	public UILayoutTable layoutTable_env;

	[Header("普通事件")]
	public Transform trans_event;

	public UITexture texture_icon;

	private int _dungeonId;

	private List<UINode_envDesc> _listEnv = new List<UINode_envDesc>();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RoguePreviewTip_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RoguePreviewTip_RefreshPanel>(CallBack_RefreshPanel);
		for (int i = 0; i < _listEnv.Count; i++)
		{
			Object.Destroy(_listEnv.get_Item(i).gameObject);
		}
		_listEnv.Clear();
	}

	public void CallBack_RefreshPanel(int type, int eventId)
	{
		if (IsBattleType(type))
		{
			GLMisc.SetActive(trans_battle, in_enable: true);
			GLMisc.SetActive(trans_event, in_enable: false);
			GameData_RogueFightEvent data = Singleton<DataHub>.Get().GetData<GameData_RogueFightEvent>(eventId);
			if (data != null)
			{
				RefreshDungeonEnv(data.DungeonId);
				GLMisc.SetText(label_title, data.Desc);
				GLMisc.SetText(label_desc, data.PreDesc);
				GLMisc.SetText(label_name, GLMisc.StringText("UI_RoguePreviewTip_Name5"));
				_dungeonId = data.DungeonId;
			}
			GameData_Rogue rougeGameData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>().GetRougeGameData();
			if (rougeGameData != null)
			{
				RefreshDungeonWeak(rougeGameData);
			}
		}
		else
		{
			GLMisc.SetActive(trans_battle, in_enable: false);
			GLMisc.SetActive(trans_event, in_enable: true);
			GameData_RogueOptionalEvent data2 = Singleton<DataHub>.Get().GetData<GameData_RogueOptionalEvent>(eventId);
			if (data2 != null)
			{
				GLMisc.SetUITexture(texture_icon, GLMisc.LoadUITexture("EventTip" + data2.Type, "Rogue/tips"));
				GLMisc.SetText(label_title, data2.Desc);
				GLMisc.SetText(label_desc, data2.PreDesc);
				GLMisc.SetText(label_name, GLMisc.StringText("UI_RoguePreviewTip_Name" + data2.Type));
			}
		}
	}

	private void RefreshDungeonWeak(GameData_Rogue data)
	{
		if (data == null)
		{
			return;
		}
		List<int> dungeonWeak = data.DungeonWeak;
		for (int i = 0; i < arrObj_weak.Length; i++)
		{
			if (dungeonWeak.Contains(i + 1))
			{
				GLMisc.SetActive(arrObj_weak[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_weak[i], in_enable: false);
			}
		}
		grid_weak.Reposition();
	}

	private void RefreshDungeonEnv(int _dungeonId)
	{
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(_dungeonId);
		if (data == null || (string.IsNullOrEmpty(data.startBuffGroupPlayer) && string.IsNullOrEmpty(data.startBuffGroupMonster)))
		{
			for (int i = 0; i < _listEnv.Count; i++)
			{
				GLMisc.SetActive(_listEnv.get_Item(i).gameObject, in_enable: false);
			}
			return;
		}
		string[] array = data.startBuffGroupPlayer.Split('|');
		string[] array2 = data.startBuffGroupMonster.Split('|');
		List<int> list = new List<int>();
		for (int j = 0; j < array.Length; j++)
		{
			if (!string.IsNullOrEmpty(array[j]))
			{
				int.TryParse(array[j], out var result);
				list.Add(result);
			}
		}
		for (int k = 0; k < array2.Length; k++)
		{
			if (!string.IsNullOrEmpty(array2[k]))
			{
				int.TryParse(array2[k], out var result2);
				list.Add(result2);
			}
		}
		if (_listEnv.Count < list.Count)
		{
			for (int l = 0; l < list.Count; l++)
			{
				GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(l));
				if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect))
				{
					if (l < _listEnv.Count)
					{
						UINode_envDesc uINode_envDesc = _listEnv.get_Item(l);
						uINode_envDesc.RefreshData(data2.icon, data2.groupEffect);
						GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
					}
					else
					{
						UINode_envDesc uINode_envDesc2 = Object.Instantiate(uiNode_instEnv, layoutTable_env.transform);
						uINode_envDesc2.RefreshData(data2.icon, data2.groupEffect);
						GLMisc.SetActive(uINode_envDesc2.gameObject, in_enable: true);
						_listEnv.Add(uINode_envDesc2);
					}
				}
			}
		}
		else
		{
			for (int m = 0; m < _listEnv.Count; m++)
			{
				UINode_envDesc uINode_envDesc3 = _listEnv.get_Item(m);
				if (m < list.Count)
				{
					GameData_BuffGroupEx data3 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(m));
					if (data3 != null && !string.IsNullOrEmpty(data3.groupEffect))
					{
						uINode_envDesc3.RefreshData(data3.icon, data3.groupEffect);
						GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
					}
				}
				else
				{
					GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
				}
			}
		}
		layoutTable_env.Reposition();
	}

	public void CB_EnemyInfo()
	{
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(_dungeonId);
		if (data != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_DungeonInfo>()?.Invoke(data);
		}
	}

	private bool IsBattleType(int type)
	{
		if (type != 5 && type != 6)
		{
			return type == 7;
		}
		return true;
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
