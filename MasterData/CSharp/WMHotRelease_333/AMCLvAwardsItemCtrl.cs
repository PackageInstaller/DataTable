using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AMCLvAwardsItemCtrl : HotBehaviour
{
	public GameObject Mask;

	public GameObject BaseAwardAnchor;

	public GameObject BaseAwardLockImg;

	public GameObject[] AdvAwardResItems;

	public GameObject[] AdvAwardAnchors;

	public GameObject[] AdvAwardLockImgs;

	public RectTransform LeftLine;

	public RectTransform RightLine;

	public Text LvText;

	private int _level;

	private int _curLv;

	private int _maxLv;

	private int _curStage;

	private float _selfWidth;

	private Vector2 _lvTextLocalPos;

	private Vector2 _leftLineLocalPos;

	private Vector2 _rightLineLocalPos;

	private CallBackInt _onClick;

	private CommonResItemCtrl _baseAwardItem;

	private List<CommonResItemCtrl> _advAwardItemList = new List<CommonResItemCtrl>();

	private Transform _lvLineParent;

	private bool _haveChangeLvLineParent;

	private void Awake()
	{
		_selfWidth = GetComponent<RectTransform>().sizeDelta.x;
	}

	public static AMCLvAwardsItemCtrl GetItem(Transform parentTrans, Transform lvLineParent)
	{
		AMCLvAwardsItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parentTrans, "ScenePrefabs/AdvMonthCard/AMCLvAwardsItem", -1, string.Empty).GetHotComponent<AMCLvAwardsItemCtrl>();
		hotComponent._lvLineParent = lvLineParent;
		return hotComponent;
	}

	public void InitAndRefresh(string activtiyId, int stage, int level, int curLv, int maxLv, bool haveBaseGot, bool haveAdvGot, CallBackInt onClick)
	{
		_curStage = stage;
		_level = level;
		_curLv = curLv;
		_maxLv = maxLv;
		_onClick = onClick;
		if (!_haveChangeLvLineParent)
		{
			_lvTextLocalPos = LvText.transform.localPosition;
			_leftLineLocalPos = LeftLine.localPosition;
			_rightLineLocalPos = RightLine.localPosition;
			SetLevelAndLineParent(_lvLineParent);
			_haveChangeLvLineParent = true;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicAdvMonthCardLevelAwardsInfo.get_Item(activtiyId + "_" + level);
		if (_baseAwardItem == null)
		{
			_baseAwardItem = CommonResItemCtrl.GetItemParent(BaseAwardAnchor);
		}
		string text = readOnlyDictionary.get_Item("base_rewards");
		_baseAwardItem.ShowResUI(text, useNew: false, "132", 1, (!(text.Split('-')[0] == "6")) ? "96" : "132");
		bool canClick = haveBaseGot || _level > _curLv;
		_baseAwardItem.SetCanClick(canClick);
		if (haveBaseGot)
		{
			_baseAwardItem.ShowHaveGotMask();
		}
		else
		{
			_baseAwardItem.HideHaveGotMask();
		}
		string[] array = readOnlyDictionary.get_Item("advanced_rewards").Split(';');
		AdvAwardResItems[1].SetActive(array.Length > 1);
		for (int i = 0; i < AdvAwardAnchors.Length && i < array.Length; i++)
		{
			if (_advAwardItemList.Count < i + 1)
			{
				CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(AdvAwardAnchors[i]);
				_advAwardItemList.Add(itemParent);
			}
			string text2 = array[i];
			_advAwardItemList.get_Item(i).ShowResUI(text2, useNew: false, "132", 1, (!(text2.Split('-')[0] == "6")) ? "96" : "132");
			bool canClick2 = haveAdvGot || _level > _curLv;
			_advAwardItemList.get_Item(i).SetCanClick(canClick2);
			if (_curStage > 0)
			{
				if (haveAdvGot)
				{
					_advAwardItemList.get_Item(i).ShowHaveGotMask();
				}
				else
				{
					_advAwardItemList.get_Item(i).HideHaveGotMask();
				}
			}
		}
		RefreshLock();
		RefreshLevelUI();
		RefreshButtonListener(haveBaseGot && haveAdvGot);
		Mask.SetActive(_curStage == 0);
	}

	private void RefreshButtonListener(bool haveGot)
	{
		Button component = GetComponent<Button>();
		component.onClick.RemoveAllListeners();
		if (_level <= _curLv && !haveGot)
		{
			component.onClick.AddListener(OnClick);
		}
	}

	public void SetHaveGot(bool baseGot, bool advGot)
	{
		if (baseGot)
		{
			_baseAwardItem.ShowHaveGotMask();
			_baseAwardItem.SetCanClick(can: true);
		}
		if (advGot)
		{
			foreach (CommonResItemCtrl advAwardItem in _advAwardItemList)
			{
				advAwardItem.SetCanClick(can: true);
				if (_curStage > 0)
				{
					advAwardItem.ShowHaveGotMask();
				}
			}
		}
		if (baseGot && advGot)
		{
			GetComponent<Button>().onClick.RemoveAllListeners();
		}
	}

	private void RefreshLock()
	{
		BaseAwardLockImg.SetActive(_level > _curLv);
		GameObject[] advAwardLockImgs = AdvAwardLockImgs;
		foreach (GameObject gameObject in advAwardLockImgs)
		{
			gameObject.SetActive(_curStage == 0 || _level > _curLv);
		}
	}

	private void RefreshLevelUI()
	{
		LeftLine.gameObject.SetActive(_level != 1);
		RightLine.gameObject.SetActive(_level != _maxLv);
		LeftLine.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (_level == _maxLv) ? _selfWidth : (_selfWidth / 2f));
		RightLine.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (_level == 1) ? _selfWidth : (_selfWidth / 2f));
		LvText.text = _level.ToString("00");
	}

	public void RefreshStage(int stage, int lv, bool haveGotBase, bool haveGotAdv)
	{
		_curStage = stage;
		_curLv = lv;
		RefreshLock();
		RefreshLevelUI();
		RefreshButtonListener(haveGotBase && haveGotAdv);
		Mask.SetActive(_curStage == 0);
		SetHaveGot(haveGotBase, haveGotAdv);
	}

	public void RefreshCurLevel(int curLv, bool haveBaseGot, bool haveAdvGot)
	{
		_curLv = curLv;
		if (_level > _curLv)
		{
			return;
		}
		_baseAwardItem.SetCanClick(haveBaseGot);
		foreach (CommonResItemCtrl advAwardItem in _advAwardItemList)
		{
			advAwardItem.SetCanClick(haveAdvGot);
		}
		RefreshLock();
		RefreshLevelUI();
		RefreshButtonListener(haveBaseGot && haveAdvGot);
	}

	public void SetLocalPos(Vector2 pos)
	{
		transform.localPosition = pos;
		LvText.transform.localPosition = new Vector2(pos.x + _lvTextLocalPos.x, pos.y + _lvTextLocalPos.y);
		LeftLine.localPosition = new Vector2(pos.x + _leftLineLocalPos.x, pos.y + _leftLineLocalPos.y);
		RightLine.localPosition = new Vector2(pos.x + _rightLineLocalPos.x, pos.y + _rightLineLocalPos.y);
	}

	private void SetLevelAndLineParent(Transform parentTrans)
	{
		LvText.transform.SetParent(parentTrans);
		LeftLine.transform.SetParent(parentTrans);
		RightLine.transform.SetParent(parentTrans);
	}

	private void OnClick()
	{
		if (_onClick != null)
		{
			_onClick(_level);
		}
	}
}
