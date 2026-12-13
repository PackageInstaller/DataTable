using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GmHeroUIController : UIControllerBase
{
	private int m_selectedCharId;

	[AutoBind("./AddHeroBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_addHeroBtn;

	[AutoBind("./GrowHeroBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_growHeroBtn;

	[AutoBind("./ResetHeroBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_resetHeroBtn;

	[AutoBind("./CharInputField", AutoBindAttribute.InitState.NotInit, false)]
	protected InputField m_charInputField;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_addHeroBtn", OnAddHeroBtnClick);
		SetButtonClickListener("m_growHeroBtn", OnGrowHeroBtnClick);
		SetButtonClickListener("m_resetHeroBtn", OnResetHeroBtnClick);
		RegEvent();
	}

	private void OnAddHeroBtnClick(UIControllerBase _1)
	{
		StartCoroutine(AddHero());
	}

	private void OnGrowHeroBtnClick(UIControllerBase _1)
	{
		StartCoroutine(GrowHero());
	}

	private void OnResetHeroBtnClick(UIControllerBase _1)
	{
		StartCoroutine(ResetHero());
	}

	private void RegEvent()
	{
		Singleton<EventManager>.Instance._0024nNb(EventID.Gm_CharSelected, (int selectedCharId) =>
		{
			m_selectedCharId = selectedCharId;
			m_charInputField.text = selectedCharId.ToString();
		});
	}

	private IEnumerator AddHero()
	{
		if (!int.TryParse(m_charInputField.text, out var result) || IsOwnSelectedChar(result))
		{
			yield break;
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"AddCharacter {result}", (int num) =>
		{
			if (num == 0)
			{
				TipWindowUITask.ShowTipWindow("操作成功,1秒后重新登陆");
				Relogin();
			}
		});
	}

	private IEnumerator GrowHero()
	{
		if (!IsOwnSelectedChar(m_selectedCharId) || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: GamePlayer gamePlayer }))
		{
			yield break;
		}
		IStaticActor staticActor = gamePlayer._0024ahD(m_selectedCharId);
		int playerLevelMax = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
		if (gamePlayer._0024VdD() < playerLevelMax)
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"SetPlayerLevel {playerLevelMax}", delegate
			{
			});
		}
		int charLevelMax = ConfigDataCharacterLevelInfo.CharLevelMax;
		if (gamePlayer._0024ahD(m_selectedCharId)._0024fbC() < charLevelMax)
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"CharacterLevelUp {m_selectedCharId} {charLevelMax}", delegate
			{
			});
		}
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_selectedCharId);
		foreach (InnerPowerBranch value in Enum.GetValues(typeof(InnerPowerBranch)))
		{
			int maxInnerPowerUnitLevel = configDataInnerPowerInfo.GetMaxInnerPowerUnitLevel(value);
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"LearnInnerPower {m_selectedCharId} {(int)value} {maxInnerPowerUnitLevel}", delegate
			{
			});
		}
		BlackJack.ProjectU.Common.CharacterInfo characterInfo = gamePlayer._0024yGD(m_selectedCharId);
		if (characterInfo == null)
		{
			yield break;
		}
		int num = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(m_selectedCharId).UpStarCounts.Count + 1;
		if (characterInfo.Star < num)
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"CharacterStarUp {m_selectedCharId} {num}", delegate
			{
			});
		}
		if (characterInfo.Weapon == null)
		{
			yield break;
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"WeaponGradeUp {characterInfo.Weapon.Config.GradeMax} {m_selectedCharId}", delegate
		{
		});
		int weaponEnhanceMaxLv = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv;
		if (gamePlayer._0024ahD(m_selectedCharId)._0024vDC() < weaponEnhanceMaxLv)
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"WeaponEnhance {m_selectedCharId} {weaponEnhanceMaxLv}", delegate
			{
			});
		}
		List<int> equipIdList = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(m_selectedCharId).EquipIds;
		int num2 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo()
			where keyValuePair.Value.EquipId == equipIdList.FirstOrDefault()
			select keyValuePair.Value.Section).Max();
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"EquipEnhance {m_selectedCharId} {num2}", delegate
		{
		});
		foreach (CharacterStargazingStepInfo item in staticActor._0024hjC())
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item.StepId);
			if (item.Level < configDataCharacterStargazingStepInfo.LevelNum)
			{
				CommandLineModuleNet.GMCmd.SendGMCmdReq($"setcharacterstargazinglevel {m_selectedCharId} {item.StepId} {configDataCharacterStargazingStepInfo.LevelNum}", delegate
				{
				});
			}
		}
		foreach (CharacterStargazingStepInfo item2 in staticActor._0024ijC())
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item2.StepId);
			if (item2.Level < configDataCharacterStargazingStepInfo2.LevelNum)
			{
				CommandLineModuleNet.GMCmd.SendGMCmdReq($"setcharacterbigstarlevel {m_selectedCharId} {item2.StepId} {configDataCharacterStargazingStepInfo2.LevelNum}", delegate
				{
				});
			}
		}
		if (staticActor._0024TGd())
		{
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"unlockdivineweapon {1} {m_selectedCharId}", delegate
			{
			});
			CommandLineModuleNet.GMCmd.SendGMCmdReq($"SetStarCrystalSlotRecommend {m_selectedCharId} {1}", delegate
			{
			});
		}
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"SetInnerForceMax {m_selectedCharId} {1}", delegate
		{
		});
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"SetInnerForceSkill {m_selectedCharId} {1} {0}", delegate
		{
		});
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"unlockallskins {m_selectedCharId}", delegate
		{
		});
		TipWindowUITask.ShowTipWindow("操作成功,10秒后重新登陆");
		yield return new WaitForSeconds(10f);
		Relogin();
	}

	private IEnumerator ResetHero()
	{
		yield return new WaitForSeconds(0.1f);
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"rj -c {m_selectedCharId}", (int num) =>
		{
			if (num == 0)
			{
				TipWindowUITask.ShowTipWindow("操作成功,1秒后重新登陆");
				Relogin();
			}
		});
	}

	private bool IsOwnSelectedChar(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		if (!(from charInstanceInfo in projectUPlayerContext.GetOwnedCharacters()
			select charInstanceInfo.m_charId).Contains(_1))
		{
			return false;
		}
		return true;
	}

	private void Relogin()
	{
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		LoginUITask.ReturnToLoginAndSwitchUser();
		if (UIUtility.FindUITaskWithType(typeof(LoginUITask)) is LoginUITask loginUITask)
		{
			loginUITask.DelaySecondsToEnterGame(1f);
		}
	}
}
