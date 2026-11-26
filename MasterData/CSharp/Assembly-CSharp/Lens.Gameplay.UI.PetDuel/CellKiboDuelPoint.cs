using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class CellKiboDuelPoint : UIModule
{
	private const string TOGGLE_CONDITION = "toggle_condition";

	private LToggleBinderWrapBool m_toggleCondition;

	private const string POINT_ANIM = "pointAnim";

	private Animation m_pointAnim;

	public bool used;

	public int index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_pointAnim = bind.GetComponent<Animation>("pointAnim");
		m_toggleCondition = new LToggleBinderWrapBool("toggle_condition", bind);
	}

	public override void Created()
	{
		m_toggleCondition.Value = false;
	}

	public void SetUsed(bool b)
	{
		used = b;
	}

	public void RefreshToggle(bool toggle)
	{
		m_toggleCondition.Value = toggle;
		if (!toggle)
		{
			m_pointAnim.Play("anim_petduel_skill_point_use");
		}
	}
}
