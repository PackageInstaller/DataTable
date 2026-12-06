using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleSettingV2Ctrl : WMBaseDialog
{
	public Text Exit;

	public Text Return;

	public Text RestartText;

	public RawImage BG;

	public GameSettingTagsCtrl SoundToggle;

	public GameSettingTagsCtrl GameToggle;

	public BattleSoundSettingCtrl SoundSetting;

	public BattleGameSettingCtrl GameSetting;

	public BattleTipSettingCtrl TipSetting;

	public CanvasGroup CanvasSelf;

	public Text[] StarText;

	public GameObject Content;

	private Dictionary<int, CallbackVoid> _setDic = new Dictionary<int, CallbackVoid>();

	public GameObject IgnoreClick;

	private bool _beforeSound;

	private bool _beforeGame;

	private bool _beforeTip;

	public bool IsSpeedUp { get; set; }

	public static BattleSettingV2Ctrl GetBattleSettingDialog()
	{
		BattleSettingV2Ctrl battleSettingV2Ctrl = LogicUtils.AddChild<BattleSettingV2Ctrl>(UIRootCtrl.inst.canvas_top.transform, "ScenePrefabs/Battle/BattleSetting/BattleSettingV2.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(battleSettingV2Ctrl.transform);
		battleSettingV2Ctrl.transform.SetAsFirstSibling();
		return battleSettingV2Ctrl;
	}

	public void Init()
	{
		Exit.rectTransform.sizeDelta = new Vector2(Exit.preferredWidth + 1f, Exit.preferredHeight + 1f);
		Return.rectTransform.sizeDelta = new Vector2(Return.preferredWidth + 1f, Return.preferredHeight + 1f);
		RestartText.rectTransform.sizeDelta = new Vector2(RestartText.preferredWidth + 1f, RestartText.preferredHeight + 1f);
		IsSpeedUp = false;
		bool flag = !PlayerGuideCtrl.HasFinished(LocalPlayer.inst.model.guide_stage);
		Transform transform = base.transform.Find("Content/btn/Esc");
		transform.gameObject.SetActive(!flag);
		Transform transform2 = base.transform.Find("Content/btn/restart");
		transform2.gameObject.SetActive(!flag && GameCtrl.inst.MapInfo.type != MapType.BossChallenge);
		SoundToggle.Init(ToggleSoundChanged);
		GameToggle.Init(ToggleGameChanged);
		Text[] starText = StarText;
		foreach (Text text in starText)
		{
			text.rectTransform.sizeDelta = new Vector2(text.preferredWidth, text.preferredHeight);
		}
	}

	public void Show()
	{
		EffectUtils.ShowBlurEffect(gameObject, BG);
		BattleTimeScale.inst.Pause();
		SoundToggle.BtnToggle.isOn = true;
		SoundToggle.OnValueChange(isOn: true);
	}

	private void ToggleSoundChanged(bool isOn)
	{
		if (isOn != _beforeSound)
		{
			_beforeSound = isOn;
			SoundSetting.gameObject.SetActive(isOn);
			if (isOn)
			{
				SoundSetting.Init();
			}
		}
	}

	private void ToggleGameChanged(bool isOn)
	{
		if (isOn != _beforeGame)
		{
			_beforeGame = isOn;
			GameSetting.gameObject.SetActive(isOn);
			if (isOn)
			{
				GameSetting.Init();
			}
		}
	}

	private void ToggleTipChanged(bool isOn)
	{
		if (isOn != _beforeTip)
		{
			_beforeTip = isOn;
			TipSetting.gameObject.SetActive(isOn);
			if (isOn)
			{
				TipSetting.Init();
			}
		}
	}

	public void OnClose()
	{
		if (_setDic.Count > 0)
		{
			foreach (KeyValuePair<int, CallbackVoid> item in _setDic)
			{
				item.Value();
			}
			_setDic.Clear();
		}
		else
		{
			BattleTimeScale.inst.Play();
		}
		CanvasSelf.DOFade(0f, 0.3f).OnComplete(() =>
		{
			SoundToggle.BtnToggle.isOn = true;
			gameObject.SetActive(value: false);
		});
	}

	public void BattleFinish()
	{
		if (GameCtrl.inst.MapInfo.type == MapType.BossChallenge)
		{
			BattleTimeScale.inst.BackToOne();
			BG.gameObject.SetActive(value: false);
			Content.SetActive(value: false);
			IgnoreClick.SetActive(value: true);
			GameCtrl.inst.OnBattleComplete(isVictory: true);
		}
		else
		{
			BattleTimeScale.inst.BackToOne();
			BG.gameObject.SetActive(value: false);
			Content.SetActive(value: false);
			IgnoreClick.SetActive(value: true);
			GameCtrl.inst.OnQuitBattle();
		}
	}

	public void OnRestart()
	{
		if (bool.Parse(Cookie.GetPrivate("MapIsFirstBattle", "true")))
		{
			StartCoroutine(ClearAndRestart());
			return;
		}
		if (LocalPlayer.inst.model.asyn_strength > MapCtrl.inst.mapData.strength || MapCtrl.inst.mapData.strength == 0)
		{
			RestartQuiteNet(() =>
			{
				StartCoroutine(ClearAndRestart());
			});
			return;
		}
		BattleTimeScale.inst.Play();
		StrengthPanelContral item = StrengthPanelContral.GetItem();
		item.MoveToTop();
		item.Show();
	}

	private void RestartQuiteNet(CallbackVoid cb)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)(int)GameCtrl.inst.MapInfo.type);
		dictionary.set_Item("chapterId", (object)GameCtrl.inst.MapInfo.chapterId);
		dictionary.set_Item("mapId", (object)GameCtrl.inst.MapInfo.id);
		if (!GameCtrl.inst.MapInfo.isLockUnits)
		{
			List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(GameCtrl.inst.BattleTeamId).CardList;
			dictionary.set_Item("cardList", (object)cardList);
		}
		int num = int.Parse(Cookie.GetPrivate("battleStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("beginTime", (object)num);
		dictionary.set_Item("mapStartTime", (object)Cookie.GetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("storyStartTime", (object)Cookie.GetPrivate("storyStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("use_time", (object)(RpcClient.inst.ServerTime - num));
		dictionary.set_Item("useActiveSkill", (object)BattleStatisticsCtrl.Inst.GetPlayerCorpsUseActiveSkillInfo());
		dictionary.set_Item("attackDamage", (object)BattleStatisticsCtrl.Inst.GetAttackDamage());
		dictionary.set_Item("repairDamage", (object)BattleStatisticsCtrl.Inst.GetRepairDamage());
		dictionary.set_Item("getKillCount", (object)BattleStatisticsCtrl.Inst.GetKillCount());
		dictionary.set_Item("sufferDamage", (object)BattleStatisticsCtrl.Inst.GetSufferDamage());
		RpcClient.inst.RpcWait("main.logic_chapter.on_battle_quit", dictionary, (object rst) =>
		{
			cb?.Invoke();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private AsyncOperation BeginUnloadBattle()
	{
		WMTimer.DestroyManager();
		BaseBattleScene.inst.cameraCtrl.Clear();
		AsyncOperation asyncOperation = null;
		string scenePath = MapCtrl.inst.mapData.scenePath;
		try
		{
			BaseBattleScene.inst.OnBattleComplete();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
		return SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName(scenePath));
	}

	private IEnumerator ClearAndRestart()
	{
		IgnoreClick.SetActive(value: true);
		string mapId = GameCtrl.inst.MapInfo.id;
		AsyncOperation asyncUnloadBattle = BeginUnloadBattle();
		while (!asyncUnloadBattle.isDone)
		{
			yield return new WaitForEndOfFrame();
		}
		BaseBattleScene.inst.ClearGuestureCtrlCallBack();
		BaseBattleScene.inst.OnSceneForwarded();
		HideDialog();
	}
}
