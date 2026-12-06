using System;
using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Dungeon : UIBase
{
	public static bool Disabled = false;

	public static readonly int REST_TIME_MAX = 5940;

	[Header("倒计时")]
	public GameObject uiObj_time;

	public UILabel uiLabel_min;

	public Transform trans_bgNormal;

	public Transform trans_bgRed;

	[Header("自动战斗")]
	public GameObject uiObj_autoInactive;

	public UILabel label_lock;

	public GameObject uiObj_lockTips;

	public GameObject uiObj_autoActive;

	public TweenRotation uiTween_rot;

	public UILabel uiLabel_auto;

	public UI2DSprite uiSprite_auto;

	public Transform trans_autoAnim;

	[Header("自动战斗设定")]
	public GameObject uiObj_autoSet;

	public UI2DSprite sprite_autoSetArrow;

	public GameObject uiObj_setFriendActive;

	public GameObject uiObj_setFriendInactive;

	public GameObject uiObj_setSpecialActive;

	public GameObject uiObj_setSpecialInactive;

	public GameObject uiObj_setOugiActive;

	public GameObject uiObj_setOugiInactive;

	public GameObject uiObj_setMissActive;

	public GameObject uiObj_setMissInactive;

	public TweenPosition tweenPosition;

	[Header("手动锁定")]
	public GameObject uiObj_forceLock;

	public Animator anim_timer;

	public Animation anim;

	private Ctrl_Dungeon _ctrlDungeon;

	private int _rest;

	private StringBuilder _timeText = new StringBuilder();

	private bool _isShowAutoSetting;

	private float _delayTotalTime;

	private Action _delayAction;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_UpdateTime>(CallBack_UpdateTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_ActivateAutoCombat>(CallBack_RefreshBtnAutoCombat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_UnlockAutoCombat>(CallBack_EnableAuto);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_ActiveForceLock>(CallBack_EnableForceLock);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_ActiveLockTips>(CallBack_EnableLockTips);
		Singleton<SignalManager>.Get().Subscribe<Signal_FLush_SwitchHandMode>(Callback_SwitchHandMode);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon_ShowUI>(CallBack_ShowUI);
		Disabled = false;
		_ctrlDungeon = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Dungeon>();
		_rest = 0;
		int handMode = Singleton<GameSettingManager>.Get().HandMode;
		Callback_SwitchHandMode((HandMode)handMode);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrlDungeon.RP_RequestDungeonData();
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		UIWidget uIWidget = uiObj_UIContent.SafeAddComponent<UIWidget>();
		if (uIWidget != null)
		{
			uIWidget.alpha = 0f;
			CallBack_ShowUI(enabled: true);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_UpdateTime>(CallBack_UpdateTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_ActivateAutoCombat>(CallBack_RefreshBtnAutoCombat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_UnlockAutoCombat>(CallBack_EnableAuto);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_ActiveForceLock>(CallBack_EnableForceLock);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_ActiveLockTips>(CallBack_EnableLockTips);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FLush_SwitchHandMode>(Callback_SwitchHandMode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon_ShowUI>(CallBack_ShowUI);
		_ctrlDungeon.RP_StopLevelTimer();
	}

	public override void ShowUIContent()
	{
		base.ShowUIContent();
		InitAutoSettting();
	}

	public void CB_LevelOption()
	{
		_ctrlDungeon.RP_QuitLevel();
	}

	public void CB_AutoCombat()
	{
		_ctrlDungeon.RP_AutoCombat();
		AutoCloseAutoSetting();
	}

	public void CB_DungeonWin()
	{
		bool flag = false;
		if (Debug.isDebugBuild)
		{
			flag = true;
		}
		if (flag)
		{
			MonoSingleton<DCombatFramePlayer>.Get().Stop();
			MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(in_win: true, null);
		}
	}

	public void CB_ForceLock()
	{
		_ctrlDungeon.RP_ForceLock();
	}

	public void CB_LongPressForceLock()
	{
		_ctrlDungeon.RP_LongPressForceLock();
	}

	private void CallBack_ShowUI(bool enabled)
	{
		if (enabled)
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 1f);
		}
		else
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 0f);
		}
	}

	private void CallBack_UpdateTime(float restTime)
	{
		int num = (int)Mathf.Ceil(restTime);
		if (_rest == num)
		{
			return;
		}
		_rest = num;
		if (num > REST_TIME_MAX || num < 0)
		{
			GLMisc.SetActive(uiObj_time, in_enable: false);
			uiLabel_min.text = "--";
			anim_timer.SetBool("Start", value: false);
			return;
		}
		GLMisc.SetActive(uiObj_time, in_enable: true);
		if (num == 0)
		{
			anim_timer.SetBool("Start", value: false);
		}
		else if (num <= 10)
		{
			uiLabel_min.color = CommonColor.C_FF5863;
			anim_timer.SetBool("Start", value: true);
		}
		else if (num <= 30)
		{
			uiLabel_min.color = CommonColor.C_FF5863;
			anim_timer.SetBool("Start", value: false);
		}
		else
		{
			uiLabel_min.color = CommonColor.C_FFFFFF;
			anim_timer.SetBool("Start", value: false);
		}
		if (num <= 10)
		{
			GLMisc.SetActive(trans_bgNormal, in_enable: false);
			GLMisc.SetActive(trans_bgRed, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(trans_bgNormal, in_enable: true);
			GLMisc.SetActive(trans_bgRed, in_enable: false);
		}
		_timeText.Clear();
		_timeText.Append((num / 60).ToString("00"));
		_timeText.Append(':');
		_timeText.Append((num - num / 60 * 60).ToString("00"));
		uiLabel_min.text = _timeText.ToString();
	}

	private void CallBack_RefreshBtnAutoCombat(bool enable, bool isInit)
	{
		if (enable)
		{
			uiLabel_auto.color = CommonColor.C_FF8560;
			uiSprite_auto.color = CommonColor.C_FF8560;
			uiTween_rot.PlayForward();
			GLMisc.SetActive(trans_autoAnim, in_enable: true);
			GLMisc.SetActive(uiObj_autoSet, in_enable: true);
			if (!isInit)
			{
				_isShowAutoSetting = true;
				SwichAutoArrow();
			}
		}
		else
		{
			uiLabel_auto.color = CommonColor.C_E2E2E2;
			uiSprite_auto.color = CommonColor.C_E2E2E2;
			uiTween_rot.Finish();
			GLMisc.SetActive(trans_autoAnim, in_enable: false);
			GLMisc.SetActive(uiObj_autoSet, in_enable: false);
		}
	}

	private void Callback_SwitchHandMode(HandMode hand)
	{
		switch (hand)
		{
		case HandMode.Custom:
		{
			Vector2[] array = new Vector2[7];
			List<CSV_keyPos> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_keyPos>();
			if (list != null && list.Count > 0)
			{
				CSV_keyPos cSV_keyPos = list.get_Item(0);
				_ = cSV_keyPos.model;
				string[] array2 = cSV_keyPos.config.Split(';');
				Vector2 vector = default;
				for (int i = 0; i < array.Length; i++)
				{
					if (i < array2.Length / 2)
					{
						float.TryParse(array2[i * 2], out vector.x);
						float.TryParse(array2[i * 2 + 1], out vector.y);
						array[i] = vector;
						continue;
					}
					array[i] = Vector2.zero;
					if (i == 6)
					{
						array[i] = GameSettingManager.RIGHTHAND_KEYPOS_LOCK;
					}
				}
			}
			else
			{
				array[6] = GameSettingManager.RIGHTHAND_KEYPOS_LOCK;
			}
			uiObj_forceLock.transform.localPosition = array[6];
			break;
		}
		case HandMode.Left:
		{
			Vector2 rIGHTHAND_KEYPOS_LOCK = GameSettingManager.RIGHTHAND_KEYPOS_LOCK;
			rIGHTHAND_KEYPOS_LOCK.x *= -1f;
			uiObj_forceLock.transform.localPosition = rIGHTHAND_KEYPOS_LOCK;
			break;
		}
		default:
			uiObj_forceLock.transform.localPosition = GameSettingManager.RIGHTHAND_KEYPOS_LOCK;
			break;
		}
	}

	private void CallBack_EnableAuto(bool canAssist, bool open)
	{
		if (canAssist & open)
		{
			GLMisc.SetActive(uiObj_autoInactive, in_enable: false);
			GLMisc.SetActive(uiObj_autoActive, in_enable: true);
			return;
		}
		GLMisc.SetActive(uiObj_autoInactive, in_enable: true);
		GLMisc.SetActive(uiObj_autoActive, in_enable: false);
		if (!open)
		{
			GLMisc.SetText(label_lock, Singleton<SystemOpenManager>.Get().GetCloseNotifyText(EnumSystemOpen.AutoBattle));
		}
		else
		{
			GLMisc.SetText(label_lock, Localization.Get("UI_AutoBattle_Enable"));
		}
	}

	private void CallBack_EnableForceLock(bool isAcitve)
	{
		GLMisc.SetActive(uiObj_forceLock, isAcitve);
	}

	private void CallBack_EnableLockTips(bool isAcitve)
	{
		GLMisc.SetActive(uiObj_lockTips, isAcitve);
		DelayInvokeOnce(2f, () =>
		{
			GLMisc.SetActive(uiObj_lockTips, in_enable: false);
		});
	}

	private void InitAutoSettting()
	{
		UpdateSetFriend();
		UpdateSetSpecial();
		UpdateSetOugi();
		UpdateSetMiss();
		CloseAutoSetting();
	}

	private void AutoCloseAutoSetting()
	{
		if (_isShowAutoSetting)
		{
			DelayInvokeFunc(2f, CloseAutoSetting);
		}
	}

	private void Update()
	{
		if (!MonoSingleton<DCombatFramePlayer>.Get().Paused)
		{
			_delayTotalTime -= Time.deltaTime;
			if (_delayTotalTime <= 0f && _delayAction != null)
			{
				_delayAction?.Invoke();
				_delayAction = null;
			}
		}
	}

	private void DelayInvokeFunc(float delayTime, Action action)
	{
		_delayAction = action;
		_delayTotalTime = delayTime;
	}

	private void CloseAutoSetting()
	{
		_isShowAutoSetting = false;
		SwichAutoArrow();
	}

	private void SwichAutoArrow()
	{
		if (_isShowAutoSetting)
		{
			sprite_autoSetArrow.flip = UIBasicSprite.Flip.Nothing;
			tweenPosition.PlayForward();
		}
		else
		{
			sprite_autoSetArrow.flip = UIBasicSprite.Flip.Horizontally;
			tweenPosition.PlayReverse();
		}
	}

	private void UpdateSetFriend()
	{
		bool autoEntrance = Singleton<GameSettingManager>.Get().AutoEntrance;
		GLMisc.SetActive(uiObj_setFriendActive, autoEntrance);
		GLMisc.SetActive(uiObj_setFriendInactive, !autoEntrance);
	}

	private void UpdateSetMiss()
	{
		bool autoMiss = Singleton<GameSettingManager>.Get().AutoMiss;
		GLMisc.SetActive(uiObj_setMissActive, autoMiss);
		GLMisc.SetActive(uiObj_setMissInactive, !autoMiss);
	}

	private void UpdateSetSpecial()
	{
		bool autoSpecial = Singleton<GameSettingManager>.Get().AutoSpecial;
		GLMisc.SetActive(uiObj_setSpecialActive, autoSpecial);
		GLMisc.SetActive(uiObj_setSpecialInactive, !autoSpecial);
	}

	private void UpdateSetOugi()
	{
		bool autoOugi = Singleton<GameSettingManager>.Get().AutoOugi;
		GLMisc.SetActive(uiObj_setOugiActive, autoOugi);
		GLMisc.SetActive(uiObj_setOugiInactive, !autoOugi);
	}

	public void CB_ClickSetFriend()
	{
		bool autoEntrance = Singleton<GameSettingManager>.Get().AutoEntrance;
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoEntranceSet>()?.Invoke(!autoEntrance);
		UpdateSetFriend();
		AutoCloseAutoSetting();
		Singleton<GameSettingManager>.Get().Save();
	}

	public void CB_ClickSetMiss()
	{
		bool autoMiss = Singleton<GameSettingManager>.Get().AutoMiss;
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoMissSet>()?.Invoke(!autoMiss);
		UpdateSetMiss();
		AutoCloseAutoSetting();
		Singleton<GameSettingManager>.Get().Save();
	}

	public void CB_ClickSetSpecial()
	{
		bool autoSpecial = Singleton<GameSettingManager>.Get().AutoSpecial;
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoSpecialSet>()?.Invoke(!autoSpecial);
		UpdateSetSpecial();
		AutoCloseAutoSetting();
		Singleton<GameSettingManager>.Get().Save();
	}

	public void CB_ClickSetOugi()
	{
		bool autoOugi = Singleton<GameSettingManager>.Get().AutoOugi;
		Singleton<SignalManager>.Get().Find<Signal_Setting__AutoOugiSet>()?.Invoke(!autoOugi);
		UpdateSetOugi();
		AutoCloseAutoSetting();
		Singleton<GameSettingManager>.Get().Save();
	}

	public void CB_ClickAutoSettingArrow()
	{
		_isShowAutoSetting = !_isShowAutoSetting;
		SwichAutoArrow();
		AutoCloseAutoSetting();
	}
}
