using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_DungeonEnv : UIBase
{
	private static readonly int PANEL_MIN_HEIGHT = 460;

	public UI2DSprite uiSprite_bg;

	public UINode_envDesc uiNode_instEnv;

	public UILayoutTable uiLayout_env;

	private List<UINode_envDesc> _listEnv = new List<UINode_envDesc>();

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonEnv_RefreshEnv>(CallBack_SetDungeonEnv);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DungeonEnv_RefreshBountyEnv>(CallBack_SetDungeonEnv);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonEnv_RefreshEnv>(CallBack_SetDungeonEnv);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DungeonEnv_RefreshBountyEnv>(CallBack_SetDungeonEnv);
		for (int i = 0; i < _listEnv.Count; i++)
		{
			Object.Destroy(_listEnv.get_Item(i).gameObject);
		}
		_listEnv.Clear();
	}

	public void CallBack_SetDungeonEnv(ProtoData_BountyEvent protoData)
	{
		if (protoData != null)
		{
			List<int> list = new List<int>();
			int[] traits = protoData.traits;
			for (int i = 0; i < traits.Length; i++)
			{
				GameData_WantedTraits data = Singleton<DataHub>.Get().GetData<GameData_WantedTraits>(traits[i]);
				if (data != null)
				{
					string[] array = data.StartBuffGroup.Split('|');
					for (int j = 0; j < array.Length; j++)
					{
						int.TryParse(array[j], out var result);
						list.Add(result);
					}
				}
			}
			if (list.Count > 0)
			{
				if (_listEnv.Count < list.Count)
				{
					for (int k = 0; k < list.Count; k++)
					{
						GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(k));
						if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect))
						{
							if (k < _listEnv.Count)
							{
								UINode_envDesc uINode_envDesc = _listEnv.get_Item(k);
								uINode_envDesc.RefreshData(data2.icon, data2.groupEffect);
								GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
							}
							else
							{
								UINode_envDesc uINode_envDesc2 = Object.Instantiate(uiNode_instEnv, uiLayout_env.transform);
								uINode_envDesc2.RefreshData(data2.icon, data2.groupEffect);
								GLMisc.SetActive(uINode_envDesc2.gameObject, in_enable: true);
								_listEnv.Add(uINode_envDesc2);
							}
						}
					}
				}
				else
				{
					for (int l = 0; l < _listEnv.Count; l++)
					{
						UINode_envDesc uINode_envDesc3 = _listEnv.get_Item(l);
						if (l < list.Count)
						{
							GameData_BuffGroupEx data3 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(l));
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
				uiLayout_env.Reposition();
			}
		}
		uiSprite_bg.height = GetPanelHeight();
	}

	public void CallBack_SetDungeonEnv(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			string[] array = dungeonData.startBuffGroupPlayer.Split('|');
			string[] array2 = dungeonData.startBuffGroupMonster.Split('|');
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					int.TryParse(array[i], out var result);
					list.Add(result);
				}
			}
			for (int j = 0; j < array2.Length; j++)
			{
				if (!string.IsNullOrEmpty(array2[j]))
				{
					int.TryParse(array2[j], out var result2);
					list.Add(result2);
				}
			}
			if (list.Count > 0)
			{
				if (_listEnv.Count < list.Count)
				{
					for (int k = 0; k < list.Count; k++)
					{
						GameData_BuffGroupEx data = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(k));
						if (data != null && !string.IsNullOrEmpty(data.groupEffect))
						{
							if (k < _listEnv.Count)
							{
								UINode_envDesc uINode_envDesc = _listEnv.get_Item(k);
								uINode_envDesc.RefreshData(data.icon, data.groupEffect);
								GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
							}
							else
							{
								UINode_envDesc uINode_envDesc2 = Object.Instantiate(uiNode_instEnv, uiLayout_env.transform);
								uINode_envDesc2.RefreshData(data.icon, data.groupEffect);
								GLMisc.SetActive(uINode_envDesc2.gameObject, in_enable: true);
								_listEnv.Add(uINode_envDesc2);
							}
						}
					}
				}
				else
				{
					for (int l = 0; l < _listEnv.Count; l++)
					{
						UINode_envDesc uINode_envDesc3 = _listEnv.get_Item(l);
						if (l < list.Count)
						{
							GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(l));
							if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect))
							{
								uINode_envDesc3.RefreshData(data2.icon, data2.groupEffect);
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
				uiLayout_env.Reposition();
			}
		}
		uiSprite_bg.height = GetPanelHeight();
	}

	private int GetPanelHeight()
	{
		return Mathf.Max(PANEL_MIN_HEIGHT, (int)NGUIMath.CalculateRelativeWidgetBounds(uiLayout_env.transform).size.y);
	}
}
