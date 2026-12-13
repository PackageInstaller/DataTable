using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiDuelChooseItemUIController : UIControllerBase
{
	public Action<long, GameObject> ActionOnClick;

	private const string StateNormal = "Normal";

	private static readonly string[] BattlePosStates = new string[3] { "XianFeng", "DaJiang", "ZhuShuai" };

	private long m_cricketUid;

	private TaiWuXiShuaiCricketSpine m_cricketSpine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_selectImage;

	[AutoBind("./BattlePos", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_battlePos;

	[AutoBind("./BattlePos", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_battlePosState;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Detail/Quality", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_qualityState;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_spineParent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
		}
		ActionOnClick = null;
		DeSpawnSpine();
		base.Clear();
	}

	public void DeSpawnSpine()
	{
		if (!(m_cricketSpine == null))
		{
			TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(null, m_cricketSpine.transform);
			m_cricketSpine = null;
		}
	}

	public void SetData(TaiWuXiShuaiCricketInfo _1, int _1, bool _1)
	{
		if ((object)m_cricketSpine == null)
		{
			m_cricketSpine = TaiWuXiShuaiUIUtility.SpawnOrDeSpawnCricketSpine(m_spineParent);
		}
		m_cricketUid = _1.CricketUid;
		m_state.SetToUIStateExtra("Normal");
		m_qualityState.SetToUIStateExtra(TaiWuXiShuaiUIUtility.GetCricketQualityStateName(_1.Grade));
		m_nameText.text = TaiWuXiShuaiUIUtility.GetCricketName(_1);
		m_selectImage.SetActive(_1);
		bool flag = _1 >= 0 && _1 < BattlePosStates.Length;
		m_battlePos.SetActive(flag);
		if (flag)
		{
			m_battlePosState.SetToUIStateExtra(BattlePosStates[_1]);
		}
		if (m_cricketSpine.SetData(_1))
		{
			m_cricketSpine.PlayIdle();
		}
		m_button.interactable = true;
	}

	private void OnButtonClick()
	{
		if (m_button.interactable)
		{
			ActionOnClick?.Invoke(m_cricketUid, gameObject);
		}
	}
}
