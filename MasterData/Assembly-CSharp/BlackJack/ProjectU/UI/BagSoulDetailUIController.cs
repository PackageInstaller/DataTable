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

	public void ShowSoulView(SoulItemInfo _1)
	{
		if (_1 != null)
		{
			if (m_itemctrl == null)
			{
				m_itemctrl = GameObjectUtility.AddControllerToGameObject<BagSoulBigIcon>(m_itemDummyObj);
			}
			m_soulItem = _1;
			m_nameText.text = UIUtility.GetItemName(_1.m_itemId, _1.m_type);
			m_itemctrl.ShowSoul(_1);
			m_itemctrl.SetActiveSafely(_1: true);
			m_descText.text = UIUtility.GetItemDesc(_1.m_itemId, _1.m_type);
			ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1.m_itemId);
			if (configDataSoulStoneInfo != null)
			{
				m_descText.text = ConfigDataUtils._0024kGb(configDataSoulStoneInfo.ItemDescStrKey);
			}
			m_lockState.GetComponent<CommonUIStateController>().SetToUIStateExtra(_1.IsLocked ? "Lock" : "Unlock");
			m_lockState.SetActiveSafely(UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose, _1: false));
			bool flag = GameStaticVar.gamePlayer._0024zCD(_1.InstanceId);
			bool flag2 = !_1.IsLocked && !flag;
			m_refuseState.SetActiveSafely(flag2);
			if (flag2)
			{
				m_refuseState.GetComponent<CommonUIStateController>().SetToUIStateExtra(_1.PreDiscard ? "Lock" : "Unlock");
			}
			UpdateRarity((int)UIUtility.GetItemRarity(_1.m_itemId, _1.m_type));
			ShowProp(_1);
			UpdateSuit(_1);
		}
	}

	private void UpdateRarity(int _1)
	{
		switch (_1)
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

	private void ShowProp(SoulItemInfo _1)
	{
		m_PropItems.ClearItem();
		RepeatedField<CommonPropertyInfo> baseProperties = _1.Config.BaseProperties;
		Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(_1.Config.BaseGrowGroupId);
		for (int i = 0; i < baseProperties.Count; i++)
		{
			BagPropertyItemCtrl bagPropertyItemCtrl = m_PropItems.CreateItem();
			Fix64 fix = Fix64.One;
			if (dictionary.ContainsKey(_1.Level))
			{
				fix = (Fix64)dictionary.get_Item(_1.Level).GrowCoefficient / Formula.Fix64_100;
			}
			bagPropertyItemCtrl.ShowProp(baseProperties.get_Item(i), fix, true, true);
		}
		Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(_1.Level);
		if (configDataSoulLevelInfo == null)
		{
			return;
		}
		int j;
		for (j = 0; j < _1.AdvanceProperties.Count; j++)
		{
			BagPropertyItemCtrl bagPropertyItemCtrl2 = m_PropItems.CreateItem();
			KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Key).First((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Value.UnlockCount > j);
			if (keyValuePair.Value != null)
			{
				bagPropertyItemCtrl2.ShowProp(_1.AdvanceProperties.get_Item(j), Fix64.One, j < configDataSoulLevelInfo.UnlockCount, _1: true, keyValuePair.Value.ID);
			}
			else
			{
				bagPropertyItemCtrl2.ShowProp(_1.AdvanceProperties.get_Item(j), Fix64.One, j < configDataSoulLevelInfo.UnlockCount, true);
			}
		}
	}

	private void UpdateSuit(SoulItemInfo _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = projectUPlayerContext.GamePlayer._0024zCD(_1.InstanceId);
		int _2 = 0;
		int num = 0;
		if (flag)
		{
			int num2 = projectUPlayerContext.GamePlayer._0024ZCD(_1.InstanceId);
			num = CommonActorCompWeapon._0024hv((from keyValuePair in projectUPlayerContext.GamePlayer._0024ahD(num2)._0024Did()
				select keyValuePair.Value).ToList(), ref _2);
		}
		int num3 = 0;
		foreach (KeyValuePair<int, ConfigDataSoulSuitInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulSuitInfo())
		{
			if (item.Value.Group == _1.Config.SuitGroupId)
			{
				num3 = item.Key;
				break;
			}
		}
		if (num != num3)
		{
			_2 = 0;
			num = num3;
		}
		m_suitRoot.SetActiveSafely(_1: false);
		m_suitActiveText.text = "";
		m_preopertyItem1.SetActiveSafely(_1: false);
		m_preopertyItem2.SetActiveSafely(_1: false);
		if (num <= 0 || ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num) == null)
		{
			return;
		}
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num);
		m_suitRoot.SetActiveSafely(_1: true);
		m_preopertyItem1.SetActiveSafely(_1: true);
		if (_2 <= 1 || configDataSoulSuitInfo.Rarity == Rarity.Rarity_SSR)
		{
			m_suitActiveText.SetActiveSafely(_1: false);
		}
		else
		{
			m_suitActiveText.SetActiveSafely(_1: true);
			m_suitActiveText.text = "";
		}
		m_suitText1.text = ConfigDataUtils._0024kGb(configDataSoulSuitInfo.TweDesStrKey);
		m_suitText2.text = ConfigDataUtils._0024kGb(configDataSoulSuitInfo.ThreeDesStrKey);
		if (_2 <= 1)
		{
			m_preopertyItem1.SetToUIStateExtra("Unactive");
		}
		else
		{
			m_preopertyItem1.SetToUIStateExtra("Active");
		}
		if (!string.IsNullOrEmpty(ConfigDataUtils._0024kGb(configDataSoulSuitInfo.ThreeDesStrKey)))
		{
			m_preopertyItem2.SetActiveSafely(_1: true);
			if (_2 < 3)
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
