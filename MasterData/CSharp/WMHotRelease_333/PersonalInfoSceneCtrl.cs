using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PersonalInfoSceneCtrl : WMBaseDialog
{
	public RawImage RolePaint;

	public RawImage CardPaint;

	public GameObject CardName;

	public Transform Parent;

	public GameObject ChangeClothesBtn;

	public Transform ChangeClothesRpAnchor;

	public Image ArmySoldierIcon;

	public Text CodeNameText;

	public Text NameText;

	public RectTransform NameBgRect;

	public RectTransform CodeNameBgRectTrans;

	public GameObject CommunityBtns;

	public GameObject FacebookBtn;

	public GameObject DiscordBtn;

	private bool _isShowOther;

	private CardBaseModel _model;

	private HomePageCtrl _homePage;

	private ChangeClothesCtrl _changeClothes = new ChangeClothesCtrl();

	private string _commonder = string.Empty;

	private string _commonderSelectId = string.Empty;

	private CallBackVoid _onClickHomeCb;

	private GameObject _rpChangeClothes;

	private bool showChangeClothes;

	private int _curSupportCardCount;

	private CallBackInt _onRealReturnCb;

	public static PersonalInfoSceneCtrl Show(bool isShowOther = false, string uid = "", string areaId = "", CallBackVoid onClickHomeCb = null, bool autoOpenSetSpCard = false, CallBackInt onRealReturnCb = null, bool showReportBtn = false)
	{
		PersonalInfoSceneCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/PersonalInfo/PersonalInfoScene.prefab", -1, string.Empty).GetHotComponent<PersonalInfoSceneCtrl>();
		Common.InitFullRect(hotComponent.transform);
		hotComponent.Init(isShowOther, uid, areaId, onClickHomeCb, autoOpenSetSpCard, onRealReturnCb, showReportBtn);
		return hotComponent;
	}

	private void Init(bool isShowOther, string uid, string areaId, CallBackVoid onClickHomeCb, bool autoOpenSetSpCard, CallBackInt onRealReturnCb, bool showReportBtn)
	{
		_isShowOther = isShowOther;
		_onClickHomeCb = onClickHomeCb;
		_onRealReturnCb = onRealReturnCb;
		ChangeClothesBtn.SetActive(value: false);
		CommunityBtns.SetActive(!isShowOther);
		FacebookBtn.SetActive(value: false);
		DiscordBtn.SetActive(value: false);
		_homePage = HomePageCtrl.GetHomePage(Parent);
		_homePage.Init(isShowOther, uid, areaId, (object obj) =>
		{
			if (isShowOther)
			{
				ShowCardPaitning((CardBaseModel)obj);
			}
			else
			{
				ChangeClothesBtn.SetActive(value: true);
				RefreshChangeClothesBtnRp(obj as Dictionary<string, object>);
				if (autoOpenSetSpCard)
				{
					_homePage.OnClickSetSupportCard();
				}
			}
		}, (int count) =>
		{
			_curSupportCardCount = count;
		}, showReportBtn);
		if (!isShowOther)
		{
			_commonder = LocalPlayer.inst.model.commander_clothes;
			ShowCommander(_commonder);
		}
	}

	private void ShowCardPaitning(CardBaseModel cardModel)
	{
		RolePaint.gameObject.SetActive(value: false);
		WMResourcesHelper.LoadTextureToRawImage(CardPaint, StringConcatCache.GetCardSkinPath(cardModel.CardId, cardModel.SkinId), (Texture tex) =>
		{
			CardPaint.SetNativeSize();
			CardPaint.transform.localPosition = cardModel.SkinInfo.PaintingPosMP;
			CardPaint.transform.localScale = cardModel.SkinInfo.PaintingScaleMP;
		});
		CodeNameText.text = cardModel.EliteStaticInfo.NumberBasic;
		CodeNameBgRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Abs(CodeNameText.rectTransform.localPosition.x) + CodeNameText.preferredWidth + 11f);
		NameText.text = cardModel.NumberNormal;
		NameText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NameText.preferredWidth);
		NameBgRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Abs(NameText.rectTransform.localPosition.x) + NameText.preferredWidth + 43f);
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", "soldier_type_v5_" + (int)cardModel.ArmySoldier);
		ArmySoldierIcon.SetNativeSize();
		CardName.SetActive(value: true);
	}

	private void ShowCommander(string commonder)
	{
		CardPaint.gameObject.SetActive(value: false);
		string text = commonder;
		if (LocalPlayer.inst.model.sex == 1)
		{
			text = commonder + "_f";
		}
		_model = CardManager.Inst.GetCardByCardId(LocalPlayer.inst.model.mainSceneCardId);
		WMResourcesHelper.LoadTextureToRawImage(RolePaint, "Textures/PersonalInfoScene/CommanderSkin/ui-slg-nvdz-" + text + ".png", (Texture tex) =>
		{
			RolePaint.SetNativeSize();
		});
	}

	public void SwitchCheckClothes()
	{
		SwitchPage("checkclother");
	}

	private void SwitchPage(string PageName)
	{
		if (PageName == "checkclother")
		{
			if (_changeClothes == null)
			{
				_changeClothes = ChangeClothesCtrl.GetDialog(Parent);
				_changeClothes.Init(_homePage.HeadDic, _commonder, (int _selectHeadId) =>
				{
					ShowCommander(_selectHeadId.ToString());
				}, ChangeClothes, SwitchPage);
			}
			else
			{
				Vector3 localPosition = _changeClothes.transform.localPosition;
				_changeClothes.gameObject.transform.localPosition = new Vector3(localPosition.x - 10000f, localPosition.y, localPosition.z);
			}
			ChangeClothesBtn.SetActive(value: false);
			CommunityBtns.SetActive(value: false);
			Vector3 localPosition2 = _homePage.transform.localPosition;
			_homePage.gameObject.transform.localPosition = new Vector3(localPosition2.x + 10000f, localPosition2.y, localPosition2.z);
			showChangeClothes = true;
		}
		if (PageName == "Info")
		{
			RefreshChangeClothesBtnRp(_homePage.HeadDic);
			ChangeClothesBtn.SetActive(value: true);
			CommunityBtns.SetActive(!_isShowOther);
			Vector3 localPosition3 = _homePage.transform.localPosition;
			_homePage.gameObject.transform.localPosition = new Vector3(localPosition3.x - 10000f, localPosition3.y, localPosition3.z);
			Vector3 localPosition4 = _changeClothes.transform.localPosition;
			_changeClothes.gameObject.transform.localPosition = new Vector3(localPosition4.x + 10000f, localPosition4.y, localPosition4.z);
			ShowCommander(_commonder);
			showChangeClothes = false;
		}
	}

	private void ChangeClothes(int id)
	{
		_commonder = id.ToString();
	}

	private void RefreshChangeClothesBtnRp(Dictionary<string, object> headDic)
	{
		List<object> list = WMJson.Deserialize(Cookie.GetPrivate("HasSelectSkinCmdIdList")) as List<object>;
		List<int> list2 = new List<int>();
		if (list != null)
		{
			foreach (object item in list)
			{
				list2.Add(int.Parse(item.ToString()));
			}
		}
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item2 in LogicCache.DicCardCommanderConfig)
		{
			if (LogicCache.DicCardCommanderConfig.get_Item(item2.Key).get_Item("is_open_skin") == "0" || LogicCache.DicCardCommanderConfig.get_Item(item2.Key).get_Item("create_add") == "1" || !LogicCache.DicHeadImageParam.ContainsKey(item2.Key) || !headDic.ContainsKey(LogicCache.DicHeadImageParam.get_Item(item2.Key).get_Item("id")) || list2.Contains(item2.Key))
			{
				continue;
			}
			if (_rpChangeClothes == null)
			{
				_rpChangeClothes = RedPoint.Show(ChangeClothesRpAnchor);
			}
			_rpChangeClothes.SetActive(value: true);
			return;
		}
		if ((object)_rpChangeClothes != null)
		{
			_rpChangeClothes.SetActive(value: false);
		}
	}

	public void ClickReturn()
	{
		Transform transform = Parent.FindChildRecursive("ChangeHeadImageDialog");
		Transform transform2 = Parent.FindChildRecursive("ChangeSupportCardPanel");
		if (showChangeClothes)
		{
			SwitchPage("Info");
			showChangeClothes = false;
			return;
		}
		if ((bool)transform)
		{
			HotBehaviour.DestroyImmediate(transform.gameObject);
			return;
		}
		if ((bool)transform2)
		{
			HotBehaviour.DestroyImmediate(transform2.gameObject);
			return;
		}
		HideDialog();
		if (_onRealReturnCb != null)
		{
			_onRealReturnCb(_curSupportCardCount);
		}
	}

	private void OnClickFacebook()
	{
	}

	private void OnClickDiscord()
	{
	}

	public void OnClickReturnMainscene()
	{
		HideDialog();
		if (_onClickHomeCb != null)
		{
			_onClickHomeCb();
		}
	}
}
