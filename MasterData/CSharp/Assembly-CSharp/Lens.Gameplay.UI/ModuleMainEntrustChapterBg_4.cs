using System;
using System.Collections;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMainEntrustChapterBg_4 : ModuleMainEntrustChapterBg
{
	protected const string SAMLLWIND = "samllwind";

	protected Animation m_samllwind;

	private const float MAX_SPEED = 4f;

	private AnimationState m_samllwindState;

	public override void BindComponent()
	{
		base.BindComponent();
		m_samllwind = bind.GetComponent<Animation>("samllwind");
	}

	protected override void OnInit()
	{
		IEnumerator enumerator = m_samllwind.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				AnimationState samllwindState = (AnimationState)enumerator.Current;
				m_samllwindState = samllwindState;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		if (!(m_samllwindState == null))
		{
			m_samllwindState.speed = 1f;
		}
	}

	protected override void OnProgressChanged(float progress)
	{
		if (!(m_samllwindState == null))
		{
			m_samllwindState.speed = 1f + progress * 4f;
		}
	}
}
