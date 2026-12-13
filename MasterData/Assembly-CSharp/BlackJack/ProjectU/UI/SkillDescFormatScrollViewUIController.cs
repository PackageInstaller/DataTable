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

	public void Init(GameObject _1, GameObject _1)
	{
		m_formatDescItemPrefab = _1;
		m_formatDescItemParent = _1;
		m_formatDescItemPrefab.SetActiveSafely(_1: false);
		m_formatDescItemPool.Setup(m_formatDescItemPrefab, m_formatDescItemParent);
	}

	public bool ShowFormatDesc(string _1, SkillTypeEnum _1, bool _1 = true)
	{
		CommonUtility.FormatSkillDesc(_1, _1, m_formatDescList, _1);
		return ShowFormatDesc(m_formatDescList);
	}

	public bool ShowFormatDesc(List<SkillFormatInfo> _1)
	{
		if (_1 == null || _1.Count <= 0)
		{
			Deactive();
			return false;
		}
		int num = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			SkillFormatInfo skillFormatInfo = _1.get_Item(i);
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

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnLinkTextClick != null)
		{
			EventOnLinkTextClick(_1, _1);
		}
	}
}
