using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OperateActivityUIController : UIControllerBase
{
	private OPATBtnParentNewUIController m_buttonParentCtrl;

	private OPATPanelParentUIController m_panelParentCtrl;

	private Dictionary<ulong, Transform> m_bannerPrefabs = new Dictionary<ulong, Transform>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelGorup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./SevenDayExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sdExplainBtn;

	[AutoBind("./BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_bannerImage;

	[AutoBind("./ToggleList", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_buttonParent;

	[AutoBind("./PanelGorup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_panelParent;

	public event Action<ILBOperationalActivityBase, ActivityParam> EventPanelItemClickCb;

	public event Action<ILBOperationalActivityBase> EventPanelActivityBtnClickCb;

	public event Action EventPanelExplainBtnClickCb;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buttonParentCtrl = m_buttonParent.gameObject.AddComponent<OPATBtnParentNewUIController>();
		OPATBtnParentNewUIController buttonParentCtrl = m_buttonParentCtrl;
		buttonParentCtrl.EventToggleBtnClickCb = (Action<ILBOperationalActivityBase>)Delegate.Combine(buttonParentCtrl.EventToggleBtnClickCb, new Action<ILBOperationalActivityBase>(EventToggleBtnClickCbInfo));
		m_panelParentCtrl = m_panelParent.gameObject.AddComponent<OPATPanelParentUIController>();
		m_panelParentCtrl.EventPanelItemClickCb += OnPanelItemClick;
		m_explainBtn.onClick.AddListener(OnPanelExplainBtnClick);
		m_sdExplainBtn.onClick.AddListener(OnPanelExplainBtnClick);
	}

	public void SetToShowState()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateAllInfos(List<ILBOperationalActivityBase> p1, ILBOperationalActivityBase p2)
	{
		m_buttonParentCtrl.UpdateAllInfos(p1, p2);
		if (p1 == null || p1.Count <= 0)
		{
			CloseAllPanels();
		}
	}

	public void SelectInfo(ILBOperationalActivityBase p1)
	{
		m_buttonParentCtrl.UpdateInfo(p1);
		m_buttonParentCtrl.SetSelectState(p1);
		m_panelParentCtrl.OpenInfo(p1);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_bannerImage.gameObject, 0);
		if (p1 != null && m_bannerPrefabs.ContainsKey(p1._0024Eke()))
		{
			m_bannerPrefabs.get_Item(p1._0024Eke()).gameObject.SetActiveSafely(p2: true);
		}
		else if (p1 != null && !string.IsNullOrEmpty(p1._0024Fke().Image))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(p1._0024Fke().Image);
			if (null != asset)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_bannerImage);
				m_bannerPrefabs.set_Item(p1._0024Eke(), gameObject.transform);
			}
		}
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ((p1 != null) ? ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(p1._0024eke()) : null);
		bool flag = ((configDataOperationalActivityDescription != null && p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin) ? true : false);
		m_explainBtn.SetActiveSafely(configDataOperationalActivityDescription != null && !flag);
		m_explainBtn.transform.SetAsLastSibling();
		m_sdExplainBtn.SetActiveSafely(flag);
	}

	public void UpdateInfo(ILBOperationalActivityBase p1)
	{
		p1?._0024Eke();
		m_buttonParentCtrl.UpdateInfo(p1);
		m_panelParentCtrl.UpdateInfo(p1);
	}

	public void RefreshRedPoint()
	{
		m_buttonParentCtrl.RefreshRedPoint();
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void CloseAllPanels()
	{
		m_panelParentCtrl.CloseAll();
		foreach (KeyValuePair<ulong, Transform> bannerPrefab in m_bannerPrefabs)
		{
			UnityEngine.Object.Destroy(bannerPrefab.Value.gameObject);
		}
		m_bannerPrefabs.Clear();
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_bannerImage.gameObject, 0);
		m_explainBtn.SetActiveSafely(p2: false);
	}

	private void EventToggleBtnClickCbInfo(ILBOperationalActivityBase p1)
	{
		if (EventPanelActivityBtnClickCb != null)
		{
			EventPanelActivityBtnClickCb(p1);
		}
	}

	private void OnPanelItemClick(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (EventPanelItemClickCb != null)
		{
			EventPanelItemClickCb(p1, p2);
		}
	}

	private void OnPanelExplainBtnClick()
	{
		if (EventPanelExplainBtnClickCb != null)
		{
			EventPanelExplainBtnClickCb();
		}
	}
}
