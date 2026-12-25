using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationFaBaoDevelopUIController : UIControllerBase
{
	private List<GDTribulationFaBaoSlotNodeUIController> m_fabaoSlotNodes = new List<GDTribulationFaBaoSlotNodeUIController>();

	private List<GDTribulationFaBaoStrengthNodePointUIController> m_fabaoStrengthNodes = new List<GDTribulationFaBaoStrengthNodePointUIController>();

	private List<FaBaoMainPropUIController> m_propList = new List<FaBaoMainPropUIController>();

	private ConfigDataGDTribulationFaBaoSetupInfo m_GDfabaoConf;

	private Coroutine m_updateTextCoroutine;

	private GDTribulationEntryInfo m_entryInfo;

	public Action ActionOnBackBtnClick;

	public Action ActionOnResetBtnClick;

	public Action ActionOnMainFaBaoClick;

	public Action<int> ActionOnFaBaoModuleClick;

	public Action<int> ActionOnFaBaoStrengthClick;

	public Action<ItemType, int> ActionOnFaBaoPointItemClick;

	public Action ActionOnFaBaoLevelUp;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Detail/DetailToggle/ItemGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fabaoBtn;

	[AutoBind("./Detail/DetailToggle/ItemGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fabaoIcon;

	[AutoBind("./Detail/DetailToggle/ItemGroup/NameGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fabaoPropertyIcon;

	[AutoBind("./Detail/Title/Image/PropertyImg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fabaoPropertyIconBig;

	[AutoBind("./Detail/DetailToggle/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoSkillEnergyCost;

	[AutoBind("./Detail/DetailToggle/ItemGroup/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoName;

	[AutoBind("./Detail/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoNameBig;

	[AutoBind("./PlayerCurrency/Currency1/ChongZhiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fabaoResetBtn;

	[AutoBind("./PlayerCurrency/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoSlotPointRemainCount;

	[AutoBind("./PlayerCurrency/Currency1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fabaoPointIcon;

	[AutoBind("./PlayerCurrency/Currency1/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotPointBtn;

	[AutoBind("./PlayerCurrency/Currency2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoStrengthPointRemainCount;

	[AutoBind("./PlayerCurrency/Currency2/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fabaoStrengthPointIcon;

	[AutoBind("./PlayerCurrency/Currency2/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_strengthPointBtn;

	[AutoBind("./Detail/DetailToggle/Attribute/Title/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoUpgradeAfterTime;

	[AutoBind("./Detail/DetailToggle/Attribute/Title/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoEffect;

	[AutoBind("./Detail/DetailToggle/ItemGroup/ItemLittleGroup/ItemLittDummy1/ItemHP", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemHP;

	[AutoBind("./Detail/DetailToggle/ItemGroup/ItemLittleGroup/ItemLittDummy2/ItemAD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemAD;

	[AutoBind("./Detail/DetailToggle/ItemGroup/ItemLittleGroup/ItemLittDummy3/ItemMag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemMag;

	[AutoBind("./Detail/DetailToggle/ItemGroup/ItemLittleGroup/ItemLittDummy4/ItemDef", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDef;

	[AutoBind("./Detail/DetailToggle/ItemGroup/ItemLittleGroup/ItemLittDummy5/ItemMD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemMD;

	[AutoBind("./Detail/Title/Level/State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fabaoUnlockCountState;

	[AutoBind("./Detail/Title/Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoLevel;

	[AutoBind("./Detail/DetailToggle/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_fabaoNodesRoot;

	[AutoBind("./Detail/DetailToggle/RightGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_fabaoStrengthRoot;

	[AutoBind("./Detail/DetailToggle/FXGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upgradeEffect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backBtn.AddClickListener(OnBackBtnClick);
		m_fabaoResetBtn.AddClickListener(OnResetBtnClick);
		m_fabaoBtn.AddClickListener(OnMainFaBaoClick);
		m_explainBtn.AddClickListener(OnExplainBtnClick);
		m_slotPointBtn.AddClickListener(OnSlotPointBtnClick);
		m_strengthPointBtn.AddClickListener(OnStrengthPointBtnClick);
		GameObject[] array = new GameObject[5] { m_itemHP, m_itemAD, m_itemMag, m_itemDef, m_itemMD };
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject == null))
			{
				FaBaoMainPropUIController item = GameObjectUtility.AddControllerToGameObject<FaBaoMainPropUIController>(gameObject);
				m_propList.Add(item);
			}
		}
		m_fabaoSlotNodes.Clear();
		for (int j = 0; j < m_fabaoNodesRoot.childCount; j++)
		{
			Transform child = m_fabaoNodesRoot.GetChild(j);
			if (child.name.StartsWith("ItemGroup"))
			{
				GDTribulationFaBaoSlotNodeUIController gDTribulationFaBaoSlotNodeUIController = child.gameObject.AddPrefabController<GDTribulationFaBaoSlotNodeUIController>();
				m_fabaoSlotNodes.Add(gDTribulationFaBaoSlotNodeUIController);
				gDTribulationFaBaoSlotNodeUIController.ActionOnNodeClick = OnSlotNodeClick;
			}
		}
		m_fabaoStrengthNodes.Clear();
		for (int k = 0; k < m_fabaoStrengthRoot.childCount; k++)
		{
			Transform child2 = m_fabaoStrengthRoot.GetChild(k);
			if (child2.name.StartsWith("ItemGroup"))
			{
				GDTribulationFaBaoStrengthNodePointUIController gDTribulationFaBaoStrengthNodePointUIController = child2.gameObject.AddPrefabController<GDTribulationFaBaoStrengthNodePointUIController>();
				m_fabaoStrengthNodes.Add(gDTribulationFaBaoStrengthNodePointUIController);
				gDTribulationFaBaoStrengthNodePointUIController.ActionOnNodeClick = OnStrengthNodeClick;
			}
		}
	}

	public void ShowUI(ConfigDataGDTribulationEntryInfo p1, IFaBaoActor p2, bool p3)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show", !p3);
		m_GDfabaoConf = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(p1.FaBaoSetup);
		if (m_GDfabaoConf != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_GDfabaoConf.SlotPointItemId);
			if (configDataItemInfo != null)
			{
				m_fabaoPointIcon.SetSpriteSafely(configDataItemInfo.ItemIcon);
			}
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_GDfabaoConf.StrengthPointItemId);
			if (configDataItemInfo2 != null)
			{
				m_fabaoStrengthPointIcon.SetSpriteSafely(configDataItemInfo2.ItemIcon);
			}
			m_entryInfo = GameStaticVar.gamePlayer._0024zXd(p1.ID);
			ConfigDataFaBaoInfo configDataFaBaoInfo = p2._0024Fqd();
			m_fabaoSlotPointRemainCount.SetTextSafely(GDTribulationMainUtil.GetRemainSlotPointCount(p1.ID));
			m_fabaoStrengthPointRemainCount.SetTextSafely(GDTribulationMainUtil.GetRemainStrengthPointCount(p1.ID));
			if (!string.IsNullOrEmpty(configDataFaBaoInfo.SmallIcon))
			{
				m_fabaoIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataFaBaoInfo.SmallIcon));
				ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataFaBaoInfo.ActorSign);
				m_fabaoPropertyIcon.SetSpriteSafely(configDataActorSignInfo.SmallRectIconPath);
				m_fabaoPropertyIconBig.SetSpriteSafely(configDataActorSignInfo.SmallRectIconPath);
			}
			int p4 = GameStaticVar.gamePlayer._0024Eyd(m_entryInfo, GDTribulationFabaoStrengthType.GDTribulationFabaoStrengthType_SKillFaBaoPoint);
			m_fabaoSkillEnergyCost.SetTextSafely(p4);
			string arg = configDataFaBaoInfo.Name.Substring(0, 1);
			string arg2 = configDataFaBaoInfo.Name.Substring(1);
			m_fabaoName.SetTextSafely($"{arg}<size=74>{arg2}</size>");
			m_fabaoNameBig.SetTextSafely($"{arg}<size=74>{arg2}</size>");
			int num = m_entryInfo._0024cjb();
			m_fabaoLevel.SetTextSafely(UIUtility.GetComplexChineseNumber(num));
			m_fabaoUnlockCountState.SetToUIStateExtra((num == 0) ? "None" : "Common");
			if (m_updateTextCoroutine != null)
			{
				StopCoroutine(m_updateTextCoroutine);
			}
			if (!string.IsNullOrEmpty(GDTribulationMainUtil.GetFabaoNextFreshTime(p1.ID)))
			{
				m_updateTextCoroutine = StartCoroutine(UpdateTextCoroutine());
			}
			else
			{
				m_fabaoUpgradeAfterTime.gameObject.SetActive(value: false);
			}
			m_fabaoEffect.SetTextSafely(GDTribulationMainUtil.GetFabaoCharExtDesc(p1.ID));
			ShowModules(m_GDfabaoConf, m_entryInfo);
			ShowProps(p2);
			UpdateFaBaoPoint(p1.ID);
		}
	}

	public void UpdateFaBaoPoint(int p1)
	{
		m_fabaoSlotPointRemainCount.SetTextSafely(GDTribulationMainUtil.GetRemainSlotPointCount(p1));
		m_fabaoStrengthPointRemainCount.SetTextSafely(GDTribulationMainUtil.GetRemainStrengthPointCount(p1));
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	public void ShowModuleUnlockAnim(int p1, Action p2 = null)
	{
		m_fabaoSlotNodes.Find((GDTribulationFaBaoSlotNodeUIController gDTribulationFaBaoSlotNodeUIController) => gDTribulationFaBaoSlotNodeUIController.FaBaoId == p1)?.UpdateNodeInfo(p1, GDTribulationFaBaoUnlockState.GrowUp);
		p2?.Invoke();
	}

	public void ShowStrengthAnim(int p1, Action p2 = null)
	{
		if (p1 == 5)
		{
			m_upgradeEffect.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				if (flag && p2 != null)
				{
					p2();
				}
			});
		}
		else
		{
			m_fabaoStrengthNodes.Find((GDTribulationFaBaoStrengthNodePointUIController gDTribulationFaBaoStrengthNodePointUIController) => gDTribulationFaBaoStrengthNodePointUIController.StrengthType == (GDTribulationFabaoStrengthType)p1)?.UpdateNodeState(GDTribulationFaBaoUnlockState.GrowUp);
		}
	}

	private void ShowModules(ConfigDataGDTribulationFaBaoSetupInfo p1, GDTribulationEntryInfo p2)
	{
		for (int i = 0; i < p1.FaBaoSlotIds.Count; i++)
		{
			int num = p1.FaBaoSlotIds.get_Item(i);
			if (i < m_fabaoSlotNodes.Count)
			{
				GDTribulationFaBaoSlotNodeUIController gDTribulationFaBaoSlotNodeUIController = m_fabaoSlotNodes.get_Item(i);
				GDTribulationFaBaoUnlockState p3 = (p2.UnlockFaBaoSlotIds.Contains(num) ? GDTribulationFaBaoUnlockState.Common : GDTribulationFaBaoUnlockState.Lock);
				gDTribulationFaBaoSlotNodeUIController.UpdateNodeInfo(num, p3);
			}
		}
		for (int j = 0; j < p1.FaBaoStrengthIds.Count; j++)
		{
			int p4 = p1.FaBaoStrengthIds.get_Item(j);
			ConfigDataGDTribulationFabaoStrengthInfo configDataGDTribulationFabaoStrengthInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(p4);
			if (configDataGDTribulationFabaoStrengthInfo != null)
			{
				p2.StrengthLevelInfos.TryGetValue((int)configDataGDTribulationFabaoStrengthInfo.SType, out var value);
				if (j < m_fabaoStrengthNodes.Count)
				{
					m_fabaoStrengthNodes.get_Item(j).UpdateNodeInfo(p4, value, p1.StrengthPointItemId);
				}
			}
		}
	}

	private void ShowProps(IFaBaoActor p1)
	{
		PropertiesId[] array = new PropertiesId[5]
		{
			PropertiesId.PropertiesId_HpMax_F,
			PropertiesId.PropertiesId_Attack_F,
			PropertiesId.PropertiesId_Spirit_F,
			PropertiesId.PropertiesId_PhysicDefend_F,
			PropertiesId.PropertiesId_MagicDefend_F
		};
		int p2 = p1._0024qOC();
		for (int i = 0; i < array.Length; i++)
		{
			PropertiesId propertiesId = array[i];
			FaBaoMainPropUIController faBaoMainPropUIController = m_propList.get_Item(i);
			Fix64 p3 = p1._0024LGC(propertiesId);
			faBaoMainPropUIController.ShowProp(p2, propertiesId, p3);
		}
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationFaBao);
	}

	private void OnBackBtnClick()
	{
		if (ActionOnBackBtnClick != null)
		{
			ActionOnBackBtnClick();
		}
	}

	private void OnResetBtnClick()
	{
		if (ActionOnResetBtnClick != null)
		{
			ActionOnResetBtnClick();
		}
	}

	private void OnMainFaBaoClick()
	{
		if (ActionOnMainFaBaoClick != null)
		{
			ActionOnMainFaBaoClick();
		}
	}

	private void OnSlotNodeClick(int p1)
	{
		if (ActionOnFaBaoModuleClick != null)
		{
			ActionOnFaBaoModuleClick(p1);
		}
	}

	private void OnStrengthNodeClick(int p1)
	{
		if (ActionOnFaBaoModuleClick != null)
		{
			ActionOnFaBaoStrengthClick(p1);
		}
	}

	private void OnSlotPointBtnClick()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_GDfabaoConf.SlotPointItemId);
		if (configDataItemInfo != null && ActionOnFaBaoPointItemClick != null)
		{
			ActionOnFaBaoPointItemClick(configDataItemInfo.ItemType, configDataItemInfo.ID);
		}
	}

	private void OnStrengthPointBtnClick()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_GDfabaoConf.StrengthPointItemId);
		if (configDataItemInfo != null && ActionOnFaBaoPointItemClick != null)
		{
			ActionOnFaBaoPointItemClick(configDataItemInfo.ItemType, configDataItemInfo.ID);
		}
	}

	private IEnumerator UpdateTextCoroutine()
	{
		m_fabaoUpgradeAfterTime.gameObject.SetActive(value: true);
		int faBaoLevel = m_entryInfo._0024cjb();
		string fabaoNextFreshTime = GDTribulationMainUtil.GetFabaoNextFreshTime(m_entryInfo.Id);
		while (!string.IsNullOrEmpty(fabaoNextFreshTime))
		{
			string p = StringTableId.StringTableId_GDFabaoNextUpgradeTime.GetString() + " " + fabaoNextFreshTime;
			m_fabaoUpgradeAfterTime.SetTextSafely(p);
			yield return new WaitForSeconds(1f);
			if (m_entryInfo._0024cjb() > faBaoLevel)
			{
				ActionOnFaBaoLevelUp?.Invoke();
				faBaoLevel = m_entryInfo._0024cjb();
			}
			fabaoNextFreshTime = GDTribulationMainUtil.GetFabaoNextFreshTime(m_entryInfo.Id);
		}
		m_fabaoUpgradeAfterTime.gameObject.SetActive(value: false);
		yield return new WaitForSeconds(1f);
		m_updateTextCoroutine = null;
	}
}
