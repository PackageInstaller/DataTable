using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CreateLifeUITask : UnchartedDailyUITask
{
	private List<UnchartedGroupInfo> m_groupInfoList;

	private int m_curSelectIndex;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CreateLifeUILayer",
			m_layerResPath = ConstDefine.m_unchartedBossResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CreateLifeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CreateLifeUIController"),
			m_ctrlName = "CreateLifeUIController"
		}
	};

	private CreateLifeUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override UnchartedDailyUIController dailyUICtrl => m_mainCtrl;

	protected override SecretsCopyType secretsType => SecretsCopyType.SecretsCopyType_CreateLife;

	public static CreateLifeUITask StartTask(UIIntent p1, ItemGetApproachData p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(CreateLifeUITask).Name);
		UnchartedDailyUITask.SetApproachData(p3, p2);
		if (!(UIManager.Instance.StartUITask(p3, p2: true) is CreateLifeUITask result))
		{
			Debug.LogError("start CreateLifeUITask error! ");
			return null;
		}
		return result;
	}

	public CreateLifeUITask(string p1)
		: base(p1)
	{
	}

	protected override void OnBindCtrl()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CreateLifeUIController;
	}

	protected override void OnClearCtrl()
	{
		m_mainCtrl = null;
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnSoulItemClicked = OnSoulItemClicked;
			m_mainCtrl.ActionOnPropertyClick = OnPropertyItemClick;
		}
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnSoulItemClicked = null;
			m_mainCtrl.ActionOnPropertyClick = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShowAnim();
		}
		CreateLifeGroupInfo p = GetCurGroupInfo() as CreateLifeGroupInfo;
		m_mainCtrl.UpdateView(m_curSelectIndex, p);
	}

	private void OnSoulItemClicked(CreateLifeSoulItemUIController p1)
	{
		SoulGroupDescUITask.StartTask(p1.id, p1.transform as RectTransform);
	}

	private void OnPropertyItemClick(int p1)
	{
		if (m_curSelectIndex != p1)
		{
			m_curSelectIndex = p1;
			UpdateView();
		}
	}

	protected override void OnStartOrSweepError(int p1)
	{
		if (BagUtilty.CheckBagOverflowWithBagType(BagType.BagType_Soul))
		{
			BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, m_currIntent, Pause);
		}
		else
		{
			base.OnStartOrSweepError(p1);
		}
	}

	protected override void OnSweepBtnClicked(UnchartedDailyGroupItemInfo p1)
	{
		int prevBagSoulCount = GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count();
		UnchartedUIUtility.SendSweepSecretsDailyCopyNetTask(p1.secretsType, p1.id, m_approachData, () =>
		{
			if (GameStaticVar.gamePlayer._0024niD<SoulItemInfo>().Count() > prevBagSoulCount)
			{
				BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
			}
		}, OnStartOrSweepError);
	}

	protected override UnchartedGroupInfo GetCurGroupInfo()
	{
		if (m_groupInfoList == null)
		{
			m_groupInfoList = Singleton<UnchartedManager>.Instance.GetGroupList(GameFunctionType.GameFunctionType_CreateLife);
		}
		if (m_curSelectIndex >= m_groupInfoList.Count)
		{
			return null;
		}
		return m_groupInfoList.get_Item(m_curSelectIndex) as CreateLifeGroupInfo;
	}
}
