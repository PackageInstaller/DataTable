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

	public void UpdateView(TaiWuXiShuaiCricketInfo _1, int _1, bool _1)
	{
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.Refresh(_1);
		}
		if (m_nameText != null)
		{
			m_nameText.text = ((_1 == null) ? string.Empty : TaiWuXiShuaiUIUtility.GetCricketName(_1));
		}
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(_1);
		}
		RefreshBattlePos(_1);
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

	private void RefreshBattlePos(int _1)
	{
		bool flag = _1 >= 0 && _1 < BattlePosStates.Length;
		if (m_battlePosRoot != null)
		{
			m_battlePosRoot.SetActiveSafely(flag);
		}
		if (flag)
		{
			SetState(m_battlePosState, BattlePosStates[_1]);
		}
	}

	private void OnCricketClick(TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		if (_1 != null)
		{
			ActionOnClick?.Invoke(_1.CricketUid, _1);
		}
	}

	private static void SetState(CommonUIStateController _1, string _1)
	{
		if (!(_1 == null) && !string.IsNullOrEmpty(_1) && _1.GetUIStateDescByName(_1) != null)
		{
			_1.SetToUIStateExtra(_1);
		}
	}
}
