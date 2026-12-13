using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PreviewRewardUIController : UIControllerBase
{
	private GameObjectPool<PreviewRewardItemUIController> m_itemPool = new GameObjectPool<PreviewRewardItemUIController>();

	[AutoBind("./Detail/ListItem/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummyObj;

	[AutoBind("./Detail/ListItem/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameText;

	[AutoBind("./Detail/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listItemObj;

	[AutoBind("./Detail/RewardListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentObj;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<BagItem> _1, bool _1 = false)
	{
		m_itemPool.Deactive();
		if (_1 == null)
		{
			Debug.LogError("in PreviewRewardUIController, UpdateView error!");
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			m_itemPool.Allocate(out var _).ShowView(_1.get_Item(i), _1.get_Item(i).m_count > 0, _1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_listItemObj, m_contentObj);
		m_listItemObj.SetActiveSafely(_1: false);
	}
}
