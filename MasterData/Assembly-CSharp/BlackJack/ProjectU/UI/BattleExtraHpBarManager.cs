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

	public static BattleExtraHpBarManager CreateMgr(int _1, GameObject _1, Transform _1, Image _1, Image _1, TweenColor _1)
	{
		if (_1 == 0)
		{
			return null;
		}
		ConfigDataExtraHpBarCharacterInfo configDataExtraHpBarCharacterInfo = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(_1);
		if (configDataExtraHpBarCharacterInfo == null)
		{
			return null;
		}
		BattleExtraHpBarManager battleExtraHpBarManager = new BattleExtraHpBarManager(configDataExtraHpBarCharacterInfo);
		battleExtraHpBarManager.Init(_1, _1, _1, _1, _1);
		return battleExtraHpBarManager;
	}

	public BattleExtraHpBarManager(ConfigDataExtraHpBarCharacterInfo _1)
	{
		m_hpBarConfig = _1;
	}

	private void Init(GameObject _1, Transform _1, Image _1, Image _1, TweenColor _1)
	{
		m_firstBlood = _1;
		m_secondBlood = _1;
		m_bloodPrefab = _1;
		m_bloodParent = _1;
		m_backColor = _1;
	}

	public bool UpdateConfigInfo(int _1)
	{
		m_hpBarConfig = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(_1);
		return m_hpBarConfig != null;
	}

	public void UpdateBloodInfo(BattleActorInfo _1, int _1 = -1, int _1 = -1, int _1 = -1)
	{
		if (_1 != null && _1.BattleActor != null)
		{
			_1 = ((_1 == -1) ? _1 : _1);
			UpdateBloodImageColor(_1, _1);
			UpdateExtraHpInfo(_1, _1, _1);
		}
	}

	private void UpdateExtraHpInfo(BattleActorInfo _1, int _1, int _1 = -1)
	{
		if (m_bloodPrefab == null)
		{
			return;
		}
		int num = _1.BattleActor._0024fFC();
		int num2 = ((_1 >= 0) ? _1 : _1.BattleActor._0024FFC());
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
		if (_1 >= 0)
		{
			num3 = num - 1 - _1;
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
			m_ctrls.get_Item(i).SetActiveSafely(_1: false);
		}
	}

	private void UpdateBloodImageColor(BattleActorInfo _1, int _1 = -1)
	{
		if (m_firstBlood == null || m_secondBlood == null)
		{
			return;
		}
		int num = ((_1 >= 0) ? _1 : _1.BattleActor._0024FFC());
		if (num >= 0 && num < m_hpBarConfig.ExtraHpBarList.Count)
		{
			int num2 = m_hpBarConfig.ExtraHpBarList.get_Item(num);
			uint num3 = Convert.ToUInt32(ConfigDataLoader.Instance.GetConfigDataExtraHpBarInfo(num2).HpColor, 16);
			m_firstBlood.color = UIUtility.HexToColor(num3);
			Color color = Color.black;
			if (num < m_hpBarConfig.ExtraHpBarList.Count - 1)
			{
				num3 = Convert.ToUInt32(ConfigDataLoader.Instance.GetConfigDataExtraHpBarInfo(m_hpBarConfig.ExtraHpBarList.get_Item(num + 1)).HpColor, 16);
				color = UIUtility.HexToColor(num3);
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
