using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ChangeCampUIController : UIControllerBase
{
	public enum eTabType
	{
		ChangeCamp,
		CampMusic
	}

	private GameObjectPool<ChangeCampUIItemController> m_itemPool = new GameObjectPool<ChangeCampUIItemController>();

	public ChangeCampUIItemController m_itemCtrl;

	private List<ConfigDataCampInfo> m_confLst = new List<ConfigDataCampInfo>();

	public eTabType m_curTabType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/MiddlePanel/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/MiddlePanel/ScrollView/Viewport/Content/SceneItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sceneItem;

	[AutoBind("./Detail/ChangeCampButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeCampTabBtn;

	[AutoBind("./Detail/ChangeMusicButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_campMusicTabBtn;

	[AutoBind("./Detail/ChangeCampButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeCampTabState;

	[AutoBind("./Detail/ChangeMusicButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_campMusicTabState;

	[AutoBind("./Detail/MiddlePanel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_campDetailPanel;

	[AutoBind("./Detail/MiddlePanel/MusicPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_musicDetailPanel;

	[AutoBind("./Detail/MiddlePanel/MusicPanel/MusicScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_musicListPanel;

	[AutoBind("./Detail/BG/LineGroup/CampSelectLine", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_campSelectLine;

	[AutoBind("./Detail/BG/LineGroup/MusicSelectLine", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_musicSelectLine;

	public event Action<ChangeCampUIItemController> EventOnClick;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(bool p1)
	{
		UpdateList();
		if (p1)
		{
			SwitchTab(m_curTabType);
		}
	}

	public void SwitchTab(eTabType p1)
	{
		m_curTabType = p1;
		bool flag = p1 == eTabType.ChangeCamp;
		m_changeCampTabState.SetToUIStateExtra(flag ? "Select" : "Unselect");
		m_campMusicTabState.SetToUIStateExtra(flag ? "Unselect" : "Select");
		m_campDetailPanel.SetActiveSafely(flag);
		m_musicDetailPanel.SetActiveSafely(!flag);
		m_campSelectLine.SetActiveSafely(flag);
		m_musicSelectLine.SetActiveSafely(!flag);
	}

	private void UpdateList()
	{
		m_itemPool.Deactive();
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		int curCampId = CommonLogicUtil.GetCurCampId();
		foreach (ConfigDataCampInfo item in m_confLst)
		{
			bool p = false;
			ChangeCampUIItemController changeCampUIItemController = m_itemPool.Allocate(out p);
			if (p)
			{
				changeCampUIItemController.EventOnClick += OnItemClick;
			}
			bool p2 = gamePlayer._0024aMD(item.ID, out var _);
			changeCampUIItemController.ShowView(item, p2);
			if (m_itemCtrl == null && item.ID == curCampId)
			{
				m_itemCtrl = changeCampUIItemController;
			}
		}
		if (m_itemCtrl != null)
		{
			m_itemCtrl.SetSelect(p1: true);
		}
	}

	private void OnItemClick(ChangeCampUIItemController p1)
	{
		if (!(m_itemCtrl != null) || !m_itemCtrl.Equals(p1))
		{
			if (m_itemCtrl != null)
			{
				m_itemCtrl.SetSelect(p1: false);
			}
			m_itemCtrl = p1;
			p1.SetSelect(p1: true);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_sceneItem.gameObject, m_content);
		m_sceneItem.SetActiveSafely(p2: false);
		foreach (KeyValuePair<int, ConfigDataCampInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCampInfo())
		{
			if (item.Value.Type == CampType.CampType_Normal && item.Value.CanChange)
			{
				m_confLst.Add(item.Value);
			}
		}
	}
}
