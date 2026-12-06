using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeSkinPanelCtrl : HotBehaviour
{
	public GameObject SkinGroup;

	public Text SkinNum;

	public TextMeshProUGUI SkinDescribe;

	public GameObject ActiveSwitch;

	public GameObject ArmouredSwitch;

	public WMScrollViewExtras ScrollViewExtras;

	public CanvasGroup SkinDescribeTrans;

	public CanvasGroup DefineButTrans;

	public GameObject NoText;

	private GameObject[] _switchChildGOsActive = new GameObject[4];

	private GameObject[] _switchChildGOsArmoured = new GameObject[4];

	private List<CardSkinItemCtrl> _skinItemList = new List<CardSkinItemCtrl>();

	private Dictionary<int, int> _skinIndexIdDic = new Dictionary<int, int>();

	private CardBoardSceneCtrl _cardBoardSceneCtrl;

	private int _nowSkinIndex;

	private int _thisCardAllSkinNum;

	public int TempSkinId { get; private set; }

	public static ChangeSkinPanelCtrl Show(Transform parent)
	{
		ChangeSkinPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/CardMainScene/ChangeSkinPanel.prefab", -1, string.Empty).GetHotComponent<ChangeSkinPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(CardBoardSceneCtrl cardBoardSceneCtrl)
	{
		_cardBoardSceneCtrl = cardBoardSceneCtrl;
		GetActiveSwichChilds();
		RefreshPanel();
	}

	public void RefreshPanel()
	{
		ScrollViewExtras.Reset();
		InitSkinPanel();
		RefreshSkinDescribe();
	}

	private void InitSkinPanel()
	{
		for (int i = 0; i < _skinItemList.Count; i++)
		{
			Object.DestroyImmediate(_skinItemList.get_Item(i).gameObject);
		}
		_thisCardAllSkinNum = 0;
		_nowSkinIndex = 0;
		_skinItemList.Clear();
		_skinIndexIdDic.Clear();
		CardBaseModel nowSelcetModel = _cardBoardSceneCtrl.NowSelcetModel;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardSkins.get_Item(nowSelcetModel.CardId.ToString());
		int num = int.Parse(readOnlyDictionary.get_Item("skinId"));
		for (int j = 0; j < num + 1; j++)
		{
			string key = nowSelcetModel.CardId + "_" + j;
			if (!LogicCache.DicCardSkinConfig.ContainsKey(key))
			{
				continue;
			}
			SkinInfo skinInfo = CardBaseModel.ChangeSkinInfo(nowSelcetModel.CardId.ToString(), j.ToString());
			if (skinInfo.IsUseAtPf == 1)
			{
				_thisCardAllSkinNum++;
				int count = _skinItemList.Count;
				if (j == nowSelcetModel.SkinId)
				{
					_nowSkinIndex = count;
				}
				CardSkinItemCtrl cardSkinItemCtrl = CardSkinItemCtrl.Show(SkinGroup);
				cardSkinItemCtrl.Init(nowSelcetModel.CardId, j, isEmpty: false, _skinItemList.Count, (int index) =>
				{
					ScrollViewExtras.AutoScrollToIndex(index);
				});
				_skinIndexIdDic.Add(count, j);
				_skinItemList.Add(cardSkinItemCtrl);
			}
		}
		TempSkinId = _skinIndexIdDic.get_Item(_nowSkinIndex);
		ScrollViewExtras.Init(OnDragStart, OnDragEnd, ChangeRole, (float alpha, Transform Namebase, int index, float distance) =>
		{
			if ((index != 0 || !(distance > 0f)) && (index != _skinItemList.Count - 1 || !(distance < 0f)))
			{
				DefineButTrans.alpha = alpha;
				SkinDescribeTrans.alpha = alpha;
				_cardBoardSceneCtrl.HeroSpine.transform.GetComponent<CanvasGroup>().alpha = alpha;
			}
		}, ChangeItemScale, _nowSkinIndex);
	}

	private void OnDragStart()
	{
		_cardBoardSceneCtrl.Mask.SetActive(value: true);
	}

	private void OnDragEnd(int index)
	{
		if (_cardBoardSceneCtrl.NowSelcetModel.HaveSkinIds.ContainsKey(_skinIndexIdDic.get_Item(index)))
		{
			DefineButTrans.gameObject.SetActive(value: true);
		}
		else
		{
			DefineButTrans.gameObject.SetActive(value: false);
		}
		_nowSkinIndex = index;
		TempSkinId = _skinIndexIdDic.get_Item(_nowSkinIndex);
		RefreshClickSwichBtn(_switchChildGOsActive, _cardBoardSceneCtrl.NowSelcetActive);
		RefreshClickSwichBtn(_switchChildGOsArmoured, _cardBoardSceneCtrl.NowSelcetArmoured);
		_cardBoardSceneCtrl.Mask.SetActive(value: false);
	}

	private void ChangeRole(int index)
	{
		_nowSkinIndex = index;
		TempSkinId = _skinIndexIdDic.get_Item(_nowSkinIndex);
		RefreshRolePainting();
		if (_cardBoardSceneCtrl.NowSelcetModel.HaveSkinIds.ContainsKey(_skinIndexIdDic.get_Item(index)))
		{
			DefineButTrans.gameObject.SetActive(value: true);
		}
		else
		{
			DefineButTrans.gameObject.SetActive(value: false);
		}
		RefreshSkinDescribe();
	}

	private void ChangeItemScale(float alpha, Transform item)
	{
		if ((double)alpha < 0.6)
		{
			item.gameObject.transform.Find("NameBase").GetComponent<CanvasGroup>().alpha = 0f;
		}
		else
		{
			item.gameObject.transform.Find("NameBase").GetComponent<CanvasGroup>().alpha = alpha;
		}
	}

	public void SetSkinActiveOn()
	{
		_cardBoardSceneCtrl.NowSelcetActive = true;
		RefreshRolePainting();
		RefreshClickSwichBtn(_switchChildGOsActive, isOpen: true);
	}

	public void SetSkinArmoured()
	{
		_cardBoardSceneCtrl.NowSelcetArmoured = true;
		RefreshRolePainting();
		RefreshClickSwichBtn(_switchChildGOsArmoured, isOpen: true);
	}

	public void SetSkinActiveOff()
	{
		_cardBoardSceneCtrl.NowSelcetActive = false;
		RefreshRolePainting();
		RefreshClickSwichBtn(_switchChildGOsActive, isOpen: false);
	}

	public void SetSkinArmouredOff()
	{
		_cardBoardSceneCtrl.NowSelcetArmoured = false;
		RefreshRolePainting();
		RefreshClickSwichBtn(_switchChildGOsArmoured, isOpen: false);
	}

	private void RefreshClickSwichBtn(GameObject[] SwitchObject, bool isOpen)
	{
		SkinInfo skinInfo = CardBaseModel.ChangeSkinInfo(_cardBoardSceneCtrl.NowSelcetModel.CardId.ToString(), TempSkinId.ToString());
		if ((!skinInfo.IsUseLv2D && !_cardBoardSceneCtrl.NowSelcetArmoured) || (!skinInfo.IsUseArmouredLv2D && _cardBoardSceneCtrl.NowSelcetArmoured))
		{
			NoText.SetActive(value: true);
			ActiveSwitch.SetActive(value: false);
		}
		else
		{
			NoText.SetActive(value: false);
			ActiveSwitch.SetActive(value: true);
		}
		SetActiveSwitchChildsState(SwitchObject, isOpen, !isOpen, !isOpen, isOpen);
	}

	private void GetActiveSwichChilds()
	{
		_switchChildGOsActive[0] = ActiveSwitch.transform.GetChild(0).gameObject;
		_switchChildGOsActive[1] = ActiveSwitch.transform.GetChild(1).gameObject;
		_switchChildGOsActive[2] = ActiveSwitch.transform.GetChild(2).gameObject;
		_switchChildGOsActive[3] = ActiveSwitch.transform.GetChild(3).gameObject;
		_switchChildGOsArmoured[0] = ArmouredSwitch.transform.GetChild(0).gameObject;
		_switchChildGOsArmoured[1] = ArmouredSwitch.transform.GetChild(1).gameObject;
		_switchChildGOsArmoured[2] = ArmouredSwitch.transform.GetChild(2).gameObject;
		_switchChildGOsArmoured[3] = ArmouredSwitch.transform.GetChild(3).gameObject;
	}

	private void SetActiveSwitchChildsState(GameObject[] _activeSwitchChild, bool first, bool second, bool third, bool fourth)
	{
		_activeSwitchChild[0].SetActive(first);
		_activeSwitchChild[1].SetActive(second);
		_activeSwitchChild[2].SetActive(third);
		_activeSwitchChild[3].SetActive(fourth);
	}

	private void RefreshRolePainting()
	{
		CardBoardSceneCtrl.RefreshClickRolePainting(_cardBoardSceneCtrl.NowSelcetModel.CardId, TempSkinId, _cardBoardSceneCtrl.NowSelcetArmoured, _cardBoardSceneCtrl.NowSelcetActive, _cardBoardSceneCtrl.CardPainting, _cardBoardSceneCtrl.HeroSpine);
	}

	public void RefreshSkinDescribe()
	{
		SkinInfo skinInfo = CardBaseModel.ChangeSkinInfo(_cardBoardSceneCtrl.NowSelcetModel.CardId.ToString(), TempSkinId.ToString());
		SkinNum.text = string.Format(HotBehaviour.LANG("1346"), "<color=#31afff>" + _cardBoardSceneCtrl.NowSelcetModel.NumberNormal + "</color>", "<color=#ff9b00>" + _cardBoardSceneCtrl.NowSelcetModel.HaveSkinIds.Count + "</color>/" + _thisCardAllSkinNum);
		float num = SkinNum.preferredHeight - SkinNum.rectTransform.sizeDelta.y;
		if (num > 0f)
		{
			SkinNum.rectTransform.sizeDelta = new Vector2(SkinNum.rectTransform.sizeDelta.x, SkinNum.preferredHeight + 1f);
		}
		SkinDescribe.text = skinInfo.AidePictureExplain;
		SkinDescribe.alpha = 1f;
		float num2 = SkinDescribe.preferredHeight - SkinDescribe.rectTransform.sizeDelta.y;
		if (num2 > 0f)
		{
			SkinDescribe.rectTransform.sizeDelta = new Vector2(SkinDescribe.rectTransform.sizeDelta.x, SkinDescribe.preferredHeight + 1f);
		}
		_cardBoardSceneCtrl.RefreshCardNameDesc(_cardBoardSceneCtrl.NowSelcetModel.CardId, TempSkinId);
	}

	public void OnClickChangeSkin()
	{
		_cardBoardSceneCtrl.NetChangeRoleOrSkinOrBg(TempSkinId, LocalPlayer.inst.model.bgSelectId, () =>
		{
			AfterChangeSkinGoBack();
		});
	}

	private void AfterChangeSkinGoBack()
	{
		if (_cardBoardSceneCtrl.IsCardSkip)
		{
			_cardBoardSceneCtrl.OnClickReturn();
		}
		else
		{
			_cardBoardSceneCtrl.OnClickReturnMainscene();
		}
	}
}
