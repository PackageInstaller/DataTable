using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardFileItemCtrl : HotBehaviour
{
	public RawImage CardFace;

	public Image Frame;

	public Text Name;

	public Image ArmySoldierIcon;

	public GameObject StarOrigin;

	public Transform StarParent;

	public WmCommonButton WmBtn;

	public GameObject Lock;

	private List<GameObject> _starList = new List<GameObject>();

	private int _cardId;

	private CallBackInt _onClick;

	private bool _isLock;

	public CardBaseModel CardModel { get; private set; }

	private void Start()
	{
		WmBtn.onClick.AddListener(OnPointerUp);
	}

	private void Destory()
	{
		WmBtn.onClick.RemoveAllListeners();
	}

	public static CardFileItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/FileScene/CardFileItem.prefab", -1, string.Empty).GetHotComponent<CardFileItemCtrl>();
	}

	public void ShowCard(CardBaseModel cardInfo, CallBackInt onClick, bool isLock)
	{
		CardModel = cardInfo;
		_onClick = onClick;
		_cardId = cardInfo.CardId;
		_isLock = isLock;
		Lock.SetActive(_isLock);
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			Name.resizeTextForBestFit = true;
		}
		Name.text = cardInfo.EliteStaticInfo.NumberBasic;
		ShowStar();
		WMResourcesHelper.LoadSpriteToImage(ArmySoldierIcon, "SoldierType", StringConcatCache.GetArmySoldierImgName(cardInfo.ArmySoldier));
		ArmySoldierIcon.SetNativeSize();
		string path = "Textures/CardBookFace/dyjm-dy-" + cardInfo.CardId + "_" + cardInfo.SkinId + ".png";
		WMResourcesHelper.LoadTextureToRawImage(CardFace, path, (Texture rst) =>
		{
			CardFace.SetNativeSize();
		});
		Name.gameObject.SetActive(value: true);
		ArmySoldierIcon.gameObject.SetActive(value: true);
		WMResourcesHelper.LoadSpriteToImage(Frame, "CardAttribute", "bd-" + cardInfo.Stars);
	}

	private void ShowStar()
	{
		if (_starList.Count >= CardModel.Stars)
		{
			for (int i = 0; i < _starList.Count; i++)
			{
				if (i < CardModel.Stars)
				{
					_starList.get_Item(i).SetActive(value: true);
				}
				else
				{
					_starList.get_Item(i).SetActive(value: false);
				}
			}
			return;
		}
		for (int j = 0; j < CardModel.Stars; j++)
		{
			if (j < _starList.Count)
			{
				_starList.get_Item(j).SetActive(value: true);
				continue;
			}
			GameObject gameObject = Object.Instantiate(StarOrigin);
			gameObject.transform.SetParent(StarParent);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject.SetActive(value: true);
			_starList.Add(gameObject);
		}
	}

	public void OnPointerUp()
	{
		if (!_isLock && _onClick != null)
		{
			_onClick(_cardId);
		}
	}
}
