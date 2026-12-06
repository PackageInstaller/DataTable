using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;
using UnityEngine.SceneManagement;
using behaviac;

namespace GameLogic.GameModules.StoryModule;

public class DramaAgent : Agent
{
	public enum EnumBehaviacBlockType
	{
		HttpResponse = 1,
		TaskUiHasData,
		GachaUiHasData,
		QteShow,
		GachaPoolHistory,
		BlockTillUiClose,
		BlockTillSceneLoaded
	}

	public int ChoosedDialogBranchIdx;

	private int ChoosedTelestoryBranchIdx;

	public static int isWorldSwitchEffectON = 0;

	public float ParamFloat;

	public int ParamInt;

	public string ParamString = "";

	public int RandomNumber;

	public int RandomNumber02;

	public int RandomNumber03;

	private static readonly string _DRAMA_CAMERA_NODE_NAME = "CamDrama/";

	public static int HideBubbleCount = 0;

	private int _selfHideBubbleCount;

	private bool _end;

	private Vector3 _nowCamFromPos = Vector3.zero;

	private Quaternion _nowCamFromRotation = Quaternion.identity;

	private Vector3 _nowCamToPos = Vector3.zero;

	private Quaternion _nowCamToRotation = Quaternion.identity;

	private float _nowCamSwitchStartTime;

	private float _nowCamSwitchTotalTime;

	private string _nowCharacterManualAnim = "";

	private int _nowBlockType = -1;

	private string _nowBlockParam = "";

	private bool _nowBlockGotResult = true;

	private int _nowBlockResult = -1;

	private string _batchHttpRequestToken;

	private int _fixTutorialGachaPool;

	public static int FixTutorialGachaPool = 0;

	private CommonEffect _pvEffect;

	public static bool NowUiManualShowStatus = true;

	private static uint _playedSfxId = 0u;

	private bool _lastGachaPoolHistory;

	private string _sceneName;

	private Dictionary<GameObject, bool> _gameObjectState = new Dictionary<GameObject, bool>();

	private string _dramaScenario = string.Empty;

	private static int _uiShowCounter = 0;

	private static int _controlCounter = 0;

	private float _existTime;

	private float _nextWaitTime;

	public void _set_ChoosedTelestoryBranchIdx(int value)
	{
		ChoosedTelestoryBranchIdx = value;
	}

	public int _get_ChoosedTelestoryBranchIdx()
	{
		return ChoosedTelestoryBranchIdx;
	}

	public void Boss_talk(List<string> talk_string, List<Vector3> talk_time, bool dark_side)
	{
	}

	public void Character_setPosition(int char_id, string marker_name)
	{
		List<Character> charactersByID = Singleton<CharacterManager>.Get().GetCharactersByID(char_id);
		if (charactersByID.Count > 0)
		{
			MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[marker_name].Locate(charactersByID.get_Item(0));
		}
	}

	public EBTStatus Loading_drama()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Loading_drama_pre(string in_text)
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Loading_drama_choose()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Loading_drama_choose_pre(List<string> in_option)
	{
		if (in_option == null || in_option.Count == 0)
		{
			Debug.LogError("no option");
			return EBTStatus.BT_SUCCESS;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Dialog_fadeText__ChooseBranch>(() =>
		{
		}, new object[1] { in_option });
		return EBTStatus.BT_SUCCESS;
	}

	public void Loading_drama_result(int in_result)
	{
	}

	public void Npc_playAnim(int param0, string param1)
	{
	}

	public void Npc_delete(int param0)
	{
	}

	public void NPC_patrol(int param0, List<Vector3> param1, int param2, bool param3)
	{
	}

	public void NPC_setPosition(int model_id, string marker_name)
	{
	}

	public void NPC_moveTo(int param0, Vector3 param1, bool param2)
	{
	}

	public void Portrait_changePose(string param0)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Dialog__ChangePortraitAnim>(new object[2] { param0, false });
	}

	public void Portrait_show(int param0)
	{
		int num = param0;
		string text = "";
		if (num == 0 && Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Current != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Current.BindChar != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Current.BindChar.ActiveModelData != null)
		{
			num = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Current.BindChar.ActiveModelData.ID;
		}
		text = GLMisc.GetModelPostfix(Enum_modelResPostFix.DialogUI);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Dialog__ShowPortrait>(new object[3] { num, text, true });
	}

