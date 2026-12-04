using System;
using DG.Tweening;
using UnityEngine;
using XCTools;

namespace Flux;

[Serializable]
public class XCMoveEvent : XCLineEvent
{
	public CharacterController cc;

	public Vector3 startDetal = Vector3.zero;

	public bool isBezier;

	public bool lookForward;

	public Vector3 _handlePoint;

	private Matrix4x4 m4;

	public override void Init(SkillOwner owner, XCEventsTrack eventOwner)
	{
		base.Init(owner, eventOwner);
		m4 = skillOwner.AttackerTF.localToWorldMatrix;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		base.OnTrigger(timeSinceTrigger, context);
		if (startVec != Vector3.zero)
		{
			ApplyDetalVec(startDetal);
		}
	}

	public override void ApplyDetalVec(Vector3 detalMove)
	{
		cc = OwnerTF.GetComponent<CharacterController>();
		if (cc != null)
		{
			if ((SelfRunner as XCEventsRunner).isMainSkill && (SelfRunner as XCEventsRunner).isBreak)
			{
				_hasFinished = true;
				return;
			}
			cc.Move(m4.MultiplyVector(detalMove));
		}
		else
		{
			OwnerTF.Translate(m4.MultiplyVector(detalMove), Space.World);
		}
		if (lookForward)
		{
			OwnerTF.forward = m4.MultiplyVector(detalMove);
		}
	}

	public override Vector3 GetVec3Value(float t)
	{
		float t2 = DOVirtual.EasedValue(0f, 1f, t, easeType);
		if (isBezier)
		{
			return MathTool.GetBezierPoint2(startVec, endVec, _handlePoint, t2);
		}
		return MathTool.LinearVec3(startVec, endVec, t2);
	}
}
