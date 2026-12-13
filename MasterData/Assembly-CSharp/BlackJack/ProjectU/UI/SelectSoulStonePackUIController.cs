using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SelectSoulStonePackUIController : UIControllerBase
{
	private bool m_isPanelShow;

	private SoulStonePackViewInfo[] m_soulStonePacks;

	private int m_charId;

	private readonly SoulStoneUIController[] m_soulStoneUICtrls = new SoulStoneUIController[3];

	private readonly GameObjectPool<SoulStonePackUIController> m_soulStonePackPool = new GameObjectPool<SoulStonePackUIController>();

	private int m_selectedPackInsId = -1;

	private SoulStonePackGrowthUIController m_growthUICtrl;

	private SoulPackSetConfirmPanel m_reaffirmPanelUICtrl;

	private CharacterSelectChgType m_charSelectChangeType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_emptyStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_bgBtn;

	[AutoBind("./Detail/CarrySkillGroup/SoulStoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_inlaidSoulStoneRoot;

	[AutoBind("./Detail/SoulStoneGroup/SoulStoneScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_soulStonePackRoot;

	[AutoBind("./Detail/SoulStoneGroup/SoulStoneScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_soulStonePackTemplate;

	[AutoBind("./Detail/SoulStoneGroup/LevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_substituteBtn;

	[AutoBind("./Detail/SoulDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_soulStoneDescRoot;

	[AutoBind("./Detail/SoulDescDummy/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_descBgButton;

	[AutoBind("./Detail/FullScreenDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_fullScreenRoot;

	[AutoBind("./SuitProperties", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_soulStonePackGrowthRoot;

	private const int InlaidMaxCount = 3;

	public event Action EventOnPanelClose;

	public event Action<int, int> EventOnSelectSoulStonePackConfirm;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < 3; i++)
		{
			Transform child = m_inlaidSoulStoneRoot.GetChild(i).GetChild(1);
			m_soulStoneUICtrls[i] = GameObjectUtility.AddControllerToGameObject<SoulStoneUIController>(child.gameObject);
			m_soulStoneUICtrls[i].Init();
			int idx = i;
			m_soulStoneUICtrls[i].RegisterItemClickEvent(delegate
			{
				OnSoulStoneClick(m_soulStoneUICtrls[idx]);
			});
		}
		m_soulStonePackPool.Setup(m_soulStonePackTemplate, m_soulStonePackRoot.gameObject);
		m_bgBtn.onClick.AddListener(OnPanelClose);
		m_substituteBtn.onClick.AddListener(OnSubstituteBtnClick);
	}

	public void UpdateSelectSoulStonePackPanel(int _1, SoulItemInfo[] _1, SoulStonePackViewInfo[] _1, CharacterSelectChgType _1 = CharacterSelectChgType.Change)
	{
		m_charSelectChangeType = _1;
		m_charId = _1;
		if (!m_isPanelShow)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: false, delegate
			{
				m_isPanelShow = true;
			});
		}
		UpdateInlaidSoulStones(_1);
		if (_1.Length != 0)
		{
			Array.Sort(_1, (SoulStonePackViewInfo soulStonePackViewInfo, SoulStonePackViewInfo soulStonePackViewInfo2) => soulStonePackViewInfo.m_soulStonePackInsId - soulStonePackViewInfo2.m_soulStonePackInsId);
		}
		m_selectedPackInsId = ((m_selectedPackInsId == -1 && _1.Length != 0) ? _1[0].m_soulStonePackInsId : (-1));
		UpdateSoulStonePacks(_1, m_selectedPackInsId);
		SetSubstituteButton();
	}

	private void UpdateInlaidSoulStones(SoulItemInfo[] _1)
	{
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneUICtrls[i].UpdateSoulStoneInfo(_1[i]);
		}
	}

	private void UpdateSoulStonePacks(SoulStonePackViewInfo[] _1, int _1)
	{
		m_soulStonePacks = _1;
		m_soulStonePackPool.Deactive();
		if (_1 == null || _1.Length == 0)
		{
			m_emptyStateCtrl.SetToUIStateExtra("Empty");
			return;
		}
		m_emptyStateCtrl.SetToUIStateExtra("Normal");
		for (int i = 0; i < _1.Length; i++)
		{
			SoulStonePackUIController soulStonePackUIController = m_soulStonePackPool.Allocate(out var _2);
			if (_2)
			{
				soulStonePackUIController.EventOnSoulStonePackClick += OnSoulStonePackSelected;
				soulStonePackUIController.EventOnInspectSoulStonePack += OnInspectSoulStonePack;
				soulStonePackUIController.EventOnSoulStoneClick += OnSoulStoneClick;
			}
			bool flag = _1 == _1[i].m_soulStonePackInsId;
			soulStonePackUIController.UpdateSoulStonePackInfo(_1[i], flag);
		}
	}

	private void SetSubstituteButton()
	{
		SoulStonePackViewInfo soulStonePackViewInfo = Array.Find(m_soulStonePacks, (SoulStonePackViewInfo soulStonePackViewInfo2) => soulStonePackViewInfo2.m_soulStonePackInsId == m_selectedPackInsId);
		if (soulStonePackViewInfo != null)
		{
			m_substituteBtn.SetActiveSafely(!soulStonePackViewInfo.m_isInUse);
		}
		else
		{
			m_substituteBtn.SetActiveSafely(_1: false);
		}
	}

	private void OnSoulStonePackSelected(int _1)
	{
		m_selectedPackInsId = _1;
		SetSubstituteButton();
		foreach (SoulStonePackUIController item in m_soulStonePackPool.GetList())
		{
			item.UpdateSelectedState(m_selectedPackInsId);
		}
	}

	private void OnInspectSoulStonePack(int _1)
	{
		if (m_growthUICtrl == null)
		{
			m_growthUICtrl = GameObjectUtility.AddControllerToGameObject<SoulStonePackGrowthUIController>(m_soulStonePackGrowthRoot);
			m_growthUICtrl.SetActiveSafely(_1: false);
		}
		SoulStonePackViewInfo soulStonePackViewInfo = Array.Find(m_soulStonePacks, (SoulStonePackViewInfo soulStonePackViewInfo2) => soulStonePackViewInfo2.m_soulStonePackInsId == _1);
		m_growthUICtrl.ShowSoulStonePackGrowth(soulStonePackViewInfo.m_soulStonePackName, soulStonePackViewInfo.m_soulStones);
	}

	private void OnSoulStoneClick(SoulStoneUIController _1)
	{
		SoulItemInfo soulStoneInfo = _1.SoulStoneInfo;
		if (soulStoneInfo != null)
		{
			SoulStoneDesTask.StartTask(soulStoneInfo, _1.gameObject, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode);
		}
	}

	private void OnPanelClose()
	{
		m_selectedPackInsId = -1;
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_isPanelShow = false;
			if (EventOnPanelClose != null)
			{
				EventOnPanelClose();
			}
		});
	}

	private void OnSubstituteBtnClick()
	{
		SoulStonePackViewInfo soulStonePackViewInfo = Array.Find(m_soulStonePacks, (SoulStonePackViewInfo soulStonePackViewInfo2) => soulStonePackViewInfo2.m_soulStonePackInsId == m_selectedPackInsId);
		if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.SoulInLayWarning))
		{
			if (Array.Exists(soulStonePackViewInfo.m_hostCharIds, (int num) => num != 0 && num != m_charId))
			{
				if (m_reaffirmPanelUICtrl == null)
				{
					GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("SoulInsetTipUIPrefab"), m_fullScreenRoot, _1: false);
					m_reaffirmPanelUICtrl = GameObjectUtility.AddControllerToGameObject<SoulPackSetConfirmPanel>(gameObject);
					m_reaffirmPanelUICtrl.SetActiveSafely(_1: false);
				}
				m_reaffirmPanelUICtrl.Show(m_charId, soulStonePackViewInfo, OnSelectSoulStonePackPackConfirm);
			}
			else
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulSetTip5), OnSelectSoulStonePackPackConfirm, null);
			}
		}
		else
		{
			OnSelectSoulStonePackPackConfirm();
		}
	}

	private void OnSelectSoulStonePackPackConfirm()
	{
		SoulStonePackViewInfo soulStonePackViewInfo = Array.Find(m_soulStonePacks, (SoulStonePackViewInfo soulStonePackViewInfo2) => soulStonePackViewInfo2.m_soulStonePackInsId == m_selectedPackInsId);
		if (m_charSelectChangeType == CharacterSelectChgType.ByYourSelf)
		{
			if (EventOnSelectSoulStonePackConfirm != null)
			{
				EventOnSelectSoulStonePackConfirm(m_charId, soulStonePackViewInfo.m_soulStonePackInsId);
			}
			return;
		}
		EquipSeparatorType equipSeparatorType = BattleHelper._0024SUb();
		if (equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			SoulStonePlanEquipNetTask soulStonePlanEquipNetTask = new SoulStonePlanEquipNetTask(soulStonePackViewInfo.m_soulStonePackInsId, m_charId);
			soulStonePlanEquipNetTask.EventOnStop += (Task task) =>
			{
				SoulStonePlanEquipNetTask soulStonePlanEquipNetTask2 = task as SoulStonePlanEquipNetTask;
				if (soulStonePlanEquipNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(soulStonePlanEquipNetTask2.Result);
				}
				else if (EventOnSelectSoulStonePackConfirm != null)
				{
					EventOnSelectSoulStonePackConfirm(m_charId, soulStonePlanEquipNetTask2.m_instanceId);
				}
			};
			soulStonePlanEquipNetTask.Start();
			return;
		}
		new EquipSeparatorSoulPlanApplyReqNetTask(equipSeparatorType, m_charId, soulStonePackViewInfo.m_soulStonePackInsId).Send((EquipSeparatorSoulPlanApplyReqNetTask equipSeparatorSoulPlanApplyReqNetTask) =>
		{
			if (equipSeparatorSoulPlanApplyReqNetTask.Result == 0)
			{
				foreach (int effectCharId in equipSeparatorSoulPlanApplyReqNetTask.m_effectCharIds)
				{
					Singleton<EventManager>.Instance._0024sNb(EventID.EquipSeparatorFormationUpdateActorData, effectCharId);
				}
				if (EventOnSelectSoulStonePackConfirm != null)
				{
					EventOnSelectSoulStonePackConfirm(m_charId, equipSeparatorSoulPlanApplyReqNetTask.m_planId);
				}
			}
		});
	}
}
