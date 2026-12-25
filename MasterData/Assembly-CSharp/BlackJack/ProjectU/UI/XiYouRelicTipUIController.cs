using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRelicTipUIController : UIControllerBase
{
	public XiYouRelicTipInfoUIController m_infoCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ButtonBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_infoCtrl = GameObjectUtility.AddControllerToGameObject<XiYouRelicTipInfoUIController>(m_itemRoot);
	}

	public void UpdateInstance(XiyouRelicInfo p1, List<XiyouRelicInfo> p2)
	{
		m_infoCtrl.UpdateInstance(p1, p2);
	}

	public void UpdateConfig(int p1, List<XiyouRelicInfo> p2)
	{
		m_infoCtrl.UpdateConfig(p1, p2);
	}

	public void UpdatePos(GameObject p1)
	{
		Vector3 position = p1.transform.position;
		m_itemRoot.gameObject.transform.position = position;
		RectTransform rectTransform = gameObject.transform as RectTransform;
		RectTransform rectTransform2 = m_itemRoot.gameObject.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		if (!(rectTransform == null) && !(rectTransform2 == null))
		{
			Vector2 anchoredPosition = rectTransform2.anchoredPosition;
			anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, -1f * rectTransform.rect.width / 2f + rectTransform2.rect.width / 2f, rectTransform.rect.width / 2f - rectTransform2.rect.width / 2f);
			anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, -1f * rectTransform.rect.height / 2f, rectTransform.rect.height / 2f - rectTransform2.rect.height);
			rectTransform2.anchoredPosition = anchoredPosition;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	private RectTransform GetBgTramsform()
	{
		return gameObject.transform as RectTransform;
	}
}