	public void Portrait_hide()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Dialog__ShowPortrait>(new object[3] { 0, "", false });
	}

	public int Package_item_amount(int item_id)
	{
		int num = 0;
		if (Singleton<PlayerManager>.Get().Master != null)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(item_id);
			if (data == null)
			{
				return 0;
			}
			int ot_num = 0;
			if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetParamterItemNum(data.itemType, out ot_num))
			{
				return ot_num;
			}
			List<ProtoData_Item> listPlayerItem = Singleton<PlayerManager>.Get().Master.PackageSubSystem.ListPlayerItem;
			for (int i = 0; i < listPlayerItem.Count; i++)
			{
				ProtoData_Item protoData_Item = listPlayerItem.get_Item(i);
				if (protoData_Item.CsvId() == item_id && !DataMisc.IsEquipWeared(Singleton<PlayerManager>.Get().Master, protoData_Item.itemId))
				{
					num += protoData_Item.itemNum;
				}
			}
		}
		return num;
	}

	public void Play_soundEffect(string effect_name, float v_volume, float v_pitch)
	{
		if (_playedSfxId != 0)
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopSFX(_playedSfxId, isloop: false);
			_playedSfxId = 0u;
		}
		MonoSingleton<WwiseAudioMgr>.Get().PlaySFX(effect_name, (uint id, float duration) =>
		{
			_playedSfxId = id;
		});
	}

	public EBTStatus Play_DramaFile()
	{
		if (string.IsNullOrEmpty(_dramaScenario))
		{
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_RUNNING;
	}

	public EBTStatus Play_DramaFile_pre(string DramaFile_name, string in_preString, string in_sufString)
	{
		_dramaScenario = DramaFile_name;
		if (_dramaScenario.IsNullOrEmpty() && MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null && dungeonContext.DungeonGameData != null)
			{
				_dramaScenario = in_preString + dungeonContext.DungeonGameData.ID + in_sufString;
			}
		}
		Singleton<ScenarioManager>.Get().PlayScenario(_dramaScenario);
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus play_anim_prefab()
	{
		if (_pvEffect == null)
		{
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_RUNNING;
	}

	public EBTStatus play_anim_prefab_pre(string anim_name, int anim_time)
	{
		if (MonoSingleton<EffectMgr>.Valid())
		{
			_pvEffect = MonoSingleton<EffectMgr>.Get().PlayEffect("Prefab/Effect/" + anim_name, null);
		}
		return EBTStatus.BT_SUCCESS;
	}

	public void WorldSwitchEffect_play(float param0)
	{
		MonoSingleton<WorldSceneMgr>.Get().AddWorldSwitchEffect(param0 / 1000f);
	}

	public int Taskstep_state_inquire(int param0)
	{
		return 0;
	}

	public int Task_state_inquire(int param0)
	{
		return 0;
	}

	public void Long_level_Tutorial(int page_id)
	{
		Singleton<SignalManager>.Get().Find<Signal_Play_GroupRisk__ShowDungeonHelp>()?.Invoke(page_id, 0f);
	}

	public void Long_level_reward(int reward_id, int page_id)
	{
		Singleton<SignalManager>.Get().Find<Signal_Dungeon__GroupRiskDungeonEnd>()?.Invoke(reward_id, page_id, b_isWin: false);
	}

	public void World_Warp(int in_WorldID, string Marker_name)
	{
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(in_WorldID, Marker_name);
	}

	public uint Character_create(int param0, Vector3 param1, float param2)
	{
		Character character = Singleton<CharacterManager>.Get().CreateCharacter(param0);
		if (character == null || character.ActiveModel == null)
		{
			return 0u;
		}
		character.ActiveModel.Hop(param1, keepDir: false, rayCheck: false, character.ActiveModel.useMonsterBarrier);
		character.Rotate(new Vector3(0f, param2, 0f), SmoothType.Immediate);
		return character.RemoteSerial;
	}

	public void UI_open(string param0)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { param0 });
	}

	public void UI_open_entrance(int param0)
	{
	}

	public bool Is_nowTime_passed(int hour_time, int minute_time)
	{
		return IsNowTimePass(hour_time, minute_time);
	}

	public EBTStatus WaitTime(float in_time)
	{
		if (_nextWaitTime == 0f)
		{
			_nextWaitTime = _existTime + in_time;
		}
		if (_existTime >= _nextWaitTime)
		{
			_nextWaitTime = 0f;
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_RUNNING;
	}

	public static int Param_get(string param0)
	{
		return 0;
	}

	public void Cut_off_player_control(bool is_cut)
	{
		if (!Singleton<CharacterManager>.Valid())
		{
			return;
		}
		_controlCounter += ((!is_cut) ? 1 : (-1));
		is_cut = _controlCounter < 0;
		Character target = Singleton<CharacterManager>.Get().Target;
		if (is_cut)
		{
			if (target != null)
			{
				DCombater dCombater = Singleton<DCombatManager>.Get()?.GetValidCombater(target);
				if (dCombater != null)
				{
					dCombater.RequestStop();
				}
				else
				{
					target.Stop();
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Input__TargetBindEnable>()?.Invoke(0, enable: false);
			if (Singleton<DCombatSetting>.Valid())
			{
				Singleton<DCombatSetting>.Get().PauseAidedBattle(pause: true);
			}
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__TargetBindEnable>()?.Invoke(0, enable: true);
			if (Singleton<DCombatSetting>.Valid())
			{
				Singleton<DCombatSetting>.Get().PauseAidedBattle(pause: false);
			}
		}
	}

	public EBTStatus Dialog_showText()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_showText_pre(string param0, string param1)
	{
		Localization.Get(param0);
		if (param1 == "0")
		{
			_ = Singleton<PlayerManager>.Get().Master.Name;
		}
		else
		{
			Localization.Get(param1);
		}
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_screen()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_screen_pre(List<string> param0)
	{
		if (param0 == null || param0.Count == 0)
		{
			Debug.LogError("no branchs");
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_portrait()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_portrait_pre(int param0, List<string> param1, string param2)
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_pre(List<string> param0)
	{
		if (param0 == null || param0.Count == 0)
		{
			Debug.LogError("no branch");
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public void Send_mail_to_player(int mail_id)
	{
		Singleton<MailManager>.Get().Send(mail_id);
	}

	public EBTStatus Condition_BT_Pause()
	{
		if (!_nowBlockGotResult)
		{
			return EBTStatus.BT_RUNNING;
		}
		_nowBlockType = -1;
		_nowBlockParam = "";
		return EBTStatus.BT_SUCCESS;
	}

	public void Condition_BT_Pause_pre(int condition_type, string extra_param)
	{
		_nowBlockType = condition_type;
		_nowBlockParam = extra_param;
		_nowBlockGotResult = false;
		if (_nowBlockType != 5)
		{
			return;
		}
		int result = 0;
		int.TryParse(_nowBlockParam, out result);
		string url = Proto_Gacha__poolHistory.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Gacha__poolHistory proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				_lastGachaPoolHistory = proto.FLAG != 1;
				_nowBlockGotResult = true;
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, result);
	}

	public void UI_close(string param0)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { param0 });
	}

	public void DeactivateActiveArtScene()
	{
		MonoSingleton<WorldSceneMgr>.Get()?.DeactivateActiveArtScene();
	}

	public void CameraPositionSmoothRevert()
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_posSmoothRestore>()?.Invoke();
	}

	public void CameraRotationSmoothRevert()
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_rotSmoothRestore>()?.Invoke();
	}

	public float GetCurrentGenBossBornWaitting()
	{
		return Singleton<DataHub>.Get().GetData<GameData_Model>(getBossModelID())?.bornDelay.ToFloat10000() ?? 1f;
	}

	public int get_now_date()
	{
		return GetNowDay();
	}

	public int get_now_day_week()
	{
		return GetNowWeekDay();
	}

	public int Now_model_id()
	{
		int result = 0;
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target != null && target.ActiveModel != null)
		{
			result = target.ActiveModelData.ID;
		}
		return result;
	}

	public int Personality_get()
	{
		return Singleton<PlayerManager>.Get().Master.Disposition;
	}

	public int Get_Player_sex()
	{
		if (!Singleton<PlayerManager>.Get().IsMasterMale())
		{
			return 2;
		}
		return 1;
	}

	public int Get_ClearanceLevel()
	{
		_ = Singleton<PlayerManager>.Get().Master;
		return 0;
	}

	public int Get_Mainbuddy_level()
	{
		if (Singleton<PlayerManager>.Valid() && Singleton<PlayerManager>.Get().Master != null)
		{
			return Singleton<PlayerManager>.Get().Master.Level;
		}
		return 1;
	}

	public bool check_clearance_salary()
	{
		return false;
	}

	public void Character_changePose(int param0, string param1)
	{
		Character character = null;
		if (_nowCharacterManualAnim == param1)
		{
			return;
		}
		_nowCharacterManualAnim = param1;
		if (param0 == 0)
		{
			character = Singleton<CharacterManager>.Get().Target;
		}
		else
		{
			List<Character> charactersByID = Singleton<CharacterManager>.Get().GetCharactersByID(param0);
			if (charactersByID != null && charactersByID.Count > 0)
			{
				character = charactersByID.get_Item(0);
			}
		}
		if (character != null)
		{
			character.Stop();
			character.ActiveModel.PlayAnimation(param1);
			character.ActiveModel.PlayDefault(queued: true, 0.3f);
		}
	}

	public void Light_switch(string in_lightName)
	{
	}

	public void Character_moveTo(int param0, Vector3 param1, bool param2)
	{
		Vector3 vector = param1;
		bool flag = param2;
		Character character = null;
		if (param0 == 0)
		{
			character = Singleton<CharacterManager>.Get().Target;
		}
		else
		{
			List<Character> charactersByID = Singleton<CharacterManager>.Get().GetCharactersByID(param0);
			if (charactersByID != null && charactersByID.Count > 0)
			{
				character = charactersByID.get_Item(0);
			}
		}
		if (character != null && character.ActiveModel != null)
		{
			DCombater dCombater = null;
			if (Singleton<DCombatManager>.Valid())
			{
				dCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
			}
			dCombater?.ShutdownCombat();
			if (GLMisc.GetTerrainHeight(vector, out var height))
			{
				vector.y = height;
			}
			if (flag)
			{
				character.RunTo(vector, SmoothType.Fast);
			}
			else
			{
				character.WalkTo(vector, SmoothType.Slow);
			}
			dCombater?.StartCombat();
		}
	}

	public void Taskstep_take(int param0)
	{
	}

	public EBTStatus Taskstep_take_block(int step_id)
	{
		if (_nowBlockType == -1)
		{
			_nowBlockType = 1;
			_nowBlockParam = "/task/acquire";
			_nowBlockGotResult = false;
			return EBTStatus.BT_RUNNING;
		}
		if (!_nowBlockGotResult)
		{
			return EBTStatus.BT_RUNNING;
		}
		_nowBlockType = -1;
		_nowBlockParam = "";
		return EBTStatus.BT_SUCCESS;
	}

	public void Unlock_buddy(uint param0)
	{
		Singleton<PlayerManager>.Get().Master.Proto_BuddySystem_unlock((int)param0);
	}

	public EBTStatus Dialog_clubTalk()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_clubTalk_pre(string in_text, string in_name, int club_level, int model_id)
	{
		string text = Localization.Get(in_text);
		string text2 = "";
		text2 = ((!(in_name == "0")) ? Localization.Get(in_name) : Singleton<PlayerManager>.Get().Master.Name);
		string modelPostfix = GLMisc.GetModelPostfix(Enum_modelResPostFix.DialogUI);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_ClearanceDialog__ShowText>(() =>
		{
		}, new object[6] { text, text2, model_id, modelPostfix, club_level, true });
		return EBTStatus.BT_SUCCESS;
	}

	public void UI_setShow(bool param0)
	{
		_uiShowCounter += (param0 ? 1 : (-1));
		bool flag = _uiShowCounter >= 0;
		Singleton<SignalManager>.Get().Find<Signal_Flush_DramaEnableAllControlUI>()?.Invoke(flag);
		Singleton<SignalManager>.Get()?.Find<Signal_UI_EnableWorldUI>()?.Invoke(flag);
		_ = MonoSingleton<GameMain>.Get().MainCamera;
		if (flag)
		{
			MonoSingleton<UIMgr>.Get().RecoverNowShownUI();
		}
		else
		{
			MonoSingleton<UIMgr>.Get().HideNowShownUI(Name_UI.UI_DungeonTip);
		}
	}

	public void UI_setShow_mask(string ui_name, bool in_show)
	{
		if (in_show)
		{
			MonoSingleton<UIMgr>.Get().RecoverNowShownUI();
		}
		else
		{
			MonoSingleton<UIMgr>.Get().HideNowShownUI(ui_name);
		}
	}

	public void UI_setShowFade(bool is_fadeIn, float smooth_time)
	{
	}

	public void ControlButton_SetShow(ControlButtonDrama button_name, bool in_show)
	{
		Singleton<TutorialManager>.Get().SetControl((int)button_name, in_show);
	}

	public void DungeonUI_SetShow(DungeonUIDrama ui_name, bool in_show)
	{
		if (ui_name == DungeonUIDrama.Stamina)
		{
			Singleton<SignalManager>.Get().Find<Signal_Tutorial__nodeChange>()?.Invoke(UIChildNode.Stamina, in_show);
		}
	}

	public void Start_BT_Record(string record_name)
	{
	}

	public void PreloadScene(string Param)
	{
		Singleton<GameSceneManager>.Get().LoadScene(Param, LoadSceneMode.Additive, sync: false, (Scene scene) =>
		{
			_sceneName = Param;
			_gameObjectState.Clear();
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				_gameObjectState.Add(gameObject, gameObject.activeSelf);
				gameObject.SetActive(value: false);
			}
			if (_nowBlockType == 7)
			{
				_nowBlockGotResult = true;
				_nowBlockResult = 1;
			}
		});
	}

	public void Player_faceto(float in_posX, float in_posZ)
	{
		Character target = Singleton<CharacterManager>.Get().Target;
		if (!(target == null))
		{
			target.Face(new Vector3(in_posX, target.Position.y, in_posZ), SmoothType.Immediate);
		}
	}

	public void Player_setPosition(float param0, float param1, float param2, float param3)
	{
		Character target = Singleton<CharacterManager>.Get().Target;
		if (!(target == null) && !(target.ActiveModel == null) && !(target.ActiveModel.CC == null))
		{
			bool flag = target.ActiveModel.CC.enabled;
			target.ActiveModel.CC.enabled = false;
			target.ActiveModel.Hop(new Vector3(param0, param1, param2), keepDir: false, rayCheck: false, target.ActiveModel.useMonsterBarrier);
			target.ActiveModel.CC.enabled = flag;
			target.Rotate(new Vector3(0f, param3, 0f), SmoothType.Immediate);
		}
	}

	public void Clearance_salary()
	{
	}

	public bool Item_Wear_Condition(int buddy_id, int item_type)
	{
		int num = buddy_id;
		Player master = Singleton<PlayerManager>.Get().Master;
		if (master != null && master.BuddySubSystem != null)
		{
			if (buddy_id == 0 && master.BuddySubSystem.Main != null)
			{
				num = master.BuddySubSystem.Main.ID;
			}
			if (master.BuddySubSystem.Collection != null)
			{
				for (int i = 0; i < master.BuddySubSystem.Collection.Length; i++)
				{
					Buddy buddy = master.BuddySubSystem.Collection[i];
					if (buddy != null && buddy.ID == num)
					{
						return buddy.EquipWear.CanEquip(item_type, 0);
					}
				}
			}
		}
		return false;
	}

	public int Block_Result_Condition()
	{
		return _nowBlockResult;
	}

	public int Dodge_Result_Condition()
	{
		return _nowBlockResult;
	}

	public bool Practice_Done_Condition(int challenge_id)
	{
		_ = Singleton<PlayerManager>.Get().Master;
		return false;
	}

	public bool Player_Buddy_Condition(int buddy_id)
	{
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			for (int i = 0; i < Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection.Length; i++)
			{
				if (Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i] != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i].ID == buddy_id)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool Is_Equipcore_equiped()
	{
		Player master = Singleton<PlayerManager>.Get().Master;
		if (master != null && master.BuddySubSystem != null && master.BuddySubSystem.Collection != null)
		{
			for (int i = 0; i < master.BuddySubSystem.Collection.Length; i++)
			{
				Buddy buddy = master.BuddySubSystem.Collection[i];
				if (buddy != null && buddy.EquipWear != null && buddy.EquipWear[EnumEquipSlot.Core] > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void StartGacha()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Gacha });
	}

	public void Star_BT(string bt_name)
	{
		MonoSingleton<BehaviacMgr>.Get().CreateDramaAgent(bt_name);
	}

	public void Change_main_buddy(int buddy_id)
	{
		if (buddy_id != 0)
		{
			Singleton<PlayerManager>.Get().Master.BuddySubSystem.ChangeBuddy(buddy_id);
			return;
		}
		Buddy main = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Main;
		Singleton<PlayerManager>.Get().Master.BuddySubSystem.ChangeBuddy(main.ID);
	}

	public void ReplaceActiveArtScene()
	{
		if (_gameObjectState.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, bool> item in _gameObjectState)
		{
			if (item.Key != null)
			{
				item.Key.SetActive(item.Value);
			}
		}
		MonoSingleton<WorldSceneMgr>.Get()?.ReplaceActiveArtScene(_sceneName);
		MonoSingleton<WorldCameraCradle>.Get()?.InitMainCameras();
	}

	public bool Is_step_condition_clear(int param0)
	{
		if (Singleton<TaskManager>.Get().GetTaskStatus(param0) == 30)
		{
			return true;
		}
		return Singleton<TaskManager>.Get().IsTaskCanComplete(param0);
	}

	public bool Is_specified_condition_get(int param0, int param1)
	{
		return Singleton<TaskManager>.Get().IsTaskConditionComplete(param0, param1);
	}

	public void First_Gacha_JP(int gachapool_id)
	{
		FixTutorialGachaPool = gachapool_id;
		HelperGotoUI.Go("抽卡/0/10");
	}

	public void Delete_role()
	{
		MonoSingleton<VGMain>.Get().DeleteAccount();
	}

	public void Character_destroy(uint param0)
	{
		Character character = Singleton<CharacterManager>.Get().GetCharacter(param0);
		if (character != null)
		{
			UnityEngine.Object.Destroy(character.gameObject);
		}
	}

	public void Destroy_item(int param0, int param1)
	{
		Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__consume(param0, param1);
	}

	public void UI_textBoard2_SetContent(bool param0, string param1)
	{
	}

	public void UI_textBoard3_SetContent(string title, string text)
	{
	}

	public void UI_textBoard_SetContent(string param0)
	{
	}

	public static void Param_set(string param0, int param1)
	{
	}

	public void Joystick_SetSprite_A(string param0)
	{
	}

	public void Camera_playAnim(string param0, string param1)
	{
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (mainCamera == null)
		{
			return;
		}
		GameObject gameObject = GameObject.Find(_DRAMA_CAMERA_NODE_NAME + param0);
		if (!(gameObject == null))
		{
			mainCamera.transform.parent = gameObject.transform;
			mainCamera.transform.localPosition = Vector3.zero;
			mainCamera.transform.localRotation = Quaternion.identity;
			Animator component = gameObject.GetComponent<Animator>();
			if (component != null)
			{
				component.enabled = true;
				component.Play(param1, -1, 0f);
			}
		}
	}

	public EBTStatus Camera_move()
	{
		if (MonoSingleton<WorldCameraCradle>.Get().IsCameraStill(0.5f))
		{
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_RUNNING;
	}

	public EBTStatus Camera_move_pre(int param0, float param1, float param2)
	{
		MonoSingleton<WorldCameraCradle>.Get().ChangeRouter(param0, param1, param2);
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Camera_switch()
	{
		if (_nowCamSwitchStartTime != 0f)
		{
			return EBTStatus.BT_RUNNING;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Camera_switch_pre(string param0, float param1)
	{
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (mainCamera == null)
		{
			Debug.LogError("no camera");
			return EBTStatus.BT_SUCCESS;
		}
		string text = _DRAMA_CAMERA_NODE_NAME + param0;
		GameObject gameObject = null;
		gameObject = ((!(param0 == "")) ? GameObject.Find(text) : MonoSingleton<WorldCameraCradle>.Get().CameraCradle.gameObject);
		if (gameObject == null)
		{
			Debug.LogError("no camera parent: " + text);
			return EBTStatus.BT_SUCCESS;
		}
		mainCamera.transform.parent = gameObject.transform;
		mainCamera.transform.localPosition = Vector3.zero;
		mainCamera.transform.localRotation = Quaternion.identity;
		_nowCamFromPos = mainCamera.transform.position;
		_nowCamFromRotation = mainCamera.transform.rotation;
		_nowCamToPos = gameObject.transform.position;
		_nowCamToRotation = gameObject.transform.rotation;
		_nowCamSwitchStartTime = Time.realtimeSinceStartup;
		_nowCamSwitchTotalTime = param1;
		Animator component = gameObject.gameObject.GetComponent<Animator>();
		if (component != null)
		{
			component.enabled = false;
		}
		mainCamera.transform.position = _nowCamFromPos;
		mainCamera.transform.rotation = _nowCamFromRotation;
		return EBTStatus.BT_SUCCESS;
	}

	public void World_switch(int world_type)
	{
		WorldMode worldMode = WorldMode.WorldA;
		switch (world_type)
		{
		case 0:
			worldMode = WorldMode.WorldA;
			break;
		case 1:
			worldMode = WorldMode.WorldB;
			break;
		}
		if (MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMode != worldMode)
		{
			Singleton<SignalManager>.Get().Find<Signal_World__ModeChangeRequest>()?.Invoke(worldMode, WorldChangeMode.Mode2, immediate: false);
		}
	}

	public void Control_switch(bool param0)
	{
		bool flag = param0;
		Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(flag);
		if (!flag && Singleton<CharacterManager>.Valid())
		{
			Character target = Singleton<CharacterManager>.Get().Target;
			if (target != null)
			{
				target.Stop();
			}
		}
	}

	public int RandomNum()
	{
		return Singleton<DCombatManager>.Get().Random(10000);
	}

	public EBTStatus Submit_BT_Record()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public void Stage_clear()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() == null)
		{
			return;
		}
		bool flag = false;
		GameData_Dungeon dungeonGameData = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData;
		if (dungeonGameData != null && !string.IsNullOrEmpty(dungeonGameData.endCondition) && !string.IsNullOrEmpty(dungeonGameData.endCondition))
		{
			string[] array = dungeonGameData.endCondition.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (GLMisc.ParseVecIISFromStr_cache(array[i]).x == 1)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			Singleton<SignalManager>.Get().Find<Signal_Dungeon__EndEvent>()?.Invoke(DungeonEndEvent.DramaEnd);
		}
	}

	public void Syn_package_head()
	{
	}

	public void Syn_package_tail()
	{
	}

	public void Current_level_clear()
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(in_win: true, null);
		}
	}

	public void Taskstep_done(int param0)
	{
		TaskData taskData = DataMisc.GetTaskData(param0);
		if (taskData != null)
		{
			Singleton<TaskManager>.Get().Proto_task_completeTask(new List<int> { param0 }, (EnumTaskType)taskData.taskType);
		}
	}

	public void UI_bossShow(int param0, string param1, string param2, int param3)
	{
		Localization.Get(param1);
		Localization.Get(param2);
	}

	public EBTStatus Show_telestory_list()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Show_telestory_list_pre(List<string> tele_id)
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Show_Newbie_Guide()
	{
		if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Tutorial))
		{
			return EBTStatus.BT_RUNNING;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public void Show_Newbie_Guide_Pre(string ui_name, string ui_anchor, bool is_cover, string guide_txt, bool anykey_continue, int effect_type, bool use_btn_click)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Tutorial });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Tutorial__Init>(new object[7] { ui_name, ui_anchor, is_cover, guide_txt, anykey_continue, effect_type, use_btn_click });
	}

	public void Tutorial_UI_Highlight(string ui_name, string anchor_point)
	{
		GameObject gameObject = null;
		bool flag = true;
		UIBase uI = MonoSingleton<UIMgr>.Get().GetUI<UIBase>(ui_name);
		if (uI != null)
		{
			gameObject = uI.gameObject;
		}
		else
		{
			gameObject = GameObject.Find(ui_name);
			flag = false;
		}
		if (gameObject == null)
		{
			Debug.LogError("can't find ui:" + ui_name + "|" + anchor_point);
			return;
		}
		Transform transform = UI_Tutorial.RecursiveFindChild(gameObject.transform, anchor_point);
		if (transform == null)
		{
			Debug.LogError("can't find node:" + ui_name + "|" + anchor_point);
			return;
		}
		CommonEffect commonEffect = GLMisc.PlayUIEffect("eff_UI_putonganjian", transform);
		if (commonEffect != null)
		{
			if (flag)
			{
				commonEffect.transform.localScale = new Vector3(540f, 540f, 540f);
			}
			Misc.SetLayer(commonEffect.gameObject, transform.gameObject.layer);
		}
	}

	public void Tutorial_Open_UI(string ui_name)
	{
		HelperGotoUI.Go(ui_name);
	}

	public void Tutorial_change_UI_position(int UI_position, string head_icon)
	{
		UI_Tutorial.SetTextPosition(UI_position);
	}

	public void Switch_button_state(string button_name, bool button_state)
	{
		UIBase uI = MonoSingleton<UIMgr>.Get().GetUI<UIBase>(button_name);
		if (uI != null)
		{
			BoxCollider[] componentsInChildren = uI.GetComponentsInChildren<BoxCollider>(includeInactive: false);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = button_state;
			}
		}
	}

	public void Tutorial_change_skill(int skill_id_new, int skill_id_org)
	{
	}

	public bool GachaPool_status_check()
	{
		return _lastGachaPoolHistory;
	}

	public void Tutorial_replace_skill(int new_skill, int current_skill)
	{
	}

	public EBTStatus Tutorial_battle_fake_button()
	{
		UI_Tutorial uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Tutorial>(Name_UI.UI_Tutorial);
		if (uI != null && uI.uiScript_keyIndicate.IsFinish)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Tutorial });
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_RUNNING;
	}

	public EBTStatus Tutorial_battle_fake_button_pre(List<string> btn_list, int btn_current, int btn_press_time, string ui_name, string ui_anchor)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Tutorial });
		List<VecInt2> list = new List<VecInt2>();
		if (btn_list != null)
		{
			for (int i = 0; i < btn_list.Count; i++)
			{
				int result = 0;
				int result2 = 0;
				string[] array = btn_list.get_Item(i).Split('#');
				if (array.Length == 2)
				{
					int.TryParse(array[0], out result);
					int.TryParse(array[1], out result2);
					VecInt2 item = new VecInt2(result, result2);
					list.Add(item);
				}
			}
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Tutorial__KeyIndicat>(new object[5] { list, btn_current, btn_press_time, ui_name, ui_anchor });
		return EBTStatus.BT_SUCCESS;
	}

	public void UI_changePosition(string param0, Vector3 param1)
	{
		UIBase uI = MonoSingleton<UIMgr>.Get().GetUI<UIBase>(param0);
		if (uI != null)
		{
			uI.transform.localPosition = param1;
		}
	}

	public void CameraPositionSmoothChange(float PosSmooth)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_posSmooth>()?.Invoke(PosSmooth);
	}

	public void CameraRotationSmoothChange(float RotSmooth)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_rotSmooth>()?.Invoke(RotSmooth);
	}

	public void Control_switchVirtual(bool param0)
	{
		bool flag = param0;
		Singleton<SignalManager>.Get().Find<Signal_Input__VirtualControlEnable>()?.Invoke(flag);
		if (!flag && Singleton<CharacterManager>.Valid())
		{
			Character target = Singleton<CharacterManager>.Get().Target;
			if (target != null)
			{
				target.Stop();
			}
		}
	}

	public void Control_setShow(bool param0)
	{
		bool value = param0;
		if (MonoSingleton<WorldTargetInput>.Valid())
		{
			MonoSingleton<WorldTargetInput>.Get().ShowVirtualInput(value);
		}
		if (MonoSingleton<VrJoyStick>.Valid())
		{
			MonoSingleton<VrJoyStick>.Get().EnableJoystick(value);
		}
	}

	public void Pause_level_time(bool isPause)
	{
		if (MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().BtPause(isPause);
		}
	}

	public void StopBubble()
	{
		_selfHideBubbleCount++;
		HideBubbleCount++;
	}

	public void Game_Pause(bool is_pause)
	{
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(is_pause);
		}
	}

	public void Add_task_item(int item_id, int item_num)
	{
		Add_item(item_id, item_num);
	}

	public void Add_item(int item_id, int item_num)
	{
		Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__add(item_id, item_num, 0, 0);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(item_id);
		if (data != null && data.itemType != 12)
		{
			Debug.LogError("非法增加道具：" + item_id);
		}
	}

	public void Joystick_use_control(string key_id_string)
	{
	}

	public void Joystick_show_control(string key_id_string, int show_type)
	{
		if (MonoSingleton<TutorialJoystickMgr>.Valid())
		{
			MonoSingleton<TutorialJoystickMgr>.Get().SetJoystickBtn(key_id_string, show_type);
			key_id_string.Contains("RT");
		}
	}

	public void Summon_monster(string group_name, int monster_id, string marker_name, float delay_time, int camp_num)
	{
		WorldMarker worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[marker_name];
		CharacterGroup.Create(group_name, (Camp)camp_num, new GroupMember[1]
		{
			new GroupMember
			{
				CharacterID = monster_id,
				DelayTime = delay_time,
				MarkerPos = worldMarker.CachedTrans.position,
				MarkerRot = worldMarker.CachedTrans.rotation
			}
		}, CharacterTag.Zero, null);
	}

	public void GachaPool_Choice(int gachapool_id)
	{
		_fixTutorialGachaPool = gachapool_id;
		FixTutorialGachaPool = gachapool_id;
	}

	public void Newbie_Guide_Start(int guide_id)
	{
		Singleton<TutorialManager>.Get().Tutorial_start(guide_id);
	}

	public bool Newbie_Guide_Condition(int guide_id)
	{
		return Singleton<TutorialManager>.Get().IsComplete(guide_id);
	}

	public void Newbie_Guide_Complete(int guide_id)
	{
		Singleton<TutorialManager>.Get().Tutorial_end();
	}

	public void Player_MovetoMarker(string param0)
	{
		WorldMarker worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[param0];
		Character target = Singleton<CharacterManager>.Get().Target;
		if (!(target == null))
		{
			bool flag = target.ActiveModel.CC.enabled;
			target.ActiveModel.CC.enabled = false;
			worldMarker.Locate(target);
			target.ActiveModel.CC.enabled = flag;
		}
	}

	public void Level_Switch(int param0)
	{
	}

	public void Auto_Focus_ClearanceChallenge(int cl_level, int challenge_id)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Clearance_challenge__focusOnChallenge>(new object[2] { cl_level, challenge_id });
	}

	private void Awake()
	{
		Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Net__HttpResponse>(callBack_Net_Http_response);
		Singleton<SignalManager>.Get().Subscribe<Signal_EffectDestroyOnTimeEnd>(callback_EffectDestroy);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playEnd>(callback_ScenarioEnd);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Net__HttpResponse>(callBack_Net_Http_response);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EffectDestroyOnTimeEnd>(callback_EffectDestroy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playEnd>(callback_ScenarioEnd);
	}

	private void callBack_Net_Http_response(bool in_success, string in_httpUrl, bool in_needWaitNet)
	{
		if (_nowBlockType == 1 && in_httpUrl.Contains(_nowBlockParam))
		{
			_nowBlockGotResult = true;
			_nowBlockResult = (in_success ? 1 : 0);
		}
	}

	private void callback_EffectDestroy(CommonEffect in_effect)
	{
		if (_pvEffect == in_effect)
		{
			_pvEffect = null;
		}
	}

	private void callback_ScenarioEnd(string scenarioName)
	{
		if (_dramaScenario == scenarioName)
		{
			_dramaScenario = string.Empty;
		}
	}

	private void Update()
	{
		if (!_end)
		{
			_existTime += Time.deltaTime;
			updateCamSwitch();
			updateBtBlock();
			updateEnd();
		}
	}

	public static bool IsNowTimePass(int hour_time, int minute_time)
	{
		DateTime dateTime = Misc.LocalDateTime();
		int hour = dateTime.Hour;
		int minute = dateTime.Minute;
		if (hour > hour_time)
		{
			return true;
		}
		if (hour < hour_time)
		{
			return false;
		}
		if (minute >= minute_time)
		{
			return true;
		}
		return false;
	}

	public static int GetNowDay()
	{
		return Misc.LocalDateTime().Day;
	}

	public static int GetNowWeekDay()
	{
		DateTime dateTime = Misc.LocalDateTime();
		if (dateTime.DayOfWeek != DayOfWeek.Sunday)
		{
			return (int)dateTime.DayOfWeek;
		}
		return 7;
	}

	private void updateCamSwitch()
	{
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (!(mainCamera == null) && _nowCamSwitchStartTime != 0f)
		{
			float num = Time.realtimeSinceStartup - _nowCamSwitchStartTime;
			float num2 = 1f;
			if (_nowCamSwitchTotalTime > 0f)
			{
				num2 = Mathf.Clamp(num / _nowCamSwitchTotalTime, 0f, 1f);
			}
			mainCamera.transform.position = Vector3.Lerp(_nowCamFromPos, _nowCamToPos, num2);
			mainCamera.transform.rotation = Quaternion.Lerp(_nowCamFromRotation, _nowCamToRotation, num2);
			if (num2 == 1f)
			{
				_nowCamSwitchStartTime = 0f;
			}
		}
	}

	public int getBossModelID()
	{
		int result = -1;
		List<DCombater> combaters = new List<DCombater>(5);
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonMonsterController>.Valid())
		{
			Singleton<DCombatManager>.Get().GetValidCombatersByCamp(Camp.Blue, ref combaters);
			if (combaters != null && combaters.Count > 0)
			{
				for (int i = 0; i < combaters.Count; i++)
				{
					GameData_Character data = combaters.get_Item(i).Data;
					if (data != null && data.alias.LineSpliteContain_and("BOSS"))
					{
						result = data.model;
						break;
					}
				}
			}
		}
		return result;
	}

	private void updateBtBlock()
	{
		if (_nowBlockType == -1 || _nowBlockGotResult)
		{
			return;
		}
		if (_nowBlockType == 2)
		{
			MonoSingleton<UIMgr>.Valid();
		}
		else if (_nowBlockType == 3)
		{
			MonoSingleton<UIMgr>.Valid();
		}
		else if (_nowBlockType == 4)
		{
			if (!MonoSingleton<UIMgr>.Valid() || !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_LevelControl))
			{
				return;
			}
			UI_LevelControl uI = MonoSingleton<UIMgr>.Get().GetUI<UI_LevelControl>(Name_UI.UI_LevelControl);
			if (uI != null)
			{
				SkillButton[] uiArrScript_skillBtn = uI.uiArrScript_skillBtn;
				if (uiArrScript_skillBtn != null && uiArrScript_skillBtn.Length > 7 && uiArrScript_skillBtn[7].gameObject.activeSelf)
				{
					_nowBlockGotResult = true;
					_nowBlockResult = 1;
				}
			}
		}
		else if (_nowBlockType == 6 && MonoSingleton<UIMgr>.Valid() && !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(_nowBlockParam))
		{
			_nowBlockGotResult = true;
			_nowBlockResult = 1;
		}
	}

	private void updateEnd()
	{
		bool flag = false;
		if (MonoSingleton<WaitNetShowMgr>.Valid())
		{
			flag = MonoSingleton<WaitNetShowMgr>.Get().IsEnable();
		}
		if (!flag && btexec() != EBTStatus.BT_RUNNING)
		{
			_end = true;
			endFunc();
		}
	}

	private void endFunc()
	{
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		if (MonoSingleton<WorldCameraCradle>.Valid() && MonoSingleton<WorldCameraCradle>.Get().CameraCradle != null)
		{
			GameObject gameObject = MonoSingleton<WorldCameraCradle>.Get().CameraCradle.gameObject;
			if (mainCamera != null)
			{
				if (gameObject != null && mainCamera.transform.parent != gameObject.transform)
				{
					mainCamera.transform.parent = gameObject.transform;
				}
				mainCamera.transform.localPosition = Vector3.zero;
				mainCamera.transform.localRotation = Quaternion.identity;
			}
		}
		if (_fixTutorialGachaPool != 0)
		{
			FixTutorialGachaPool = 0;
		}
		if (_selfHideBubbleCount > 0)
		{
			HideBubbleCount -= _selfHideBubbleCount;
			HideBubbleCount = Mathf.Max(HideBubbleCount, 0);
		}
		Singleton<SignalManager>.Get().Find<Signal_BT__AgentEnd>()?.Invoke(this);
	}
}
