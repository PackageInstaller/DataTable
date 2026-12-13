using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTreeDetailUICtrl : UIControllerBase
{
	public const string CostSize = "60";

	public const string CostNotEnoughColor = "#DD2A2A";

	public const string LockColor = "#E13636";

	public const string UnlockColor = "#33DD33";

	public int FacultyId;

	public ConfigDataTearlessGateFacultyInfo FacultyCfg;

	public int Level;

	public ConfigDataTearlessGateFacultyLevelInfo FacultyLevelCfg;

	public int NextLevel;

	public ConfigDataTearlessGateFacultyLevelInfo FacultyNextLevelCfg;

	public int MaxLevel;

	public FlopGameTalentTreeNodeView m_nodeView;

	public GameObject[] m_unlockCondGameObjs;

	public Text[] m_unlockCondDescTexts;

	public Text[] m_unlockCondNumTexts;

	private GMAddItemView m_gmAddItemView;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBg;

	[AutoBind("./StarNameGroupNew/Level/LevelGroup/DenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtMaxLevel;

	[AutoBind("./StarNameGroupNew/Level/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./StarNameGroupNew/Level/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nodeViewGameObject;

	[AutoBind("./GiftGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectGroupStateCtrl;

	[AutoBind("./GiftGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_desc1StateCtrl;

	[AutoBind("./GiftGroup/ItemGroup/Item1/TextGroup/Text/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc1;

	[AutoBind("./GiftGroup/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_desc2StateCtrl;

	[AutoBind("./GiftGroup/ItemGroup/Item2/TextGroup/Text/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc2;

	[AutoBind("./DownButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomStateCtrl;

	[AutoBind("./DownButton/Food", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCostInfo;

	[AutoBind("./DownButton/Food/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCostIcon;

	[AutoBind("./DownButton/Food/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCost;

	[AutoBind("./DownButton/Lock", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_unlockCondLayout;

	[AutoBind("./DownButton/Lock/Notice1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockCond1;

	[AutoBind("./DownButton/Lock/Notice1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtUnlockCondDesc1;

	[AutoBind("./DownButton/Lock/Notice1/NumText", AutoBindAttribute.InitState.Inactive, false)]
	public Text m_txtUnlockCondNum1;

	[AutoBind("./DownButton/Lock/Notice2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockCond2;

	[AutoBind("./DownButton/Lock/Notice2/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtUnlockCondDesc2;

	[AutoBind("./DownButton/Lock/Notice2/NumText", AutoBindAttribute.InitState.Inactive, false)]
	public Text m_txtUnlockCondNum2;

	[AutoBind("./DownButton/StarButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnStudy;

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[FlopGameTalentTreeDetailUICtrl] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameTalentTreeDetailUICtrl] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[FlopGameTalentTreeDetailUICtrl] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[FlopGameTalentTreeDetailUICtrl] {_1}");
	}

	public static void LogException(Exception _1, string _1 = "")
	{
		Debug.LogError($"[FlopGameTalentTreeDetailUICtrl] {_1}{_1.Message}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_nodeView = GameObjectUtility.AddControllerToGameObject<FlopGameTalentTreeNodeView>(m_nodeViewGameObject);
		m_unlockCondGameObjs = new GameObject[2] { m_unlockCond1, m_unlockCond2 };
		m_unlockCondDescTexts = new Text[2] { m_txtUnlockCondDesc1, m_txtUnlockCondDesc2 };
		m_unlockCondNumTexts = new Text[2] { m_txtUnlockCondNum1, m_txtUnlockCondNum2 };
		SetNameText(string.Empty);
		SetCostText("--", "--");
		SetLevelText("--", "--");
	}

	public void SetActive(bool _1, bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", !_1, _1: true, delegate
		{
			m_stateCtrl.SetActiveSafely(_1);
		});
	}

	public void SetNameText(string _1)
	{
		m_txtName.SetTextSafely(_1);
	}

	public void SetCostText(string _1, string _1)
	{
		m_txtCost.SetTextSafely(string.Format("<size={0}>{1}</size>/{2}", "60", _1, _1));
	}

	public void SetCostText(int _1, int _1)
	{
		if (_1 >= _1)
		{
			SetCostText(_1.ToString(), _1.ToString());
			return;
		}
		m_txtCost.SetTextSafely(string.Format("<size={0}><color={1}>{2}</color></size>/{3}", "60", "#DD2A2A", _1, _1));
	}

	public void SetCostIcon(int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		Sprite sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
		m_imgCostIcon.SetSpriteSafely(sprite);
	}

	public void SetLevelText(string _1, string _1)
	{
		m_txtLevel.SetTextSafely(_1);
		m_txtMaxLevel.SetTextSafely(_1);
	}

	public void Refresh(ConfigDataTearlessGateFacultyInfo _1)
	{
		FacultyId = _1?.ID ?? 0;
		FacultyCfg = _1;
		Level = GameStaticVar.gamePlayer._0024Hce(FacultyId);
		FacultyLevelCfg = _1.GetLevelCfg(Level);
		NextLevel = Level + 1;
		FacultyNextLevelCfg = _1.GetLevelCfg(NextLevel);
		MaxLevel = GameStaticVar.gamePlayer._0024LdD(FacultyCfg);
		bool flag = !_1.LevelConfs.IsNullOrEmpty();
		bool flag2 = FacultyNextLevelCfg == null || GameStaticVar.gamePlayer._0024mdD(FacultyNextLevelCfg);
		bool flag3 = GameStaticVar.gamePlayer._0024Ice(FacultyId);
		bool flag4 = FacultyNextLevelCfg != null && GameStaticVar.gamePlayer._0024ShD(FacultyNextLevelCfg.NeedItems);
		string text = "Normal";
		if (!flag)
		{
			text = "Lock";
		}
		else if (flag3)
		{
			text = "MaxLevel";
		}
		else if (!flag2)
		{
			text = "Lock";
		}
		else if (!flag4)
		{
			text = "CanNotBuy";
		}
		SetNameText(_1.GetLocName("???"));
		m_nodeView.InitData(_1);
		m_nodeView.Refresh(_1: false);
		SetLevelText(Level.ToString(), MaxLevel.ToString());
		RefreshLevelEffectDesc(FacultyCfg, FacultyLevelCfg, FacultyNextLevelCfg);
		RefreshUnlockConditionLayout(FacultyNextLevelCfg);
		RefreshCostArea(FacultyNextLevelCfg);
		m_bottomStateCtrl.SetToUIStateExtra(text);
	}

	public void RefreshLevelEffectDesc(ConfigDataTearlessGateFacultyInfo _1, ConfigDataTearlessGateFacultyLevelInfo _1, ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		bool flag = GameStaticVar.gamePlayer._0024Ice(_1.ID);
		m_desc1StateCtrl.SetToUIStateExtra((_1 == null) ? "lock" : "normal");
		m_txtDesc1.SetTextSafely(_1.GetLocDesc());
		m_desc2StateCtrl.SetToUIStateExtra("normal");
		m_txtDesc2.SetTextSafely(_1.GetLocDesc());
		m_effectGroupStateCtrl.SetToUIStateExtra(flag ? "MaxLevel" : "Normal");
	}

	public void RefreshUnlockConditionLayout(ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		List<string> list = new List<string>();
		List<bool> list2 = new List<bool>();
		if (_1 != null)
		{
			int unlockFacultyLevel = _1.UnlockFacultyLevel;
			if (unlockFacultyLevel > 0)
			{
				string unlockTips = FlopGameTalentTreeHelper.GetUnlockTips1(unlockFacultyLevel);
				list.Add(unlockTips);
				list2.Add(GameStaticVar.gamePlayer._0024ice() >= unlockFacultyLevel);
			}
			foreach (KeyValueInfo unlockCond in _1.UnlockConds)
			{
				int key = unlockCond.Key;
				int value = unlockCond.Value;
				string unlockTips2 = FlopGameTalentTreeHelper.GetUnlockTips2(ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(key).GetLocName("???"), value);
				list.Add(unlockTips2);
				list2.Add(GameStaticVar.gamePlayer._0024Hce(key) >= value);
			}
			if (list.IsNullOrEmpty())
			{
				LogWarning($"FacultyId '{FacultyId}' levelCfg '{_1.ID}' Not exist unlock conditions!");
			}
		}
		for (int i = 0; i < m_unlockCondGameObjs.Length; i++)
		{
			GameObject gameObject = m_unlockCondGameObjs[i];
			Text text = m_unlockCondDescTexts[i];
			Text text2 = m_unlockCondNumTexts[i];
			if (list.IsIndexValid(i))
			{
				gameObject.SetActiveSafely(_1: true);
				text.supportRichText = true;
				text.SetTextSafely(string.Format("<color={0}>{1}</color>", list2.get_Item(i) ? "#33DD33" : "#E13636", list.get_Item(i)));
				text2.SetTextSafely(string.Empty);
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
				text.SetTextSafely(string.Empty);
				text2.SetTextSafely(string.Empty);
			}
		}
	}

	public void RefreshCostArea(ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		if (_1 != null && _1.NeedItems.IsIndexValid(0))
		{
			ItemInfo itemInfo = _1.NeedItems.get_Item(0);
			int itemId = itemInfo.ItemId;
			ItemType itemType = itemInfo.ItemType;
			BagItem bagItem = null;
			try
			{
				bagItem = GameStaticVar.gamePlayer._0024ThD<BagItem>(itemType, itemId);
			}
			catch (IndexOutOfRangeException ex)
			{
				LogException(ex, _1.ID + "的货币id配置错误！");
			}
			int num = bagItem?.m_count ?? 0;
			SetCostText(num, itemInfo.Count);
			SetCostIcon(itemId);
			SetButtonClickListener("m_btnCostInfo", delegate
			{
				CommonItemIconUIController.ShowDefaultItemClickDesc(itemType, itemId, m_imgCostIcon.gameObject);
				Log($"NeedItems(length{_1.NeedItems.Count}): {itemId}");
			});
		}
		else
		{
			SetCostText("--", "--");
			SetButtonClickListener("m_btnCostInfo", null);
		}
	}
}
