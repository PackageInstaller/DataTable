using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public abstract class PickUp2Handed : MonoBehaviour
{
	public int GUIspace;

	public InteractionSystem interactionSystem;

	public InteractionObject obj;

	public Transform pivot;

	public Transform holdPoint;

	public float pickUpTime = 0.3f;

	private float FHBBDEPPPKA;

	private float ODEBEPEJCAA;

	private Vector3 LLCHGONACPD;

	private Quaternion LNFOEMNPFFD;

	private bool BJIFAJEFMOF
	{
		get
		{
			if (!DGNMAOACKGO)
			{
				return PHLFECIBOLK;
			}
			return true;
		}
	}

	private bool DGNMAOACKGO
	{
		get
		{
			if (interactionSystem.GABIINNFGKN(FullBodyBipedEffector.LeftHand))
			{
				return interactionSystem.OHGONLDCPDL(FullBodyBipedEffector.LeftHand) == obj;
			}
			return false;
		}
	}

	private bool PHLFECIBOLK
	{
		get
		{
			if (interactionSystem.GABIINNFGKN(FullBodyBipedEffector.RightHand))
			{
				return interactionSystem.OHGONLDCPDL(FullBodyBipedEffector.RightHand) == obj;
			}
			return false;
		}
	}

	private void Start()
	{
		InteractionSystem interactionSystem = this.interactionSystem;
		interactionSystem.OnInteractionStart = (InteractionSystem.KOHCGGALAHG)Delegate.Combine(interactionSystem.OnInteractionStart, new InteractionSystem.KOHCGGALAHG(HEDCNIKFCDC));
		InteractionSystem interactionSystem2 = this.interactionSystem;
		interactionSystem2.OnInteractionPause = (InteractionSystem.KOHCGGALAHG)Delegate.Combine(interactionSystem2.OnInteractionPause, new InteractionSystem.KOHCGGALAHG(HEAHGBMBIPL));
		InteractionSystem interactionSystem3 = this.interactionSystem;
		interactionSystem3.OnInteractionResume = (InteractionSystem.KOHCGGALAHG)Delegate.Combine(interactionSystem3.OnInteractionResume, new InteractionSystem.KOHCGGALAHG(OnDrop));
	}

	protected abstract void BMGHNNDMDAL();

	private void HEAHGBMBIPL(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP)
	{
		if (HPPGPPIBCAA == FullBodyBipedEffector.LeftHand && !(BJIKAOBMKOP != obj))
		{
			obj.transform.parent = interactionSystem.transform;
			Rigidbody component = obj.GetComponent<Rigidbody>();
			if (component != null)
			{
				component.isKinematic = true;
			}
			LLCHGONACPD = obj.transform.position;
			LNFOEMNPFFD = obj.transform.rotation;
			FHBBDEPPPKA = 0f;
			ODEBEPEJCAA = 0f;
		}
	}

	private void OnGUI()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Space(GUIspace);
		if (!BJIFAJEFMOF)
		{
			if (GUILayout.Button("Pick Up " + obj.name))
			{
				interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.LeftHand, obj, HLJOCLGBCMH: false);
				interactionSystem.ELEADFNHLHE(FullBodyBipedEffector.RightHand, obj, HLJOCLGBCMH: false);
			}
		}
		else
		{
			GUILayout.BeginVertical();
			if (PHLFECIBOLK && GUILayout.Button("Release Right"))
			{
				interactionSystem.PKBCKJJBJNI(FullBodyBipedEffector.RightHand);
			}
			if (DGNMAOACKGO && GUILayout.Button("Release Left"))
			{
				interactionSystem.PKBCKJJBJNI(FullBodyBipedEffector.LeftHand);
			}
			if (GUILayout.Button("Drop " + obj.name))
			{
				interactionSystem.PFKIDBMGDED();
			}
			GUILayout.EndVertical();
		}
		GUILayout.EndHorizontal();
	}

	private void HEDCNIKFCDC(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP)
	{
		if (HPPGPPIBCAA == FullBodyBipedEffector.LeftHand && !(BJIKAOBMKOP != obj))
		{
			BMGHNNDMDAL();
			holdPoint.rotation = obj.transform.rotation;
		}
	}

	private void OnDrop(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP)
	{
		if (!BJIFAJEFMOF && !(BJIKAOBMKOP != obj))
		{
			obj.transform.parent = null;
			if (obj.GetComponent<Rigidbody>() != null)
			{
				obj.GetComponent<Rigidbody>().isKinematic = false;
			}
		}
	}

	private void LateUpdate()
	{
		if (BJIFAJEFMOF)
		{
			FHBBDEPPPKA = Mathf.SmoothDamp(FHBBDEPPPKA, 1f, ref ODEBEPEJCAA, pickUpTime);
			obj.transform.position = Vector3.Lerp(LLCHGONACPD, holdPoint.position, FHBBDEPPPKA);
			obj.transform.rotation = Quaternion.Lerp(LNFOEMNPFFD, holdPoint.rotation, FHBBDEPPPKA);
		}
	}

	private void OnDestroy()
	{
		if (!(this.interactionSystem == null))
		{
			InteractionSystem interactionSystem = this.interactionSystem;
			interactionSystem.OnInteractionStart = (InteractionSystem.KOHCGGALAHG)Delegate.Remove(interactionSystem.OnInteractionStart, new InteractionSystem.KOHCGGALAHG(HEDCNIKFCDC));
			InteractionSystem interactionSystem2 = this.interactionSystem;
			interactionSystem2.OnInteractionPause = (InteractionSystem.KOHCGGALAHG)Delegate.Remove(interactionSystem2.OnInteractionPause, new InteractionSystem.KOHCGGALAHG(HEAHGBMBIPL));
			InteractionSystem interactionSystem3 = this.interactionSystem;
			interactionSystem3.OnInteractionResume = (InteractionSystem.KOHCGGALAHG)Delegate.Remove(interactionSystem3.OnInteractionResume, new InteractionSystem.KOHCGGALAHG(OnDrop));
		}
	}
}
