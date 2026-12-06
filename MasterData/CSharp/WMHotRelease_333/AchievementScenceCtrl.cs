using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class AchievementScenceCtrl : WMBaseScene
{
	public GameObject AchievementPanel;

	public Text FinishCount;

	public ScrollRect List;

	public GameObject ListGroup;

	public GameObject HideItemPos;

	public ToggleGroup TypeBtnGroup;

	public CanvasGroup CanvasSelf;

	public Image GetAllAward;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _typeConfig;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _itemConfig;

	private Dictionary<int, AchievementItemCtrl> _achievementDic = new Dictionary<int, AchievementItemCtrl>();

	private Dictionary<int, AchievementTypeBtnItemCtrl> _btnTypeItemDic = new Dictionary<int, AchievementTypeBtnItemCtrl>();

	private Dictionary<string, object> _progressInfo;

	private int _nowChoseType = -1;

	private int _finishCount;

	private Dictionary<int, int> _maxCount = new Dictionary<int, int>();

	private UIItemPoolComponent<AchievementItemCtrl> _achievementPool;

	private Dictionary<int, int> _haveComplete = new Dictionary<int, int>();

	private int _canGetCount;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		InitScene();
	}

	private void Awake()
	{
		_achievementPool = new UIItemPoolComponent<AchievementItemCtrl>();
		_achievementPool.Init(CreateAchievement, HideAchievement);
	}

	private void OnDestroy()
	{
		_achievementPool.Clear();
	}

	private void InitScene()
	{
		CanvasSelf.alpha = 0f;
		CanvasSelf.DOFade(1f, 0.5f);
		RpcClient.inst.RpcWait("main.logic_achievement.on_getPlayerAchievementInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			_progressInfo = dictionary.get_Item("progressInfo") as Dictionary<string, object>;
			_typeConfig = LogicCache.DicAchievementTypeConfig;
			_itemConfig = LogicCache.DicAchievementConfig;
			List<object> list = dictionary.get_Item("haveComplete") as List<object>;
			_finishCount = list.Count;
			FinishCount.text = _finishCount.ToString();
			_haveComplete.Clear();
			foreach (object item in list)
			{
				int key = int.Parse(item.ToString());
				IReadOnlyDictionary<string, string> readOnlyDictionary = _itemConfig.get_Item(key);
				int key2 = int.Parse(readOnlyDictionary.get_Item("achievement_type"));
				if (!_haveComplete.ContainsKey(key2))
				{
					_haveComplete.Add(key2, 0);
				}
				_haveComplete.get_Item(key2)++;
			}
			ShowAchievementTypes();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	private void ShowAchievementTypes()
	{
		_canGetCount = 0;
		_maxCount.Clear();
		Common.ClearChilds(TypeBtnGroup.transform);
		_btnTypeItemDic.Clear();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item2 in _typeConfig)
		{
			int num = int.Parse(item2.Value.get_Item("id"));
			Dictionary<string, object> dictionary = _progressInfo.get_Item(num.ToString()) as Dictionary<string, object>;
			bool isNew = false;
			foreach (KeyValuePair<string, object> item3 in dictionary)
			{
				Dictionary<string, object> dictionary2 = item3.Value as Dictionary<string, object>;
				bool flag = bool.Parse(dictionary2.get_Item("complete").ToString());
				bool flag2 = bool.Parse(dictionary2.get_Item("getAward").ToString());
				if (flag && !flag2)
				{
					isNew = true;
					_canGetCount++;
				}
			}
			_maxCount.Add(num, int.Parse(item2.Value.get_Item("max_conut")));
			int num2 = (_haveComplete.ContainsKey(num) ? _haveComplete.get_Item(num) : 0);
			AchievementTypeBtnItemCtrl item = AchievementTypeBtnItemCtrl.GetItem(TypeBtnGroup.transform, "ScenePrefabs/Achievement/AchievementTypeBtnItem");
			item.Init(num, item2.Value.get_Item("type_name"), TypeBtnGroup, ChangeType);
			item.ChangeLight(isNew);
			item.RefreshProgress((float)num2 / float.Parse(item2.Value.get_Item("max_conut")));
			_btnTypeItemDic.Add(num, item);
		}
		string spriteName = ((_canGetCount != 0) ? "ui-cj-qblq-gl" : "ui-cj-qblq-an");
		WMResourcesHelper.LoadSpriteToImage(GetAllAward, "Achievement", spriteName);
		GetAllAward.SetNativeSize();
		if (_nowChoseType != -1)
		{
			int nowChoseType = _nowChoseType;
			_nowChoseType = -1;
			if (AchievementPanel.activeSelf)
			{
				_btnTypeItemDic.get_Item(nowChoseType).ToggleItem.isOn = true;
			}
		}
		else
		{
			_btnTypeItemDic.get_Item(1).ToggleItem.isOn = true;
		}
	}

	public void ChangeType(int type)
	{
		if (_nowChoseType != type)
		{
			_nowChoseType = type;
			ShowAchievement();
		}
	}

	private void ShowAchievement()
	{
		foreach (KeyValuePair<int, AchievementItemCtrl> item in _achievementDic)
		{
			_achievementPool.HideObject(item.Value);
		}
		_achievementDic.Clear();
		Dictionary<string, object> dictionary = _progressInfo.get_Item(_nowChoseType.ToString()) as Dictionary<string, object>;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		foreach (KeyValuePair<string, object> item2 in dictionary)
		{
			Dictionary<string, object> dictionary2 = item2.Value as Dictionary<string, object>;
			int num = int.Parse(item2.Key);
			if (!(_itemConfig.get_Item(num).get_Item("is_show") == "1"))
			{
				AchievementItemCtrl achievementItemCtrl = _achievementPool.GetObject();
				achievementItemCtrl.transform.SetParent(ListGroup.transform);
				achievementItemCtrl.Init(int.Parse(item2.Key), dictionary2, List, ShowTitleGetPanel);
				_achievementDic.Add(int.Parse(item2.Key), achievementItemCtrl);
				if (!bool.Parse(dictionary2.get_Item("complete").ToString()))
				{
					list2.Add(num);
				}
				else if (!bool.Parse(dictionary2.get_Item("getAward").ToString()))
				{
					list.Add(num);
				}
				else
				{
					list3.Add(num);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			_achievementDic.get_Item(list.get_Item(i)).gameObject.SetActive(value: true);
			_achievementDic.get_Item(list.get_Item(i)).transform.SetAsLastSibling();
		}
		for (int j = 0; j < list2.Count; j++)
		{
			_achievementDic.get_Item(list2.get_Item(j)).gameObject.SetActive(value: true);
			_achievementDic.get_Item(list2.get_Item(j)).transform.SetAsLastSibling();
		}
		for (int k = 0; k < list3.Count; k++)
		{
			_achievementDic.get_Item(list3.get_Item(k)).gameObject.SetActive(value: true);
			_achievementDic.get_Item(list3.get_Item(k)).transform.SetAsLastSibling();
		}
		ListGroup.GetHotComponent<ItemWaitLayoutGroup>().RefreshItemPos();
	}

	private void Refresh()
	{
		InitScene();
	}

	private void ShowTitleGetPanel(bool isNextComplete)
	{
		Refresh();
	}

	public void OnClickAll()
	{
		if (_canGetCount != 0)
		{
			RpcClient.inst.Rpc("main.logic_achievement.on_getAllAchievementAward", null, (object rst) =>
			{
				ResFinalData resFinalData = new ResFinalData();
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				resFinalData.ResList = dictionary.get_Item("rstList") as List<object>;
				CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, resFinalData, (bool isAward) =>
				{
				}, isDrawCard: false);
				Refresh();
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}
	}

	public void OnClickClose()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			CanvasSelf.DOFade(1f, 0.2f).OnComplete(() =>
			{
				GameAudioManger.Inst.StopVoice(isCallBack: false);
				WMSceneManager.inst.ReturnScene();
			});
		}
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			CanvasSelf.DOFade(1f, 0.2f).OnComplete(() =>
			{
				GameAudioManger.Inst.StopVoice(isCallBack: false);
				WMSceneManager.inst.Forward(Scenes.MainScene);
			});
		}
	}

	private AchievementItemCtrl CreateAchievement()
	{
		return AchievementItemCtrl.GetItem(ListGroup);
	}

	private void HideAchievement(AchievementItemCtrl item)
	{
		item.transform.SetParent(HideItemPos.transform);
	}
}
