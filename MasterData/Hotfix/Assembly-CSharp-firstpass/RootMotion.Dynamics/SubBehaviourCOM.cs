using System;
using UnityEngine;

namespace RootMotion.Dynamics;

[Serializable]
public class SubBehaviourCOM : SubBehaviourBase
{
	[Serializable]
	public enum Mode
	{
		FeetCentroid,
		CenterOfPressure
	}

	public Mode mode;

	public float velocityDamper = 1f;

	public float velocityLerpSpeed = 5f;

	public float velocityMax = 1f;

	public float centerOfPressureSpeed = 5f;

	public Vector3 offset;

	[HideInInspector]
	public bool[] groundContacts;

	[HideInInspector]
	public Vector3[] groundContactPoints;

	private LayerMask groundLayers;

	public Vector3 position { get; private set; }

	public Vector3 direction { get; private set; }

	public float angle { get; private set; }

	public Vector3 velocity { get; private set; }

	public Vector3 centerOfPressure { get; private set; }

	public Quaternion rotation { get; private set; }

	public Quaternion inverseRotation { get; private set; }

	public bool isGrounded { get; private set; }

	public float lastGroundedTime { get; private set; }

	private Vector3 MDNEBDBHBJN()
	{
		Vector3 zero = Vector3.zero;
		int num = 0;
		for (int i = 0; i < behaviour.puppetMaster.muscles.Length; i++)
		{
			if (behaviour.puppetMaster.muscles[i].props.group == Muscle.Group.Foot)
			{
				zero += behaviour.puppetMaster.muscles[i].rigidbody.worldCenterOfMass;
				num++;
			}
		}
		return zero / num;
	}

	private Vector3 CMNEFCLCCFP()
	{
		Vector3 zero = Vector3.zero;
		float num = 0f;
		Muscle[] muscles = behaviour.puppetMaster.muscles;
		foreach (Muscle muscle in muscles)
		{
			zero += muscle.rigidbody.worldCenterOfMass * muscle.rigidbody.mass;
			num += muscle.rigidbody.mass;
		}
		return zero /= num;
	}

	public void DIJEBFFMCGA(BehaviourBase PKLGAOKENDO, LayerMask IAKEOIFOIBA)
	{
		behaviour = PKLGAOKENDO;
		groundLayers = IAKEOIFOIBA;
		rotation = Quaternion.identity;
		groundContacts = new bool[PKLGAOKENDO.puppetMaster.muscles.Length];
		groundContactPoints = new Vector3[groundContacts.Length];
		PKLGAOKENDO.OnPreActivate = (BehaviourBase.LGHNHAHMOJC)Delegate.Combine(PKLGAOKENDO.OnPreActivate, new BehaviourBase.LGHNHAHMOJC(BKBBHBPGJPE));
		PKLGAOKENDO.OnPreLateUpdate = (BehaviourBase.IMDJDFFDLEP)Delegate.Combine(PKLGAOKENDO.OnPreLateUpdate, new BehaviourBase.IMDJDFFDLEP(JKMHBFPODLI));
		PKLGAOKENDO.OnPreDeactivate = (BehaviourBase.LGHNHAHMOJC)Delegate.Combine(PKLGAOKENDO.OnPreDeactivate, new BehaviourBase.LGHNHAHMOJC(PPIDDCMGLJN));
		PKLGAOKENDO.OnPreMuscleCollision = (BehaviourBase.EPHANOOLLCO)Delegate.Combine(PKLGAOKENDO.OnPreMuscleCollision, new BehaviourBase.EPHANOOLLCO(NCPLOLPCMPJ));
		PKLGAOKENDO.OnPreMuscleCollisionExit = (BehaviourBase.EPHANOOLLCO)Delegate.Combine(PKLGAOKENDO.OnPreMuscleCollisionExit, new BehaviourBase.EPHANOOLLCO(LGLFFEGPIGK));
		PKLGAOKENDO.OnHierarchyChanged = (BehaviourBase.LGHNHAHMOJC)Delegate.Combine(PKLGAOKENDO.OnHierarchyChanged, new BehaviourBase.LGHNHAHMOJC(FEALINANJOI));
	}

