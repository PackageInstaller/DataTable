using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XunTianJiEnterUIController : UIControllerBase
{
	private GameObjectPool<XunTianJiEnterItemUIController> m_itemPool = new GameObjectPool<XunTianJiEnterItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ChapterRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ChapterItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemObj;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public event Action<int> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<XunTianJiEnterItemUIController>(m_itemObj);
		m_itemPool.Setup(m_itemObj, m_itemRoot);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		string text = (_1 ? "Show" : "Close");
		if (m_mainStateCtrl.GetUIStateDescByName(text) == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, text, false, true));
	}

	public void UpdatePanel()
	{
		m_itemPool.Deactive();
		foreach (int key in ConfigDataLoader.Instance.GetAllConfigDataTianDiCollectXunTianJiInfo().Keys)
		{
			bool  = false;
			XunTianJiEnterItemUIController xunTianJiEnterItemUIController = m_itemPool.Allocate(out );
			if ()
			{
				xunTianJiEnterItemUIController.Init(OnItemClick);
			}
			xunTianJiEnterItemUIController.UpdateItem(key);
		}
	}

	private void OnItemClick(int _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
	}
}
