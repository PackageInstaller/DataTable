using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;

public class UI_RotateEnemyInfo : UIBase
{
	public UILabel uiLabel_name;

	public UILabel[] arrLabel_desc = new UILabel[3];

	public UIPanel uiPanel_desc;

	public UICtrl_enemyList uiCtrl_enemyList_upper;

	public UICtrl_enemyList uiCtrl_enemyList_lower;

	private bool isClickUpper = true;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateEnemyInfo_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_ShowEnemyInfo>(CallBack_SelectEnemy);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateEnemyInfo_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_ShowEnemyInfo>(CallBack_SelectEnemy);
	}

	private void CallBack_RefreshPanel(GameData_RotationDungeon rotationDungeon)
	{
		if (rotationDungeon == null)
		{
			return;
		}
		int dungeonId = rotationDungeon.GetDungeonId(1);
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
		if (data != null)
		{
			string[] array = data.monstGroup.Split('|');
			List<GameData_DungeonEnemy> list = new List<GameData_DungeonEnemy>();
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					GameData_DungeonEnemy data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result);
					if (data2 != null)
					{
						list.Add(data2);
					}
				}
			}
			uiCtrl_enemyList_lower.RefreshData(list, (GameData_DungeonEnemy enemyData) =>
			{
				isClickUpper = false;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ShowEnemyInfo>()?.Invoke(enemyData);
			});
		}
		int dungeonId2 = rotationDungeon.GetDungeonId(0);
		GameData_Dungeon data3 = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId2);
		if (data3 == null)
		{
			return;
		}
		string[] array2 = data3.monstGroup.Split('|');
		List<GameData_DungeonEnemy> list2 = new List<GameData_DungeonEnemy>();
		for (int num = 0; num < array2.Length; num++)
		{
			if (int.TryParse(array2[num], out var result2))
			{
				GameData_DungeonEnemy data4 = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result2);
				if (data4 != null)
				{
					list2.Add(data4);
				}
			}
		}
		uiCtrl_enemyList_upper.RefreshData(list2, (GameData_DungeonEnemy enemyData) =>
		{
			isClickUpper = true;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ShowEnemyInfo>()?.Invoke(enemyData);
		});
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
		if (isClickUpper)
		{
			uiCtrl_enemyList_upper.RefreshSelect(enemyData.ID);
			uiCtrl_enemyList_lower.RefreshSelect(0);
		}
		else
		{
			uiCtrl_enemyList_upper.RefreshSelect(0);
			uiCtrl_enemyList_lower.RefreshSelect(enemyData.ID);
		}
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
