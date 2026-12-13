using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OperationalNoticeDummyUIController : UIControllerBase
{
	private List<LBShareOperationalActivityBase> m_showList = new List<LBShareOperationalActivityBase>();

	private Dictionary<ulong, OperationalNoticeUIController> m_showedListMap = new Dictionary<ulong, OperationalNoticeUIController>();

	private int m_showIndex;

	private ulong m_showInstanceId;

	[AutoBind("./LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftBtn;

	[AutoBind("./RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightBtn;

	[AutoBind("./PanelParent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelParent;

	public event Action<ulong> EventOnShareBtnClick;

	public event Action EventOnCloseBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_leftBtn.OnClick.AddListener(OnLeftBtnClick);
		m_rightBtn.OnClick.AddListener(OnRightBtnClick);
		m_leftBtn.SetActiveSafely(_1: false);
		m_rightBtn.SetActiveSafely(_1: false);
	}

	public void UpdateNotice(List<LBShareOperationalActivityBase> _1, bool _1 = false)
	{
		m_showList.Clear();
		m_showList.AddRange(_1);
		ShowNoticeByIndex(0, _1);
	}

	private void ShowNoticeByIndex(int _1, bool _1)
	{
		if (m_showList.Count <= _1)
		{
			return;
		}
		m_showIndex = _1;
		LBShareOperationalActivityBase lBShareOperationalActivityBase = m_showList.get_Item(_1);
		m_showInstanceId = lBShareOperationalActivityBase._0024PIe();
		if (m_showedListMap.ContainsKey(m_showInstanceId))
		{
			m_showedListMap.get_Item(m_showInstanceId).UpdateView(m_showInstanceId, _1, m_showedListMap.Count >= m_showList.Count, OnNoticePanelShowEnd);
			return;
		}
		string text = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyNoticePrefab_ABS/PopUpPrefab_Template.prefab";
		RepeatedField<ActivityParam> repeatedField = ((lBShareOperationalActivityBase != null && lBShareOperationalActivityBase._0024QIe() != null) ? lBShareOperationalActivityBase._0024QIe().OperationalActivityParms : null);
		int num = ((repeatedField != null && repeatedField.Count > 0) ? repeatedField.get_Item(0).P1 : (-1));
		ConfigDataShareActivityInfo configDataShareActivityInfo = ((num >= 0) ? ConfigDataLoader.Instance.GetConfigDataShareActivityInfo(num) : null);
		GameObject asset = AssetUtility.GetAsset<GameObject>((configDataShareActivityInfo != null) ? configDataShareActivityInfo.StaticImage : text);
		if (null == asset)
		{
			asset = AssetUtility.GetAsset<GameObject>(text);
		}
		OperationalNoticeUIController operationalNoticeUIController = GameObjectUtility.AddControllerToGameObject<OperationalNoticeUIController>(GameObjectInstanteUtil.Instantiate(asset, m_panelParent.transform));
		m_showedListMap.set_Item(m_showInstanceId, operationalNoticeUIController);
		operationalNoticeUIController.SetButtonClickListener("m_bgCloseBtn", CloseBtnCb);
		operationalNoticeUIController.SetButtonClickListener("m_shareBtn", OpenShareBtnCb);
		operationalNoticeUIController.UpdateView(m_showInstanceId, _1, m_showedListMap.Count >= m_showList.Count, OnNoticePanelShowEnd);
	}

	private void OnNoticePanelShowEnd()
	{
		foreach (KeyValuePair<ulong, OperationalNoticeUIController> item in m_showedListMap)
		{
			item.Value.gameObject.SetActiveSafely(item.Key == m_showInstanceId);
		}
		UpdateLeftRightBtn();
	}

	private void OpenShareBtnCb(UIControllerBase _1)
	{
		OperationalNoticeUIController operationalNoticeUIController = _1 as OperationalNoticeUIController;
		if (!(null == operationalNoticeUIController) && EventOnShareBtnClick != null)
		{
			EventOnShareBtnClick(operationalNoticeUIController.m_instanceId);
		}
	}

	private void CloseBtnCb(UIControllerBase _1)
	{
		if (EventOnCloseBtnClick != null && m_showedListMap.Count >= m_showList.Count)
		{
			EventOnCloseBtnClick();
		}
	}

	public void OnShareCaptureStart()
	{
		m_leftBtn.SetActiveSafely(_1: false);
		m_rightBtn.SetActiveSafely(_1: false);
		if (m_showedListMap.ContainsKey(m_showInstanceId))
		{
			m_showedListMap.get_Item(m_showInstanceId).OnShareCaptureStart();
		}
	}

	public void OnShareCaptureEnd()
	{
		UpdateLeftRightBtn();
		if (m_showedListMap.ContainsKey(m_showInstanceId))
		{
			m_showedListMap.get_Item(m_showInstanceId).OnShareCaptureEnd();
		}
	}

	private void OnLeftBtnClick()
	{
		ShowNoticeByIndex(m_showIndex - 1, _1: false);
	}

	private void OnRightBtnClick()
	{
		ShowNoticeByIndex(m_showIndex + 1, _1: false);
	}

	private void UpdateLeftRightBtn()
	{
		bool flag = m_showList.Count > 1 && m_showIndex > 0;
		bool flag2 = m_showList.Count > 1 && m_showIndex < m_showList.Count - 1;
		m_leftBtn.SetActiveSafely(flag);
		m_rightBtn.SetActiveSafely(flag2);
	}
}
