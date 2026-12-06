using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CommonResItemCtrl : HotBehaviour
{
	public RectTransform ResSize;

	public Text ResCount;

	public RawImage ResRarity;

	public RawImage ResIcon;

	public Button Btn;

	public GameObject MapInfoRarity;

	public RawImage MapICon;

	public Text MapInfoCount;

	public Text Rate;

	public GameObject MapInfoGetMask;

	public GameObject Mask;

	public Text Name;

	public Text MapDropRate;

	public GameObject SkillScene;

	public Text SkillResCount;

	public Text SkillResNeed;

	public GameObject CountBG;

	public Text CountBGText;

	public GameObject InfraLvUp;

	public Text InfraNeedCount;

	public GameObject NotEnoughMask;

	public Text TransportGetNum;

	public Image RarityLine;

	public Image MapInfoRarityLine;

	private GameObject _light;

	private GameObject _firstLight;

	private int _resId;

	private CallBackInt _onClick;

	private bool _isJump = true;

	private Dictionary<string, object> _resDic;

	public static CommonResItemCtrl GetItem(GameObject parent, CallBackInt onClick)
	{
		CommonResItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/UICommon/CommonResItem", -1, string.Empty).GetHotComponent<CommonResItemCtrl>();
		hotComponent._onClick = onClick;
		return hotComponent;
	}

	public static CommonResItemCtrl GetItemParent(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/UICommon/CommonResItem", -1, string.Empty).GetHotComponent<CommonResItemCtrl>();
	}

	public static CommonResItemCtrl Init(CommonResItemCtrl ctrl, CallBackInt onClick)
	{
		ctrl._onClick = onClick;
		return ctrl;
	}

	private void Start()
	{
		Btn.onClick.AddListener(OnClick);
	}

	private void OnDestroy()
	{
		Btn.onClick.RemoveAllListeners();
	}

	public void ShowRes(Dictionary<string, object> resDic, bool isJump)
	{
		_resDic = resDic;
		_isJump = isJump;
		int resId = int.Parse(_resDic.get_Item("r_id").ToString());
		int resCount = int.Parse(_resDic.get_Item("r_num").ToString());
		ShowResUI(resId, resCount);
		if (_light == null)
		{
			_light = Common.AddChild(transform, "Effect/UIEffect/jiangli").gameObject;
		}
		_light.SetActive(value: false);
	}

	public void ShowRes(string resStr)
	{
		string[] array = resStr.Split('-');
		int resId = int.Parse(array[1]);
		int resCount = int.Parse(array[2]);
		ShowResUI(resId, resCount);
	}

	public void ShowResWithName(Dictionary<string, object> resDic, bool isJump)
	{
		_resDic = resDic;
		_isJump = isJump;
		int num = int.Parse(_resDic.get_Item("r_id").ToString());
		int num2 = int.Parse(_resDic.get_Item("r_num").ToString());
		string text = LogicCache.DicResInfo.get_Item(num).get_Item("name");
		int num3 = int.Parse(LogicCache.DicResInfo.get_Item(num).get_Item("first_special"));
		Name.text = text;
		ShowResUI(num, num2);
		if (_light == null)
		{
			if (num3 == 1)
			{
				ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
				ResourceModel resById = resourceContainer.GetResById(num);
				bool flag = resById.r_num - num2 == 0;
				bool flag2 = bool.Parse(Cookie.GetPrivate("FirstGetRes" + num, "true"));
				if (flag && flag2)
				{
					Cookie.SetPrivate("FirstGetRes" + num, "false");
					_firstLight = LogicUtils.AddGameObjectChild(transform, "Effect/UIEffect/tishi_ui.prefab", -1, string.Empty);
				}
			}
			_light = Common.AddChild(transform, "Effect/UIEffect/jiangli").gameObject;
		}
		_light.SetActive(value: false);
	}

	public void ShowResWithNameColor(Dictionary<string, object> resDic, bool isJump, string color)
	{
		_resDic = resDic;
		_isJump = isJump;
		int num = int.Parse(_resDic.get_Item("r_id").ToString());
		int num2 = int.Parse(_resDic.get_Item("r_num").ToString());
		string text = num switch
		{
			4003 => HotBehaviour.LANG("1570"), 
			4008 => HotBehaviour.LANG("1571"), 
			_ => LogicCache.DicResInfo.get_Item(num).get_Item("name"), 
		};
		int num3 = int.Parse(LogicCache.DicResInfo.get_Item(num).get_Item("first_special"));
		ShowResUI(num, num2);
		Name.text = "<color=" + color + ">" + text + "</color>";
		if (_light == null)
		{
			if (num3 == 1)
			{
				ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
				ResourceModel resById = resourceContainer.GetResById(num);
				bool flag = resById.r_num - num2 == 0;
				bool flag2 = bool.Parse(Cookie.GetPrivate("FirstGetRes" + num, "true"));
				if (flag && flag2)
				{
					Cookie.SetPrivate("FirstGetRes" + num, "false");
					_firstLight = LogicUtils.AddGameObjectChild(transform, "Effect/UIEffect/tishi_ui.prefab", -1, string.Empty);
				}
			}
			_light = Common.AddChild(transform, "Effect/UIEffect/jiangli").gameObject;
		}
		_light.SetActive(value: false);
	}

	public void ShowLight()
	{
		_light.SetActive(value: true);
		if (_firstLight != null)
		{
			_firstLight.SetActive(value: true);
		}
	}

	public void ShowResUI(int resId, int resCount)
	{
		_resId = resId;
		ShowResIcon("132");
		ResCount.text = resCount.ToString();
		ShowResRarity("148");
	}

	public void ShowResUIWithoutCount(string resId, bool isJump = true)
	{
		_resId = int.Parse(resId);
		_isJump = isJump;
		ShowResIcon();
		ShowResRarity();
	}

	public void ChangeCount(int count)
	{
		ResCount.text = count.ToString();
	}

	public void ShowResUINoName(string resId, string num, bool isJump = true)
	{
		_resId = int.Parse(resId);
		ShowResIcon("132");
		ResCount.text = num;
		ShowResRarity("148");
		_isJump = isJump;
	}

	public void ShowResUINewFrame(string resId, string resCount)
	{
		_resId = int.Parse(resId);
		ShowResIcon("96", useNew: true);
		ResCount.fontSize = 33;
		ResCount.text = resCount;
		ShowResRarity();
		if (_light == null)
		{
			_light = Common.AddChild(transform, "Effect/UIEffect/jiangli01").gameObject;
		}
		_light.SetActive(value: false);
	}

	public void ShowResUIOnlyResIcon(string resId)
	{
		_resId = int.Parse(resId);
		ShowResIcon("96", useNew: true);
		RarityLine.gameObject.SetActive(value: false);
		ResCount.gameObject.SetActive(value: false);
		Name.gameObject.SetActive(value: false);
		Color color = ResRarity.gameObject.GetComponent<RawImage>().color;
		ResRarity.gameObject.GetComponent<RawImage>().color = new Color(color.r, color.g, color.b, 0f);
		ShowResRarity();
		if (_light == null)
		{
			_light = Common.AddChild(transform, "Effect/UIEffect/jiangli01").gameObject;
		}
		_light.SetActive(value: false);
	}

	public void ChangeRarityAlpha(float alpha)
	{
		ResRarity.color = new Color(1f, 1f, 1f, alpha);
	}

	public void ShowBiggerResUI(string resId, string resCount)
	{
		gameObject.transform.localScale = Vector3.zero;
		_resId = int.Parse(resId);
		ShowResIcon("132");
		ResCount.text = resCount;
		ShowResRarity("148");
		gameObject.transform.DOScale(Vector3.one, 1f);
	}

	public void ShowBuyExpGetRes(string resStr)
	{
		string[] array = resStr.Split('-');
		string s = array[1];
		string text = array[2];
		_resId = int.Parse(s);
		ShowResIcon();
		WMResourcesHelper.LoadTextureToRawImage(ResRarity, "ResTexture132/ui-jljs-xdk.png", (Texture tex) =>
		{
			ResRarity.SetNativeSize();
			ResSize.sizeDelta = ResRarity.GetComponent<RectTransform>().sizeDelta;
		});
		LogicUtils.RefreshRarityLineColor(RarityLine, LogicCache.DicResInfo.get_Item(_resId).get_Item("rarity"));
		ResCount.transform.parent.gameObject.SetActive(value: true);
		ResCount.fontSize = 33;
		ResCount.text = text.ToString();
	}

	public void ShowCount(int count, bool isNores = false)
	{
		CountBG.SetActive(value: true);
		if (isNores)
		{
			CountBGText.text = "—";
			return;
		}
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(_resId);
		long r_num = resById.r_num;
		CountBGText.text = "<color=#29920e>" + r_num + "</color> / " + count;
	}

	public void ShowNeedCountHaveCount(int resId, int needCount, long haveCount)
	{
		_isJump = false;
		_resId = resId;
		ShowResIcon();
		ShowResRarity();
		InfraLvUp.SetActive(value: true);
		if (haveCount >= needCount)
		{
			InfraNeedCount.text = "<color=#10d23e>" + haveCount + "</color>/" + needCount;
		}
		else
		{
			InfraNeedCount.text = "<color=#cb150f>" + haveCount + "</color>/" + needCount;
		}
		WMResourcesHelper.LoadTextureToRawImage(ResRarity, "ResTexture/ResRarity132/ui-rwzl-djts-wpk.png", (Texture tex) =>
		{
			ResRarity.SetNativeSize();
		});
		NotEnoughMask.SetActive(haveCount < needCount);
		ResRarity.raycastTarget = true;
	}

	public void ShowNoRes()
	{
		WMResourcesHelper.LoadTextureToRawImage(ResRarity, "ResTexture/ResRarity132/ui-xl-wp-m.png", (Texture tex) =>
		{
			ResRarity.SetNativeSize();
		});
		InfraLvUp.SetActive(value: false);
		ResRarity.raycastTarget = false;
		RarityLine.gameObject.SetActive(value: false);
		ResIcon.gameObject.SetActive(value: false);
	}

	public void ShowTransportCanGetNum(int num)
	{
		TransportGetNum.transform.parent.gameObject.SetActive(value: true);
		TransportGetNum.text = num.ToString();
	}

	public void ShowResUI(string resStr, bool useNew = false, string size = "132", int upTimes = 1, string iconSize = "96")
	{
		Mask.SetActive(value: false);
		ResIcon.GetComponent<CanvasGroup>().alpha = 1f;
		string[] array = resStr.Split('-');
		string s = array[1];
		string s2 = array[2];
		_resId = int.Parse(s);
		ShowResIcon(iconSize, useNew);
		ResCount.transform.parent.gameObject.SetActive(value: true);
		ResCount.fontSize = 33;
		ResCount.text = (int.Parse(s2) * upTimes).ToString();
		ShowResRarity(size);
	}

	public void ShowMapDropRate(string resStr, string type, bool useNew = false, string size = "132", int upTimes = 1)
	{
		Mask.SetActive(value: false);
		ResIcon.GetComponent<CanvasGroup>().alpha = 1f;
		string[] array = resStr.Split('-');
		string s = array[1];
		string s2 = array[2];
		_resId = int.Parse(s);
		ShowResIcon("96", useNew);
		ResCount.transform.parent.gameObject.SetActive(value: true);
		ResCount.fontSize = 33;
		ResCount.text = (int.Parse(s2) * upTimes).ToString();
		if (string.IsNullOrEmpty(type))
		{
			MapDropRate.transform.parent.gameObject.SetActive(value: false);
		}
		else
		{
			MapDropRate.transform.parent.gameObject.SetActive(value: true);
			MapDropRate.text = type;
		}
		ShowResRarity(size);
	}

	public void ShowResUIMapInfo(string resStr, string type, bool useNew = false, string size = "96", int upTimes = 1)
	{
		MapInfoGetMask.SetActive(value: false);
		ResIcon.GetComponent<CanvasGroup>().alpha = 1f;
		string[] array = resStr.Split('-');
		string s = array[1];
		string s2 = array[2];
		_resId = int.Parse(s);
		MapInfoRarity.gameObject.SetActive(value: true);
		ResRarity.gameObject.SetActive(value: false);
		MapInfoCount.text = (int.Parse(s2) * upTimes).ToString();
		if (string.IsNullOrEmpty(type))
		{
			Rate.transform.parent.gameObject.SetActive(value: false);
		}
		else
		{
			Rate.transform.parent.gameObject.SetActive(value: true);
			Rate.text = type;
		}
		int backgroudSize = int.Parse(size);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		string text = readOnlyDictionary.get_Item("img");
		if (readOnlyDictionary.get_Item("r_type") == "6" && LogicCache.DicCardCommanderConfig.ContainsKey(int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(_resId.ToString()).get_Item("cardId"))) && LocalPlayer.inst.model.sex == 1)
		{
			text += "_f";
		}
		WMResourcesHelper.LoadTextureToRawImage(MapICon, "ResTexture/Res" + size + "/" + text + ".png", (Texture tex) =>
		{
			if (useNew)
			{
				MapICon.rectTransform.sizeDelta = new Vector2(backgroudSize, backgroudSize);
			}
			else
			{
				MapICon.SetNativeSize();
			}
		});
		LogicUtils.RefreshRarityLineColor(MapInfoRarityLine, readOnlyDictionary.get_Item("rarity"));
	}

	public void ShowResUIOfSignIn(string resStr)
	{
		string[] array = resStr.Split('-');
		string s = array[1];
		string text = array[2];
		_resId = int.Parse(s);
		ShowResIcon();
		ResCount.transform.parent.gameObject.SetActive(value: true);
		ResCount.fontSize = 33;
		ResCount.text = text;
		ShowResRarity("132", isSignIn: true);
	}

	public void ShowResInSkillScene(string[] strArr)
	{
		string text = strArr[1];
		string text2 = strArr[2];
		_resId = int.Parse(text);
		ShowResIcon();
		SkillScene.SetActive(value: true);
		SkillResCount.text = text2;
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(_resId);
		long r_num = resById.r_num;
		long num = long.Parse(text2);
		if (num > r_num)
		{
			SkillResNeed.text = "<color=#dc4e07>" + r_num + "</color> / " + num;
			if (text == "4001")
			{
				SkillResNeed.text = "<color=#dc4e07>" + num + "</color>";
			}
		}
		else
		{
			SkillResNeed.text = r_num + " / " + num;
			if (text == "4001")
			{
				SkillResNeed.text = num.ToString();
			}
		}
		ShowResRarity();
	}

	public void ShowResUIOfGoodsInfo(string resStr)
	{
		Mask.SetActive(value: false);
		ResIcon.GetComponent<CanvasGroup>().alpha = 1f;
		string[] array = resStr.Split('-');
		string s = array[1];
		_resId = int.Parse(s);
		ShowResIcon("96", useNew: true);
		ResCount.transform.parent.gameObject.SetActive(value: false);
		ResRarity.gameObject.SetActive(value: true);
		ResRarity.rectTransform.sizeDelta = new Vector2(116f, 116f);
		ResSize.sizeDelta = ResRarity.GetComponent<RectTransform>().sizeDelta;
		ShowResRarity("116");
	}

	public void ShowResUIOfMonthCard(string resStr)
	{
		Mask.SetActive(value: false);
		ResIcon.GetComponent<CanvasGroup>().alpha = 1f;
		string[] array = resStr.Split('-');
		string s = array[1];
		string text = array[2];
		_resId = int.Parse(s);
		ShowResIcon("168");
		ResCount.text = text;
		ResRarity.gameObject.SetActive(value: true);
		ResRarity.rectTransform.sizeDelta = new Vector2(188f, 188f);
		ResSize.sizeDelta = ResRarity.GetComponent<RectTransform>().sizeDelta;
		ResRarity.texture = null;
		string rarity = LogicCache.DicResInfo.get_Item(_resId).get_Item("rarity");
		LogicUtils.RefreshRarityLineColor(RarityLine, rarity);
		ColorUtility.TryParseHtmlString("#000000", out var color);
		ResRarity.color = color;
		ResRarity.DOFade(0.4f, 0f);
	}

	private void ShowResIcon(string size = "96", bool useNew = false)
	{
		int backgroudSize = int.Parse(size);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		string text = readOnlyDictionary.get_Item("img");
		if (readOnlyDictionary.get_Item("r_type") == "6" && LogicCache.DicCardCommanderConfig.ContainsKey(int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(_resId.ToString()).get_Item("cardId"))) && LocalPlayer.inst.model.sex == 1)
		{
			text += "_f";
		}
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res" + size + "/" + text + ".png", (Texture tex) =>
		{
			if (useNew)
			{
				ResIcon.rectTransform.sizeDelta = new Vector2(backgroudSize, backgroudSize);
			}
			else
			{
				ResIcon.SetNativeSize();
			}
		});
	}

	private void ShowResRarity(string size = "132", bool isSignIn = false)
	{
		string text = ((!isSignIn) ? "ResRarity132/ui-jljs-xdk" : "ResRarityTrans132/ui-mrqd-jlk-0");
		int bgSize = int.Parse(size);
		string rarity = LogicCache.DicResInfo.get_Item(_resId).get_Item("rarity");
		WMResourcesHelper.LoadTextureToRawImage(ResRarity, "ResTexture/" + text + ".png", (Texture tex) =>
		{
			ResRarity.rectTransform.sizeDelta = new Vector2(bgSize, bgSize);
			ResSize.sizeDelta = ResRarity.GetComponent<RectTransform>().sizeDelta;
		});
		LogicUtils.RefreshRarityLineColor(RarityLine, rarity);
	}

	public int GetResId()
	{
		return _resId;
	}

	public void ShowHaveGotMask()
	{
		Mask.SetActive(value: true);
		ResIcon.GetComponent<CanvasGroup>().alpha = 0.5f;
	}

	public void HideHaveGotMask()
	{
		Mask.SetActive(value: false);
		ResIcon.GetComponent<CanvasGroup>().alpha = 1f;
	}

	public void ShowMapInfoHaveGotMask()
	{
		MapInfoGetMask.SetActive(value: true);
		ResIcon.GetComponent<CanvasGroup>().alpha = 0.5f;
	}

	public void ShowCommonHaveGotMask()
	{
		MapInfoGetMask.SetActive(value: true);
	}

	public void HideMapInfoHaveGotMask()
	{
		MapInfoGetMask.SetActive(value: false);
		ResIcon.GetComponent<CanvasGroup>().alpha = 1f;
	}

	public void SetCanClick(bool can)
	{
		ResRarity.raycastTarget = can;
	}

	public void OnClick()
	{
		if (_onClick == null)
		{
			StorageResInfoDialogCtrl.GetDialog().Show(_resId, _isJump);
		}
		else
		{
			_onClick(_resId);
		}
	}

	public void Show168ResUI(string resStr, string textPram = "<color=#fffefe><size=40>{0}</size></color>")
	{
		string[] array = resStr.Split('-');
		string s = array[1];
		string arg = array[2];
		_resId = int.Parse(s);
		ShowResIcon("168");
		ResCount.text = string.Format(textPram, arg);
		WMResourcesHelper.LoadTextureToRawImage(ResRarity, "ResTexture/ResBase168/rw-zx-1.png", (Texture tex) =>
		{
			ResRarity.SetNativeSize();
		});
	}

	public void CommonShowRes(string resId, string resNum, bool showResNum = true, bool isJump = true, string bgSize = "132", string resSize = "96", bool resUseNew = false)
	{
		_isJump = isJump;
		_resId = int.Parse(resId);
		ShowResIcon(resSize, resUseNew);
		if (showResNum)
		{
			ResCount.fontSize = ((!(resSize == "96")) ? 40 : 33);
			ResCount.text = resNum;
		}
		ShowResRarity(bgSize);
	}
}
