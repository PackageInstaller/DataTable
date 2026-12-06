using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;

public class UI_DungeonInfo : UIBase
{
	public UILabel uiLabel_name;

	public UILabel[] arrLabel_desc = new UILabel[3];

	public UICtrl_enemyList uiCtrl_enemyList;

	public UIPanel uiPanel_desc;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_DungeonInfo>(CallBack_DungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_EnemyInfo>(CallBack_EnemyInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_ShowEnemyInfo>(CallBack_SelectEnemy);
		SSReport.ssReportDungeon.viewDungeonMonster = true;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_DungeonInfo>(CallBack_DungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_EnemyInfo>(CallBack_EnemyInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_ShowEnemyInfo>(CallBack_SelectEnemy);
	}

	private void CallBack_DungeonInfo(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null)
		{
			return;
		}
		string[] array = dungeonData.monstGroup.Split('|');
		List<GameData_DungeonEnemy> list = new List<GameData_DungeonEnemy>();
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				GameData_DungeonEnemy data = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result);
				if (data != null)
				{
					list.Add(data);
				}
			}
		}
		uiCtrl_enemyList.RefreshData(list, (GameData_DungeonEnemy enemyData) =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ShowEnemyInfo>()?.Invoke(enemyData);
		});
	}

	private void CallBack_EnemyInfo(List<GameData_DungeonEnemy> listEnemy)
	{
		if (listEnemy != null)
		{
			uiCtrl_enemyList.RefreshData(listEnemy, (GameData_DungeonEnemy data) =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ShowEnemyInfo>()?.Invoke(data);
			});
		}
	}

	private void CallBack_SelectEnemy(GameData_DungeonEnemy enemyData)
	{
		if (enemyData == null)
		{
			return;
		}
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel_desc);
		uiLabel_name.text = enemyData.name;
		for (int i = 0; i < arrLabel_desc.Length; i++)
		{
			if (i < enemyData.desc.Length)
			{
				arrLabel_desc[i].text = GLMisc.ReplaceSpace(enemyData.desc[i]);
			}
			else
			{
				arrLabel_desc[i].text = string.Empty;
			}
		}
		uiCtrl_enemyList.RefreshSelect(enemyData.ID);
	}
}
