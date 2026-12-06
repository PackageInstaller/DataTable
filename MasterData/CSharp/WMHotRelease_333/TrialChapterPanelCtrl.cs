using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrialChapterPanelCtrl : ActivityBaseCtrl
{
	public Image ArmyTypeLogo;

	public Text ArmyTypeName;

	public Text CardName;

	public RawImage CardRoleImg;

	public Image CardStar;

	public Transform TagGroup2;

	public Text ActivityName;

	public Text ActivityLastTime;

	public Transform CardGroup;

	public ToggleGroup CardHeadToggleGroup;

	public Transform AwardGroup;

	public Transform AwardHidePos;

	public RectTransform BasePreview;

	public RectTransform ActivityLastTimeBg;

	private List<string> _cardList = new List<string>();

	private Dictionary<string, string> _cardTrialChapterDic = new Dictionary<string, string>();

	private int _cardId;

	private Coroutine _coroutine;

	private List<TrialAwardItemCtrl> _awardList = new List<TrialAwardItemCtrl>();

	private List<TrialAwardItemCtrl> _awardLoadList = new List<TrialAwardItemCtrl>();

	private List<DrawCardTagCtrl> _tagList = new List<DrawCardTagCtrl>();

	private List<DrawCardTagCtrl> _tagList2 = new List<DrawCardTagCtrl>();

	private Dictionary<string, Dictionary<string, object>> _mapInfoDic = new Dictionary<string, Dictionary<string, object>>();

	private Dictionary<string, int> _cardSceneDic = new Dictionary<string, int>();

	private int _choseIndex;

	private ActivitySceneCtrl _activitySceneCtrl;

	public static int MinChapterId = 9999;

	private void OnEnable()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			RefreshLastTime();
		}
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activitySceneCtrl = activitySceneCtrl;
		_activityId = activityId;
		BasePreview.sizeDelta = new Vector2(BasePreview.GetChild(0).GetComponent<Text>().preferredWidth + 72f, 56f);
		_choseIndex = 0;
		if (_activitySceneCtrl.sceneData.objParam != null)
		{
			string[] array = _activitySceneCtrl.sceneData.objParam.ToString().Split('_');
			if (array.Length == 3)
			{
				_choseIndex = int.Parse(array[2]);
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)2);
		dictionary.set_Item("chapterId", (object)1);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getMapsByTypeChapter", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("mapsInfo") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item in dictionary3)
			{
				Dictionary<string, object> value = item.Value as Dictionary<string, object>;
				_mapInfoDic.Add(item.Key, value);
			}
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardPoolConfig = LogicCache.DicCardPoolConfig;
			string[] array2 = LogicCache.GetDicByKey(0, LogicCache.DicDrawCardConfig).get_Item("trial_chapter_order").Split(';');
			for (int i = 0; i < array2.Length; i++)
			{
				int num = int.Parse(array2[i]);
				if (!string.IsNullOrEmpty(dicCardPoolConfig.get_Item(num).get_Item("pool_main_card")) && !string.IsNullOrEmpty(dicCardPoolConfig.get_Item(num).get_Item("trial_chapter")) && MainSceneNoticeUICtrl.CheckDrawCardPool(num))
				{
					string[] array3 = dicCardPoolConfig.get_Item(num).get_Item("pool_main_card").Split(';');
					string[] array4 = dicCardPoolConfig.get_Item(num).get_Item("trial_chapter").Split(';');
					if (array3.Length != array4.Length)
					{
						Debug.LogError("请检查" + num + "卡池试用关和试用卡牌数量是否相等");
					}
					for (int j = 0; j < array3.Length; j++)
					{
						if (!_cardList.Contains(array3[j]))
						{
							_cardList.Add(array3[j]);
							_cardTrialChapterDic.Add(array3[j], array4[j]);
							_cardSceneDic.Add(array3[j], num);
						}
					}
				}
			}
			ActivityName.text = LogicCache.DicActivityChapterConfig.get_Item(7 + "_" + _activityId).get_Item("title");
			LoadCardHeadItem();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void RefreshLastTime()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		int key = _cardSceneDic.get_Item(_cardId.ToString());
		if (!LocalPlayer.inst.model.drawCardEndTimeDic.ContainsKey(key))
		{
			Debug.LogError("请检查卡牌id为" + _cardId + "的相关卡池的结束时间");
		}
		long endTime = LocalPlayer.inst.model.drawCardEndTimeDic.get_Item(key);
		_coroutine = StartCoroutine(ChangeCd(endTime, _coroutine, ActivityLastTime));
		ActivityLastTime.rectTransform.sizeDelta = new Vector2(ActivityLastTime.preferredWidth + 10f, ActivityLastTime.rectTransform.sizeDelta.y);
		ActivityLastTimeBg.sizeDelta = new Vector2(ActivityLastTime.preferredWidth + 70f, ActivityLastTime.rectTransform.sizeDelta.y + 5f);
	}

	private void LoadCardTag()
	{
		foreach (DrawCardTagCtrl item in _tagList2)
		{
			item.transform.SetParent(AwardHidePos);
			_tagList.Add(item);
		}
		_tagList2.Clear();
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardConfig = LogicCache.DicCardConfig;
		string text = dicCardConfig.get_Item(_cardId).get_Item("tag_arr");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(';');
		string text2 = dicCardConfig.get_Item(_cardId).get_Item("tag_color");
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "#141414";
		}
		for (int i = 0; i < array.Length; i++)
		{
			Transform tagGroup = TagGroup2;
			DrawCardTagCtrl drawCardTagCtrl;
			if (_tagList.Count != 0)
			{
				drawCardTagCtrl = _tagList.get_Item(0);
				_tagList.Remove(drawCardTagCtrl);
				drawCardTagCtrl.transform.SetParent(tagGroup);
			}
			else
			{
				drawCardTagCtrl = DrawCardTagCtrl.GetItem(tagGroup);
			}
			drawCardTagCtrl.Show(text2, HotBehaviour.LANG(array[i]));
			_tagList2.Add(drawCardTagCtrl);
		}
	}

	private void LoadAward()
	{
		foreach (TrialAwardItemCtrl awardLoad in _awardLoadList)
		{
			awardLoad.transform.SetParent(AwardHidePos);
			_awardList.Add(awardLoad);
		}
		_awardLoadList.Clear();
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicMapInfos = LogicCache.DicMapInfos;
		string key = _cardTrialChapterDic.get_Item(_cardId.ToString());
		string[] array = dicMapInfos.get_Item(key).get_Item("first_winReward").Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('-');
			TrialAwardItemCtrl trialAwardItemCtrl;
			if (_awardList.Count != 0)
			{
				trialAwardItemCtrl = _awardList.get_Item(0);
				_awardList.Remove(trialAwardItemCtrl);
				trialAwardItemCtrl.transform.SetParent(AwardGroup);
			}
			else
			{
				trialAwardItemCtrl = TrialAwardItemCtrl.GetItem(AwardGroup.gameObject);
			}
			bool haveGet = bool.Parse(_mapInfoDic.get_Item(key).get_Item("hasWin").ToString());
			trialAwardItemCtrl.Init(int.Parse(array3[1]), int.Parse(array3[2]), haveGet);
			_awardLoadList.Add(trialAwardItemCtrl);
		}
	}

	private void LoadCardHeadItem()
	{
		List<TrialCardHeadItemCtrl> list = new List<TrialCardHeadItemCtrl>();
		for (int i = 0; i < _cardList.Count; i++)
		{
			string text = _cardList.get_Item(i);
			int nowIndex = i;
			TrialCardHeadItemCtrl item = TrialCardHeadItemCtrl.GetItem(CardGroup);
			item.Init(int.Parse(text), (int selectCardId) =>
			{
				RefreshPanel(selectCardId, nowIndex);
			});
			item.toggle.group = CardHeadToggleGroup;
			string key = _cardTrialChapterDic.get_Item(text.ToString());
			bool flag = _mapInfoDic.get_Item(key).get_Item("lastTime").ToString() != "0";
			item.SetRedPonitActive(!flag);
			list.Add(item);
		}
		if (list.Count > _choseIndex)
		{
			list.get_Item(_choseIndex).toggle.isOn = true;
			return;
		}
		Debug.LogError("之前选中的卡牌已不存在，默认选中第一个卡牌");
		if (list.Count > 0)
		{
			list.get_Item(0).toggle.isOn = true;
		}
	}

	private void RefreshPanel(int cardId, int nowIndex)
	{
		_choseIndex = nowIndex;
		_cardId = cardId;
		CardBaseModel model = new CardBaseModel().InitStaticModel(cardId, 3, 1);
		WMResourcesHelper.LoadTextureToRawImage(CardRoleImg, StringConcatCache.GetCardSkinPath(model.CardId, model.SkinId), (Texture tex) =>
		{
			CardRoleImg.SetNativeSize();
			CardRoleImg.transform.localPosition = model.SkinInfo.PaintingPosYL;
			CardRoleImg.transform.localScale = model.SkinInfo.PaintingScaleYL;
		});
		CardName.text = model.EliteStaticInfo.NumberBasic;
		CardStar.fillAmount = model.Stars / 5;
		ArmyTypeName.text = LogicCache.GetDicByKey((int)model.ArmySoldier + "_" + (int)model.ArmySpecify, LogicCache.DicArmyTypeConfig).get_Item("name");
		WMResourcesHelper.LoadSpriteToImage(ArmyTypeLogo, "SoldierType", "trial_card_type_" + (int)model.ArmySoldier);
		ArmyTypeLogo.SetNativeSize();
		LoadAward();
		LoadCardTag();
		RefreshLastTime();
	}

	public void OnClickPreview()
	{
		if (_cardId != 0)
		{
			DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
			dialog.Show(_cardId);
		}
	}

	public void OnClickTestCard()
	{
		if (_cardId != 0)
		{
			string text = _cardTrialChapterDic.get_Item(_cardId.ToString());
			DrawCardScene.ForwardToTestMap(text, _mapInfoDic.get_Item(text));
			_activitySceneCtrl.sceneData.objParam = 7 + "_" + _activityId + "_" + _choseIndex;
		}
	}

	public static bool CheckTrialChapterisOpen()
	{
		int num = 9999;
		bool result = false;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardPoolConfig = LogicCache.DicCardPoolConfig;
		foreach (int key in dicCardPoolConfig.Keys)
		{
			if (!string.IsNullOrEmpty(dicCardPoolConfig.get_Item(key).get_Item("pool_main_card")) && !string.IsNullOrEmpty(dicCardPoolConfig.get_Item(key).get_Item("trial_chapter")) && MainSceneNoticeUICtrl.CheckDrawCardPool(key))
			{
				result = true;
				string s = dicCardPoolConfig.get_Item(key).get_Item("trial_activity_id");
				if (int.TryParse(s, out var _))
				{
					num = ((int.Parse(s) >= num) ? num : int.Parse(s));
				}
			}
		}
		MinChapterId = num;
		return result;
	}
}
