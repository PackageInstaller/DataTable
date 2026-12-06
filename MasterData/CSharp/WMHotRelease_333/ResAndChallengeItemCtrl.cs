using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResAndChallengeItemCtrl : HotBehaviour
{
	public RawImage Bg;

	public Text ChapterName;

	public Text ChallengeName;

	public GameObject Bottom;

	public Text BottomText;

	public RawImage[] AwardGameObj;

	public Button ClickBtn;

	public GameObject Lock;

	public GameObject LockChallenge;

	public Text LockChallengeText;

	private int _chapterId;

	private CallBackInt _callBack;

	private bool _isLock;

	private int _typeId;

	private Dictionary<int, FeatureType> _fratureDic = new Dictionary<int, FeatureType>
	{
		{
			1,
			FeatureType.GiantHammer
		},
		{
			2,
			FeatureType.Omega2B
		},
		{
			3,
			FeatureType.BoomRock
		},
		{
			4,
			FeatureType.CandySparrow
		},
		{
			5,
			FeatureType.TigerP
		},
		{
			6,
			FeatureType.TwoCrab
		},
		{
			7,
			FeatureType.Kebechet
		}
	};

	public static ResAndChallengeItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/ChapterScene/ResAndChallengeItem.prefab", -1, string.Empty).GetHotComponent<ResAndChallengeItemCtrl>();
	}

	private void Awake()
	{
		ClickBtn.onClick.AddListener(OnClick);
	}

	private void OnDestroy()
	{
		ClickBtn.onClick.RemoveAllListeners();
	}

	public void Init(int chapterId, int typeId, IReadOnlyDictionary<string, string> config, bool isOpenBottomText, bool isOpenChapterNameText, bool isOpenChallengeNameText, CallBackInt callBack)
	{
		_chapterId = chapterId;
		_callBack = callBack;
		_typeId = typeId;
		string text = config.get_Item("awardId");
		string[] array = text.Split(';');
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicResInfo = LogicCache.DicResInfo;
		int num = 0;
		_isLock = false;
		Lock.SetActive(value: false);
		if (_typeId == 11 && FeatureUnlockManager.FeatureLocked(_fratureDic.get_Item(_chapterId)))
		{
			LockChallenge.SetActive(value: true);
			string key = LogicCache.GetDicByKey((int)_fratureDic.get_Item(_chapterId), LogicCache.DicFeatureUnlockConfig).get_Item("locked_tips");
			LockChallengeText.text = HotBehaviour.LANG(key);
		}
		string[] array2 = array;
		foreach (string s in array2)
		{
			string text2 = dicResInfo.get_Item(int.Parse(s)).get_Item("img");
			RawImage awardIamge = AwardGameObj[num];
			WMResourcesHelper.LoadTextureToRawImage(awardIamge, "ResTexture/Res96/" + text2 + ".png", (Texture tex) =>
			{
				awardIamge.SetNativeSize();
				awardIamge.gameObject.SetActive(value: true);
			});
			awardIamge.gameObject.SetActive(value: true);
			num++;
		}
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/ChapterScene/" + config.get_Item("title") + ".png", (Texture tex) =>
		{
			Bg.SetNativeSize();
		});
		if (isOpenChallengeNameText)
		{
			ChallengeName.text = config.get_Item("chapterName");
			ChallengeName.gameObject.SetActive(value: true);
		}
		else
		{
			ChallengeName.gameObject.SetActive(value: false);
		}
		if (isOpenChapterNameText)
		{
			ChapterName.text = config.get_Item("chapterName");
			ChapterName.gameObject.SetActive(value: true);
		}
		else
		{
			ChapterName.gameObject.SetActive(value: false);
		}
		if (isOpenBottomText)
		{
			ShowWeek(config.get_Item("openTime").Split(';'));
			Bottom.SetActive(value: true);
		}
		else
		{
			Bottom.SetActive(value: false);
		}
	}

	public void OnClick()
	{
		if (!CheckLock(_chapterId) && !_isLock && _callBack != null)
		{
			_callBack(_chapterId);
		}
	}

	private bool CheckLock(int id)
	{
		if (_typeId == 11)
		{
			return FeatureUnlockManager.FeatureLocked(_fratureDic.get_Item(id), showTips: true);
		}
		return false;
	}

	public void LockResources()
	{
		_isLock = true;
		Lock.SetActive(value: true);
	}

	private void ShowWeek(string[] weekday)
	{
		string text = string.Empty;
		for (int i = 0; i < weekday.Length; i++)
		{
			switch (weekday[i])
			{
			case "0":
				BottomText.text = HotBehaviour.LANG("1300");
				return;
			case "1":
				text += HotBehaviour.LANG("1292");
				break;
			case "2":
				text += HotBehaviour.LANG("1293");
				break;
			case "3":
				text += HotBehaviour.LANG("1294");
				break;
			case "4":
				text += HotBehaviour.LANG("1295");
				break;
			case "5":
				text += HotBehaviour.LANG("1296");
				break;
			case "6":
				text += HotBehaviour.LANG("1297");
				break;
			case "7":
				text += HotBehaviour.LANG("1298");
				break;
			}
			BottomText.text = string.Format(HotBehaviour.LANG("1299"), text);
		}
	}
}
