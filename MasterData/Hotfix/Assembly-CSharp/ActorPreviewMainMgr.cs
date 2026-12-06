using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class ActorPreviewMainMgr : WorldMgrBase
{
	public int playerId = 3;

	public string playerMarker = "Marker0";

	public int[] selectedSkills;

	public int targetId = 3204;

	public string targetMarker = "Marker1";

	public string targetGroupName = "";

	private DCombater _player;

	private List<DCombater> _targets = new List<DCombater>();

	protected override void Update()
	{
		base.Update();
		GameTimer.Update(Time.deltaTime);
	}

	public void CreatePlayer()
	{
		Singleton<SignalManager>.Get().Find<Signal_Input__TargetChange>()?.Invoke(0, null);
		if (_player != null)
		{
			Character bindChar = _player.BindChar;
			Singleton<DCombatManager>.Get().RemoveCombater(bindChar);
			bindChar.Term();
			_player = null;
		}
		CharacterTag zero = CharacterTag.Zero;
		zero.Add(TagEnum.CampRed);
		Character character = Singleton<CharacterManager>.Get().CreateCharacter(playerId, zero);
		MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[playerMarker].Locate(character);
		MonoSingleton<EffectMgr>.Get().ClearEffects();
		refreshCharSkill(character);
	}

	public void CreateTarget()
	{
		if (string.IsNullOrEmpty(targetGroupName))
		{
			Character character = Singleton<CharacterManager>.Get().CreateCharacter(targetId, CharacterTag.Zero);
			MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[targetMarker].Locate(character);
			return;
		}
		string code = targetGroupName;
		GroupMember groupMember = new GroupMember
		{
			CharacterID = targetId,
			MarkerPos = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[targetMarker].CachedTrans.position,
			MarkerRot = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[targetMarker].CachedTrans.rotation
		};
		CharacterGroup.Create(code, Camp.Blue, new GroupMember[1] { groupMember }, CharacterTag.Zero, null);
	}

	public void ClearTargets()
	{
		List<DCombater> list = new List<DCombater>(_targets);
		for (int i = 0; i < list.Count; i++)
		{
			Singleton<DCombatManager>.Get().RemoveCombater(list.get_Item(i).BindChar);
		}
	}

	public void SetPlayerSkillActionEntry(int in_skillId, int in_index)
	{
		if (_player != null && _player.BindChar != null && _player.BindChar.SkillSystem != null)
		{
			_player.BindChar.SkillSystem.SetEntryAction(in_skillId, in_index);
		}
	}

	public void SetSkillInputValue(int in_skillId, ControlButton key)
	{
		if (_player != null && _player.BindChar != null && _player.BindChar.SkillSystem != null)
		{
			_player.BindChar.SkillSystem.SetSkillInput(in_skillId, key);
		}
	}

	protected override void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__KeyPress>(Callback_InputKeyPress);
		Singleton<SignalManager>.Get().Subscribe<Signal_Character__Create>(Callback_CharacterCreate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__RemoveCombater>(Callback_CombatRemoveCombater);
		selectedSkills = new int[16];
		DCombatFramePlayer.Init().Play();
		GLMisc.Init();
		DataMisc.Init();
		if (MonoSingleton<WorldTargetInput>.Valid())
		{
			MonoSingleton<WorldTargetInput>.Get().ShowVirtualInput(value: false);
		}
		Singleton<UIDamageTextManager>.Get().Init();
	}

	protected override void Term()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__KeyPress>(Callback_InputKeyPress);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__Create>(Callback_CharacterCreate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__RemoveCombater>(Callback_CombatRemoveCombater);
		DCombatFramePlayer.Term();
		Singleton<UIDamageTextManager>.Get().Dispose();
	}

	private void Callback_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		gameObject.SetActive(value: true);
		Singleton<SignalManager>.Get().Find<Signal_World__ModeChangeRequest>()?.Invoke(WorldMode.WorldB, WorldChangeMode.Mode1, immediate: true);
		Singleton<DCombatManager>.Get().SetAllyCamp(Camp.Red);
		playerId = 3;
		playerMarker = "Marker0";
		CreatePlayer();
		Singleton<SignalManager>.Get().Find<Signal_World__LoadEndLoadUI>()?.Invoke(id, initParam);
	}

	private void Callback_InputKeyPress(int index, int key)
	{
	}

	private void refreshCharSkill(Character mo_char)
	{
		for (int i = 0; i < selectedSkills.Length; i++)
		{
			selectedSkills[i] = 0;
		}
		int num = 0;
		Dictionary<int, int> devCharacterSkillMap = DataMisc.GetDevCharacterSkillMap(mo_char.Data.ID);
		foreach (KeyValuePair<int, int> item in devCharacterSkillMap)
		{
			if (item.Key < selectedSkills.Length)
			{
				selectedSkills[item.Key] = item.Value;
				num++;
			}
		}
		if (num == 0 && devCharacterSkillMap.Count > 0)
		{
			foreach (KeyValuePair<int, int> item2 in devCharacterSkillMap)
			{
				if (num < selectedSkills.Length)
				{
					selectedSkills[num++] = item2.Value;
				}
			}
		}
		Dictionary<int, Skill> dictionary = new Dictionary<int, Skill>();
		for (int j = 0; j < selectedSkills.Length; j++)
		{
			int num2 = selectedSkills[j];
			GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(num2);
			if (data != null)
			{
				dictionary.set_Item(num2, new Skill(data));
			}
		}
		Dictionary<int, int> devCharacterSkillMap2 = DataMisc.GetDevCharacterSkillMap(mo_char.Data.ID);
		if (devCharacterSkillMap2 != null)
		{
			foreach (int value in devCharacterSkillMap2.Values)
			{
				if (!dictionary.ContainsKey(value))
				{
					GameData_Skill data2 = Singleton<DataHub>.Get().GetData<GameData_Skill>(value);
					if (data2 != null && (data2.type == 6 || data2.type == 9))
					{
						dictionary.set_Item(value, new Skill(data2));
					}
				}
			}
		}
		Misc.SetFieldRefl("_skillDict", mo_char.SkillSystem, dictionary);
		mo_char.SkillSystem.SetSelectSkills();
	}

	private void Callback_CharacterCreate(Character character)
	{
		int num = -1;
		if (character != null && character.Data != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_ModelAvatar> dataList);
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i) != null && dataList.get_Item(i).defaultModel == 1 && dataList.get_Item(i).charId == character.Data.ID)
				{
					num = dataList.get_Item(i).ID;
					break;
				}
			}
		}
		if (num > 0 && character != null)
		{
			character.SetAvatar(num);
		}
		if (character.Trait.Check(TagEnum.CampRed))
		{
			if (_player == null)
			{
				_player = Singleton<DCombatManager>.Get().CreateCombater(character, Camp.Red, 0u);
				_player.SetManual(manual: true);
				_player.StartCombat();
				Singleton<CharacterManager>.Get().SetTargetCharacter(character);
				int currentWorldStartRouter = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldStartRouter;
				MonoSingleton<WorldCameraCradle>.Get().ChangeRouter(currentWorldStartRouter, 0f, 0f);
			}
			else
			{
				_targets.Add(Singleton<DCombatManager>.Get().CreateCombater(character, Camp.Red, 0u));
			}
		}
		else
		{
			_targets.Add(Singleton<DCombatManager>.Get().CreateCombater(character, Camp.Blue, 0u));
		}
	}

	private void Callback_CombatRemoveCombater(DCombater combater)
	{
		if (_player == combater)
		{
			_player.BindChar.Term();
			_player = null;
			Singleton<CharacterManager>.Get().SetTargetCharacter(null);
			return;
		}
		DCombater dCombater = _targets.FirstOrDefault((DCombater dCombater2) => dCombater2 == combater);
		if (dCombater != null)
		{
			_targets.Remove(dCombater);
		}
		combater.BindChar.Term();
	}
}
