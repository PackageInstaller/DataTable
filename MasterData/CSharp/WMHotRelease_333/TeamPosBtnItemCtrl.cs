using UnityEngine;
using UnityEngine.UI;

public class TeamPosBtnItemCtrl : HotBehaviour
{
	public Button ClickBtn;

	public GameObject AddImage;

	public GameObject CardInfos;

	public RawImage CardFace;

	public Image EliteIcon;

	public Image SoldierIcon;

	public Image Frame;

	public Text Lv;

	public RawImage Empty;

	public GameObject FixMask;

	public WmCommonButton SupportBtn;

	public GameObject Mask;

	public GameObject ForbidMask;

	private bool _isLock;

	private int _cardId;

	private CallBackInt _onClick;

	private CallBackInt _onClickSupport;

	private bool _isSupport;

	private bool _isForbid;

	private bool _isFix;

	private void Destory()
	{
		ClickBtn.onClick.RemoveAllListeners();
		SupportBtn.onClick.RemoveAllListeners();
	}

	public static TeamPosBtnItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardGroupV2/TeamPosBtnItem.prefab", -1, string.Empty).GetHotComponent<TeamPosBtnItemCtrl>();
	}

	public void Show(bool isLock, CallBackInt onClick, CallBackInt onClickSupport)
	{
		_isLock = isLock;
		_onClickSupport = onClickSupport;
		_onClick = onClick;
		WMResourcesHelper.LoadTextureToRawImage(Empty, "Textures/CardGroupV2/ui-zy-rwk3.png", (Texture rst) =>
		{
			Empty.SetNativeSize();
		});
		AddImage.SetActive(!_isLock);
		Mask.SetActive(_isLock);
		CardInfos.SetActive(value: false);
		FixMask.SetActive(value: false);
		SupportBtn.gameObject.SetActive(value: false);
		_cardId = -1;
		_isSupport = false;
		_isForbid = false;
		_isFix = false;
		if (!_isLock)
		{
			ClickBtn.onClick.AddListener(OnClickPos);
		}
	}

	public void ShowSupportBtn()
	{
		if (!_isFix)
		{
			SupportBtn.gameObject.SetActive(value: true);
			SupportBtn.onClick.AddListener(OnClickSupport);
		}
	}

	public void ShowCardInfo(CardBaseModel model = null, bool isSupport = false, bool isFix = false, bool isForbid = false, bool isBalance = false)
	{
		_isSupport = isSupport;
		_isForbid = isForbid;
		_isFix = isFix;
		string path;
		if (_isSupport)
		{
			path = "Textures/CardGroupV2/ui-zy-rwk2.png";
		}
		else
		{
			path = ((!isFix) ? "Textures/CardGroupV2/ui-zy-rwk3.png" : "Textures/CardGroupV2/ui-zy-rwk1.png");
		}
		WMResourcesHelper.LoadTextureToRawImage(Empty, path, (Texture rst) =>
		{
			Empty.SetNativeSize();
		});
		FixMask.SetActive(isFix);
		if (model == null)
		{
			_cardId = -1;
			CardFace.gameObject.SetActive(value: false);
			CardInfos.SetActive(value: false);
			return;
		}
		WMResourcesHelper.LoadTextureToRawImage(CardFace, "Textures/CardGetFace/" + model.SkinInfo.PaintingGetFace + ".png", (Texture rst) =>
		{
			CardFace.SetNativeSize();
		});
		WMResourcesHelper.LoadSpriteToImage(SoldierIcon, "SoldierType", StringConcatCache.GetArmySoldierImgName(model.ArmySoldier));
		SoldierIcon.SetNativeSize();
		if (model.Elite > 0)
		{
			WMResourcesHelper.LoadSpriteToImage(EliteIcon, "CardGroupV3", StringConcatCache.GetGroupEliteImgName(model.Elite));
			EliteIcon.SetNativeSize();
		}
		else
		{
			EliteIcon.gameObject.SetActive(value: false);
		}
		string text = ((!isBalance) ? "<color=#FAF7EF>" : "<color=#69ac51>");
		Lv.text = text + HotBehaviour.LANG("20") + model.Level + "</color>";
		CardInfos.SetActive(value: true);
		_cardId = model.CardId;
		LogicUtils.RefreshCardRarityLineColor(Frame, model.Stars);
		ForbidMask.SetActive(_isForbid);
	}

	public void OnClickPos()
	{
		if (_onClick != null)
		{
			_onClick(_cardId);
		}
	}

	public void OnClickSupport()
	{
		if (_onClickSupport != null)
		{
			_onClickSupport(_cardId);
		}
	}

	public bool GetIsSupport()
	{
		return _isSupport;
	}

	public int GetShowCardId()
	{
		return _cardId;
	}

	public void OnClickMask()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1899"));
	}
}
