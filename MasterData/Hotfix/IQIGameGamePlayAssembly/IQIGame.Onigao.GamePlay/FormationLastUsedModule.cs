using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class FormationLastUsedModule : Singleton<FormationLastUsedModule>
{
	private class SaveData
	{
		public Dictionary<string, int> records = new Dictionary<string, int>();
	}

	private class PendingRecord
	{
		public string scene;

		public int targetId;

		public int formId;
	}

	public const string SceneChallenge = "Challenge";

	public const string SceneTower = "Tower";

	public const string ScenePetEggChallenge = "PetEggChallenge";

	public const string SceneWorldBoss = "WorldBoss";

	private PendingRecord _pendingRecord;

	private PlayerPreferenceString _preference;

	private SaveData _saveData;

	private FormationLastUsedModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		_pendingRecord = null;
		_preference = new PlayerPreferenceString(string.Format("{0}_{1}", "Game_FormationLastUsed", playerPOD.pid), string.Empty);
		Load();
		AddEventListener();
	}

	private void AddEventListener()
	{
		MsgDispatcher.AddListener<BattleEnterPOD>(MsgEventType.BattleView_Start, CommitPendingOnBattleStart);
	}

	private void RemoveEventListener()
	{
		MsgDispatcher.RemoveListener<BattleEnterPOD>(MsgEventType.BattleView_Start, CommitPendingOnBattleStart);
	}

	public void ClearModule()
	{
		RemoveEventListener();
		_pendingRecord = null;
		_preference = null;
		_saveData = null;
	}

	public void Save(string scene, int targetId, int formId)
	{
		if (IsValidKey(scene, targetId) && formId > 0)
		{
			EnsureLoaded();
			_saveData.records.set_Item(MakeKey(scene, targetId), formId);
			Save();
		}
	}

	public int Get(string scene, int targetId, int defaultFormId)
	{
		if (!IsValidKey(scene, targetId))
		{
			return 0;
		}
		EnsureLoaded();
		if (!_saveData.records.TryGetValue(MakeKey(scene, targetId), out var value))
		{
			return 0;
		}
		if (!IsFormationUsable(value))
		{
			return 0;
		}
		return value;
	}

	public void SetPending(string scene, int targetId, int formId)
	{
		if (IsValidKey(scene, targetId) && formId > 0)
		{
			_pendingRecord = new PendingRecord
			{
				scene = scene,
				targetId = targetId,
				formId = formId
			};
		}
	}

	public void CommitPendingOnBattleStart(BattleEnterPOD pod)
	{
		PendingRecord pendingRecord = _pendingRecord;
		_pendingRecord = null;
		if (pendingRecord != null && pod != null && IsBattleTypeMatch(pendingRecord.scene, pod.battleType))
		{
			Save(pendingRecord.scene, pendingRecord.targetId, pendingRecord.formId);
		}
	}

	private void EnsureLoaded()
	{
		if (_saveData == null)
		{
			Load();
		}
	}

	private void Load()
	{
		_saveData = new SaveData();
		if (_preference == null || string.IsNullOrEmpty(_preference.Value))
		{
			return;
		}
		try
		{
			_saveData = JsonHelper.DeserializeJson<SaveData>(_preference.Value) ?? new SaveData();
			SaveData saveData = _saveData;
			if (saveData.records == null)
			{
				saveData.records = new Dictionary<string, int>();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			_saveData = new SaveData();
		}
	}

	private void Save()
	{
		if (_preference != null)
		{
			_preference.Value = JsonHelper.SerializeObject(_saveData);
		}
	}

	private static bool IsValidKey(string scene, int targetId)
	{
		if (!string.IsNullOrEmpty(scene))
		{
			return targetId > 0;
		}
		return false;
	}

	private static string MakeKey(string scene, int targetId)
	{
		return scene + "_" + targetId;
	}

	private static bool IsFormationUsable(int formId)
	{
		FormationData formation = Singleton<FormationModule>.Instance.GetFormation(formId);
		if (formation != null)
		{
			return formation.GetRegularCount() > 0;
		}
		return false;
	}

	private static bool IsBattleTypeMatch(string scene, BattleType battleType)
	{
		if ((!(scene == "Challenge") || battleType != BattleType.Challenge) && (!(scene == "Tower") || battleType != BattleType.Tower) && (!(scene == "PetEggChallenge") || battleType != BattleType.PetEggChallenge))
		{
			if (scene == "WorldBoss")
			{
				return battleType == BattleType.WorldBoss;
			}
			return false;
		}
		return true;
	}
}
