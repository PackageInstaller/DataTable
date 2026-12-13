using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterWeaponUseFaBaoUIController : UIControllerBase
{
	public class FaBaoUIData
	{
		public int fabaoId;

		public FaBaoActor fabaoActor;

		public ConfigDataFaBaoInfo fabaoCfg;
	}

	public static int s_selectedFaBaoId;

	public static int s_selectedFaBaoSlotIndex;

	private StaticActor m_sActor;

	private CharacterDetailDataType m_charType;

	private FaBaoActor m_currCharUsingFaBaoActor;

	private int m_currCharUsingFaBaoSlotId;

	public CharacterWeaponFaBaoTipUIController m_fabaoTipCtrl;

	private List<FaBaoUIData> m_fabaoDatas = new List<FaBaoUIData>();

	private List<string> m_currBuffDesc = new List<string>();

	private List<CharacterWeaponFaBaoBuffItemUIController> m_buffCtrls = new List<CharacterWeaponFaBaoBuffItemUIController>(4);

	private List<CharacterWeaponFaBaoBuffItemUIController> m_buffCtrls2 = new List<CharacterWeaponFaBaoBuffItemUIController>(4);

	private List<CharacterWeaponFaBaoItemUIController> m_fabaoItemCtrls = new List<CharacterWeaponFaBaoItemUIController>();

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Margin/Detail/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightBgBtn;

	[AutoBind("./TipPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipPanel;

	[AutoBind("./TipPanel/BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipPanelBgBtn;

	[AutoBind("./Margin/Detail/Part1/PatternImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleFabao;

	[AutoBind("./Margin/Detail/Part1/PatternImage/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleBingRen;

	[AutoBind("./Margin/Detail/Part1/UnCarryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unuseBtn;

	[AutoBind("./Margin/Detail/Part1/Detail/ScrollGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fabaoIconGroupStateCtrl;

	[AutoBind("./Margin/Detail/Part1/Detail/ScrollGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fabaoImg;

	[AutoBind("./Margin/Detail/Part1/Detail/ScrollGroup/ScrollRect1", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_buffListView;

	[AutoBind("./Margin/Detail/Part1/Detail/ScrollGroup/ScrollRect1/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffListViewContent;

	[AutoBind("./Margin/Detail/Part1/Detail/ScrollGroup/ScrollRect1/ViewPort/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffItemPrefab;

	[AutoBind("./Margin/Detail/Part1/Detail/ScrollGroup/ScrollRect2", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_buffListView2;

	[AutoBind("./Margin/Detail/Part1/Detail/ScrollGroup/ScrollRect2/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffListViewContent2;

	[AutoBind("./Margin/Detail/Part1/Detail/ScrollGroup/ScrollRect2/ViewPort/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffItemPrefab2;

	[AutoBind("./Margin/Detail/ListPanel/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_fabaoListView;

	[AutoBind("./Margin/Detail/ListPanel/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	[AutoBind("./Margin/Detail/ListPanel/ListScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fabaoItemPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_unuseBtn", OnUnuseBtnClick);
		SetButtonClickListener("m_rightBgBtn", OnRightBgBtnClick);
		SetButtonClickListener("m_tipPanelBgBtn", OnRightBgBtnClick);
		m_buffItemPrefab.SetActiveSafely(_1: false);
		m_buffItemPrefab2.SetActiveSafely(_1: false);
		m_fabaoItemCtrls.Clear();
		m_objPool.EventOnPoolObjectCreated += OnFaBaoItemCreate;
		m_objPool.CreatePools();
		m_fabaoItemPrefab.SetActiveSafely(_1: false);
		m_fabaoTipCtrl = GameObjectUtility.AddControllerToGameObject<CharacterWeaponFaBaoTipUIController>(m_tipPanel);
		CharacterWeaponFaBaoTipUIController fabaoTipCtrl = m_fabaoTipCtrl;
		fabaoTipCtrl.EventOnCharUseFaBao = (Action<int, FaBaoActor, int>)Delegate.Combine(fabaoTipCtrl.EventOnCharUseFaBao, new Action<int, FaBaoActor, int>(OnEventUseFaBao));
		CharacterWeaponFaBaoTipUIController fabaoTipCtrl2 = m_fabaoTipCtrl;
		fabaoTipCtrl2.EventOnCharUnuseFaBao = (Action<int, FaBaoActor, int>)Delegate.Combine(fabaoTipCtrl2.EventOnCharUnuseFaBao, new Action<int, FaBaoActor, int>(OnEventUnuseFaBao));
		m_tipPanel.SetActiveSafely(_1: false);
		m_tipPanelBgBtn.SetActiveSafely(_1: true);
	}

	public override void Clear()
	{
		base.Clear();
		for (int i = 0; i < m_fabaoItemCtrls.Count; i++)
		{
			if (m_fabaoItemCtrls.get_Item(i) != null)
			{
				m_fabaoItemCtrls.get_Item(i).Clear();
			}
		}
		m_fabaoItemCtrls.Clear();
		m_fabaoDatas.Clear();
		if ((bool)m_fabaoTipCtrl)
		{
			m_fabaoTipCtrl.Clear();
		}
		m_sActor = null;
		m_currCharUsingFaBaoActor = null;
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(StaticActor _1, bool _1 = true, CharacterDetailDataType _1 = CharacterDetailDataType.Normal)
	{
		m_sActor = _1;
		m_charType = _1;
		UpdateFaBaoDatas();
		UpdateBuffData();
		RefreshBuffInfo();
		RefreshFaBaoListView(_1);
	}

	public void ShowFaBaoTip(FaBaoActor _1, int _1, int _1 = 0)
	{
		m_fabaoTipCtrl.m_rootStateCtrl.SetToUIStateExtra("Show", false, false);
		m_fabaoTipCtrl.RefreshView(_1, _1, _1, m_charType);
	}

	public void CloseFaBaoTip()
	{
		if (m_fabaoTipCtrl.gameObject.activeSelf)
		{
			m_fabaoTipCtrl.m_rootStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				m_fabaoTipCtrl.gameObject.SetActiveSafely(_1: false);
			});
		}
	}

	public void SetSelectFaBaoSlot(int _1, int _1)
	{
		s_selectedFaBaoId = _1;
		s_selectedFaBaoSlotIndex = _1;
		OnEventRefreshSelect();
	}

	private void RefreshBuffInfo()
	{
		bool flag = m_currCharUsingFaBaoActor != null;
		m_titleBingRen.SetActiveSafely(!flag);
		m_titleFabao.SetActiveSafely(flag);
		m_unuseBtn.SetActiveSafely(flag);
		m_fabaoIconGroupStateCtrl.SetToUIStateExtra(flag ? "Icon" : "NoneIcon", true, false);
		if (flag)
		{
			FaBaoUtility.SetFaBaoSmallIcon(m_fabaoImg, m_currCharUsingFaBaoActor._0024RNC());
		}
		if (flag)
		{
			int i;
			for (i = 0; i < m_currBuffDesc.Count; i++)
			{
				CharacterWeaponFaBaoBuffItemUIController orCreateBuffItem = GetOrCreateBuffItem(i);
				orCreateBuffItem.SetActiveSafely(_1: true);
				orCreateBuffItem.Refresh(m_currBuffDesc.get_Item(i));
			}
			for (; i < m_buffCtrls.Count; i++)
			{
				m_buffCtrls.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		else
		{
			int j;
			for (j = 0; j < m_currBuffDesc.Count; j++)
			{
				CharacterWeaponFaBaoBuffItemUIController orCreateBuffItem2 = GetOrCreateBuffItem2(j);
				orCreateBuffItem2.SetActiveSafely(_1: true);
				orCreateBuffItem2.Refresh(m_currBuffDesc.get_Item(j));
			}
			for (; j < m_buffCtrls2.Count; j++)
			{
				m_buffCtrls2.get_Item(j).SetActiveSafely(_1: false);
			}
		}
	}

	private void RefreshFaBaoListView(bool _1 = true)
	{
		m_fabaoListView.totalCount = m_fabaoDatas.Count;
		m_fabaoListView.RefillCells((!_1) ? m_fabaoListView.StartItemIndex : 0, _1);
	}

	private void OnFaBaoItemCreate(string _1, GameObject _1)
	{
		CharacterWeaponFaBaoItemUIController characterWeaponFaBaoItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterWeaponFaBaoItemUIController>(_1);
		characterWeaponFaBaoItemUIController.EventOnItemUpdate = (Action<CharacterWeaponFaBaoItemUIController>)Delegate.Combine(characterWeaponFaBaoItemUIController.EventOnItemUpdate, new Action<CharacterWeaponFaBaoItemUIController>(OnHeroItemUpdate));
		characterWeaponFaBaoItemUIController.EventOnRefreshSelectSlot = (Action)Delegate.Combine(characterWeaponFaBaoItemUIController.EventOnRefreshSelectSlot, new Action(OnEventRefreshSelect));
		characterWeaponFaBaoItemUIController.EventOnShowFaBaoTip = (Action<FaBaoActor, int>)Delegate.Combine(characterWeaponFaBaoItemUIController.EventOnShowFaBaoTip, new Action<FaBaoActor, int>(OnEventShowFaBaoTip));
		characterWeaponFaBaoItemUIController.EventOnCharUnuseFaBao = (Action<int, FaBaoActor, int>)Delegate.Combine(characterWeaponFaBaoItemUIController.EventOnCharUnuseFaBao, new Action<int, FaBaoActor, int>(OnEventUnuseFaBao));
		m_fabaoItemCtrls.Add(characterWeaponFaBaoItemUIController);
	}

	private void OnHeroItemUpdate(CharacterWeaponFaBaoItemUIController _1)
	{
		if ((bool)_1)
		{
			_1.Refresh(m_fabaoDatas.GetValueSafely(_1.ItemIndex), m_sActor);
		}
	}

	private void OnUnuseBtnClick(UIControllerBase _1)
	{
		if (m_sActor != null)
		{
			OnEventUnuseFaBao(m_sActor._0024MIC(), m_currCharUsingFaBaoActor, m_currCharUsingFaBaoSlotId);
		}
	}

	private void OnEventRefreshSelect()
	{
		for (int i = 0; i < m_fabaoItemCtrls.Count; i++)
		{
			if (m_fabaoItemCtrls.get_Item(i) != null)
			{
				m_fabaoItemCtrls.get_Item(i).RefreshSelectSlot();
			}
		}
	}

	private void OnEventUseFaBao(int _1, FaBaoActor _1, int _1)
	{
		if (_1 == null || _1 <= 0)
		{
			return;
		}
		StaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(m_charType, _1) as StaticActor;
		if (!FaBaoUtility.IsFaBaoFuMoForCareerOk(_1._0024RNC(), staticActor))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FaBaoFuMoWrongCareer));
			return;
		}
		Action<bool> netOK = (bool flag) =>
		{
			if (flag)
			{
				CloseFaBaoTip();
				RefreshView(m_sActor, _1: false, m_charType);
				Singleton<EventManager>.Instance._0024vNb(EventID.FaBao_WeaponFuMoChanged);
			}
		};
		if (m_charType != CharacterDetailDataType.EquipSeparator)
		{
			new FaBaoEnchantCharNetTask(_1._0024RNC(), _1, _1).Send((FaBaoEnchantCharNetTask faBaoEnchantCharNetTask) =>
			{
				netOK(faBaoEnchantCharNetTask.Result == 0);
			});
		}
		else
		{
			EquipSeparatorWrapper.SendEquipFabaoMsg(_1, _1._0024RNC(), _1, _1: true, netOK);
		}
	}

	private void OnEventUnuseFaBao(int _1, FaBaoActor _1, int _1)
	{
		if (_1 == null || _1 <= 0)
		{
			return;
		}
		Action<bool> netOK = (bool flag) =>
		{
			if (flag)
			{
				CloseFaBaoTip();
				RefreshView(m_sActor, _1: false, m_charType);
				Singleton<EventManager>.Instance._0024vNb(EventID.FaBao_WeaponFuMoChanged);
			}
		};
		Action action = () =>
		{
			if (m_charType != CharacterDetailDataType.EquipSeparator)
			{
				new FaBaoEnchantCharNetTask(_1._0024RNC(), _1, 0).Send((FaBaoEnchantCharNetTask faBaoEnchantCharNetTask) =>
				{
					netOK(faBaoEnchantCharNetTask.Result == 0);
				});
			}
			else
			{
				EquipSeparatorWrapper.SendEquipFabaoMsg(GameStaticVar.gamePlayer._0024NVd(Singleton<EquipSeparatorDataManager>.Instance.GetEquipSeparatorType(), _1._0024RNC(), _1), _1._0024RNC(), _1, _1: false, netOK);
			}
		};
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FaBaoFuMoConfirmUnuseFaBao), action, null);
	}

	private void OnEventShowFaBaoTip(FaBaoActor _1, int _1)
	{
		ShowFaBaoTip(_1, (m_sActor != null) ? m_sActor._0024MIC() : 0, _1);
	}

	private void OnRightBgBtnClick(UIControllerBase _1)
	{
		CloseFaBaoTip();
	}

	private CharacterWeaponFaBaoBuffItemUIController GetOrCreateBuffItem(int _1)
	{
		if (_1 < m_buffCtrls.Count)
		{
			return m_buffCtrls.get_Item(_1);
		}
		CharacterWeaponFaBaoBuffItemUIController characterWeaponFaBaoBuffItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterWeaponFaBaoBuffItemUIController>(GameObjectInstanteUtil.Instantiate(m_buffItemPrefab, m_buffListViewContent.transform));
		characterWeaponFaBaoBuffItemUIController.Init();
		m_buffCtrls.Add(characterWeaponFaBaoBuffItemUIController);
		return characterWeaponFaBaoBuffItemUIController;
	}

	private CharacterWeaponFaBaoBuffItemUIController GetOrCreateBuffItem2(int _1)
	{
		if (_1 < m_buffCtrls2.Count)
		{
			return m_buffCtrls2.get_Item(_1);
		}
		CharacterWeaponFaBaoBuffItemUIController characterWeaponFaBaoBuffItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterWeaponFaBaoBuffItemUIController>(GameObjectInstanteUtil.Instantiate(m_buffItemPrefab2, m_buffListViewContent2.transform));
		characterWeaponFaBaoBuffItemUIController.Init();
		m_buffCtrls2.Add(characterWeaponFaBaoBuffItemUIController);
		return characterWeaponFaBaoBuffItemUIController;
	}

	private void UpdateBuffData()
	{
		if (m_sActor == null)
		{
			m_currCharUsingFaBaoActor = null;
			m_currCharUsingFaBaoSlotId = 0;
			m_currBuffDesc.Clear();
			return;
		}
		int charWeaponUsingFaBao = CustomizedCharacterUIUtility.GetCharWeaponUsingFaBao(m_charType, m_sActor._0024MIC(), out m_currCharUsingFaBaoSlotId);
		if (charWeaponUsingFaBao > 0)
		{
			m_currCharUsingFaBaoActor = GameStaticVar.gamePlayer._0024WsD(charWeaponUsingFaBao) as FaBaoActor;
			FaBaoUtility.GetFaBaoFuMoCharWeaponBuffDatas(charWeaponUsingFaBao, m_currBuffDesc);
		}
		else
		{
			m_currCharUsingFaBaoActor = null;
			FaBaoUtility.GetCharWeaponOriginalBuffDescribes(m_sActor, m_currBuffDesc);
		}
	}

	private void UpdateFaBaoDatas()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		m_fabaoDatas.Clear();
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo())
		{
			FaBaoActor faBaoActor = gamePlayer._0024WsD(item.Key) as FaBaoActor;
			if (!FaBaoUtility.IsFaBaoFuMoSlotsAllLocked(faBaoActor))
			{
				FaBaoUIData faBaoUIData = new FaBaoUIData();
				faBaoUIData.fabaoId = item.Key;
				faBaoUIData.fabaoCfg = item.Value;
				faBaoUIData.fabaoActor = faBaoActor;
				m_fabaoDatas.Add(faBaoUIData);
			}
		}
		s_selectedFaBaoId = 0;
		s_selectedFaBaoSlotIndex = -1;
	}
}
