using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectMemberListUITask(string p1) : UITask(typeof(SBSectMemberListUITask).Name)
{
	private SBSectMemberListUIController m_mainCtrl;

	private SceneLayerBase m_otherMemberListLayer;

	private SBSectHeroListUIController m_otherMemberListCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "SBSectMemberListUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastPassSkillPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SBSectHeroListUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastAvailableApprenticePanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectMemberListUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectMemberListUIController"),
			m_ctrlName = "SBSectMemberListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectHeroListUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectHeroListUIController"),
			m_ctrlName = "SBSectHeroListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(SBSectMemberListUITask).Name);
		UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as SBSectMemberListUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_otherMemberButton", OnClickShowOtherMember);
			m_mainCtrl.EventOnClose += OnClickClose;
			m_mainCtrl.EventOnShowCharacterDetail += OnShowCharacterDetail;
		}
		m_otherMemberListLayer = m_layerArray[1];
		m_otherMemberListCtrl = m_uiCtrlArray[1] as SBSectHeroListUIController;
		if (m_otherMemberListCtrl != null)
		{
			m_otherMemberListCtrl.SetButtonClickListener("m_closeButton", OnClickCloseOtherMember);
			m_otherMemberListCtrl.EventOnShowCharacterDetail += OnShowCharacterDetail;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		GameStaticVar.gamePlayer._0024hEe();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(flag);
	}

	private void OnShowCharacterDetail(int p1)
	{
		SBSectHeroDetailUITask.StartUITask(p1, m_currIntent);
	}

	private void OnClickClose()
	{
		SBSectHomeUIUtil.ClearMemberListRedMark();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnClickShowOtherMember(UIControllerBase p1)
	{
		if (m_otherMemberListLayer != null && m_otherMemberListLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_otherMemberListLayer);
		}
		m_otherMemberListCtrl.UpdateView(p1: true);
		PlayUIProcess(m_otherMemberListCtrl.CreateUIProcess(p1: true));
	}

	private void OnClickCloseOtherMember(UIControllerBase p1)
	{
		PlayUIProcess(m_otherMemberListCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_otherMemberListLayer != null && m_otherMemberListLayer.State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(m_otherMemberListLayer);
			}
		});
	}
}