	private void JKMHBFPODLI(float PHLIBECGKMO)
	{
		isGrounded = IGHDMILPJAK();
		if (mode == Mode.FeetCentroid || !isGrounded)
		{
			centerOfPressure = MDNEBDBHBJN();
		}
		else
		{
			Vector3 vector = (isGrounded ? LANKMECHNPF() : MDNEBDBHBJN());
			centerOfPressure = ((centerOfPressureSpeed <= 2f) ? vector : Vector3.Lerp(centerOfPressure, vector, PHLIBECGKMO * centerOfPressureSpeed));
		}
		position = CMNEFCLCCFP();
		Vector3 vector2 = HBCMNKEAGKL() - position;
		vector2.y = 0f;
		vector2 = Vector3.ClampMagnitude(vector2, velocityMax);
		velocity = ((velocityLerpSpeed <= 0f) ? vector2 : Vector3.Lerp(velocity, vector2, PHLIBECGKMO * velocityLerpSpeed));
		position += velocity * velocityDamper;
		position += behaviour.puppetMaster.targetRoot.rotation * offset;
		direction = position - centerOfPressure;
		rotation = Quaternion.FromToRotation(Vector3.up, direction);
		inverseRotation = Quaternion.Inverse(rotation);
		angle = Quaternion.Angle(Quaternion.identity, rotation);
	}

	private void FEALINANJOI()
	{
		Array.Resize(ref groundContacts, behaviour.puppetMaster.muscles.Length);
		Array.Resize(ref groundContactPoints, behaviour.puppetMaster.muscles.Length);
	}

	private void PPIDDCMGLJN()
	{
		velocity = Vector3.zero;
	}

	private Vector3 BFFGAHKDADM()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < behaviour.puppetMaster.muscles.Length; i++)
		{
			zero += behaviour.puppetMaster.muscles[i].rigidbody.velocity * behaviour.puppetMaster.muscles[i].rigidbody.mass;
		}
		return zero;
	}

	private Vector3 LANKMECHNPF()
	{
		Vector3 zero = Vector3.zero;
		int num = 0;
		for (int i = 0; i < groundContacts.Length; i++)
		{
			if (groundContacts[i])
			{
				zero += groundContactPoints[i];
				num++;
			}
		}
		return zero / num;
	}

	private void BKBBHBPGJPE()
	{
		position = CMNEFCLCCFP();
		centerOfPressure = MDNEBDBHBJN();
		direction = position - centerOfPressure;
		angle = Vector3.Angle(direction, Vector3.up);
		velocity = Vector3.zero;
	}

	private void NCPLOLPCMPJ(JBOBCMHHCCC EPCMFJADIGC)
	{
		if (PEMJKOEHKGK.IFJABGMAMOB(groundLayers, EPCMFJADIGC.BMALJDGNHOM.gameObject.layer) && EPCMFJADIGC.BMALJDGNHOM.contacts.Length != 0)
		{
			lastGroundedTime = Time.time;
			groundContacts[EPCMFJADIGC.CLCLPKCGMOD] = true;
			if (mode == Mode.CenterOfPressure)
			{
				groundContactPoints[EPCMFJADIGC.CLCLPKCGMOD] = HNNHPCHDHAG(EPCMFJADIGC.BMALJDGNHOM);
			}
		}
	}

	private void LGLFFEGPIGK(JBOBCMHHCCC EPCMFJADIGC)
	{
		if (PEMJKOEHKGK.IFJABGMAMOB(groundLayers, EPCMFJADIGC.BMALJDGNHOM.gameObject.layer))
		{
			groundContacts[EPCMFJADIGC.CLCLPKCGMOD] = false;
			groundContactPoints[EPCMFJADIGC.CLCLPKCGMOD] = Vector3.zero;
		}
	}

	private bool IGHDMILPJAK()
	{
		for (int i = 0; i < groundContacts.Length; i++)
		{
			if (groundContacts[i])
			{
				return true;
			}
		}
		return false;
	}

	private Vector3 HNNHPCHDHAG(Collision BMALJDGNHOM)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < BMALJDGNHOM.contacts.Length; i++)
		{
			zero += BMALJDGNHOM.contacts[i].point;
		}
		return zero / BMALJDGNHOM.contacts.Length;
	}

	private Vector3 HBCMNKEAGKL()
	{
		Vector3 zero = Vector3.zero;
		float num = 0f;
		Muscle[] muscles = behaviour.puppetMaster.muscles;
		foreach (Muscle muscle in muscles)
		{
			zero += muscle.rigidbody.worldCenterOfMass * muscle.rigidbody.mass;
			zero += muscle.rigidbody.velocity * muscle.rigidbody.mass;
			num += muscle.rigidbody.mass;
		}
		return zero /= num;
	}
}
