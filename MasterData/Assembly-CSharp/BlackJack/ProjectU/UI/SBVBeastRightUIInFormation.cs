using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBVBeastRightUIInFormation : UIControllerBase
{
	public HuanShouPlateUIController m_plateUI;

	public ConfigDataSBSectHuanShouCrystalPlateInfo m_plateInfo;

	public bool m_isShowBeastScroll;

	public List<SBSectHuanShouPrefabInstance> m_beastList;

	public SBSectHuanShouPrefabInstance m_selectedInstance;

	public Transform m_crystalRoot;

	public GameObject m_panItem;

	public GameObjectPool<SBVBeastScrollItemUIInFormation> m_beastItemPool;

	public int m_activeSelectBeastItemIndex;

	[AutoBind("./Main/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_panScrollView;

	[AutoBind("./Main/ScrollView/ViewPort/CharacterContent", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_panContent;

	[AutoBind("./Main/Prefabs/SkillItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panItemPrefab;

	[AutoBind("./Main/Prefabs/ProgrammeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_beastItem;

	[AutoBind("./Main/Prefabs", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabs;

	[AutoBind("./Main/Prefabs/PlateItem", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_crystalRootPrefab;

	[AutoBind("./Main/BattleAssistGroup/TargetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeBeastButton;

	[AutoBind("./Main/BattleAssistGroup/TargetButton/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_activeBeasticon;

	[AutoBind("./Main/ScrollViewOrGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scrollViewOrGroupUIState;

	[AutoBind("./Main/ScrollViewOrGroup/ProgrammeScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_beastScrollRect;

	[AutoBind("./Main/ScrollViewOrGroup/ProgrammeScrollView/Viewport/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonGroupScroll;

	[AutoBind("./Main/ScrollViewOrGroup/ProgrammeGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonGroupNoScroll;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleSBVBeastPrefab/BeastAssistUIPrefab.prefab";

	public event Action<SBVBeastScrollItemUIInFormation> EventOnBeastItemClick;

	public event Action EventOnCloseBeastDescUI;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prefabs.SetActiveSafely(p2: false);
		m_panItem.SetActiveSafely(p2: false);
		m_beastItem.SetActiveSafely(p2: false);
		m_panItem = UnityEngine.Object.Instantiate(m_panItemPrefab, m_panContent);
		m_crystalRoot = UnityEngine.Object.Instantiate(m_crystalRootPrefab, m_panContent);
		m_beastItemPool = new GameObjectPool<SBVBeastScrollItemUIInFormation>();
		m_beastItemPool.Setup(m_beastItem, gameObject);
		ShowBeastScrollView(p1: false, p2: true);
	}

	public void RefreshUI()
	{
		try
		{
			RefreshBeastList();
			RefreshActiveBeastUI();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	public void SetSelectBeastScrollItem(int p1)
	{
		foreach (SBVBeastScrollItemUIInFormation item in m_beastItemPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.SetSelect(item.m_huanShouPrefabInstance._0024mic() == p1);
			}
		}
		m_activeSelectBeastItemIndex = p1;
	}

	public UIProcess AutoSwitchBeastScrollView()
	{
		return ShowBeastScrollView(!m_isShowBeastScroll, p2: false, p3: true);
	}

	public UIProcess ShowBeastScrollView(bool p1, bool p2 = false, bool p3 = false, int p4 = -1)
	{
		m_isShowBeastScroll = p1;
		if (p1)
		{
			RefreshScrollViewState();
			SetSelectBeastScrollItem(p4);
		}
		else
		{
			CloseBeastDescUI();
		}
		bool flag = m_beastItemPool.GetList().Count > 9;
		CommonUIStateController commonUIStateController = (flag ? m_buttonGroupScroll : m_buttonGroupNoScroll);
		if (p1 & flag & p3)
		{
			m_beastScrollRect.ScrollToBottom();
		}
		if (p2)
		{
			commonUIStateController.SetToUIStateExtra(p1 ? "Show" : "Close", p2: true);
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(commonUIStateController, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void CloseBeastDescUI()
	{
		if (EventOnCloseBeastDescUI != null)
		{
			EventOnCloseBeastDescUI();
		}
	}

	private void RefreshBeastList()
	{
		m_beastList = GameStaticVar.gamePlayer._0024dEe();
		int p = GameStaticVar.gamePlayer._0024oBD();
		m_selectedInstance = SBVBeastHelper.GetPlayerHuanShouPrefabInstance(p);
		int num = 0;
		foreach (SBSectHuanShouPrefabInstance beast in m_beastList)
		{
			if (beast != null)
			{
				num++;
			}
		}
		bool p2 = num > 9;
		FillBeastScrollUI(p2);
	}

	private void FillBeastScrollUI(bool p1)
	{
		m_beastItemPool.Deactive();
		GameObject p2 = (p1 ? m_buttonGroupScroll.gameObject : m_buttonGroupNoScroll.gameObject);
		foreach (SBSectHuanShouPrefabInstance beast in m_beastList)
		{
			if (beast == null)
			{
				continue;
			}
			bool p3 = false;
			SBVBeastScrollItemUIInFormation item = m_beastItemPool.Allocate(out p3, p2);
			if (p3)
			{
				item.m_btn.OnClick.AddListener(() =>
				{
					if (EventOnBeastItemClick != null)
					{
						EventOnBeastItemClick(item);
					}
				});
			}
			item.RefreshUI(beast);
			item.SetSelect(p1: false);
		}
	}

	private void RefreshActiveBeastUI()
	{
		try
		{
			int p = ((m_plateInfo != null) ? m_plateInfo.ID : 0);
			ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_selectedInstance._0024fNe());
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
			m_activeBeasticon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
			int num = m_selectedInstance._0024gNe();
			Image component = m_panItem.transform.Find("IconImage").GetComponent<Image>();
			if (num == 0)
			{
				component.SetActiveSafely(p2: false);
			}
			else
			{
				component.SetActiveSafely(p2: true);
				m_plateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(num);
				component.sprite = AssetUtility.GetSprite(m_plateInfo.Icon);
			}
			RefreshPlateUI(p);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void RefreshPlateUI(int p1)
	{
		if (m_plateInfo != null)
		{
			if (m_plateInfo.ID != p1 && m_plateUI != null)
			{
				UnityEngine.Object.Destroy(m_plateUI.gameObject);
				m_plateUI = null;
			}
			if (m_plateUI == null)
			{
				m_plateUI = HuanShouPlateUIController.CreateItemIcon(m_crystalRoot, m_plateInfo);
			}
			SBSectHuanShouCrystalPlanInfo valueSafely = GameStaticVar.gamePlayer._0024CEe().GetValueSafely(m_selectedInstance._0024FNe());
			m_plateUI.ShowView(valueSafely, p2: false);
			m_plateUI.SetAllAddVisible(p1: false);
		}
	}

	private void RefreshScrollViewState()
	{
		bool flag = m_beastItemPool.GetList().Count > 9;
		Debug.Log("RefreshScrollViewState " + flag);
		m_scrollViewOrGroupUIState.SetToUIStateExtra(flag ? "ScrollView" : "Normal", p2: true);
	}
}
