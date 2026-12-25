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

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[FlopGameTalentTreeDetailUICtrl] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameTalentTreeDetailUICtrl] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FlopGameTalentTreeDetailUICtrl] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FlopGameTalentTreeDetailUICtrl] {p1}");
	}

	public static void LogException(Exception p1, string p2 = "")
	{
		Debug.LogError($"[FlopGameTalentTreeDetailUICtrl] {p2}{p1.Message}");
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

	public void SetActive(bool p1, bool p2)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", !p2, p3: true, (bool flag) =>
		{
			m_stateCtrl.SetActiveSafely(p1);
		});
	}

	public void SetNameText(string p1)
	{
		m_txtName.SetTextSafely(p1);
	}

	public void SetCostText(string p1, string p2)
	{
		m_txtCost.SetTextSafely(string.Format("<size={0}>{1}</size>/{2}", "60", p1, p2));
	}

	public void SetCostText(int p1, int p2)
	{
		if (p1 >= p2)
		{
			SetCostText(p1.ToString(), p2.ToString());
			return;
		}
		m_txtCost.SetTextSafely(string.Format("<size={0}><color={1}>{2}</color></size>/{3}", "60", "#DD2A2A", p1, p2));
	}

	public void SetCostIcon(int p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		Sprite p2 = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
		m_imgCostIcon.SetSpriteSafely(p2);
	}

	public void SetLevelText(string p1, string p2)
	{
		m_txtLevel.SetTextSafely(p1);
		m_txtMaxLevel.SetTextSafely(p2);
	}

	public void Refresh(ConfigDataTearlessGateFacultyInfo p1)
	{
		FacultyId = p1?.ID ?? 0;
		FacultyCfg = p1;
		Level = GameStaticVar.gamePlayer._0024Jde(FacultyId);
		FacultyLevelCfg = p1.GetLevelCfg(Level);
		NextLevel = Level + 1;
		FacultyNextLevelCfg = p1.GetLevelCfg(NextLevel);
		MaxLevel = GameStaticVar.gamePlayer._0024NeD(FacultyCfg);
		bool flag = !p1.LevelConfs.IsNullOrEmpty();
		bool flag2 = FacultyNextLevelCfg == null || GameStaticVar.gamePlayer._0024oeD(FacultyNextLevelCfg);
		bool flag3 = GameStaticVar.gamePlayer._0024Kde(FacultyId);
		bool flag4 = FacultyNextLevelCfg != null && GameStaticVar.gamePlayer._0024UiD(FacultyNextLevelCfg.NeedItems);
		string p2 = "Normal";
		if (!flag)
		{
			p2 = "Lock";
		}
		else if (flag3)
		{
			p2 = "MaxLevel";
		}
		else if (!flag2)
		{
			p2 = "Lock";
		}
		else if (!flag4)
		{
			p2 = "CanNotBuy";
		}
		SetNameText(p1.GetLocName("???"));
		m_nodeView.InitData(p1);
		m_nodeView.Refresh(p1: false);
		SetLevelText(Level.ToString(), MaxLevel.ToString());
		RefreshLevelEffectDesc(FacultyCfg, FacultyLevelCfg, FacultyNextLevelCfg);
		RefreshUnlockConditionLayout(FacultyNextLevelCfg);
		RefreshCostArea(FacultyNextLevelCfg);
		m_bottomStateCtrl.SetToUIStateExtra(p2);
	}

	public void RefreshLevelEffectDesc(ConfigDataTearlessGateFacultyInfo p1, ConfigDataTearlessGateFacultyLevelInfo p2, ConfigDataTearlessGateFacultyLevelInfo p3)
	{
		bool flag = GameStaticVar.gamePlayer._0024Kde(p1.ID);
		m_desc1StateCtrl.SetToUIStateExtra((p2 == null) ? "lock" : "normal");
		m_txtDesc1.SetTextSafely(p2.GetLocDesc());
		m_desc2StateCtrl.SetToUIStateExtra("normal");
		m_txtDesc2.SetTextSafely(p3.GetLocDesc());
		m_effectGroupStateCtrl.SetToUIStateExtra(flag ? "MaxLevel" : "Normal");
	}

	public void RefreshUnlockConditionLayout(ConfigDataTearlessGateFacultyLevelInfo p1)
	{
		List<string> list = new List<string>();
		List<bool> list2 = new List<bool>();
		if (p1 != null)
		{
			int unlockFacultyLevel = p1.UnlockFacultyLevel;
			if (unlockFacultyLevel > 0)
			{
				string unlockTips = FlopGameTalentTreeHelper.GetUnlockTips1(unlockFacultyLevel);
				list.Add(unlockTips);
				list2.Add(GameStaticVar.gamePlayer._0024kde() >= unlockFacultyLevel);
			}
			foreach (KeyValueInfo unlockCond in p1.UnlockConds)
			{
				int key = unlockCond.Key;
				int value = unlockCond.Value;
				string unlockTips2 = FlopGameTalentTreeHelper.GetUnlockTips2(ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(key).GetLocName("???"), value);
				list.Add(unlockTips2);
				list2.Add(GameStaticVar.gamePlayer._0024Jde(key) >= value);
			}
			if (list.IsNullOrEmpty())
			{
				LogWarning($"FacultyId '{FacultyId}' levelCfg '{p1.ID}' Not exist unlock conditions!");
			}
		}
		for (int i = 0; i < m_unlockCondGameObjs.Length; i++)
		{
			GameObject p2 = m_unlockCondGameObjs[i];
			Text text = m_unlockCondDescTexts[i];
			Text p3 = m_unlockCondNumTexts[i];
			if (list.IsIndexValid(i))
			{
				p2.SetActiveSafely(p2: true);
				text.supportRichText = true;
				text.SetTextSafely(string.Format("<color={0}>{1}</color>", list2.get_Item(i) ? "#33DD33" : "#E13636", list.get_Item(i)));
				p3.SetTextSafely(string.Empty);
			}
			else
			{
				p2.SetActiveSafely(p2: false);
				text.SetTextSafely(string.Empty);
				p3.SetTextSafely(string.Empty);
			}
		}
	}

	public void RefreshCostArea(ConfigDataTearlessGateFacultyLevelInfo p1)
	{
		if (p1 != null && p1.NeedItems.IsIndexValid(0))
		{
			ItemInfo itemInfo = p1.NeedItems.get_Item(0);
			int itemId = itemInfo.ItemId;
			ItemType itemType = itemInfo.ItemType;
			BagItem bagItem = null;
			try
			{
				bagItem = GameStaticVar.gamePlayer._0024ViD<BagItem>(itemType, itemId);
			}
			catch (IndexOutOfRangeException p2)
			{
				LogException(p2, p1.ID + "的货币id配置错误！");
			}
			int p3 = bagItem?.m_count ?? 0;
			SetCostText(p3, itemInfo.Count);
			SetCostIcon(itemId);
			SetButtonClickListener("m_btnCostInfo", (UIControllerBase uIControllerBase) =>
			{
				CommonItemIconUIController.ShowDefaultItemClickDesc(itemType, itemId, m_imgCostIcon.gameObject);
				Log($"NeedItems(length{p1.NeedItems.Count}): {itemId}");
			});
		}
		else
		{
			SetCostText("--", "--");
			SetButtonClickListener("m_btnCostInfo", null);
		}
	}
}
