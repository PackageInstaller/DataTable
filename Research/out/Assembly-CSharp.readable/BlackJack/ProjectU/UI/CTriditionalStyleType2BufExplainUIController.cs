using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2BufExplainUIController : UIControllerBase
{
	private GameObjectPool<CTriditionalStyleType2CharBufExplainItemUIController> m_charBufPool = new GameObjectPool<CTriditionalStyleType2CharBufExplainItemUIController>();

	private GameObjectPool<BattleCTriditionalStyleBufExplainUIItemBig> m_commonBufPool = new GameObjectPool<BattleCTriditionalStyleBufExplainUIItemBig>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_styleStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBgButton;

	[AutoBind("./Detail/UpperLeftGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_commonBufScrollRect;

	[AutoBind("./Detail/UpperLeftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commonBufItemRoot;

	[AutoBind("./Detail/UpperLeftGroup/ScrollView/Viewport/Content/ItemBigGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commonBufItemObj;

	[AutoBind("./Detail/UpperLeftGroup/ScrollView (1)/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charBufItemRoot;

	[AutoBind("./Detail/UpperLeftGroup/ScrollView (1)/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charBufItemObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_commonBufPool.Setup(m_commonBufItemObj, m_commonBufItemRoot);
		m_commonBufItemObj.SetActiveSafely(p2: false);
		m_charBufPool.Setup(m_charBufItemObj, m_charBufItemRoot);
		m_charBufItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(Dictionary<int, List<int>> p1, List<int> p2)
	{
		m_charBufPool.Deactive();
		if (p1.Count > 0)
		{
			m_styleStateCtrl.SetToUIStateExtra("Normal");
			m_commonBufScrollRect.GetComponent<RectTransform>().SetHeight(405f);
			foreach (KeyValuePair<int, List<int>> item in p1)
			{
				foreach (int item2 in item.Value)
				{
					bool p3 = false;
					CTriditionalStyleType2CharBufExplainItemUIController cTriditionalStyleType2CharBufExplainItemUIController = m_charBufPool.Allocate(out p3);
					if (p3)
					{
						cTriditionalStyleType2CharBufExplainItemUIController.Init();
					}
					cTriditionalStyleType2CharBufExplainItemUIController.UpdateItem(item.Key, item2);
				}
			}
		}
		else
		{
			m_styleStateCtrl.SetToUIStateExtra("OnlyCommon");
			m_commonBufScrollRect.GetComponent<RectTransform>().SetHeight(750f);
		}
		m_commonBufScrollRect.verticalNormalizedPosition = 1f;
		int i = 0;
		for (int num = p2?.Count ?? 0; i < num; i++)
		{
			m_commonBufPool.Refresh(i, out var _).UpdateItem(p2.get_Item(i), i);
		}
		m_commonBufPool.DeactiveFrom(i);
	}
}
