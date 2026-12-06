using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SignInDialogCtrl : WMBaseDialog
{
	public class SignInAwardData
	{
		public int Id;

		public int ResNumber;

		public int rarity;

		public string AwardStr;

		public string AwardResId;

		public string AwardResIcon;

		public string AwardResName;
	}

	public const float DelayShowAwards = 1.6f;

	public RawImage BG;

	public Transform ItemParent;

	public Transform SelectResIcon;

	public Text DayNumber;

	public GameObject Refreshtime;

	public RawImage BG1;

	public GameObject BuyBuyMonthCardButten;

	public GameObject MonthGive;

	public GameObject NoMonthGive;

	public RectTransform SelectResIconRect;

	public RectTransform DailySign;

	public Text DailySignText;

	public Text TipText;

	private List<int> _idList = new List<int>();

	private Dictionary<int, SignInAwardData> _awardDic = new Dictionary<int, SignInAwardData>();

	private CallbackVoid _onClose;

	private bool _canClose = true;

	public static SignInDialogCtrl GetDialog()
	{
		SignInDialogCtrl signInDialogCtrl = LogicUtils.AddChild<SignInDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/SignIn/SignInDialog", -1, string.Empty);
		Common.InitFullRect(signInDialogCtrl.transform);
		return signInDialogCtrl;
	}

	private void GetAwardData()
	{
		long num = LocalPlayer.inst.model.month_end_time - RpcClient.inst.ServerTime;
		if (num <= 0)
		{
			BuyBuyMonthCardButten.SetActive(value: true);
		}
		else
		{
			MonthGive.SetActive(value: true);
			NoMonthGive.SetActive(value: false);
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in LogicCache.DicDailySignInConfig)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			int num2 = int.Parse(value.get_Item("id"));
			string text = value.get_Item("award");
			string[] array = text.Split('-');
			SignInAwardData signInAwardData = new SignInAwardData();
			signInAwardData.Id = num2;
			signInAwardData.ResNumber = int.Parse(array[2]);
			signInAwardData.AwardStr = text;
			signInAwardData.AwardResId = array[1];
			if (!list.Contains(signInAwardData.AwardResId))
			{
				list.Add(signInAwardData.AwardResId);
			}
			_idList.Add(num2);
			_awardDic.Add(num2, signInAwardData);
		}
		Dictionary<string, IReadOnlyDictionary<string, string>> dictionary = new Dictionary<string, IReadOnlyDictionary<string, string>>();
		for (int i = 0; i < list.Count; i++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(int.Parse(list.get_Item(i)));
			dictionary.Add(readOnlyDictionary.get_Item("r_id"), readOnlyDictionary);
		}
		for (int j = 0; j < _idList.Count; j++)
		{
			string awardResId = _awardDic.get_Item(_idList.get_Item(j)).AwardResId;
			SignInAwardData signInAwardData2 = _awardDic.get_Item(_idList.get_Item(j));
			signInAwardData2.AwardResIcon = dictionary.get_Item(awardResId).get_Item("img");
			signInAwardData2.AwardResName = dictionary.get_Item(awardResId).get_Item("name");
			signInAwardData2.rarity = int.Parse(dictionary.get_Item(awardResId).get_Item("rarity"));
			_awardDic.set_Item(_idList.get_Item(j), signInAwardData2);
		}
	}

	private void BeforeShow()
	{
		float num = DailySignText.preferredWidth - DailySignText.rectTransform.rect.width;
		if (num > 0f)
		{
			DailySign.sizeDelta = new Vector2(DailySign.sizeDelta.x + num + 1f, DailySign.sizeDelta.y);
			MonthGive.GetComponent<RectTransform>().sizeDelta = DailySign.sizeDelta;
			NoMonthGive.GetComponent<RectTransform>().sizeDelta = DailySign.sizeDelta;
			DailySign.transform.Find("Line").gameObject.SetActive(value: false);
		}
		OnClickItem();
		Refreshtime.SetActive(WMClientLanguage.CurrentLanguage == Language.jp);
		GetAwardData();
		EffectUtils.ShowBlurEffect(gameObject, BG);
		TipText.rectTransform.sizeDelta = new Vector2(TipText.preferredWidth + 1f, TipText.rectTransform.sizeDelta.y);
	}

	public void Show()
	{
		BeforeShow();
		RpcClient.inst.RpcWait("main.logic_daily_sign_in.on_enter_sign_in", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			int awardId = int.Parse(dictionary.get_Item("awardId").ToString());
			ShowAwardList(awardId, showSignEffect: false);
		}, (string err) =>
		{
		});
	}

	public void ShowGetAward(int awardId, CallbackVoid onClose)
	{
		_canClose = false;
		_onClose = onClose;
		BeforeShow();
		ShowAwardList(awardId, showSignEffect: true);
		WMTimer.Delay(1.6f, () =>
		{
			string awardStr = _awardDic.get_Item(awardId).AwardStr;
			long num = LocalPlayer.inst.model.month_end_time - RpcClient.inst.ServerTime;
			if (num > 0)
			{
				string[] array = LocalPlayer.inst.model.month_award_res.Split(';');
				ResFinalData resData = new ResFinalData();
				resData.ResList = new List<object>();
				for (int i = 0; i < array.Length; i++)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					string[] array2 = array[i].Split('-');
					string value = array2[0];
					string value2 = array2[1];
					string value3 = array2[2];
					dictionary.Add("r_type", value);
					dictionary.Add("r_id", value2);
					dictionary.Add("r_num", value3);
					resData.ResList.Add(dictionary);
				}
				CommonResSceneCtrl.inst.ShowItems(awardStr, (bool close) =>
				{
					_canClose = true;
					CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, resData, null, isDrawCard: false, needShowBlurBg: true, isNewPlayerPool: false, null, HotBehaviour.LANG("2051"), canOnClicked: false);
				}, isDrawCard: false, canOnClicked: false);
			}
			else
			{
				CommonResSceneCtrl.inst.ShowItems(awardStr, (bool close) =>
				{
					_canClose = true;
				}, isDrawCard: false, canOnClicked: false);
			}
		});
	}

	public void ShowGetAwardWithoutResScene(int awardId)
	{
		BeforeShow();
		ShowAwardList(awardId, showSignEffect: true);
	}

	private void ShowAwardList(int awardId, bool showSignEffect)
	{
		for (int i = 0; i < _idList.Count; i++)
		{
			SignInAwardItemCtrl item = SignInAwardItemCtrl.GetItem(ItemParent);
			int num = _idList.get_Item(i);
			bool flag = num <= awardId;
			bool flag2 = false;
			if (i == _idList.Count - 1)
			{
				flag2 = flag;
			}
			else
			{
				flag2 = flag && _idList.get_Item(i + 1) > awardId;
				DayNumber.text = string.Format(HotBehaviour.LANG("1476"), awardId.ToString("00"));
			}
			item.Show(num, flag, _awardDic.get_Item(num).AwardResIcon, _awardDic.get_Item(num).ResNumber, _awardDic.get_Item(num).rarity, flag2, showSignEffect, _awardDic.get_Item(num).AwardStr);
		}
	}

	private void OnClickItem()
	{
		string text = LogicCache.DicGoodsConfig.get_Item(LogicCache.DicGoodsConfigList.get_Item("1").get_Item(0).get_Item("goods_id")).get_Item("month_sign_res");
		string[] array = text.Split(';');
		string[] array2 = array;
		foreach (string resStr in array2)
		{
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(SelectResIcon.gameObject, (int tempId) =>
			{
				StorageResInfoDialogCtrl.GetDialog().Show(tempId, isJump: true);
			});
			item.ShowResUIOfSignIn(resStr);
			item.SetCanClick(can: false);
		}
	}

	public void dd()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(SelectResIconRect);
	}

	public string GetAwardStr(int awardId)
	{
		return _awardDic.get_Item(awardId).AwardStr;
	}

	public void OnClose()
	{
		if (_canClose)
		{
			HideDialog();
			if (_onClose != null)
			{
				_onClose();
			}
		}
	}

	public void OpenClick()
	{
		OnClose();
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Shop, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.ShopMainScene);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneEnterShopBtn);
		}
	}
}
