using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class CellDuelEnergy : UIModule
{
	protected const string HIGH_LIGHT_FILL_AMONT = "highLightFillAmont";

	protected const string NORMAL_ACTIVE = "normalActive";

	protected const string FEVER_ACTIVE = "feverActive";

	protected LImageBinderWrapFloat m_highLightFillAmont;

	protected GameObjectBinderWrapBool m_normalActive;

	protected GameObjectBinderWrapBool m_feverActive;

	protected const string CELL_ANIMATOR = "cellAnimator";

	protected Animator m_cellAnimator;

	public int Index { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellAnimator = bind.GetComponent<Animator>("cellAnimator");
		m_highLightFillAmont = new LImageBinderWrapFloat("highLightFillAmont", bind);
		m_normalActive = new GameObjectBinderWrapBool("normalActive", bind);
		m_feverActive = new GameObjectBinderWrapBool("feverActive", bind);
	}

	public override void Created()
	{
	}

	public void SetIndex(int index)
	{
		Index = index;
	}

	public void SetSelectActive(bool active)
	{
		SetSelected(active);
		SetFill(0f);
	}

	public void SetFill(float fill)
	{
		m_highLightFillAmont.Value = 0.116f + fill * 0.784f;
	}

	public void SetFilled(bool filled)
	{
		m_cellAnimator.SetBool("Filled", filled);
		SetFill(0f);
	}

	public void SetShow(bool show)
	{
		m_cellAnimator.SetBool("Show", show);
	}

	public void SetSelected(bool isSelected)
	{
		m_cellAnimator.SetBool("Selected", isSelected);
	}

	public new void PlayAnimation(string animName)
	{
		m_cellAnimator.Play(animName);
	}
}
