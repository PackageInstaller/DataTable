using DG.Tweening;
using UnityEngine;

public abstract class TweenMono : MonoBehaviour
{
	public Ease easeType;

	public int loop;

	public LoopType looptype;

	public float delay;

	public float duration = 10f;

	public bool ApplyFrom;

	public bool PlayForward = true;

	public bool ForcePlayOnAwake;

	public abstract void ANGLPNEHDMB();

	public void Awake()
	{
		NPDMGKJOMDO();
		if (ForcePlayOnAwake)
		{
			PADJHECFOCO();
		}
	}

	public virtual void NPDMGKJOMDO()
	{
	}

	public void OnDisable()
	{
		ILLIIPANEOH();
	}

	public abstract void PADJHECFOCO();

	public abstract void OFCHJEBIIKP();

	public abstract void HBGHGKJEBNF();

	protected virtual void ILLIIPANEOH()
	{
	}
}
