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

	public void UpdateAllInfos(List<ILBOperationalActivityBase> _1, ILBOperationalActivityBase _1)
	{
		m_buttonParentCtrl.UpdateAllInfos(_1, _1);
		if (_1 == null || _1.Count <= 0)
		{
			CloseAllPanels();
		}
	}

	public void SelectInfo(ILBOperationalActivityBase _1)
	{
		m_buttonParentCtrl.UpdateInfo(_1);
		m_buttonParentCtrl.SetSelectState(_1);
		m_panelParentCtrl.OpenInfo(_1);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_bannerImage.gameObject, 0);
		if (_1 != null && m_bannerPrefabs.ContainsKey(_1._0024DCe()))
		{
			m_bannerPrefabs.get_Item(_1._0024DCe()).gameObject.SetActiveSafely(_1: true);
		}
		else if (_1 != null && !string.IsNullOrEmpty(_1._0024ECe().Image))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(_1._0024ECe().Image);
			if (null != asset)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_bannerImage);
				m_bannerPrefabs.set_Item(_1._0024DCe(), gameObject.transform);
			}
		}
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ((_1 != null) ? ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(_1._0024dCe()) : null);
		bool flag = ((configDataOperationalActivityDescription != null && _1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin) ? true : false);
		m_explainBtn.SetActiveSafely(configDataOperationalActivityDescription != null && !flag);
		m_explainBtn.transform.SetAsLastSibling();
		m_sdExplainBtn.SetActiveSafely(flag);
	}

	public void UpdateInfo(ILBOperationalActivityBase _1)
	{
		_1?._0024DCe();
		m_buttonParentCtrl.UpdateInfo(_1);
		m_panelParentCtrl.UpdateInfo(_1);
	}

	public void RefreshRedPoint()
	{
		m_buttonParentCtrl.RefreshRedPoint();
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", false, true);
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
		m_explainBtn.SetActiveSafely(_1: false);
	}

	private void EventToggleBtnClickCbInfo(ILBOperationalActivityBase _1)
	{
		if (EventPanelActivityBtnClickCb != null)
		{
			EventPanelActivityBtnClickCb(_1);
		}
	}

	private void OnPanelItemClick(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (EventPanelItemClickCb != null)
		{
			EventPanelItemClickCb(_1, _1);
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
