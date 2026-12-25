using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillDescFormatScrollViewUIController : UIControllerBase
{
	public Action<string, string> EventOnLinkTextClick;

	protected GameObject m_formatDescItemParent;

	protected GameObject m_formatDescItemPrefab;

	private readonly List<SkillFormatInfo> m_formatDescList = new List<SkillFormatInfo>();

	private readonly GameObjectPool<SkillDescFormatItemUIController> m_formatDescItemPool = new GameObjectPool<SkillDescFormatItemUIController>();

	public void Init(GameObject p1, GameObject p2)
	{
		m_formatDescItemPrefab = p1;
		m_formatDescItemParent = p2;
		m_formatDescItemPrefab.SetActiveSafely(p2: false);
		m_formatDescItemPool.Setup(m_formatDescItemPrefab, m_formatDescItemParent);
	}

	public bool ShowFormatDesc(string p1, SkillTypeEnum p2, bool p3 = true)
	{
		CommonUtility.FormatSkillDesc(p1, p2, m_formatDescList, p3);
		return ShowFormatDesc(m_formatDescList);
	}

	public bool ShowFormatDesc(List<SkillFormatInfo> p1)
	{
		if (p1 == null || p1.Count <= 0)
		{
			Deactive();
			return false;
		}
		int num = 0;
		for (int i = 0; i < p1.Count; i++)
		{
			SkillFormatInfo skillFormatInfo = p1.get_Item(i);
			if (skillFormatInfo != null && !string.IsNullOrEmpty(skillFormatInfo.m_desc))
			{
				SkillDescFormatItemUIController skillDescFormatItemUIController = m_formatDescItemPool.Refresh(num, out var _, m_formatDescItemParent);
				if (!(skillDescFormatItemUIController == null))
				{
					skillDescFormatItemUIController.EventOnLinkTextClick = OnContentLinkTextClick;
					skillDescFormatItemUIController.UpdateView(skillFormatInfo);
					num++;
				}
			}
		}
		m_formatDescItemPool.DeactiveFrom(num);
		RectTransform rectTransform = m_formatDescItemParent.transform as RectTransform;
		if (rectTransform != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		}
		if (num <= 0)
		{
			Deactive();
			return false;
		}
		return true;
	}

	public void Deactive()
	{
		m_formatDescItemPool.Deactive();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (EventOnLinkTextClick != null)
		{
			EventOnLinkTextClick(p1, p2);
		}
	}
}
