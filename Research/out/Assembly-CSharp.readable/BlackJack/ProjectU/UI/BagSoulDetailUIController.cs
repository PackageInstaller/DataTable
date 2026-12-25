using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BagSoulDetailUIController : UIControllerBase
{
	private SoulItemInfo m_soulItem;

	private GameObjectPool<EquipmentPropItemUIController> m_itemGameObjectPool = new GameObjectPool<EquipmentPropItemUIController>();

	private UIItemList<BagPropertyItemCtrl> m_PropItems = new UIItemList<BagPropertyItemCtrl>();

	private BagSoulBigIcon m_itemctrl;

	[AutoBind("./ItemInfo/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityGroup;

	[AutoBind("./RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_refuseState;

	[AutoBind("./DescGroup/Mask/Group/Desc/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ItemInfo/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroupObj;

	[AutoBind("./ItemInfo/PropertyGroup/PropertyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroupObjItem;

	[AutoBind("./ItemInfo/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ItemInfo/ItemDummy/SoulItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummyObj;

	[AutoBind("./DescGroup/Mask/Group/Suit/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitRoot;

	[AutoBind("./DescGroup/Mask/Group/Suit/TitleGroup/TextSuit", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitActiveText;

	[AutoBind("./DescGroup/Mask/Group/Suit/PropertyGroup/PreopertyItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_preopertyItem1;

	[AutoBind("./DescGroup/Mask/Group/Suit/PropertyGroup/PreopertyItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitText1;

	[AutoBind("./DescGroup/Mask/Group/Suit/PropertyGroup/PreopertyItem2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_preopertyItem2;

	[AutoBind("./DescGroup/Mask/Group/Suit/PropertyGroup/PreopertyItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitText2;

	[AutoBind("./LockState", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lockState;

	public event Action<BagItem> EventOnLock;

	public event Action<SoulItemInfo> EventOnDiscard;

	public event Action<SoulItemInfo> EventOnArrange;

	public void ShowSoulView(SoulItemInfo p1)
	{
		if (p1 != null)
		{
			if (m_itemctrl == null)
			{
				m_itemctrl = GameObjectUtility.AddControllerToGameObject<BagSoulBigIcon>(m_itemDummyObj);
			}
			m_soulItem = p1;
			m_nameText.text = UIUtility.GetItemName(p1.m_itemId, p1.m_type);
			m_itemctrl.ShowSoul(p1);
			m_itemctrl.SetActiveSafely(p2: true);
			m_descText.text = UIUtility.GetItemDesc(p1.m_itemId, p1.m_type);
			ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1.m_itemId);
			if (configDataSoulStoneInfo != null)
			{
				m_descText.text = ConfigDataUtils._0024Shb(configDataSoulStoneInfo.ItemDescStrKey);
			}
			m_lockState.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1.IsLocked ? "Lock" : "Unlock");
			m_lockState.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose, p2: false));
			bool flag = GameStaticVar.gamePlayer._0024ZID(p1.InstanceId);
			bool flag2 = !p1.IsLocked && !flag;
			m_refuseState.SetActiveSafely(flag2);
			if (flag2)
			{
				m_refuseState.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1.PreDiscard ? "Lock" : "Unlock");
			}
			UpdateRarity((int)UIUtility.GetItemRarity(p1.m_itemId, p1.m_type));
			ShowProp(p1);
			UpdateSuit(p1);
		}
	}

	private void UpdateRarity(int p1)
	{
		switch (p1)
		{
		case 1:
			m_qualityGroup.SetToUIStateExtra("N");
			break;
		case 2:
			m_qualityGroup.SetToUIStateExtra("R");
			break;
		case 3:
			m_qualityGroup.SetToUIStateExtra("SR");
			break;
		case 4:
			m_qualityGroup.SetToUIStateExtra("SSR");
			break;
		default:
			m_qualityGroup.SetToUIStateExtra("N");
			break;
		}
	}

	private void ShowProp(SoulItemInfo p1)
	{
		m_PropItems.ClearItem();
		RepeatedField<CommonPropertyInfo> baseProperties = p1.Config.BaseProperties;
		Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(p1.Config.BaseGrowGroupId);
		for (int i = 0; i < baseProperties.Count; i++)
		{
			BagPropertyItemCtrl bagPropertyItemCtrl = m_PropItems.CreateItem();
			Fix64 p2 = Fix64.One;
			if (dictionary.ContainsKey(p1.Level))
			{
				p2 = (Fix64)dictionary.get_Item(p1.Level).GrowCoefficient / Formula.Fix64_100;
			}
			bagPropertyItemCtrl.ShowProp(baseProperties.get_Item(i), p2, p3: true, p4: true);
		}
		Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(p1.Level);
		if (configDataSoulLevelInfo == null)
		{
			return;
		}
		int j;
		for (j = 0; j < p1.AdvanceProperties.Count; j++)
		{
			BagPropertyItemCtrl bagPropertyItemCtrl2 = m_PropItems.CreateItem();
			KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Key).First((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Value.UnlockCount > j);
			if (keyValuePair.Value != null)
			{
				bagPropertyItemCtrl2.ShowProp(p1.AdvanceProperties.get_Item(j), Fix64.One, j < configDataSoulLevelInfo.UnlockCount, p4: true, keyValuePair.Value.ID);
			}
			else
			{
				bagPropertyItemCtrl2.ShowProp(p1.AdvanceProperties.get_Item(j), Fix64.One, j < configDataSoulLevelInfo.UnlockCount, p4: true);
			}
		}
	}

	private void UpdateSuit(SoulItemInfo p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = projectUPlayerContext.GamePlayer._0024ZID(p1.InstanceId);
		int p2 = 0;
		int num = 0;
		if (flag)
		{
			int p3 = projectUPlayerContext.GamePlayer._0024ajD(p1.InstanceId);
			num = CommonActorCompWeapon._0024iv((from keyValuePair in projectUPlayerContext.GamePlayer._0024snD(p3)._0024iNd()
				select keyValuePair.Value).ToList(), ref p2);
		}
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataSoulSuitInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulSuitInfo())
		{
			if (item.Value.Group == p1.Config.SuitGroupId)
			{
				num2 = item.Key;
				break;
			}
		}
		if (num != num2)
		{
			p2 = 0;
			num = num2;
		}
		m_suitRoot.SetActiveSafely(p2: false);
		m_suitActiveText.text = "";
		m_preopertyItem1.SetActiveSafely(p2: false);
		m_preopertyItem2.SetActiveSafely(p2: false);
		if (num <= 0 || ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num) == null)
		{
			return;
		}
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num);
		m_suitRoot.SetActiveSafely(p2: true);
		m_preopertyItem1.SetActiveSafely(p2: true);
		if (p2 <= 1 || configDataSoulSuitInfo.Rarity == Rarity.Rarity_SSR)
		{
			m_suitActiveText.SetActiveSafely(p2: false);
		}
		else
		{
			m_suitActiveText.SetActiveSafely(p2: true);
			m_suitActiveText.text = "";
		}
		m_suitText1.text = ConfigDataUtils._0024Shb(configDataSoulSuitInfo.TweDesStrKey);
		m_suitText2.text = ConfigDataUtils._0024Shb(configDataSoulSuitInfo.ThreeDesStrKey);
		if (p2 <= 1)
		{
			m_preopertyItem1.SetToUIStateExtra("Unactive");
		}
		else
		{
			m_preopertyItem1.SetToUIStateExtra("Active");
		}
		if (!string.IsNullOrEmpty(ConfigDataUtils._0024Shb(configDataSoulSuitInfo.ThreeDesStrKey)))
		{
			m_preopertyItem2.SetActiveSafely(p2: true);
			if (p2 < 3)
			{
				m_preopertyItem2.SetToUIStateExtra("Unactive");
			}
			else
			{
				m_preopertyItem2.SetToUIStateExtra("Active");
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemGameObjectPool.Setup(m_propertyGroupObjItem, m_propertyGroupObj);
		m_lockState.onClick.AddListener(OnLockItemCb);
		m_refuseState.onClick.AddListener(OnDisCardCb);
		m_PropItems.Create(m_propertyGroupObj, m_propertyGroupObj.transform, m_propertyGroupObjItem, 10);
	}

	private void OnLockItemCb()
	{
		if (EventOnLock != null)
		{
			EventOnLock(m_soulItem);
		}
	}

	private void OnDisCardCb()
	{
		if (EventOnDiscard != null)
		{
			EventOnDiscard(m_soulItem);
		}
	}

	private void OnArrangeCb()
	{
		if (EventOnArrange != null)
		{
			EventOnArrange(m_soulItem);
		}
	}
}
