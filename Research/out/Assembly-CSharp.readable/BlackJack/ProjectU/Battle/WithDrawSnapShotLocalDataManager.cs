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
		CurrentBattleSaveDir = string.Format("{0}{1}{2}/", Application.persistentDataPath, "/Config/WithdrawSnapShot/", GameStaticVar.gamePlayer._0024qkD());
		m_currentTurnSaved = false;
	}

	protected override void UnInit()
	{
	}

	public void Save(WithDrawSnapShot p1, int p2)
	{
		string p3 = JsonConvert.SerializeObject(p1);
		string dataPath = GetDataPath(p2);
		if (!Directory.Exists(CurrentBattleSaveDir))
		{
			Directory.CreateDirectory(CurrentBattleSaveDir);
		}
		FileUtility.WriteText(dataPath, p3);
		FileUtility.WriteBytes(GetScreenShotPath(p2), p1.ScreenShot);
	}

	public WithDrawSnapShot Read(int p1)
	{
		WithDrawSnapShot withDrawSnapShot = JsonConvert.DeserializeObject<WithDrawSnapShot>(FileUtility.ReadText(GetDataPath(p1)));
		byte[] screenShot = FileUtility.ReadBytes(GetScreenShotPath(p1));
		withDrawSnapShot.ScreenShot = screenShot;
		return withDrawSnapShot;
	}

	public void Delete(int p1)
	{
		string dataPath = GetDataPath(p1);
		string screenShotPath = GetScreenShotPath(p1);
		if (FileUtility.IsFileExist(dataPath))
		{
			FileUtility.DeleteFile(dataPath);
		}
		if (FileUtility.IsFileExist(screenShotPath))
		{
			FileUtility.DeleteFile(screenShotPath);
		}
	}

	public void DeleteRangeTurn(int p1, int p2)
	{
		for (int i = p1; i <= p2; i++)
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

	public void CreateSnapShot(int p1, Action p2 = null)
	{
		StartCoroutine(CreateSnapShotCoroutine(p1, p2));
	}

	private IEnumerator CreateSnapShotCoroutine(int p1, Action p2 = null)
	{
		bool isBattleUIShow = BattleUITask.GetUITask().IsShow();
		if (isBattleUIShow && !BattleCardGameHelper.IsCardGame())
		{
			BattleUITask.GetUITask().ShowOrHideBattleUI(p1: false);
		}
		yield return new WaitForEndOfFrame();
		WithDrawSnapShot p3 = new WithDrawSnapShot();
		CaptureScreen(p3);
		CollectActorData(p3, p1);
		Save(p3, p1);
		if (isBattleUIShow && !BattleCardGameHelper.IsCardGame())
		{
			BattleUITask.GetUITask().ShowOrHideBattleUI(p1: true);
		}
		m_currentTurnSaved = true;
		p2?.Invoke();
	}

	private void CaptureScreen(WithDrawSnapShot p1)
	{
		Texture2D texture2D = ScreenCapture.CaptureScreenshotAsTexture();
		p1.ScreenShot = texture2D.EncodeToJPG();
		p1.ScreenShotWidth = texture2D.width;
		p1.ScreenShotHeight = texture2D.height;
		UnityEngine.Object.Destroy(texture2D);
	}

	private void CollectActorData(WithDrawSnapShot p1, int p2)
	{
		WithDrawSnapShotTurnData withDrawSnapShotTurnData = (p1.TurnData = new WithDrawSnapShotTurnData());
		withDrawSnapShotTurnData.PlayerDeadActors = new List<WithDrawSnapShotActorData>();
		foreach (BattleActorChar item in BattleStaticVar.mainBattle._0024zfd())
		{
			BattleTeamType battleTeamType = item._0024BGC();
			if (battleTeamType != BattleTeamType.TeamB && battleTeamType != BattleTeamType.TeamBNpc && battleTeamType != BattleTeamType.TeamC && battleTeamType != BattleTeamType.TeamCNpc && item._0024FFC() && item.Master == null)
			{
				withDrawSnapShotTurnData.PlayerDeadActors.Add(new WithDrawSnapShotActorData
				{
					IsBoss = false,
					CharacterShowConfigId = item._0024JJC(),
					CharacterId = item._0024IJC()
				});
			}
		}
		withDrawSnapShotTurnData.TurnIndex = p2;
		withDrawSnapShotTurnData.AliveEnemies = new List<WithDrawSnapShotActorData>();
		foreach (BattleActorChar item2 in BattleStaticVar.mainBattle._0024QVC())
		{
			m_tempPassiveSkills.Clear();
			m_tempPositiveSkills.Clear();
			m_tempPassiveSkillCDs.Clear();
			m_tempPositiveSkillCDs.Clear();
			BattleTeamType battleTeamType2 = item2._0024BGC();
			if ((battleTeamType2 != BattleTeamType.TeamB && battleTeamType2 != BattleTeamType.TeamBNpc && battleTeamType2 != BattleTeamType.TeamC && battleTeamType2 != BattleTeamType.TeamCNpc) || !item2._0024FFC() || item2._0024iGC())
			{
				continue;
			}
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(item2._0024wgC());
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
			ActorPassiveSkill actorPassiveSkill = actor.BattleActor._0024bJC();
			if (actorPassiveSkill != null)
			{
				talentCD = actorPassiveSkill._0024xtC();
			}
			withDrawSnapShotTurnData.AliveEnemies.Add(new WithDrawSnapShotActorData
			{
				IsBoss = item2._0024Hi(),
				CharacterShowConfigId = item2._0024JJC(),
				CharacterId = item2._0024IJC(),
				MaxHp = item2._0024UGC(),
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

	private string GetDataPath(int p1)
	{
		string arg = BattleStaticVar.battleSceneId.ToString();
		string arg2 = $"{arg}_{p1.ToString()}";
		return $"{CurrentBattleSaveDir}{arg2}";
	}

	private string GetScreenShotPath(int p1)
	{
		return GetDataPath(p1) + "_img";
	}
}
