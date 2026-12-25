using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCTriditionalStyleBufBagUIController : UIControllerBase
{
	private List<CTriditionStyleBufBagPropItemUIController> m_propLst = new List<CTriditionStyleBufBagPropItemUIController>();

	private GameObjectPool<CTriditionStyleBufBagItemUIController> m_bufPool = new GameObjectPool<CTriditionStyleBufBagItemUIController>();

	private Dictionary<int, int> m_showProp = new Dictionary<int, int>();

	private List<PropertiesId> m_propIds = new List<PropertiesId>
	{
		PropertiesId.PropertiesId_HpMaxMult_S,
		PropertiesId.PropertiesId_AttackMult_S,
		PropertiesId.PropertiesId_PhysicDefendMult_S,
		PropertiesId.PropertiesId_RealCriticalRate_D,
		PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_S,
		PropertiesId.PropertiesId_SpiritMult_S,
		PropertiesId.PropertiesId_MagicDefendMult_S,
		PropertiesId.PropertiesId_CriticalRateMult_S
	};

	private int m_selectBufId;

	private List<int> m_bufIds;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn1;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn2;

	[AutoBind("./Detail/BGImages/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lev;

	[AutoBind("./Detail/BGImages/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Detail/UpperLeftGroup/BuffNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bufName;

	[AutoBind("./Detail/UpperLeftGroup/UpGroup/Weijie/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bufLv;

	[AutoBind("./Detail/UpperLeftGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bufRelateName;

	[AutoBind("./Detail/UpperLeftGroup/UpGroup/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bufRelateLv;

	[AutoBind("./Detail/UpperLeftGroup/DescScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_bufDesc;

	[AutoBind("./Detail/UpperLeftGroup/UpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemNumStateCtrl;

	[AutoBind("./Detail/UpperLeftGroup/UpGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bufDummy;

	[AutoBind("./Detail/UpperLeftGroup/UpGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bufRelateDummy;

	[AutoBind("./Detail/UpperRight/ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_bufsPanel;

	[AutoBind("./Detail/UpperRight/ItemScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_bufItem;

	[AutoBind("./Detail/DownGroup/JiaChengGroup/JiaChengItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hp;

	[AutoBind("./Detail/DownGroup/JiaChengGroup/JiaChengItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_aT;

	[AutoBind("./Detail/DownGroup/JiaChengGroup/JiaChengItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dF;

	[AutoBind("./Detail/DownGroup/JiaChengGroup/JiaChengItem3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cR;

	[AutoBind("./Detail/DownGroup/JiaChengGroup/JiaChengItem4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dP;

	[AutoBind("./Detail/DownGroup/JiaChengGroup/JiaChengItem5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mG;

	[AutoBind("./Detail/DownGroup/JiaChengGroup/JiaChengItem6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mD;

	[AutoBind("./Detail/DownGroup/JiaChengGroup/JiaChengItem7", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cRd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[8] { m_hp, m_aT, m_dF, m_cR, m_dP, m_mG, m_mD, m_cRd };
		for (int i = 0; i < array.Length; i++)
		{
			CTriditionStyleBufBagPropItemUIController item = GameObjectUtility.AddControllerToGameObject<CTriditionStyleBufBagPropItemUIController>(array[i]);
			m_propLst.Add(item);
		}
		m_bufPool.Setup(m_bufItem.gameObject, m_bufsPanel.gameObject);
		m_bufDesc.SetContentAutoData(new LinkClickAutoShowData(p1: true));
	}

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(List<int> p1)
	{
		m_bufIds = ((p1 == null) ? new List<int>() : p1);
		int num = Singleton<BattleManager>.Instance.mainBattle._0024gFd();
		m_lev.text = num.ToString();
		m_contentState.SetToUIStateExtra((p1 != null && p1.Count > 0) ? "Common" : "None");
		UpdateBufs();
		UpdateSelect();
		UpdateProp();
	}

	private void UpdateSelect()
	{
		int relateBufId = BattleCTriditionalStyleBufBagUITask.GetRelateBufId(m_bufIds, m_selectBufId);
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(m_selectBufId);
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo2 = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(relateBufId);
		int num = configDataCTriditionalStyleBufInfo?.ItemId ?? 0;
		int num2 = configDataCTriditionalStyleBufInfo2?.ItemId ?? 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(num2);
		m_bufLv.text = ((configDataCTriditionalStyleBufInfo != null) ? configDataCTriditionalStyleBufInfo.Level.ToString() : "Lv");
		m_bufName.text = ((configDataItemInfo != null) ? configDataItemInfo.ItemName : "Buff Name");
		m_bufDesc.text = ((configDataItemInfo != null) ? configDataItemInfo.ItemDesc : "Buff Desc");
		m_bufRelateLv.text = ((configDataCTriditionalStyleBufInfo2 != null) ? configDataCTriditionalStyleBufInfo2.Level.ToString() : "Lv");
		m_bufRelateName.text = ((configDataItemInfo2 != null) ? configDataItemInfo2.ItemName : "Buff Name");
		m_itemNumStateCtrl.SetToUIStateExtra((configDataCTriditionalStyleBufInfo2 != null) ? "TwoItem" : "OneItem");
		if (configDataItemInfo != null)
		{
			CommonItemIconUIController commonItemIconUIController = m_bufDummy.GetComponentInChildren<CommonItemIconUIController>();
			if (null == commonItemIconUIController)
			{
				commonItemIconUIController = UIUtility.AttachCommonItemIconCtrl(m_bufDummy.transform, p2: false, p3: false);
			}
			commonItemIconUIController.SetItemInfo(configDataItemInfo.ItemType, num, "", p4: false);
		}
		if (configDataItemInfo2 != null)
		{
			CommonItemIconUIController commonItemIconUIController2 = m_bufRelateDummy.GetComponentInChildren<CommonItemIconUIController>();
			if (null == commonItemIconUIController2)
			{
				commonItemIconUIController2 = UIUtility.AttachCommonItemIconCtrl(m_bufRelateDummy.transform, p2: false, p3: false);
			}
			commonItemIconUIController2.SetItemInfo(configDataItemInfo2.ItemType, num2, "", p4: false);
		}
	}

	private void UpdateBufs()
	{
		if (!m_bufIds.Contains(m_selectBufId) && m_bufIds.Count > 0)
		{
			m_selectBufId = m_bufIds.get_Item(0);
		}
		int i;
		for (i = 0; i < m_bufIds.Count; i++)
		{
			int p = m_bufIds.get_Item(i);
			CTriditionStyleBufBagItemUIController cTriditionStyleBufBagItemUIController = m_bufPool.Refresh(i, out var p2);
			if (p2)
			{
				cTriditionStyleBufBagItemUIController.Init(OnBufSelect);
			}
			cTriditionStyleBufBagItemUIController.UpdateItem(p);
			cTriditionStyleBufBagItemUIController.UpdateSelect(m_selectBufId);
		}
		m_bufPool.DeactiveFrom(i);
	}

	private void OnBufSelect(int p1)
	{
		m_selectBufId = p1;
		UpdateSelect();
		foreach (CTriditionStyleBufBagItemUIController item in m_bufPool.GetList())
		{
			if (item.gameObject.activeInHierarchy)
			{
				item.UpdateSelect(p1);
			}
		}
	}

	private void UpdateProp()
	{
		CalPropShow();
		for (int i = 0; i < m_propIds.Count && i < m_propLst.Count; i++)
		{
			PropertiesId propertiesId = m_propIds.get_Item(i);
			CTriditionStyleBufBagPropItemUIController cTriditionStyleBufBagPropItemUIController = m_propLst.get_Item(i);
			int p = (m_showProp.ContainsKey((int)propertiesId) ? m_showProp.get_Item((int)propertiesId) : 0);
			cTriditionStyleBufBagPropItemUIController.UpdateItem(propertiesId, p);
		}
	}

	private void CalPropShow()
	{
		m_showProp.Clear();
		foreach (int bufId in m_bufIds)
		{
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(bufId);
			if (configDataCTriditionalStyleBufInfo == null)
			{
				continue;
			}
			foreach (CommonPropertyInfo showProperties in configDataCTriditionalStyleBufInfo.ShowPropertiesList)
			{
				if (m_showProp.ContainsKey((int)showProperties.Id))
				{
					m_showProp.get_Item((int)showProperties.Id) += showProperties.Value;
				}
				else
				{
					m_showProp.Add((int)showProperties.Id, showProperties.Value);
				}
			}
		}
	}
}
