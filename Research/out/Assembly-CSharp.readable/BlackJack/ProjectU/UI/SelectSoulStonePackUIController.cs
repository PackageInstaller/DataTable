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
			m_soulStoneUICtrls[i].RegisterItemClickEvent((UIControllerBase p1) =>
			{
				OnSoulStoneClick(m_soulStoneUICtrls[idx]);
			});
		}
		m_soulStonePackPool.Setup(m_soulStonePackTemplate, m_soulStonePackRoot.gameObject);
		m_bgBtn.onClick.AddListener(OnPanelClose);
		m_substituteBtn.onClick.AddListener(OnSubstituteBtnClick);
	}

	public void UpdateSelectSoulStonePackPanel(int p1, SoulItemInfo[] p2, SoulStonePackViewInfo[] p3, CharacterSelectChgType p4 = CharacterSelectChgType.Change)
	{
		m_charSelectChangeType = p4;
		m_charId = p1;
		if (!m_isPanelShow)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false, (bool flag) =>
			{
				m_isPanelShow = true;
			});
		}
		UpdateInlaidSoulStones(p2);
		if (p3.Length != 0)
		{
			Array.Sort(p3, (SoulStonePackViewInfo soulStonePackViewInfo, SoulStonePackViewInfo soulStonePackViewInfo2) => soulStonePackViewInfo.m_soulStonePackInsId - soulStonePackViewInfo2.m_soulStonePackInsId);
		}
		m_selectedPackInsId = ((m_selectedPackInsId == -1 && p3.Length != 0) ? p3[0].m_soulStonePackInsId : (-1));
		UpdateSoulStonePacks(p3, m_selectedPackInsId);
		SetSubstituteButton();
	}

	private void UpdateInlaidSoulStones(SoulItemInfo[] p1)
	{
		for (int i = 0; i < 3; i++)
		{
			m_soulStoneUICtrls[i].UpdateSoulStoneInfo(p1[i]);
		}
	}

	private void UpdateSoulStonePacks(SoulStonePackViewInfo[] p1, int p2)
	{
		m_soulStonePacks = p1;
		m_soulStonePackPool.Deactive();
		if (p1 == null || p1.Length == 0)
		{
			m_emptyStateCtrl.SetToUIStateExtra("Empty");
			return;
		}
		m_emptyStateCtrl.SetToUIStateExtra("Normal");
		for (int i = 0; i < p1.Length; i++)
		{
			SoulStonePackUIController soulStonePackUIController = m_soulStonePackPool.Allocate(out var p3);
			if (p3)
			{
				soulStonePackUIController.EventOnSoulStonePackClick += OnSoulStonePackSelected;
				soulStonePackUIController.EventOnInspectSoulStonePack += OnInspectSoulStonePack;
				soulStonePackUIController.EventOnSoulStoneClick += OnSoulStoneClick;
			}
			bool p4 = p2 == p1[i].m_soulStonePackInsId;
			soulStonePackUIController.UpdateSoulStonePackInfo(p1[i], p4);
		}
	}

	private void SetSubstituteButton()
	{
		SoulStonePackViewInfo soulStonePackViewInfo = Array.Find(m_soulStonePacks, (SoulStonePackViewInfo p1) => p1.m_soulStonePackInsId == m_selectedPackInsId);
		if (soulStonePackViewInfo != null)
		{
			m_substituteBtn.SetActiveSafely(!soulStonePackViewInfo.m_isInUse);
		}
		else
		{
			m_substituteBtn.SetActiveSafely(p2: false);
		}
	}

	private void OnSoulStonePackSelected(int p1)
	{
		m_selectedPackInsId = p1;
		SetSubstituteButton();
		foreach (SoulStonePackUIController item in m_soulStonePackPool.GetList())
		{
			item.UpdateSelectedState(m_selectedPackInsId);
		}
	}

	private void OnInspectSoulStonePack(int p1)
	{
		if (m_growthUICtrl == null)
		{
			m_growthUICtrl = GameObjectUtility.AddControllerToGameObject<SoulStonePackGrowthUIController>(m_soulStonePackGrowthRoot);
			m_growthUICtrl.SetActiveSafely(p2: false);
		}
		SoulStonePackViewInfo soulStonePackViewInfo = Array.Find(m_soulStonePacks, (SoulStonePackViewInfo soulStonePackViewInfo2) => soulStonePackViewInfo2.m_soulStonePackInsId == p1);
		m_growthUICtrl.ShowSoulStonePackGrowth(soulStonePackViewInfo.m_soulStonePackName, soulStonePackViewInfo.m_soulStones);
	}

	private void OnSoulStoneClick(SoulStoneUIController p1)
	{
		SoulItemInfo soulStoneInfo = p1.SoulStoneInfo;
		if (soulStoneInfo != null)
		{
			SoulStoneDesTask.StartTask(soulStoneInfo, p1.gameObject, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode);
		}
	}

	private void OnPanelClose()
	{
		m_selectedPackInsId = -1;
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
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
					GameObject p = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("SoulInsetTipUIPrefab"), m_fullScreenRoot, p3: false);
					m_reaffirmPanelUICtrl = GameObjectUtility.AddControllerToGameObject<SoulPackSetConfirmPanel>(p);
					m_reaffirmPanelUICtrl.SetActiveSafely(p2: false);
				}
				m_reaffirmPanelUICtrl.Show(m_charId, soulStonePackViewInfo, OnSelectSoulStonePackPackConfirm);
			}
			else
			{
				MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulSetTip5), OnSelectSoulStonePackPackConfirm, null);
			}
		}
		else
		{
			OnSelectSoulStonePackPackConfirm();
		}
	}

	private void OnSelectSoulStonePackPackConfirm()
	{
		SoulStonePackViewInfo soulStonePackViewInfo = Array.Find(m_soulStonePacks, (SoulStonePackViewInfo p1) => p1.m_soulStonePackInsId == m_selectedPackInsId);
		if (m_charSelectChangeType == CharacterSelectChgType.ByYourSelf)
		{
			if (EventOnSelectSoulStonePackConfirm != null)
			{
				EventOnSelectSoulStonePackConfirm(m_charId, soulStonePackViewInfo.m_soulStonePackInsId);
			}
			return;
		}
		EquipSeparatorType equipSeparatorType = BattleHelper._0024EVb();
		if (equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			SoulStonePlanEquipNetTask soulStonePlanEquipNetTask = new SoulStonePlanEquipNetTask(soulStonePackViewInfo.m_soulStonePackInsId, m_charId);
			soulStonePlanEquipNetTask.EventOnStop += (Task p1) =>
			{
				SoulStonePlanEquipNetTask soulStonePlanEquipNetTask2 = p1 as SoulStonePlanEquipNetTask;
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
		new EquipSeparatorSoulPlanApplyReqNetTask(equipSeparatorType, m_charId, soulStonePackViewInfo.m_soulStonePackInsId).Send((EquipSeparatorSoulPlanApplyReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				foreach (int effectCharId in p1.m_effectCharIds)
				{
					Singleton<EventManager>.Instance._0024BOb(EventID.EquipSeparatorFormationUpdateActorData, effectCharId);
				}
				if (EventOnSelectSoulStonePackConfirm != null)
				{
					EventOnSelectSoulStonePackConfirm(m_charId, p1.m_planId);
				}
			}
		});
	}
}
