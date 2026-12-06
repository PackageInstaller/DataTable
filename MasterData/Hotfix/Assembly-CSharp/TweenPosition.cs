using DG.Tweening;
using UnityEngine;

public class TweenPosition : TweenMono
{
	public Transform transObject;

	public Vector3 from = new Vector3(0f, 0f, 0f);

	public Vector3 to = new Vector3(0f, 0f, 0f);

	public bool Rememberform = true;

	public bool ToFrom;

	public bool relativePostion;

	public TweenCallback callBack;

	private bool NBPMOABNJGI = true;

	public override void PADJHECFOCO()
	{
		DOTween.Complete(transObject);
		if (ApplyFrom)
		{
			transObject.transform.localPosition = from;
		}
		Vector3 endValue = to;
		if (relativePostion)
		{
			endValue = new Vector3(transObject.transform.localPosition.x + to.x, transObject.transform.localPosition.y + to.y, transObject.transform.localPosition.z + to.z);
		}
		Tweener t = transObject.DOLocalMove(endValue, duration).SetDelay(delay).SetEase(easeType)
			.SetLoops(loop, looptype)
			.SetAutoKill(autoKillOnCompletion: true)
			.Pause();
		if (ToFrom)
		{
			t.From();
		}
		if (PlayForward)
		{
			t.PlayForward();
		}
		else
		{
			t.PlayBackwards();
		}
		if (callBack != null)
		{
			t.OnComplete(callBack);
			callBack = null;
		}
	}

	public override void ANGLPNEHDMB()
	{
		DOTween.Kill(transObject);
	}

	public TweenPosition EAPJJGLOPOC(bool NBPMOABNJGI)
	{
		this.NBPMOABNJGI = NBPMOABNJGI;
		return this;
	}

	public override void HBGHGKJEBNF()
	{
		DOTween.Restart(transObject);
	}

	public Tweener EHEPEBBJODA()
	{
		return transObject.DOLocalMove(to, duration).SetDelay(delay).SetEase(easeType)
			.From(ToFrom)
			.SetLoops(loop, looptype);
	}

	public override void OFCHJEBIIKP()
	{
		DOTween.Pause(transObject);
	}
}
