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
		m_prefabs.SetActiveSafely(_1: false);
		m_panItem.SetActiveSafely(_1: false);
		m_beastItem.SetActiveSafely(_1: false);
		m_panItem = UnityEngine.Object.Instantiate(m_panItemPrefab, m_panContent);
		m_crystalRoot = UnityEngine.Object.Instantiate(m_crystalRootPrefab, m_panContent);
		m_beastItemPool = new GameObjectPool<SBVBeastScrollItemUIInFormation>();
		m_beastItemPool.Setup(m_beastItem, gameObject);
		ShowBeastScrollView(false, true);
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

	public void SetSelectBeastScrollItem(int _1)
	{
		foreach (SBVBeastScrollItemUIInFormation item in m_beastItemPool.GetList())
		{
			if (item.gameObject.activeSelf)
			{
				item.SetSelect(item.m_huanShouPrefabInstance._0024YEc() == _1);
			}
		}
		m_activeSelectBeastItemIndex = _1;
	}

	public UIProcess AutoSwitchBeastScrollView()
	{
		return ShowBeastScrollView(!m_isShowBeastScroll, false, true);
	}

	public UIProcess ShowBeastScrollView(bool _1, bool _1 = false, bool _1 = false, int _1 = -1)
	{
		m_isShowBeastScroll = _1;
		if (_1)
		{
			RefreshScrollViewState();
			SetSelectBeastScrollItem(_1);
		}
		else
		{
			CloseBeastDescUI();
		}
		bool flag = m_beastItemPool.GetList().Count > 9;
		CommonUIStateController commonUIStateController = (flag ? m_buttonGroupScroll : m_buttonGroupNoScroll);
		if (_1 & flag & _1)
		{
			m_beastScrollRect.ScrollToBottom();
		}
		if (_1)
		{
			commonUIStateController.SetToUIStateExtra(_1 ? "Show" : "Close", true);
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(commonUIStateController, _1 ? "Show" : "Close");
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
		m_beastList = GameStaticVar.gamePlayer._0024WXD();
		int num = GameStaticVar.gamePlayer._0024cwd();
		m_selectedInstance = SBVBeastHelper.GetPlayerHuanShouPrefabInstance(num);
		int num2 = 0;
		foreach (SBSectHuanShouPrefabInstance beast in m_beastList)
		{
			if (beast != null)
			{
				num2++;
			}
		}
		bool flag = num2 > 9;
		FillBeastScrollUI(flag);
	}

	private void FillBeastScrollUI(bool _1)
	{
		m_beastItemPool.Deactive();
		GameObject gameObject = (_1 ? m_buttonGroupScroll.gameObject : m_buttonGroupNoScroll.gameObject);
		foreach (SBSectHuanShouPrefabInstance beast in m_beastList)
		{
			if (beast == null)
			{
				continue;
			}
			bool _2 = false;
			SBVBeastScrollItemUIInFormation item = m_beastItemPool.Allocate(out _2, gameObject);
			if (_2)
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
			item.SetSelect(_1: false);
		}
	}

	private void RefreshActiveBeastUI()
	{
		try
		{
			int num = ((m_plateInfo != null) ? m_plateInfo.ID : 0);
			ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(m_selectedInstance._0024ege());
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
			m_activeBeasticon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
			int num2 = m_selectedInstance._0024fge();
			Image component = m_panItem.transform.Find("IconImage").GetComponent<Image>();
			if (num2 == 0)
			{
				component.SetActiveSafely(_1: false);
			}
			else
			{
				component.SetActiveSafely(_1: true);
				m_plateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(num2);
				component.sprite = AssetUtility.GetSprite(m_plateInfo.Icon);
			}
			RefreshPlateUI(num);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void RefreshPlateUI(int _1)
	{
		if (m_plateInfo != null)
		{
			if (m_plateInfo.ID != _1 && m_plateUI != null)
			{
				UnityEngine.Object.Destroy(m_plateUI.gameObject);
				m_plateUI = null;
			}
			if (m_plateUI == null)
			{
				m_plateUI = HuanShouPlateUIController.CreateItemIcon(m_crystalRoot, m_plateInfo);
			}
			SBSectHuanShouCrystalPlanInfo valueSafely = GameStaticVar.gamePlayer._0024wXD().GetValueSafely(m_selectedInstance._0024Ege());
			m_plateUI.ShowView(valueSafely, _1: false);
			m_plateUI.SetAllAddVisible(_1: false);
		}
	}

	private void RefreshScrollViewState()
	{
		bool flag = m_beastItemPool.GetList().Count > 9;
		Debug.Log("RefreshScrollViewState " + flag);
		m_scrollViewOrGroupUIState.SetToUIStateExtra(flag ? "ScrollView" : "Normal", true);
	}
}
