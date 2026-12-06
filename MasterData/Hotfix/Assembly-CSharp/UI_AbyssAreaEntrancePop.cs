using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_AbyssAreaEntrancePop : UIBase
{
	private static readonly string DUNGEON_TYPE_SIGN = "UI_DungeonEntancePop_Sign";

	private static readonly string DUNGEON_PLAY_ICON = "DungeonPlay";

	[Header("关卡类型")]
	public UI2DSprite uiSprite_type;

	public UILabel uiLabel_type;

	public UILabel uiLabel_title;

	public UILabel label_score;

	public UIController uIController;

	[Header("关卡环境")]
	public UINode_envDesc uiNode_instEnv;

	public UILayoutTable layoutTable_env;

	public UIPanel uiPanel_env;

	public UI2DSprite uiSprite_envMore;

	[Header("消耗")]
	public UILabel uiLabel_freeCount;

	public UILabel uiLabel_ticketCount;

	public UI2DSprite uiSprite_ticket;

	public GameObject uiObj_free;

	public GameObject uiObj_ticket;

	private Ctrl_AbyssArea ctrl_AbyssArea;

	private List<UINode_envDesc> _listEnv = new List<UINode_envDesc>();

	private float _envHeight;

	public override void Init()
	{
		base.Init();
		ctrl_AbyssArea = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssArea>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssAreaEntrancePop_InitPop>(CallBack_InitPop);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (uiPanel_env.height - uiPanel_env.clipOffset.y < _envHeight)
		{
			uiSprite_envMore.alpha = 1f;
		}
		else
		{
			uiSprite_envMore.alpha = 0f;
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssAreaEntrancePop_InitPop>(CallBack_InitPop);
		for (int i = 0; i < _listEnv.Count; i++)
		{
			Object.Destroy(_listEnv.get_Item(i).gameObject);
		}
		_listEnv.Clear();
	}

	private void CallBack_InitPop(GameData_AbyssStage abyssStageData, ProtoData_NewAbyss_StageRecord abyssAreaInfo)
	{
		if (abyssStageData == null)
		{
			return;
		}
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(abyssStageData.DungeonId);
		if (data == null)
		{
			return;
		}
		RefreshConsume();
		RefreshDungeonName(abyssStageData);
		RefreshDungeonType(data);
		RefreshDungeonEnv(data);
		if (abyssStageData.IsScoreDungeon == 1)
		{
			if (abyssStageData.DungeonType == 1 || abyssStageData.DungeonType == 2)
			{
				if (abyssAreaInfo.score == 0)
				{
					uIController.Switch(2);
				}
				else
				{
					uIController.Switch(3);
				}
			}
			else if (abyssAreaInfo.score == 0)
			{
				uIController.Switch(0);
			}
			else
			{
				uIController.Switch(1);
			}
			GLMisc.SetText(label_score, abyssAreaInfo.score.ToString());
		}
		else
		{
			uIController.Switch(4);
		}
	}

	private void RefreshDungeonName(GameData_AbyssStage dungeonData)
	{
		if (dungeonData != null)
		{
			uiLabel_title.text = dungeonData.Name;
		}
	}

	private void RefreshDungeonType(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			uiSprite_type.sprite2D = MonoSingleton<UIAtlasMgr>.Get().DungeonEntrancePop.GetSprite($"{DUNGEON_PLAY_ICON}{dungeonData.typeTitle}");
			uiLabel_type.text = Localization.Get($"{DUNGEON_TYPE_SIGN}{dungeonData.typeTitle}");
		}
	}

	private void RefreshBossTexture(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null)
		{
			return;
		}
		string[] array = dungeonData.monstGroup.Split('|');
		new List<GameData_DungeonEnemy>();
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				GameData_DungeonEnemy data = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result);
				if (data != null && data.type == 4)
				{
					break;
				}
			}
		}
	}

	private void RefreshConsume()
	{
		if (Singleton<AbyssManager>.Get().Times > 0)
		{
			GLMisc.SetActive(uiObj_free, in_enable: true);
			GLMisc.SetActive(uiObj_ticket, in_enable: false);
			uiLabel_freeCount.text = Singleton<AbyssManager>.Get().Times.ToString();
			return;
		}
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_STREETFIGHT_TICKET);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(num);
		if (data != null)
		{
			GLMisc.SetActive(uiObj_free, in_enable: false);
			GLMisc.SetActive(uiObj_ticket, in_enable: true);
			uiSprite_ticket.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(num);
			if (itemNumber <= 0)
			{
				uiLabel_ticketCount.text = $"[D53B3B]{itemNumber}[-]";
			}
			else
			{
				uiLabel_ticketCount.text = itemNumber.ToString();
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_free, in_enable: true);
			GLMisc.SetActive(uiObj_ticket, in_enable: false);
			uiLabel_freeCount.text = Singleton<AbyssManager>.Get().Times.ToString();
		}
	}

	private void RefreshDungeonEnv(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null || (string.IsNullOrEmpty(dungeonData.startBuffGroupPlayer) && string.IsNullOrEmpty(dungeonData.startBuffGroupMonster)))
		{
			for (int i = 0; i < _listEnv.Count; i++)
			{
				GLMisc.SetActive(_listEnv.get_Item(i).gameObject, in_enable: false);
			}
			return;
		}
		string[] array = dungeonData.startBuffGroupPlayer.Split('|');
		string[] array2 = dungeonData.startBuffGroupMonster.Split('|');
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
				GameData_BuffGroupEx data = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(l));
				if (data != null && !string.IsNullOrEmpty(data.groupEffect))
				{
					if (l < _listEnv.Count)
					{
						UINode_envDesc uINode_envDesc = _listEnv.get_Item(l);
						uINode_envDesc.RefreshData(data.icon, data.groupEffect);
						GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
					}
					else
					{
						UINode_envDesc uINode_envDesc2 = Object.Instantiate(uiNode_instEnv, layoutTable_env.transform);
						uINode_envDesc2.RefreshData(data.icon, data.groupEffect);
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
					GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(m));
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
		layoutTable_env.Reposition();
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel_env);
		_envHeight = NGUIMath.CalculateRelativeWidgetBounds(layoutTable_env.transform).size.y;
	}

	public void CB_ClickDungeonTeamBtn()
	{
		ctrl_AbyssArea.RP_ShowDungeonTeamInfo();
	}

	public void CB_ClickEnemyInfoBtn()
	{
		ctrl_AbyssArea.RP_ShowEnemyInfo();
	}

	public void CB_ClearScore()
	{
		ctrl_AbyssArea.RP_ShowClearScorePanel();
	}

	public void CB_EnterDungeon()
	{
		ctrl_AbyssArea.RP_Prepare();
	}

	public void CB_BossInfo()
	{
		ctrl_AbyssArea.RP_BossInfo();
	}

	public void CB_GetMoreTicket()
	{
		CommonUI.ShowConfirmTips(Localization.Get("UI_Abyss_BuyTicket"), Localization.Get("Item_name_11"), null, clickSpace: false);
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
