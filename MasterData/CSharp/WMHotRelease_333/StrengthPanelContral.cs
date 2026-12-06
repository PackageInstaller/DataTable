using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class StrengthPanelContral : WMBaseDialog
{
	public RawImage Mask;

	public Toggle LeftToggle;

	public Toggle RightToggle;

	public GameObject UILeftPanel;

	public GameObject UIRightPanel;

	public GameObject TLRes;

	public GameObject XYDRes;

	public GameObject RemainTime;

	public GameObject RedPointTransForm;

	public Text StrengthPanelTick;

	public Text AddStrengthTip;

	public Image Tangle;

	public GameObject NowStrengthParent;

	public Text Nowtlnum_txt;

	public GameObject GotStrengthParent;

	public Text Endtlnum_txt;

	public Image DayRarityLine;

	public Image NightRarityLine;

	public GameObject DayTimeBtn;

	public GameObject NightTimeBtn;

	public Text DayTimeDes;

	public Text NightTimeDes;

	public Text DayTimeHaveGetText;

	public Text NightTimeHaveGetText;

	private Text LeftText;

	private Text RightText;

	private GameObject LeftLight;

	private GameObject LeftHide;

	private GameObject RightLight;

	private GameObject RightHide;

	private CallbackVoid _getPowerCallback;

	private CallBackInt _getFreeTLCallback;

	private GameObject _redPoint;

	private Sequence seq1;

	private Sequence seq2;

	private Vector2 NowStrengthPos1 = new Vector2(-180f, 260f);

	private Vector2 NowStrengthPos2 = new Vector2(0f, 260f);

	private Vector2 GotStrengthPos1 = new Vector2(180f, 260f);

	private Vector2 GotStrengthPos2 = new Vector2(190f, 260f);

	private StrengthResItemCtrl _tlResItemCtrl;

	private StrengthResItemCtrl _xydResItemCtrl;

	private Color _textShowColor;

	private Color _textHideColor;

	private int _freePowerAwardCount;

	private void InitPrefab()
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		ColorUtility.TryParseHtmlString("#373632", out _textShowColor);
		ColorUtility.TryParseHtmlString("#908f8a", out _textHideColor);
		LeftLight = LeftToggle.gameObject.FindChild("light");
		LeftHide = LeftToggle.gameObject.FindChild("hide");
		RightLight = RightToggle.gameObject.FindChild("light");
		RightHide = RightToggle.gameObject.FindChild("hide");
		LeftText = LeftToggle.gameObject.FindChild("Text").GetComponent<Text>();
		RightText = RightToggle.gameObject.FindChild("Text").GetComponent<Text>();
		AddStrengthTip.gameObject.SetActive(value: false);
		NowStrengthParent.transform.localPosition = NowStrengthPos2;
		GotStrengthParent.SetActive(value: false);
		GotStrengthParent.transform.localPosition = GotStrengthPos2;
		GotStrengthParent.GetComponent<CanvasGroup>().alpha = 0f;
		Tangle.color = new Color(Tangle.color.r, Tangle.color.g, Tangle.color.b, 0f);
		_redPoint = RedPoint.Show(RedPointTransForm.transform);
		_redPoint.SetActive(value: false);
		LeftToggle.onValueChanged.AddListener(LeftToggleValueChange);
		RightToggle.onValueChanged.AddListener(RightToggleValueChange);
		LeftToggleValueChange(isOn: false);
		RightToggleValueChange(isOn: false);
		string rarity = LogicCache.DicResInfo.get_Item(5002).get_Item("rarity");
		LogicUtils.RefreshRarityLineColor(DayRarityLine, rarity);
		LogicUtils.RefreshRarityLineColor(NightRarityLine, rarity);
		DayTimeDes.text = string.Format(HotBehaviour.LANG("1419"), "12:00");
		NightTimeDes.text = string.Format(HotBehaviour.LANG("1419"), "18:00");
	}

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged += RefreshStrength;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged -= RefreshStrength;
	}

	private void RefreshStrength(int strength, int maxStrength)
	{
		Nowtlnum_txt.text = strength.ToString();
	}

	public static StrengthPanelContral GetItem()
	{
		return LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/MainScene/StrengthPanel.prefab", -1, string.Empty, isSetSizeZero: true).GetHotComponent<StrengthPanelContral>();
	}

	public void Show(CallbackVoid getPowerCallback = null, CallBackInt getFreeTLCallback = null)
	{
		InitPrefab();
		_getPowerCallback = getPowerCallback;
		_getFreeTLCallback = getFreeTLCallback;
		InitializeLeftUI();
		InitializeRightUI();
		CheckRedPoint();
		StartCoroutine(TimerCreate());
		LeftToggle.isOn = true;
	}

	public void MoveToTop()
	{
		transform.SetParent(UIRootCtrl.inst.canvas_top.transform);
	}

	public void OnClickDefine()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (_tlResItemCtrl.haveChooseNum != 0)
		{
			dictionary.set_Item("resType", (object)_tlResItemCtrl.itemResourseModel.r_type);
			dictionary.set_Item("resId", (object)_tlResItemCtrl.itemResourseModel.r_id);
			dictionary.set_Item("resNum", (object)_tlResItemCtrl.haveChooseNum);
		}
		else
		{
			if (_xydResItemCtrl.haveChooseNum == 0)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("808"));
				return;
			}
			dictionary.set_Item("resType", (object)_xydResItemCtrl.itemResourseModel.r_type);
			dictionary.set_Item("resId", (object)_xydResItemCtrl.itemResourseModel.r_id);
			dictionary.set_Item("resNum", (object)_xydResItemCtrl.haveChooseNum);
		}
		dictionary.set_Item("useXydTime", (object)_xydResItemCtrl.haveUseTime);
		RpcClient.inst.RpcWait("main.logic_res.on_get_strength", dictionary, (object rst) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("809"));
			LocalPlayer.inst.model.RefreshXydUseTime(rst);
			RemoveStrengthDotween();
			_tlResItemCtrl.OnClickClear();
			_xydResItemCtrl.OnClickClear();
			RefreshXydUseTimeShow();
			AddStrengthTip.gameObject.SetActive(value: false);
			if (_getPowerCallback != null)
			{
				_getPowerCallback();
			}
		}, (string ex) =>
		{
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnClickHideMask()
	{
		HideDialog();
	}

	public void InitializeLeftUI()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicStrengthPanelConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			list.Add(value.get_Item("para"));
		}
		if (_tlResItemCtrl == null)
		{
			_tlResItemCtrl = StrengthResItemCtrl.GetItem(TLRes);
			_tlResItemCtrl.InitResUI(list.get_Item(0), this);
		}
		if (_xydResItemCtrl == null)
		{
			_xydResItemCtrl = StrengthResItemCtrl.GetItem(XYDRes);
			_xydResItemCtrl.InitResUI(list.get_Item(1), this);
		}
		RefreshXydUseTimeShow();
	}

	private void RefreshXydUseTimeShow()
	{
		if (LogicCache.DicXydConfig.get_Item(0).get_Item("max_usetime") != "0")
		{
			RemainTime.GetComponent<Text>().text = string.Format(HotBehaviour.LANG("1047"), "<color=#DC4E07>" + (int.Parse(LogicCache.DicXydConfig.get_Item(0).get_Item("max_usetime")) - LocalPlayer.inst.model.use_xyd_time) + "</color>");
		}
		else
		{
			RemainTime.SetActive(value: false);
		}
	}

	public void InitializeRightUI()
	{
		string text = HotBehaviour.LANG("548");
		string text2 = HotBehaviour.LANG("549");
		DayTimeHaveGetText.text = ((!LocalPlayer.inst.model.isDayPowerGet) ? text2 : text);
		NightTimeHaveGetText.text = ((!LocalPlayer.inst.model.isNightPowerGet) ? text2 : text);
	}

	public void LeftToggleValueChange(bool isOn)
	{
		UILeftPanel.gameObject.SetActive(isOn);
		LeftLight.gameObject.SetActive(isOn);
		LeftHide.gameObject.SetActive(!isOn);
		string text;
		if (isOn)
		{
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_use_strength);
			InitializeLeftUI();
			text = string.Format("<b>{0}</b>", HotBehaviour.LANG("1414"));
			LeftText.color = _textShowColor;
		}
		else
		{
			text = HotBehaviour.LANG("1414");
			LeftText.color = _textHideColor;
		}
		LeftText.text = text;
	}

	public void RightToggleValueChange(bool isOn)
	{
		UIRightPanel.gameObject.SetActive(isOn);
		RightLight.gameObject.SetActive(isOn);
		RightHide.gameObject.SetActive(!isOn);
		string text;
		if (isOn)
		{
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_get_strength);
			InitializeRightUI();
			text = string.Format("<b>{0}</b>", HotBehaviour.LANG("1415"));
			RightText.color = _textShowColor;
		}
		else
		{
			text = HotBehaviour.LANG("1415");
			RightText.color = _textHideColor;
		}
		RightText.text = text;
	}

	public bool OnClickResCheckPowerCallBack(StrengthResItemCtrl strengthResItemCtrl)
	{
		ResetOtherItem(strengthResItemCtrl);
		if (CheckAchievePowerMax(strengthResItemCtrl.nextPerRecoverPower))
		{
			return false;
		}
		return true;
	}

	private void ResetOtherItem(StrengthResItemCtrl strengthResItemCtrl)
	{
		if (strengthResItemCtrl == _tlResItemCtrl && _xydResItemCtrl.haveUseTime != 0)
		{
			_xydResItemCtrl.OnClickClear();
		}
		else if (strengthResItemCtrl == _xydResItemCtrl && _tlResItemCtrl.haveUseTime != 0)
		{
			_tlResItemCtrl.OnClickClear();
		}
	}

	private bool CheckAchievePowerMax(int tempChangePower)
	{
		int num = _tlResItemCtrl.haveChoosePower + _xydResItemCtrl.haveChoosePower;
		if (LocalPlayer.inst.model.asyn_strength + num + tempChangePower > 999)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("804"));
			return true;
		}
		return false;
	}

	public void RefreshStrengthPanel()
	{
		int num = _tlResItemCtrl.haveChoosePower + _xydResItemCtrl.haveChoosePower;
		Endtlnum_txt.text = (LocalPlayer.inst.model.asyn_strength + num).ToString();
		if (num > 0)
		{
			AddStrengthTip.gameObject.SetActive(value: true);
			AddStrengthTip.text = string.Format(HotBehaviour.LANG("811"), "<color=#DC4E07>" + num + "</color>");
			ShowAddStrengthAnim();
		}
		else
		{
			AddStrengthTip.gameObject.SetActive(value: false);
			RemoveStrengthDotween();
		}
	}

	public void StrengthPanelTimer()
	{
		Nowtlnum_txt.text = LocalPlayer.inst.model.asyn_strength.ToString();
		if (LocalPlayer.inst.model.asyn_strength >= LocalPlayer.inst.model.max_strength)
		{
			StrengthPanelTick.text = HotBehaviour.LANG("160");
			return;
		}
		int num = 360 - (int)(RpcClient.inst.ServerTime - LocalPlayer.inst.model.last_strength_time) % 360;
		StrengthPanelTick.text = string.Format(HotBehaviour.LANG("158"), Mathf.Floor(num / 60), num % 60);
	}

	public void OnClickGetDayReward()
	{
		if (LocalPlayer.inst.model.isDayPowerGet || !DayTimeBtn.GetComponent<WmCommonButton>().interactable)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("isPowerGet", (object)"day");
		GetFreePowerAward(dictionary, () =>
		{
			ChangeBtnStatus(DayTimeBtn, isActive: false);
			LocalPlayer.inst.model.isDayPowerGet = true;
			DayTimeBtn.GetComponentInChildren<Text>().text = HotBehaviour.LANG("548");
			_freePowerAwardCount--;
			_redPoint.SetActive(_freePowerAwardCount > 0);
			if (_getFreeTLCallback != null)
			{
				_getFreeTLCallback(_freePowerAwardCount);
			}
		});
	}

	public void OnClickGetNightReward()
	{
		if (LocalPlayer.inst.model.isNightPowerGet || !NightTimeBtn.GetComponent<WmCommonButton>().interactable)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("isPowerGet", (object)"night");
		GetFreePowerAward(dictionary, () =>
		{
			ChangeBtnStatus(NightTimeBtn, isActive: false);
			LocalPlayer.inst.model.isNightPowerGet = true;
			NightTimeBtn.GetComponentInChildren<Text>().text = HotBehaviour.LANG("548");
			_freePowerAwardCount--;
			_redPoint.SetActive(_freePowerAwardCount > 0);
			if (_getFreeTLCallback != null)
			{
				_getFreeTLCallback(_freePowerAwardCount);
			}
		});
	}

	private void GetFreePowerAward(Dictionary<string, object> dicSend, CallBackVoid cb)
	{
		RpcClient.inst.RpcWait("main.logic_mission.on_getFreePowerAward", dicSend, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			if (dictionary.ContainsKey("resList"))
			{
				string data = dictionary.get_Item("resList") as string;
				CommonResSceneCtrl.inst.ShowItems(data, null, isDrawCard: false);
				cb?.Invoke();
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private IEnumerator TimerCreate()
	{
		long serverTime = RpcClient.inst.ServerTime;
		long next5Time = LogicUtils.GetNextDayTime(5);
		long next12Time = LogicUtils.GetNextDayTime(12);
		long next18Time = LogicUtils.GetNextDayTime(18);
		long nextGetTime = ((next12Time >= next18Time) ? next18Time : next12Time);
		nextGetTime = ((nextGetTime >= next5Time) ? next5Time : nextGetTime);
		if (nextGetTime == next12Time)
		{
			ChangeBtnStatus(DayTimeBtn, isActive: false);
			ChangeBtnStatus(NightTimeBtn, isActive: false);
		}
		else if (nextGetTime == next18Time)
		{
			ChangeBtnStatus(DayTimeBtn, !LocalPlayer.inst.model.isDayPowerGet);
			ChangeBtnStatus(NightTimeBtn, isActive: false);
		}
		else
		{
			ChangeBtnStatus(DayTimeBtn, !LocalPlayer.inst.model.isDayPowerGet);
			ChangeBtnStatus(NightTimeBtn, !LocalPlayer.inst.model.isNightPowerGet);
		}
		for (long nextRefreshTime = next5Time - serverTime; nextRefreshTime > 0; nextRefreshTime--)
		{
			StrengthPanelTimer();
			long nowTime = RpcClient.inst.ServerTime;
			if (nowTime == next12Time)
			{
				ChangeBtnStatus(DayTimeBtn, isActive: true);
				_freePowerAwardCount++;
				_redPoint.SetActive(value: true);
			}
			else if (nowTime == next18Time)
			{
				ChangeBtnStatus(NightTimeBtn, isActive: true);
				_freePowerAwardCount++;
				_redPoint.SetActive(value: true);
			}
			else if (nowTime == next5Time)
			{
				ChangeBtnStatus(DayTimeBtn, isActive: false);
				ChangeBtnStatus(NightTimeBtn, isActive: false);
				LocalPlayer.inst.model.isDayPowerGet = false;
				LocalPlayer.inst.model.isNightPowerGet = false;
				_freePowerAwardCount = 0;
				_redPoint.SetActive(value: false);
			}
			yield return new WaitForSecondsRealtime(1f);
		}
		yield return new WaitForSecondsRealtime(2f);
		StopCoroutine(TimerCreate());
		StartCoroutine(TimerCreate());
	}

	private void ChangeBtnStatus(GameObject gameObject, bool isActive)
	{
		WmCommonButton component = gameObject.GetComponent<WmCommonButton>();
		component.interactable = isActive;
		Image component2 = gameObject.GetComponent<Image>();
		Text componentInChildren = gameObject.GetComponentInChildren<Text>();
		string htmlString;
		if (isActive)
		{
			htmlString = "#f7f6e9";
			WMResourcesHelper.LoadSpriteToImage(component2, "StrengthPanel", "ui-jj-btn-sj");
		}
		else
		{
			htmlString = "#e9e6de";
			WMResourcesHelper.LoadSpriteToImage(component2, "StrengthPanel", "ui-sssj-btn-clbz");
		}
		ColorUtility.TryParseHtmlString(htmlString, out var color);
		componentInChildren.color = color;
	}

	private void CheckRedPoint()
	{
		RpcClient.inst.RpcWait("main.logic_mission.on_enterStrengthPanel", null, (object rst) =>
		{
			LocalPlayer.inst.model.RefreshXydUseTime(rst);
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			_freePowerAwardCount = int.Parse(dictionary.get_Item("freePower").ToString());
			_redPoint.SetActive(_freePowerAwardCount > 0);
			LocalPlayer.inst.model.isDayPowerGet = bool.Parse(dictionary.get_Item("twl_power_get").ToString());
			LocalPlayer.inst.model.isNightPowerGet = bool.Parse(dictionary.get_Item("six_power_get").ToString());
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void ShowAddStrengthAnim()
	{
		if (seq2 != null)
		{
			seq2.Kill();
		}
		seq2 = null;
		if (seq1 == null)
		{
			seq1 = DOTween.Sequence();
			seq1.SetUpdate(isIndependentUpdate: true);
			GotStrengthParent.SetActive(value: true);
			GotStrengthParent.GetComponent<CanvasGroup>().alpha = 0f;
			Tangle.color = new Color(Tangle.color.r, Tangle.color.g, Tangle.color.b, 0f);
			seq1.Insert(0f, NowStrengthParent.transform.DOLocalMove(NowStrengthPos1, 0.5f));
			seq1.Insert(0f, GotStrengthParent.transform.DOLocalMove(GotStrengthPos1, 0.5f));
			seq1.Insert(0f, GotStrengthParent.GetComponent<CanvasGroup>().DOFade(1f, 0.5f));
			seq1.Insert(0.5f, Tangle.DOFade(1f, 0.5f));
		}
	}

	private void RemoveStrengthDotween()
	{
		if (seq1 != null)
		{
			seq1.Kill();
		}
		seq1 = null;
		if (seq2 == null)
		{
			seq2 = DOTween.Sequence();
			seq2.SetUpdate(isIndependentUpdate: true);
			GotStrengthParent.GetComponent<CanvasGroup>().alpha = 1f;
			Tangle.color = new Color(Tangle.color.r, Tangle.color.g, Tangle.color.b, 1f);
			seq2.Insert(0f, Tangle.DOFade(0f, 0.5f));
			seq2.Insert(0.5f, NowStrengthParent.transform.DOLocalMove(NowStrengthPos2, 0.5f));
			seq2.Insert(0.5f, GotStrengthParent.transform.DOLocalMove(GotStrengthPos2, 0.5f));
			seq2.Insert(0.5f, GotStrengthParent.GetComponent<CanvasGroup>().DOFade(0f, 0.5f)).OnComplete(() =>
			{
				GotStrengthParent.SetActive(value: false);
			});
		}
	}
}
