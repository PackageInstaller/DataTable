using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossMapItemCtrl : HotBehaviour
{
	public Toggle Toggle;

	public Text MapName;

	public GameObject Select;

	public GameObject UnSelect;

	private bool _before;

	private Color _selectColor;

	private Color _unSelectColor;

	private CallBackVoid _onClickBack;

	private bool _haveUnLock = true;

	public static Dictionary<int, string> BossLevelNameDic = new Dictionary<int, string>
	{
		{
			1,
			HotBehaviour.LANG("1926")
		},
		{
			2,
			HotBehaviour.LANG("1927")
		},
		{
			3,
			HotBehaviour.LANG("1928")
		},
		{
			4,
			HotBehaviour.LANG("2134")
		}
	};

	public static BossMapItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/BossChallenge/BossMapItem", -1, string.Empty).GetHotComponent<BossMapItemCtrl>();
	}

	public void Init(string mapId, bool haveUnLock, CallBackVoid onClickBack)
	{
		_onClickBack = onClickBack;
		_haveUnLock = haveUnLock;
		if (haveUnLock)
		{
			Toggle.group = transform.parent.GetComponent<ToggleGroup>();
			Toggle.onValueChanged.AddListener(OnClickToggle);
		}
		else
		{
			Toggle.onValueChanged.AddListener(OnClickLock);
		}
		int key = int.Parse(LogicCache.DicBossMapsConfig.get_Item(mapId).get_Item("boss_id"));
		string text = LogicCache.DicBossChapterInfos.get_Item(key).get_Item("chapterName");
		int key2 = int.Parse(LogicCache.DicBossMapsConfig.get_Item(mapId).get_Item("boss_level"));
		MapName.text = text + " " + BossLevelNameDic.get_Item(key2);
		ColorUtility.TryParseHtmlString("#ffffff", out _selectColor);
		ColorUtility.TryParseHtmlString("#d7cdb9", out _unSelectColor);
		MapName.color = _unSelectColor;
	}

	public void OnClickToggle(bool isOn)
	{
		if (isOn == _before)
		{
			return;
		}
		_before = isOn;
		if (isOn)
		{
			MapName.color = _selectColor;
			Select.SetActive(value: true);
			UnSelect.SetActive(value: false);
			if (_onClickBack != null)
			{
				_onClickBack();
			}
		}
		else
		{
			MapName.color = _unSelectColor;
			Select.SetActive(value: false);
			UnSelect.SetActive(value: true);
		}
	}

	public void OnClickLock(bool isOn)
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1072"));
	}

	public static string[] GetThisWeekSuggestSoldierType(int bossId, int bossShowCount)
	{
		if (!LogicCache.DicBossChapterInfos.ContainsKey(bossId) || string.IsNullOrEmpty(LogicCache.DicBossChapterInfos.get_Item(bossId).get_Item("suggest_soldier_type_group")))
		{
			return new string[0];
		}
		string[] array = LogicCache.DicBossChapterInfos.get_Item(bossId).get_Item("suggest_soldier_type_group").Split(';');
		int num = (bossShowCount - 1) % array.Length;
		int key = int.Parse(array[num]);
		return LogicCache.DicBossSuggestSoldierConfig.get_Item(key).get_Item("type_group").Split(';');
	}

	public static Dictionary<AttributeType, int> GetThisWeekSuggestAddPercent(int bossId, int bossShowCount)
	{
		if (string.IsNullOrEmpty(LogicCache.DicBossChapterInfos.get_Item(bossId).get_Item("suggest_soldier_type_group")))
		{
			return new Dictionary<AttributeType, int>(0);
		}
		string[] array = LogicCache.DicBossChapterInfos.get_Item(bossId).get_Item("suggest_soldier_type_group").Split(';');
		int num = (bossShowCount - 1) % array.Length;
		int num2 = int.Parse(array[num]);
		string[] array2 = LogicCache.DicBossSuggestSoldierConfig.get_Item(num2).get_Item("suggest_soldier_buff").Split(';');
		if (array2.Length != 3)
		{
			Debug.LogError("推荐兵种属性加成参数错误：" + num2);
		}
		Dictionary<AttributeType, int> dictionary = new Dictionary<AttributeType, int>();
		dictionary.Add(AttributeType.Armor, int.Parse(array2[0]));
		dictionary.Add(AttributeType.Hp, int.Parse(array2[1]));
		dictionary.Add(AttributeType.WeaponForce, int.Parse(array2[2]));
		return dictionary;
	}

	public static IReadOnlyDictionary<string, string> GetThisWeekBossAddBuff(string mapId, int bossShowCount)
	{
		if (string.IsNullOrEmpty(LogicCache.DicBossMapsConfig.get_Item(mapId).get_Item("add_buff_group")))
		{
			return new Dictionary<string, string>(0);
		}
		string[] array = LogicCache.DicBossMapsConfig.get_Item(mapId).get_Item("add_buff_group").Split(';');
		int num = (bossShowCount - 1) % array.Length;
		int key = int.Parse(array[num]);
		return LogicCache.DicBossChanllengeAddBuff.get_Item(key);
	}
}
