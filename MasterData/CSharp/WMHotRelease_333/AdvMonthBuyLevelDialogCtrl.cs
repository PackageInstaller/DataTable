using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdvMonthBuyLevelDialogCtrl : WMBaseDialog
{
	public Text NowLevel;

	public Text NewLevel;

	public Text BuyLevelNumber;

	public Text NeedSpeed;

	public Transform Contend;

	public Text GetGoods;

	public Text GEtNumberText;

	public Text XydCountTxt;

	public RawImage Mask;

	private int _playerLevel;

	private int _playerExp;

	private int _nowExp;

	private int _nowLevel;

	private int _needPayNumber;

	private string _activtiyId;

	private int _maxExp;

	private List<int> _haveGotBaseAwardLvList;

	private List<int> _haveGotAdvAwardLvList;

	private List<int> _showBaseAwardLv = new List<int>();

	private List<int> _showAdvAwardLv = new List<int>();

	private List<IReadOnlyDictionary<string, string>> _levelAwardsConfig;

	private Dictionary<string, int> _awardDic = new Dictionary<string, int>();

	private CallbackVoid _ReqAndRefresh;

	private int _curStage;

	private UIItemPoolComponentV2 _itemPool;

	public static AdvMonthBuyLevelDialogCtrl GetDialog()
	{
		AdvMonthBuyLevelDialogCtrl advMonthBuyLevelDialogCtrl = LogicUtils.AddChild<AdvMonthBuyLevelDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/AdvMonthCard/AdvMonthBuyLevelDialog", -1, string.Empty);
		Common.InitFullRect(advMonthBuyLevelDialogCtrl.transform);
		return advMonthBuyLevelDialogCtrl;
	}

	public void Show(string activtiyId, int curLevel, int curExp, List<IReadOnlyDictionary<string, string>> levelAwardsConfig, int maxExp, List<int> haveGotBaseAwardLvList, List<int> haveGotAdvAwardLvList, CallbackVoid ReqAndRefresh, int curStage)
	{
		_itemPool = new UIItemPoolComponentV2(() => CommonResItemCtrl.GetItem(Contend.gameObject, (int tempId) =>
		{
			StorageResInfoDialogCtrl.GetDialog().Show(tempId, isJump: true);
		}));
		EffectUtils.ShowBlurEffect(gameObject, Mask, () =>
		{
			_playerLevel = curLevel;
			_nowLevel = curLevel + 1;
			_playerExp = curExp;
			_activtiyId = activtiyId;
			_maxExp = maxExp;
			_ReqAndRefresh = ReqAndRefresh;
			_levelAwardsConfig = levelAwardsConfig;
			_haveGotBaseAwardLvList = haveGotBaseAwardLvList;
			_haveGotAdvAwardLvList = haveGotAdvAwardLvList;
			_showBaseAwardLv.Clear();
			_showAdvAwardLv.Clear();
			_curStage = curStage;
			int num = ((_nowLevel - 1 != 0) ? int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + (_nowLevel - 1)).get_Item("need_exp")) : 0);
			_nowExp = curExp + int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + _nowLevel).get_Item("need_exp")) - num;
			NowLevel.text = string.Format(HotBehaviour.LANG("1639"), curLevel.ToString());
			NewLevel.text = string.Format(HotBehaviour.LANG("1639"), _nowLevel.ToString());
			BuyLevelNumber.text = "1";
			GetPayNumber();
			NeedSpeed.text = _needPayNumber.ToString();
			GetGoods.text = string.Format(HotBehaviour.LANG("1517"), _nowLevel);
			GEtNumberText.text = HotBehaviour.LANG("1506") + "：";
			RefreshRes();
			ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
			RefreshXyd(resourceContainer.GetResById(4002));
			ShowAward();
		});
	}

	private int GetCurLevel(int exp)
	{
		int num = 0;
		for (int i = 0; i < _levelAwardsConfig.Count; i++)
		{
			int num2 = int.Parse(_levelAwardsConfig.get_Item(i).get_Item("level"));
			int num3 = int.Parse(_levelAwardsConfig.get_Item(i).get_Item("need_exp"));
			if (exp >= num3 && num < num2)
			{
				num = num2;
			}
		}
		return num;
	}

	private void GetPayNumber()
	{
		_needPayNumber = 0;
		for (int i = _playerLevel + 1; i <= _nowLevel; i++)
		{
			string text = LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + i).get_Item("buy_sub_res");
			string[] array = text.Split('-');
			int num = int.Parse(array[2]);
			_needPayNumber += num;
		}
	}

	public void AddLevel()
	{
		if (_nowExp >= _maxExp)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString(HotBehaviour.LANG("1534")));
			return;
		}
		_nowLevel++;
		if (_nowLevel == 1)
		{
			_nowExp = int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + _nowLevel).get_Item("need_exp"));
		}
		else
		{
			_nowExp += int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + _nowLevel).get_Item("need_exp")) - int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + (_nowLevel - 1)).get_Item("need_exp"));
		}
		if (_nowExp >= _maxExp)
		{
			_nowExp = _maxExp;
		}
		GetPayNumber();
		RefreshLevelShow();
		RefreshRes();
		ShowAward();
	}

	public void SubtractLevel()
	{
		if (_nowLevel > _playerLevel + 1)
		{
			_nowLevel--;
			if (_nowLevel == 1)
			{
				_nowExp -= int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + _nowLevel).get_Item("need_exp"));
			}
			else if (_nowLevel == 0)
			{
				_nowExp = _playerExp;
			}
			else
			{
				_nowExp -= int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + _nowLevel).get_Item("need_exp")) - int.Parse(LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(_activtiyId + "_" + (_nowLevel - 1)).get_Item("need_exp"));
			}
			GetPayNumber();
			RefreshLevelShow();
			RefreshRes();
			ShowAward();
		}
	}

	private void RefreshRes()
	{
		_awardDic.Clear();
		_showBaseAwardLv.Clear();
		_showAdvAwardLv.Clear();
		foreach (IReadOnlyDictionary<string, string> item2 in _levelAwardsConfig)
		{
			if (int.Parse(item2.get_Item("level")) > _nowLevel)
			{
				continue;
			}
			int item = int.Parse(item2.get_Item("level"));
			if (!_haveGotBaseAwardLvList.Contains(item))
			{
				_showBaseAwardLv.Add(item);
				string text = item2.get_Item("base_rewards");
				string[] array = text.Split('-');
				string key = array[0] + "-" + array[1];
				if (_awardDic.ContainsKey(key))
				{
					_awardDic.set_Item(key, _awardDic.get_Item(key) + int.Parse(array[2]));
				}
				else
				{
					_awardDic.Add(key, int.Parse(array[2]));
				}
			}
			if (_curStage <= 0 || _haveGotAdvAwardLvList.Contains(item))
			{
				continue;
			}
			_showAdvAwardLv.Add(item);
			string text2 = item2.get_Item("advanced_rewards");
			string[] array2 = text2.Split(';');
			string[] array3 = array2;
			foreach (string text3 in array3)
			{
				string[] array4 = text3.Split('-');
				string key2 = array4[0] + "-" + array4[1];
				if (_awardDic.ContainsKey(key2))
				{
					_awardDic.set_Item(key2, _awardDic.get_Item(key2) + int.Parse(array4[2]));
				}
				else
				{
					_awardDic.Add(key2, int.Parse(array4[2]));
				}
			}
		}
	}

	private void ShowAward()
	{
		_itemPool.RecycleAll();
		foreach (KeyValuePair<string, int> item in _awardDic)
		{
			CommonResItemCtrl commonResItemCtrl = _itemPool.GetObject() as CommonResItemCtrl;
			string resStr = item.Key + "-" + item.Value;
			commonResItemCtrl.ShowBuyExpGetRes(resStr);
		}
	}

	private void RefreshLevelShow()
	{
		NewLevel.text = string.Format(HotBehaviour.LANG("1639"), _nowLevel.ToString());
		BuyLevelNumber.text = (_nowLevel - _playerLevel).ToString();
		NeedSpeed.text = _needPayNumber.ToString();
		GetGoods.text = string.Format(HotBehaviour.LANG("1517"), _nowLevel);
	}

	public void OnclickBuyLevel()
	{
		ResourceModel resById = ClientCache.GetResourceContainer().GetResById(4002);
		if (_needPayNumber > resById.r_num)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("needPayNumber", (object)_needPayNumber);
		dictionary.set_Item("nowExp", (object)_nowExp);
		RpcClient.inst.RpcWait("main.logic_activity.on_getEmpiricalValue", dictionary, (object rst) =>
		{
			if (_ReqAndRefresh != null)
			{
				_ReqAndRefresh();
			}
			if (_nowExp >= _maxExp)
			{
				OnClose();
			}
			foreach (int item in _showBaseAwardLv)
			{
				if (!_haveGotBaseAwardLvList.Contains(item))
				{
					_haveGotBaseAwardLvList.Add(item);
				}
			}
			if (_curStage > 0)
			{
				foreach (int item2 in _showAdvAwardLv)
				{
					if (!_haveGotAdvAwardLvList.Contains(item2))
					{
						_haveGotAdvAwardLvList.Add(item2);
					}
				}
			}
			_playerLevel = _nowLevel;
			_playerExp = _nowExp;
			NowLevel.text = string.Format(HotBehaviour.LANG("1639"), _nowLevel.ToString());
			AddLevel();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("AdvMonthCardSceneCtrl.OnSceneForwarded error: " + err.ToString());
		});
	}

	private void RefreshXyd(ResourceModel resModel)
	{
		if (resModel.r_id == 4002)
		{
			XydCountTxt.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
	}

	public void OnClickXYDFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4002, XydCountTxt.transform.parent.position);
	}

	public void OnClose()
	{
		HideDialog();
	}

	private void OnEnable()
	{
		ClientCache.GetResourceContainer().OnChanged += RefreshXyd;
	}

	private void OnDisable()
	{
		ClientCache.GetResourceContainer().OnChanged -= RefreshXyd;
	}
}
