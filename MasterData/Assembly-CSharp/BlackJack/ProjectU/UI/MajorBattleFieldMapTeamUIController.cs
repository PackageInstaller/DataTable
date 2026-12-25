using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapTeamUIController : UIControllerBase
{
	private int m_teamId;

	private MajorBattleFieldHeroHealthUIController m_healthView;

	private readonly GameObjectPool<MajorBattleFieldHeroHealthUIController> m_deputies = new GameObjectPool<MajorBattleFieldHeroHealthUIController>();

	[AutoBind("./OccupiedGroup/DeputyTeam/Item1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_deputyTemplate;

	[AutoBind("./OccupiedGroup/DeputyTeam", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_deputyRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./MoveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_move;

	[AutoBind("./CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancel;

	[AutoBind("./OccupiedGroup/TeamName", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./OccupiedGroup/HeroHeadGroup/HeroIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_portrait;

	public event Action<int> EventOnSelect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_healthView = GameObjectUtility.AddControllerToGameObject<MajorBattleFieldHeroHealthUIController>(m_portrait.gameObject.transform.parent.gameObject);
		m_deputies.Setup(m_deputyTemplate, m_deputyRoot);
		SetButtonClickListener("m_move", OnMove);
		SetButtonClickListener("m_cancel", OnCancel);
	}

	public void Refresh(MajorBattleFieldTeamInfo p1, bool p2, bool p3, int p4, int p5)
	{
		m_teamId = p1.TeamId;
		m_healthView.Refresh(p1.TeamId, p1);
		for (int i = 0; i < p5; i++)
		{
			m_deputies.Refresh(i, out var _).Refresh((i < p1.DeputyCharIds.Count) ? p1.DeputyCharIds.get_Item(i) : 0, p1);
		}
		m_deputies.DeactiveFrom(p5);
		CommonUIStateController state = m_state;
		string p7;
		if (p1.IsDeployed)
		{
			if (p3)
			{
				p7 = "Selected";
			}
			else
			{
				p7 = (p2 ? "CanMove" : "Exhausted");
			}
		}
		else
		{
			p7 = ((p1.LastReturnDay == p4) ? "Rest" : "NotDeployed");
		}
		state.SetToUIStateExtra(p7);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.TeamId);
		m_name.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldTeamName), configDataCharacterInfo.Name));
	}

	private void OnMove(UIControllerBase p1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(m_teamId);
		}
	}

	private void OnCancel(UIControllerBase p1)
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(0);
		}
	}

	public override void Clear()
	{
		EventOnSelect = null;
		base.Clear();
	}
}
