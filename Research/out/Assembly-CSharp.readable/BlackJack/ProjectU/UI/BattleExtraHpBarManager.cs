using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleExtraHpBarManager
{
	private ConfigDataExtraHpBarCharacterInfo m_hpBarConfig;

	private List<BattleBloodItemCtrl> m_ctrls;

	private GameObject m_bloodPrefab;

	private Transform m_bloodParent;

	private Image m_firstBlood;

	private Image m_secondBlood;

	private TweenColor m_backColor;

	public static BattleExtraHpBarManager CreateMgr(int p1, GameObject p2, Transform p3, Image p4, Image p5, TweenColor p6)
	{
		if (p1 == 0)
		{
			return null;
		}
		ConfigDataExtraHpBarCharacterInfo configDataExtraHpBarCharacterInfo = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(p1);
		if (configDataExtraHpBarCharacterInfo == null)
		{
			return null;
		}
		BattleExtraHpBarManager battleExtraHpBarManager = new BattleExtraHpBarManager(configDataExtraHpBarCharacterInfo);
		battleExtraHpBarManager.Init(p2, p3, p4, p5, p6);
		return battleExtraHpBarManager;
	}

	public BattleExtraHpBarManager(ConfigDataExtraHpBarCharacterInfo p1)
	{
		m_hpBarConfig = p1;
	}

	private void Init(GameObject p1, Transform p2, Image p3, Image p4, TweenColor p5)
	{
		m_firstBlood = p3;
		m_secondBlood = p4;
		m_bloodPrefab = p1;
		m_bloodParent = p2;
		m_backColor = p5;
	}

	public bool UpdateConfigInfo(int p1)
	{
		m_hpBarConfig = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(p1);
		return m_hpBarConfig != null;
	}

	public void UpdateBloodInfo(BattleActorInfo p1, int p2 = -1, int p3 = -1, int p4 = -1)
	{
		if (p1 != null && p1.BattleActor != null)
		{
			p4 = ((p4 == -1) ? p3 : p4);
			UpdateBloodImageColor(p1, p4);
			UpdateExtraHpInfo(p1, p2, p3);
		}
	}

	private void UpdateExtraHpInfo(BattleActorInfo p1, int p2, int p3 = -1)
	{
		if (m_bloodPrefab == null)
		{
			return;
		}
		int num = p1.BattleActor._0024zKC();
		int num2 = ((p3 >= 0) ? p3 : p1.BattleActor._0024ZKC());
		if ((num == 0 || num2 < 0) && m_hpBarConfig != null)
		{
			num = ((num == 0) ? m_hpBarConfig.ExtraHpBarList.Count : num);
			num2 = ((num2 >= 0) ? num2 : 0);
		}
		if (num2 < 0)
		{
			return;
		}
		int num3 = -1;
		if (p2 >= 0)
		{
			num3 = num - 1 - p2;
		}
		if (m_ctrls == null)
		{
			m_ctrls = new List<BattleBloodItemCtrl>();
		}
		int i;
		for (i = 0; i < num; i++)
		{
			if (i >= m_ctrls.Count)
			{
				BattleBloodItemCtrl item = GameObjectUtility.CreateObject(m_bloodPrefab, m_bloodParent).AddPrefabController<BattleBloodItemCtrl>();
				m_ctrls.Add(item);
			}
			if (i != num3)
			{
				m_ctrls.get_Item(i).Gray(num - 1 - i < num2);
			}
		}
		if (num3 >= 0 && num3 < num)
		{
			m_ctrls.get_Item(num3).Show();
		}
		for (; i < m_ctrls.Count; i++)
		{
			m_ctrls.get_Item(i).SetActiveSafely(p2: false);
		}
	}

	private void UpdateBloodImageColor(BattleActorInfo p1, int p2 = -1)
	{
		if (m_firstBlood == null || m_secondBlood == null)
		{
			return;
		}
		int num = ((p2 >= 0) ? p2 : p1.BattleActor._0024ZKC());
		if (num >= 0 && num < m_hpBarConfig.ExtraHpBarList.Count)
		{
			int p3 = m_hpBarConfig.ExtraHpBarList.get_Item(num);
			uint p4 = Convert.ToUInt32(ConfigDataLoader.Instance.GetConfigDataExtraHpBarInfo(p3).HpColor, 16);
			m_firstBlood.color = UIUtility.HexToColor(p4);
			Color color = Color.black;
			if (num < m_hpBarConfig.ExtraHpBarList.Count - 1)
			{
				p4 = Convert.ToUInt32(ConfigDataLoader.Instance.GetConfigDataExtraHpBarInfo(m_hpBarConfig.ExtraHpBarList.get_Item(num + 1)).HpColor, 16);
				color = UIUtility.HexToColor(p4);
			}
			m_secondBlood.color = color;
			if (m_backColor != null)
			{
				m_backColor.from = m_firstBlood.color;
				m_backColor.to = color;
			}
		}
	}
}
