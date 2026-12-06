using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class AbyssAreaEntranceItem : MonoBehaviour
{
	public GameObject uiObj_normal;

	public GameObject uiObj_boss;

	public GameObject uiObj_nolimit;

	public UI2DSprite sprite_bossLockBg;

	public UI2DSprite sprite_bossUnlockBg;

	public UI2DSprite sprite_enemy;

	public UILabel label_scoreBoss;

	public UILabel label_scoreEnemy;

	public UILabel label_scoreNolimit;

	public UIGrid grid_team;

	public UI2DSprite[] sprites_team;

	public UIController uIController;

	private Action _clickAction;

	public void RefreshData(GameData_AbyssStage abyssStage, int[] team, int score, bool passed, bool unlocked, Action clickAction)
	{
		_clickAction = clickAction;
		if (abyssStage == null)
		{
			return;
		}
		RefreshTeam(team);
		if (abyssStage.DungeonType == 1)
		{
			RefreshBossBg(abyssStage);
			if (abyssStage.IsScoreDungeon == 1)
			{
				GLMisc.SetText(label_scoreBoss, $"[FF8560]{score}[-] PT");
			}
			else
			{
				GLMisc.SetText(label_scoreBoss, Localization.Get("UI_AbyssMapText7"));
			}
			if (!passed)
			{
				uIController.Switch(2);
			}
			else
			{
				uIController.Switch(3);
			}
			GLMisc.SetSpriteGray(uiObj_boss, !unlocked);
		}
		else if (abyssStage.DungeonType == 2)
		{
			RefreshEnemy(abyssStage, noLimit: true);
			if (abyssStage.IsScoreDungeon == 1)
			{
				GLMisc.SetText(label_scoreNolimit, $"[FF8560]{score}[-] PT");
			}
			else
			{
				GLMisc.SetText(label_scoreNolimit, Localization.Get("UI_AbyssMapText7"));
			}
			if (!passed)
			{
				uIController.Switch(4);
			}
			else
			{
				uIController.Switch(5);
			}
			GLMisc.SetSpriteGray(uiObj_nolimit, !unlocked);
		}
		else
		{
			RefreshEnemy(abyssStage, noLimit: false);
			if (abyssStage.IsScoreDungeon == 1)
			{
				GLMisc.SetText(label_scoreEnemy, $"[FF8560]{score}[-] PT");
			}
			else
			{
				GLMisc.SetText(label_scoreEnemy, Localization.Get("UI_AbyssMapText7"));
			}
			if (!passed)
			{
				uIController.Switch(0);
			}
			else
			{
				uIController.Switch(1);
			}
			GLMisc.SetSpriteGray(uiObj_normal, !unlocked);
		}
	}

	private void RefreshBossBg(GameData_AbyssStage abyssStage)
	{
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(abyssStage.DungeonId);
		if (data == null)
		{
			return;
		}
		string[] array = data.monstGroup.Split('|');
		new List<GameData_DungeonEnemy>();
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				GameData_DungeonEnemy data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result);
				if (data2 != null && data2.type == 4)
				{
					GLMisc.SetUI2DSprite(sprite_bossLockBg, MonoSingleton<UIAtlasMgr>.Get().Abyss.GetSprite(data2.icon + "_lock"));
					GLMisc.SetUI2DSprite(sprite_bossUnlockBg, MonoSingleton<UIAtlasMgr>.Get().Abyss.GetSprite(data2.icon + "_unlock"));
					break;
				}
			}
		}
	}

	private void RefreshEnemy(GameData_AbyssStage abyssStage, bool noLimit)
	{
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(abyssStage.DungeonId);
		if (data == null)
		{
			return;
		}
		string[] array = data.monstGroup.Split('|');
		List<GameData_DungeonEnemy> list = new List<GameData_DungeonEnemy>();
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				GameData_DungeonEnemy data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonEnemy>(result);
				if (data2 != null && (data2.type == 3 || data2.type == 4))
				{
					list.Add(data2);
				}
			}
		}
		if (!noLimit)
		{
			if (list.Count > 0)
			{
				GLMisc.SetUI2DSprite(sprite_enemy, MonoSingleton<UIAtlasMgr>.Get().Enemy.GetSprite(list.get_Item(0).icon));
			}
			else
			{
				GLMisc.SetUI2DSprite(sprite_enemy, null);
			}
		}
	}

	private void RefreshTeam(int[] team)
	{
		GLMisc.HideAllChild(grid_team.transform);
		if (team == null)
		{
			return;
		}
		for (int i = 0; i < team.Length; i++)
		{
			if (i < sprites_team.Length)
			{
				GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(team[i]);
				if (data != null)
				{
					GLMisc.SetActive(sprites_team[i], in_enable: true);
					GLMisc.SetUI2DSprite(sprites_team[i], MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(data.icon));
				}
			}
		}
	}

	public void SetPosition(string pos)
	{
		VecInt2 vecInt = GLMisc.ParseVec2FromStr_noCache(pos);
		transform.localPosition = new Vector3(vecInt.x, vecInt.y, 0f);
	}

	public void CB_ClickArea()
	{
		_clickAction?.Invoke();
	}
}
