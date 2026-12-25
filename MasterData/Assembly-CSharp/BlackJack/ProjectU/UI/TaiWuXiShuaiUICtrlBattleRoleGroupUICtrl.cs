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

	public void Initialize(bool p1, Action<int> p2)
	{
		m_isSelf = p1;
		for (int i = 0; i < m_roles.Length; i++)
		{
			m_roles[i].Initialize(p1, i, p2);
		}
	}

	public void ShowPrepare(List<TaiWuXiShuaiCricketInfo> p1, int p2)
	{
		for (int i = 0; i < m_roles.Length; i++)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = ((p1 != null && i < p1.Count) ? p1.get_Item(i) : null);
			bool p3 = (m_isSelf ? (taiWuXiShuaiCricketInfo != null) : (taiWuXiShuaiCricketInfo != null && i == p2));
			m_roles[i].ShowPrepare(taiWuXiShuaiCricketInfo, p3);
		}
	}

	public void ShowReplay(List<TaiWuXiShuaiBattleCricketSnapshot> p1, bool p2)
	{
		for (int i = 0; i < m_roles.Length; i++)
		{
			TaiWuXiShuaiBattleCricketSnapshot p3 = ((p1 != null && i < p1.Count) ? p1.get_Item(i) : null);
			m_roles[i].ShowReplay(p3, p2);
		}
	}

	public void SetInteractable(bool p1)
	{
		for (int i = 0; i < m_roles.Length; i++)
		{
			m_roles[i].SetInteractable(p1);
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
