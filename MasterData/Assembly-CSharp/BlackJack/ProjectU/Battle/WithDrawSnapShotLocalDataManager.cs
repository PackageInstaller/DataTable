using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Misc;
using BlackJack.ProjectU.UI;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class WithDrawSnapShotLocalDataManager : MonoSingleton<WithDrawSnapShotLocalDataManager>
{
	private string CurrentBattleSaveDir;

	private List<int> m_tempPositiveSkills = new List<int>();

	private List<int> m_tempPassiveSkills = new List<int>();

	private List<int> m_tempPositiveSkillCDs = new List<int>();

	private List<int> m_tempPassiveSkillCDs = new List<int>();

	private bool m_currentTurnSaved;

	protected override void Init()
	{
		CurrentBattleSaveDir = string.Format("{0}{1}{2}/", Application.persistentDataPath, "/Config/WithdrawSnapShot/", GameStaticVar.gamePlayer._0024PeD());
		m_currentTurnSaved = false;
	}

	protected override void UnInit()
	{
	}

	public void Save(WithDrawSnapShot _1, int _1)
	{
		string text = JsonConvert.SerializeObject(_1);
		string dataPath = GetDataPath(_1);
		if (!Directory.Exists(CurrentBattleSaveDir))
		{
			Directory.CreateDirectory(CurrentBattleSaveDir);
		}
		FileUtility.WriteText(dataPath, text);
		FileUtility.WriteBytes(GetScreenShotPath(_1), _1.ScreenShot);
	}

	public WithDrawSnapShot Read(int _1)
	{
		WithDrawSnapShot withDrawSnapShot = JsonConvert.DeserializeObject<WithDrawSnapShot>(FileUtility.ReadText(GetDataPath(_1)));
		byte[] screenShot = FileUtility.ReadBytes(GetScreenShotPath(_1));
		withDrawSnapShot.ScreenShot = screenShot;
		return withDrawSnapShot;
	}

	public void Delete(int _1)
	{
		string dataPath = GetDataPath(_1);
		string screenShotPath = GetScreenShotPath(_1);
		if (FileUtility.IsFileExist(dataPath))
		{
			FileUtility.DeleteFile(dataPath);
		}
		if (FileUtility.IsFileExist(screenShotPath))
		{
			FileUtility.DeleteFile(screenShotPath);
		}
	}

	public void DeleteRangeTurn(int _1, int _1)
	{
		for (int i = _1; i <= _1; i++)
		{
			Delete(i);
		}
	}

	public void DeleteAll()
	{
		if (!Directory.Exists(CurrentBattleSaveDir))
		{
			return;
		}
		try
		{
			Directory.Delete(CurrentBattleSaveDir, recursive: true);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	public bool IsNeedSave()
	{
		return !m_currentTurnSaved;
	}

	public void ResetSaveState()
	{
		m_currentTurnSaved = false;
	}

	public void CreateSnapShot(int _1, Action _1 = null)
	{
		StartCoroutine(CreateSnapShotCoroutine(_1, _1));
	}

	private IEnumerator CreateSnapShotCoroutine(int _1, Action _1 = null)
	{
		bool isBattleUIShow = BattleUITask.GetUITask().IsShow();
		if (isBattleUIShow && !BattleCardGameHelper.IsCardGame())
		{
			BattleUITask.GetUITask().ShowOrHideBattleUI(false, false);
		}
		yield return new WaitForEndOfFrame();
		WithDrawSnapShot withDrawSnapShot = new WithDrawSnapShot();
		CaptureScreen(withDrawSnapShot);
		CollectActorData(withDrawSnapShot, _1);
		Save(withDrawSnapShot, _1);
		if (isBattleUIShow && !BattleCardGameHelper.IsCardGame())
		{
			BattleUITask.GetUITask().ShowOrHideBattleUI(true, false);
		}
		m_currentTurnSaved = true;
		_1?.Invoke();
	}

	private void CaptureScreen(WithDrawSnapShot _1)
	{
		Texture2D texture2D = ScreenCapture.CaptureScreenshotAsTexture();
		_1.ScreenShot = texture2D.EncodeToJPG();
		_1.ScreenShotWidth = texture2D.width;
		_1.ScreenShotHeight = texture2D.height;
		UnityEngine.Object.Destroy(texture2D);
	}

	private void CollectActorData(WithDrawSnapShot _1, int _1)
	{
		WithDrawSnapShotTurnData withDrawSnapShotTurnData = (_1.TurnData = new WithDrawSnapShotTurnData());
		withDrawSnapShotTurnData.PlayerDeadActors = new List<WithDrawSnapShotActorData>();
		foreach (BattleActorChar item in BattleStaticVar.mainBattle._0024vZC())
		{
			BattleTeamType battleTeamType = item._0024kbC();
			if (battleTeamType != BattleTeamType.TeamB && battleTeamType != BattleTeamType.TeamBNpc && battleTeamType != BattleTeamType.TeamC && battleTeamType != BattleTeamType.TeamCNpc && item._0024OaC() && item.Master == null)
			{
				withDrawSnapShotTurnData.PlayerDeadActors.Add(new WithDrawSnapShotActorData
				{
					IsBoss = false,
					CharacterShowConfigId = item._0024ReC(),
					CharacterId = item._0024QeC()
				});
			}
		}
		withDrawSnapShotTurnData.TurnIndex = _1;
		withDrawSnapShotTurnData.AliveEnemies = new List<WithDrawSnapShotActorData>();
		foreach (BattleActorChar item2 in BattleStaticVar.mainBattle._0024NqC())
		{
			m_tempPassiveSkills.Clear();
			m_tempPositiveSkills.Clear();
			m_tempPassiveSkillCDs.Clear();
			m_tempPositiveSkillCDs.Clear();
			BattleTeamType battleTeamType2 = item2._0024kbC();
			if ((battleTeamType2 != BattleTeamType.TeamB && battleTeamType2 != BattleTeamType.TeamBNpc && battleTeamType2 != BattleTeamType.TeamC && battleTeamType2 != BattleTeamType.TeamCNpc) || !item2._0024OaC() || item2._0024QbC())
			{
				continue;
			}
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item2._0024EbC());
			if (actor == null)
			{
				continue;
			}
			foreach (SkillWrap positiveSkill in actor.PositiveSkills)
			{
				m_tempPositiveSkills.Add(positiveSkill.SkillId);
				m_tempPositiveSkillCDs.Add(positiveSkill.SkillCd);
			}
			foreach (SkillWrap passiveSkill in actor.PassiveSkills)
			{
				m_tempPassiveSkills.Add(passiveSkill.SkillId);
				m_tempPassiveSkillCDs.Add(passiveSkill.SkillCd);
			}
			int talentCD = 0;
			ActorPassiveSkill actorPassiveSkill = actor.BattleActor._0024JeC();
			if (actorPassiveSkill != null)
			{
				talentCD = actorPassiveSkill._0024BoC();
			}
			withDrawSnapShotTurnData.AliveEnemies.Add(new WithDrawSnapShotActorData
			{
				IsBoss = item2._0024Hi(),
				CharacterShowConfigId = item2._0024ReC(),
				CharacterId = item2._0024QeC(),
				MaxHp = item2._0024dBC(),
				CurrentHp = item2.GetCurrHp(),
				PositiveSkillIdList = m_tempPositiveSkills.ToList(),
				PositiveSkillCDList = m_tempPositiveSkillCDs.ToList(),
				PassiveSkillIdList = m_tempPassiveSkills.ToList(),
				PassiveSkillCDList = m_tempPassiveSkillCDs.ToList(),
				TalentId = actor.TalentPassiveSkillId,
				TalentCD = talentCD
			});
		}
	}

	private string GetDataPath(int _1)
	{
		string arg = BattleStaticVar.battleSceneId.ToString();
		string arg2 = $"{arg}_{_1.ToString()}";
		return $"{CurrentBattleSaveDir}{arg2}";
	}

	private string GetScreenShotPath(int _1)
	{
		return GetDataPath(_1) + "_img";
	}
}
