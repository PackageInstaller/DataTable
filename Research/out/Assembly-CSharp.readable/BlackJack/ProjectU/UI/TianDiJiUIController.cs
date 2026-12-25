using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TianDiJiUIController : UIControllerBase
{
	private TianDiJiItemUIController m_yiJianLuItemCtrl;

	private TianDiJiItemUIController m_xunTianJiItemCtrl;

	private TianDiJiItemUIController m_shenMoItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	[AutoBind("./Detail/BookGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yiJianLuRoot;

	[AutoBind("./Detail/BookGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_xunTianJiRoot;

	[AutoBind("./Detail/BookGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shenMoRoot;

	public event Action<TianDiCollectFunType> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_yiJianLuItemCtrl = GameObjectUtility.AddControllerToGameObject<TianDiJiItemUIController>(m_yiJianLuRoot);
		m_xunTianJiItemCtrl = GameObjectUtility.AddControllerToGameObject<TianDiJiItemUIController>(m_xunTianJiRoot);
		m_shenMoItemCtrl = GameObjectUtility.AddControllerToGameObject<TianDiJiItemUIController>(m_shenMoRoot);
		m_yiJianLuItemCtrl.EventOnButtonClick += OnItemClick;
		m_xunTianJiItemCtrl.EventOnButtonClick += OnItemClick;
		m_shenMoItemCtrl.EventOnButtonClick += OnItemClick;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		string text = (p1 ? "Show" : "Close");
		if (m_mainStateCtrl.GetUIStateDescByName(text) == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, text, p3: false, p4: true));
	}

	public void UpdatePanel()
	{
		m_yiJianLuItemCtrl.UpdateItem(TianDiCollectFunType.TianDiCollectFunType_SwordCompetition, YiJianLuHelper.HasNewChapter(), YiJianLuHelper.GetProcess(), YiJianLuHelper.HasYongBing());
		m_xunTianJiItemCtrl.UpdateItem(TianDiCollectFunType.TianDiCollectFunType_XunTianJi, XunTianJiEnterUITask.HasNewChapter(), XunTianJiEnterUITask.GetProcess(), p4: false);
		m_shenMoItemCtrl.UpdateItem(TianDiCollectFunType.TianDiCollectFunType_GodDemonStory, p2: false, ShenMoBookEntryUITask.GetProcess(), p4: false);
	}

	private void OnItemClick(TianDiCollectFunType p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(p1);
		}
	}
}
