using Azur.Gameplay.Core.Play;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgAutoSubQuality : FlymsgModule
{
	protected const string ANIMATOR = "animator";

	protected Animator m_animator;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animator = bind.GetComponent<Animator>("animator");
	}

	protected override void SetData(object data)
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		TimerMgr.instance.Once((float deltaTime) =>
		{
			m_animator?.SetBool("Out", value: true);
		}, 2.5f);
		TimerMgr.instance.Once((float deltaTime) =>
		{
			CloseFlymsg();
		}, 3f);
	}
}
