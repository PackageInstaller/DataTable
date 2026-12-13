using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class FlopGameBagUIController : UIControllerBase
{
	private List<BagItem> m_bagItems = new List<BagItem>();

	private BagItem m_curBagItem;

	private int m_showScore;

	private List<FlopGameBagItemUIController> m_itemCtrlList = new List<FlopGameBagItemUIController>();

	private List<FlopGameBagPropItemUIController> m_propLst = new List<FlopGameBagPropItemUIController>();

	private Dictionary<int, int> m_showProp = new Dictionary<int, int>();

	[AutoBind("./Detail/RightGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Detail/RightGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Detail/RightGroup/ScrollView/Viewport/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_item1;

	[AutoBind("./Detail/RightGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftGroup;

	[AutoBind("./Detail/LeftGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/LeftGroup/AlreadyHaveGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Detail/LeftGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/LeftGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/LeftGroup/FontImage_Level", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fontImage_Level;

	[AutoBind("./Detail/PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hp;

	[AutoBind("./Detail/PropertyGroup/AT", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_aT;

	[AutoBind("./Detail/PropertyGroup/DF", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dF;

	[AutoBind("./Detail/PropertyGroup/CR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cR;

	[AutoBind("./Detail/PropertyGroup/DP", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dP;

	[AutoBind("./Detail/PropertyGroup/MG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mG;

	[AutoBind("./Detail/PropertyGroup/MD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mD;

	[AutoBind("./Detail/PropertyGroup/CRD", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cRd;

	[AutoBind("./Detail/RightGroup/RecomandScore/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recommandText;

	[AutoBind("./Detail/RightGroup/RecomandScore", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_recomandScore;

	[AutoBind("./Detail/RightGroup/RecomandScore/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainButton;

	[AutoBind("./Detail/DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descPrefab;

	[AutoBind("./Detail/DescPrefab/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickArea;

	[AutoBind("./Detail/DescPrefab/Group1/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailText;

	public event Action<BagItem> EventOnItemClick;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<BagItem> _1)
	{
		m_bagItems.Clear();
		m_bagItems.AddRange(_1);
		ShowList(_1: false);
		UpdateLeftInfo();
		ShowProp();
	}

	public void CleanCache()
	{
		m_curBagItem = null;
	}

	private void ShowList(bool _1)
	{
		if (m_bagItems.Count > 0 && m_curBagItem == null)
		{
			m_curBagItem = m_bagItems.get_Item(0);
		}
		int num = 16;
		int count = m_bagItems.Count;
		int totalCount = ((count > num) ? count : num);
		m_loopScrollView.totalCount = totalCount;
		if (m_curBagItem != null && m_curBagItem != m_bagItems.get_Item(0) && m_bagItems.Count != 0)
		{
			_ = m_loopScrollView.normalizedPosition;
			m_loopScrollView.RefillCells((!_1) ? m_loopScrollView.StartItemIndex : 0, _1);
		}
		else
		{
			m_loopScrollView.RefillCells();
		}
		if ((m_curBagItem == null) | _1)
		{
			ResetScrollViewToTop();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitLoopScrollViewRect();
		GameObject[] array = new GameObject[8] { m_hp, m_aT, m_dF, m_cR, m_dP, m_mG, m_mD, m_cRd };
		for (int i = 0; i < array.Length; i++)
		{
			FlopGameBagPropItemUIController item = GameObjectUtility.AddControllerToGameObject<FlopGameBagPropItemUIController>(array[i]);
			m_propLst.Add(item);
		}
		m_recomandScore.AddClickListener(ShowScoreDesc);
		m_explainButton.AddClickListener(ShowScoreDesc);
		m_clickArea.AddClickListener(HideScoreDesc);
		m_descPrefab.SetActiveSafely(_1: false);
	}

	private void InitLoopScrollViewRect()
	{
		m_listItemPool.GetPoolInfoByName("bagItem");
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		m_item1.SetActiveSafely(_1: false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		FlopGameBagItemUIController flopGameBagItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameBagItemUIController>(_1);
		flopGameBagItemUIController.Init();
		flopGameBagItemUIController.EventOnClick = OnBagItemClick;
		flopGameBagItemUIController.RegisterItemNeedFillEvent(OnBagItemNeedFill);
		m_itemCtrlList.Add(flopGameBagItemUIController);
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		FlopGameBagItemUIController flopGameBagItemUIController = _1 as FlopGameBagItemUIController;
		if (!(flopGameBagItemUIController == null))
		{
			int itemIndex = flopGameBagItemUIController.ScrollItemCtrl.ItemIndex;
			if (itemIndex < m_bagItems.Count)
			{
				BagItem bagItem = m_bagItems.get_Item(itemIndex);
				flopGameBagItemUIController.ShowItem(bagItem);
				flopGameBagItemUIController.SetActiveSafely(_1: true);
				flopGameBagItemUIController.ShowFrame(m_curBagItem == m_bagItems.get_Item(itemIndex));
			}
			else
			{
				flopGameBagItemUIController.ShowNoItem();
			}
		}
	}

	public void ResetScrollViewToTop()
	{
		m_loopScrollView.normalizedPosition = Vector2.one;
	}

	private void OnBagItemClick(UIControllerBase _1)
	{
		FlopGameBagItemUIController flopGameBagItemUIController = _1 as FlopGameBagItemUIController;
		if (flopGameBagItemUIController == null || flopGameBagItemUIController.BagItem == null)
		{
			return;
		}
		foreach (FlopGameBagItemUIController itemCtrl in m_itemCtrlList)
		{
			itemCtrl.ShowFrame(_1: false);
		}
		flopGameBagItemUIController.ShowFrame(_1: true);
		m_curBagItem = flopGameBagItemUIController.BagItem;
		UpdateLeftInfo();
		if (EventOnItemClick != null)
		{
			EventOnItemClick(flopGameBagItemUIController.BagItem);
		}
	}

	private void UpdateLeftInfo()
	{
		if (m_curBagItem == null)
		{
			m_leftGroup.SetToUIStateExtra("None");
			m_image.SetActiveSafely(_1: false);
			return;
		}
		m_leftGroup.SetToUIStateExtra("Normal");
		m_image.SetActiveSafely(_1: true);
		m_nameText.text = ConfigDataUtils._0024MGb(m_curBagItem.ItemConfig.ItemNameStrKey);
		m_descText.text = FlopGameUtils.GetArtifactDesc(m_curBagItem.m_itemId);
		m_numText.text = m_curBagItem.m_count.ToString();
		m_image.sprite = AssetUtility.GetSprite(m_curBagItem.ItemConfig.ItemIcon);
		UIUtility.SetRareImg(m_fontImage_Level, m_curBagItem.ItemConfig.Rarity);
	}

	private void ShowProp()
	{
		CalPropShow();
		List<PropertiesId> list = new List<PropertiesId>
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
		for (int i = 0; i < m_propLst.Count; i++)
		{
			PropertiesId propertiesId = list.get_Item(i);
			int num = (m_showProp.ContainsKey((int)propertiesId) ? m_showProp.get_Item((int)propertiesId) : 0);
			m_propLst.get_Item(i).ShowItem((int)propertiesId, CharacterUtil.GetPropertyValueById((int)propertiesId, num), num);
		}
		m_recommandText.text = m_showScore.ToString();
	}

	private void CalPropShow()
	{
		m_showProp.Clear();
		m_showScore = 0;
		foreach (BagItem bagItem in m_bagItems)
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(bagItem.m_itemId);
			if (configDataTearlessGateItemInfo == null)
			{
				continue;
			}
			RepeatedField<CommonPropertyInfo> showPropertiesList = configDataTearlessGateItemInfo.ShowPropertiesList;
			m_showScore += configDataTearlessGateItemInfo.Score;
			foreach (CommonPropertyInfo item in showPropertiesList)
			{
				if (m_showProp.ContainsKey((int)item.Id))
				{
					m_showProp.get_Item((int)item.Id) += item.Value;
				}
				else
				{
					m_showProp.Add((int)item.Id, item.Value);
				}
			}
		}
	}

	private void ShowScoreDesc()
	{
		m_descPrefab.SetToUIStateExtra("Show");
		m_detailText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_TearlessGateBagTip1);
	}

	private void HideScoreDesc()
	{
		m_descPrefab.SetToUIStateExtra("Close");
	}
}
