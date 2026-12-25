using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiJarItemUIController : ScrollItemBaseUIController
{
	public Action<long, GameObject> ActionOnClick;

	private static readonly string[] BattlePosStates = new string[3] { "XianFeng", "DaJiang", "ZhuShuai" };

	private TaiWuXiShuaiCricketItemUIController m_cricketItemCtrl;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_selectImage;

	[AutoBind("./BattlePos", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_battlePosRoot;

	[AutoBind("./BattlePos", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_battlePosState;

	public void UpdateView(TaiWuXiShuaiCricketInfo p1, int p2, bool p3)
	{
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.Refresh(p1);
		}
		if (m_nameText != null)
		{
			m_nameText.text = ((p1 == null) ? string.Empty : TaiWuXiShuaiUIUtility.GetCricketName(p1));
		}
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(p3);
		}
		RefreshBattlePos(p2);
	}

	public override void Clear()
	{
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.ActionOnClick = null;
			m_cricketItemCtrl.Clear();
		}
		ActionOnClick = null;
		base.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cricketItemCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiCricketItemUIController>(gameObject);
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.ActionOnClick = OnCricketClick;
		}
	}

	private void RefreshBattlePos(int p1)
	{
		bool flag = p1 >= 0 && p1 < BattlePosStates.Length;
		if (m_battlePosRoot != null)
		{
			m_battlePosRoot.SetActiveSafely(flag);
		}
		if (flag)
		{
			SetState(m_battlePosState, BattlePosStates[p1]);
		}
	}

	private void OnCricketClick(TaiWuXiShuaiCricketInfo p1, GameObject p2)
	{
		if (p1 != null)
		{
			ActionOnClick?.Invoke(p1.CricketUid, p2);
		}
	}

	private static void SetState(CommonUIStateController p1, string p2)
	{
		if (!(p1 == null) && !string.IsNullOrEmpty(p2) && p1.GetUIStateDescByName(p2) != null)
		{
			p1.SetToUIStateExtra(p2);
		}
	}
}
