using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDeploySlotUIController : UIControllerBase
{
	private int m_id;

	private MajorBattleFieldHeroHealthUIController m_healthView;

	[AutoBind("./DeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_deleteButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./PlayState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selection;

	[AutoBind("./HeroIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_portrait;

	public event Action<int> EventOnClick;

	public void Refresh(int p1, bool p2, bool p3, MajorBattleFieldTeamInfo p4)
	{
		m_id = p1;
		m_deleteButton.SetActiveSafely((p1 != 0) & p2 & p3);
		m_selection.SetToUIStateExtra(p3 ? "Select" : "Unselect");
		m_healthView.Refresh(p1, p4, p2 ? "Add" : "Empty");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_healthView = GameObjectUtility.AddControllerToGameObject<MajorBattleFieldHeroHealthUIController>(gameObject);
		SetButtonClickListener("m_button", OnClick);
		SetButtonClickListener("m_deleteButton", OnClick);
	}

	private void OnClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_id);
		}
	}

	public override void Clear()
	{
		EventOnClick = null;
		base.Clear();
	}
}
