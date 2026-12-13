using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiUICtrlBattleRoleGroupUICtrl : UIControllerBase
{
	private bool m_isSelf;

	private TaiWuXiShuaiUICtrlBattleRoleUICtrl[] m_roles;

	[AutoBind("./Top", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_top;

	[AutoBind("./Middle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_middle;

	[AutoBind("./Bottom", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bottom;

	public TaiWuXiShuaiUICtrlBattleRoleUICtrl[] Roles => m_roles;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_roles = new TaiWuXiShuaiUICtrlBattleRoleUICtrl[3]
		{
			GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiUICtrlBattleRoleUICtrl>(m_top),
			GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiUICtrlBattleRoleUICtrl>(m_middle),
			GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiUICtrlBattleRoleUICtrl>(m_bottom)
		};
	}

	public void Initialize(bool _1, Action<int> _1)
	{
		m_isSelf = _1;
		for (int i = 0; i < m_roles.Length; i++)
		{
			m_roles[i].Initialize(_1, i, _1);
		}
	}

	public void ShowPrepare(List<TaiWuXiShuaiCricketInfo> _1, int _1)
	{
		for (int i = 0; i < m_roles.Length; i++)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = ((_1 != null && i < _1.Count) ? _1.get_Item(i) : null);
			bool flag = (m_isSelf ? (taiWuXiShuaiCricketInfo != null) : (taiWuXiShuaiCricketInfo != null && i == _1));
			m_roles[i].ShowPrepare(taiWuXiShuaiCricketInfo, flag);
		}
	}

	public void ShowReplay(List<TaiWuXiShuaiBattleCricketSnapshot> _1, bool _1)
	{
		for (int i = 0; i < m_roles.Length; i++)
		{
			TaiWuXiShuaiBattleCricketSnapshot taiWuXiShuaiBattleCricketSnapshot = ((_1 != null && i < _1.Count) ? _1.get_Item(i) : null);
			m_roles[i].ShowReplay(taiWuXiShuaiBattleCricketSnapshot, _1);
		}
	}

	public void SetInteractable(bool _1)
	{
		for (int i = 0; i < m_roles.Length; i++)
		{
			m_roles[i].SetInteractable(_1);
		}
	}

	public override void Clear()
	{
		if (m_roles != null)
		{
			TaiWuXiShuaiUICtrlBattleRoleUICtrl[] roles = m_roles;
			for (int i = 0; i < roles.Length; i++)
			{
				roles[i]?.Clear();
			}
		}
		base.Clear();
	}

	public void DeSpawnSpine()
	{
		if (m_roles != null)
		{
			TaiWuXiShuaiUICtrlBattleRoleUICtrl[] roles = m_roles;
			for (int i = 0; i < roles.Length; i++)
			{
				roles[i]?.DeSpawnSpine();
			}
		}
	}
}
