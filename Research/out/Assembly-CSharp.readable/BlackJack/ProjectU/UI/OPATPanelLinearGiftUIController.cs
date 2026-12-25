using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelLinearGiftUIController : OPATPanelBaseUIController
{
	public Text m_timeTxt;

	public Transform m_content;

	public ScrollRect m_scroll;

	public OPATLinearGiftUnitUIController m_finalGiftUnitCtrl;

	private GameObjectPoolIns m_giftPool;

	protected override void OnInit()
	{
		base.OnInit();
		m_timeTxt = transform.Find("Detail/TitleText/TimeText/Text").GetComponent<Text>();
		m_content = transform.Find("Detail/ListScroll/ViewPort/List");
		m_scroll = transform.Find("Detail/ListScroll").GetComponent<ScrollRect>();
		m_finalGiftUnitCtrl = transform.Find("Detail/ListItemFinal").gameObject.AddComponent<OPATLinearGiftUnitUIController>();
		Transform child = m_content.GetChild(0);
		m_giftPool = new GameObjectPoolIns();
		m_giftPool.Setup(child.gameObject, m_content.gameObject);
		child.SetActiveSafely(p2: false);
	}

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		if (!(p1 is LBLinearGiftOperationalActivityBase lBLinearGiftOperationalActivityBase))
		{
			return;
		}
		if (null != m_timeTxt)
		{
			m_timeTxt.text = OperateActivityUIUtil.GetTimeStr(p1);
		}
		m_giftPool.Deactive();
		List<LinearGiftItem> list = lBLinearGiftOperationalActivityBase._0024ske();
		bool p2 = false;
		int num = int.MaxValue;
		for (int i = 0; i < list.Count - 1; i++)
		{
			LinearGiftItem linearGiftItem = list.get_Item(i);
			GameObject gameObject = m_giftPool.Allocate(out p2);
			if (p2)
			{
				gameObject.AddComponent<OPATLinearGiftUnitUIController>();
			}
			OPATLinearGiftUnitUIController component = gameObject.GetComponent<OPATLinearGiftUnitUIController>();
			if (p2)
			{
				component.m_onPanelItemClickCb = m_onPanelItemClickCb;
			}
			component.UpdateView(p1._0024Eke(), linearGiftItem);
			if (!linearGiftItem.HasBought && linearGiftItem.IsUnlocked && !OperateActivityUIUtil.IsGiftExpired(linearGiftItem.GiftId) && num > i)
			{
				num = i;
			}
		}
		m_finalGiftUnitCtrl.UpdateView(p1._0024Eke(), list.get_Item(list.Count - 1));
		if (m_finalGiftUnitCtrl.m_onPanelItemClickCb == null)
		{
			m_finalGiftUnitCtrl.m_onPanelItemClickCb = m_onPanelItemClickCb;
		}
		if (num < 0 || num >= list.Count - 1)
		{
			m_scroll.verticalNormalizedPosition = 1f;
			return;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_scroll.content);
		Transform child = m_content.GetChild(num + 1);
		if (!(null == child))
		{
			float num2 = 0f - child.GetComponent<RectTransform>().anchoredPosition.y;
			float y = child.GetComponent<RectTransform>().rect.size.y;
			float y2 = m_content.GetComponent<RectTransform>().rect.size.y;
			float y3 = m_scroll.GetComponent<RectTransform>().rect.size.y;
			float value = (num2 + y * 1.5f - y3) / (y2 - y3);
			value = Mathf.Clamp01(value);
			m_scroll.verticalNormalizedPosition = 1f - value;
		}
	}
}
