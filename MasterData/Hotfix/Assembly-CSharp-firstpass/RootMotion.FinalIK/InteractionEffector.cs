using System;
using System.Collections.Generic;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
public class InteractionEffector
{
	private Poser poser;

	private IKEffector effector;

	private float timer;

	private float length;

	private float weight;

	private float fadeInSpeed;

	private float defaultPositionWeight;

	private float defaultRotationWeight;

	private float defaultPull;

	private float defaultReach;

	private float defaultPush;

	private float defaultPushParent;

	private float defaultBendGoalWeight;

	private float resetTimer;

	private bool positionWeightUsed;

	private bool rotationWeightUsed;

	private bool pullUsed;

	private bool reachUsed;

	private bool pushUsed;

	private bool pushParentUsed;

	private bool bendGoalWeightUsed;

	private bool pickedUp;

	private bool defaults;

	private bool pickUpOnPostFBBIK;

	private Vector3 pickUpPosition;

	private Vector3 pausePositionRelative;

	private Quaternion pickUpRotation;

	private Quaternion pauseRotationRelative;

	private InteractionTarget interactionTarget;

	private Transform target;

	private List<bool> triggered = new List<bool>();

	private InteractionSystem interactionSystem;

	private bool started;

	public FullBodyBipedEffector effectorType { get; private set; }

	public bool isPaused { get; private set; }

	public InteractionObject interactionObject { get; private set; }

	public bool inInteraction => interactionObject != null;

	public float progress
	{
		get
		{
			if (!inInteraction)
			{
				return 0f;
			}
			if (length == 0f)
			{
				return 0f;
			}
			return timer / length;
		}
	}

	public void Update(Transform IIHMKDNGOAA, float GMLNMKJCLGK)
	{
		if (!inInteraction)
		{
			if (started)
			{
				isPaused = false;
				pickedUp = false;
				defaults = false;
				resetTimer = 1f;
				started = false;
			}
			return;
		}
		if (interactionTarget != null && !interactionTarget.rotateOnce)
		{
			interactionTarget.BPDALEJBNMO(effector.bone);
		}
		if (isPaused)
		{
			effector.position = target.TransformPoint(pausePositionRelative);
			effector.rotation = target.rotation * pauseRotationRelative;
			interactionObject.KHHAIAPMDAF(interactionSystem.PLCPKFDFEGJ.solver, effectorType, interactionTarget, timer, weight);
			return;
		}
		timer += Time.deltaTime * GMLNMKJCLGK * ((interactionTarget != null) ? interactionTarget.interactionSpeedMlp : 1f);
		weight = Mathf.Clamp(weight + Time.deltaTime * fadeInSpeed * GMLNMKJCLGK, 0f, 1f);
		bool CMCCLMMPLGI = false;
		bool KCILNKKMMAA = false;
		IGNCIACJDGG(NIGOMCKIIJB: true, out CMCCLMMPLGI, out KCILNKKMMAA);
		Vector3 b = (pickedUp ? interactionSystem.transform.TransformPoint(pickUpPosition) : target.position);
		Quaternion b2 = (pickedUp ? (interactionSystem.transform.rotation * pickUpRotation) : target.rotation);
		effector.position = Vector3.Lerp(effector.bone.position, b, weight);
		effector.rotation = Quaternion.Lerp(effector.bone.rotation, b2, weight);
		interactionObject.KHHAIAPMDAF(interactionSystem.PLCPKFDFEGJ.solver, effectorType, interactionTarget, timer, weight);
		if (CMCCLMMPLGI)
		{
			HCMFPKEGPIA(IIHMKDNGOAA);
		}
		if (KCILNKKMMAA)
		{
			FANBMNGPLKC();
		}
		float num = interactionObject.BDCJABPHONE(InteractionObject.WeightCurve.Type.PoserWeight, interactionTarget, timer);
		if (poser != null)
		{
			poser.weight = Mathf.Lerp(poser.weight, num, weight);
		}
		else if (num > 0f)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("InteractionObject " + interactionObject.name + " has a curve/multipler for Poser Weight, but the bone of effector " + effectorType.ToString() + " has no HandPoser/GenericPoser attached.", effector.bone);
		}
		if (timer >= length)
		{
			OFCHJEBIIKP();
		}
	}

	public bool EKELMLFAEFL()
	{
		if (!inInteraction)
		{
			return false;
		}
		isPaused = false;
		if (interactionSystem.OnInteractionResume != null)
		{
			interactionSystem.OnInteractionResume(effectorType, interactionObject);
		}
		return true;
	}

	private void DJGODJNKDIP()
	{
		defaultPositionWeight = interactionSystem.PLCPKFDFEGJ.solver.MFLOGMKLINF(effectorType).positionWeight;
		defaultRotationWeight = interactionSystem.PLCPKFDFEGJ.solver.MFLOGMKLINF(effectorType).rotationWeight;
		defaultPull = interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).pull;
		defaultReach = interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).reach;
		defaultPush = interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).push;
		defaultPushParent = interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).pushParent;
		defaultBendGoalWeight = interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).bendConstraint.weight;
	}

	public bool POHKNBMIBCE(float GMLNMKJCLGK)
	{
		if (inInteraction)
		{
			return false;
		}
		if (isPaused)
		{
			return false;
		}
		if (defaults)
		{
			return false;
		}
		resetTimer = Mathf.MoveTowards(resetTimer, 0f, Time.deltaTime * GMLNMKJCLGK);
		if (effector.isEndEffector)
		{
			if (pullUsed)
			{
				interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).pull = Mathf.Lerp(defaultPull, interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).pull, resetTimer);
			}
			if (reachUsed)
			{
				interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).reach = Mathf.Lerp(defaultReach, interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).reach, resetTimer);
			}
			if (pushUsed)
			{
				interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).push = Mathf.Lerp(defaultPush, interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).push, resetTimer);
			}
			if (pushParentUsed)
			{
				interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).pushParent = Mathf.Lerp(defaultPushParent, interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).pushParent, resetTimer);
			}
			if (bendGoalWeightUsed)
			{
				interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).bendConstraint.weight = Mathf.Lerp(defaultBendGoalWeight, interactionSystem.PLCPKFDFEGJ.solver.KGDIFAOBBJA(effectorType).bendConstraint.weight, resetTimer);
			}
		}
		if (positionWeightUsed)
		{
			effector.positionWeight = Mathf.Lerp(defaultPositionWeight, effector.positionWeight, resetTimer);
		}
		if (rotationWeightUsed)
		{
			effector.rotationWeight = Mathf.Lerp(defaultRotationWeight, effector.rotationWeight, resetTimer);
		}
		if (resetTimer <= 0f)
		{
			pullUsed = false;
			reachUsed = false;
			pushUsed = false;
			pushParentUsed = false;
			positionWeightUsed = false;
			rotationWeightUsed = false;
			bendGoalWeightUsed = false;
			defaults = true;
		}
		return true;
	}

	public bool FANBMNGPLKC()
	{
		if (!inInteraction)
		{
			return false;
		}
		isPaused = true;
		pausePositionRelative = target.InverseTransformPoint(effector.position);
		pauseRotationRelative = Quaternion.Inverse(target.rotation) * effector.rotation;
		if (interactionSystem.OnInteractionPause != null)
		{
			interactionSystem.OnInteractionPause(effectorType, interactionObject);
		}
		return true;
	}

	private void IGNCIACJDGG(bool NIGOMCKIIJB, out bool CMCCLMMPLGI, out bool KCILNKKMMAA)
	{
		CMCCLMMPLGI = false;
		KCILNKKMMAA = false;
		for (int i = 0; i < triggered.Count; i++)
		{
			if (triggered.get_Item(i) || (NIGOMCKIIJB && !(interactionObject.events[i].time < timer)))
			{
				continue;
			}
			interactionObject.events[i].GPIJEPMACPH(effector.bone);
			if (interactionObject.events[i].pickUp)
			{
				if (timer >= interactionObject.events[i].time)
				{
					timer = interactionObject.events[i].time;
				}
				CMCCLMMPLGI = true;
			}
			if (interactionObject.events[i].pause)
			{
				if (timer >= interactionObject.events[i].time)
				{
					timer = interactionObject.events[i].time;
				}
				KCILNKKMMAA = true;
			}
			if (interactionSystem.OnInteractionEvent != null)
			{
				interactionSystem.OnInteractionEvent(effectorType, interactionObject, interactionObject.events[i]);
			}
			triggered.set_Item(i, true);
		}
	}

	public bool OFCHJEBIIKP()
	{
		if (!inInteraction)
		{
			return false;
		}
		bool CMCCLMMPLGI = false;
		bool KCILNKKMMAA = false;
		IGNCIACJDGG(NIGOMCKIIJB: false, out CMCCLMMPLGI, out KCILNKKMMAA);
		if (interactionSystem.OnInteractionStop != null)
		{
			interactionSystem.OnInteractionStop(effectorType, interactionObject);
		}
		if (interactionTarget != null)
		{
			interactionTarget.KDILDDJFJJM();
		}
		interactionObject = null;
		weight = 0f;
		timer = 0f;
		isPaused = false;
		target = null;
		defaults = false;
		resetTimer = 1f;
		if (poser != null && !pickedUp)
		{
			poser.weight = 0f;
		}
		pickedUp = false;
		started = false;
		return true;
	}

	public bool Start(InteractionObject BJIKAOBMKOP, string LCHEENAAGGA, float GHPNFLGBKDD, bool HLJOCLGBCMH)
	{
		if (!inInteraction)
		{
			effector.position = effector.bone.position;
			effector.rotation = effector.bone.rotation;
		}
		else
		{
			if (!HLJOCLGBCMH)
			{
				return false;
			}
			defaults = false;
		}
		target = BJIKAOBMKOP.JOIDHDMLHHC(effectorType, LCHEENAAGGA);
		if (target == null)
		{
			return false;
		}
		interactionTarget = target.GetComponent<InteractionTarget>();
		interactionObject = BJIKAOBMKOP;
		if (interactionSystem.OnInteractionStart != null)
		{
			interactionSystem.OnInteractionStart(effectorType, BJIKAOBMKOP);
		}
		BJIKAOBMKOP.OEJAMLCPNBF(interactionSystem);
		triggered.Clear();
		for (int i = 0; i < BJIKAOBMKOP.events.Length; i++)
		{
			triggered.Add(item: false);
		}
		if (poser != null)
		{
			if (poser.poseRoot == null)
			{
				poser.weight = 0f;
			}
			if (interactionTarget != null)
			{
				poser.poseRoot = target.transform;
			}
			else
			{
				poser.poseRoot = null;
			}
			poser.FNLPLBONOIB();
		}
		positionWeightUsed = BJIKAOBMKOP.KOKDJLMCCBG(InteractionObject.WeightCurve.Type.PositionWeight);
		rotationWeightUsed = BJIKAOBMKOP.KOKDJLMCCBG(InteractionObject.WeightCurve.Type.RotationWeight);
		pullUsed = BJIKAOBMKOP.KOKDJLMCCBG(InteractionObject.WeightCurve.Type.Pull);
		reachUsed = BJIKAOBMKOP.KOKDJLMCCBG(InteractionObject.WeightCurve.Type.Reach);
		pushUsed = BJIKAOBMKOP.KOKDJLMCCBG(InteractionObject.WeightCurve.Type.Push);
		pushParentUsed = BJIKAOBMKOP.KOKDJLMCCBG(InteractionObject.WeightCurve.Type.PushParent);
		bendGoalWeightUsed = BJIKAOBMKOP.KOKDJLMCCBG(InteractionObject.WeightCurve.Type.BendGoalWeight);
		if (defaults)
		{
			DJGODJNKDIP();
		}
		timer = 0f;
		weight = 0f;
		fadeInSpeed = ((GHPNFLGBKDD > 0f) ? (1f / GHPNFLGBKDD) : 1000f);
		length = BJIKAOBMKOP.JKGKBGCPPDN;
		isPaused = false;
		pickedUp = false;
		pickUpPosition = Vector3.zero;
		pickUpRotation = Quaternion.identity;
		if (interactionTarget != null)
		{
			interactionTarget.BPDALEJBNMO(effector.bone);
		}
		started = true;
		return true;
	}

	public void MDNCLFHHLMF()
	{
		if (inInteraction)
		{
			float num = interactionObject.BDCJABPHONE(InteractionObject.WeightCurve.Type.RotateBoneWeight, interactionTarget, timer) * weight;
			if (num > 0f)
			{
				Quaternion b = (pickedUp ? (interactionSystem.transform.rotation * pickUpRotation) : effector.rotation);
				Quaternion quaternion = Quaternion.Slerp(effector.bone.rotation, b, num * num);
				effector.bone.localRotation = Quaternion.Inverse(effector.bone.parent.rotation) * quaternion;
			}
			if (pickUpOnPostFBBIK)
			{
				Vector3 position = effector.bone.position;
				effector.bone.position = interactionSystem.transform.TransformPoint(pickUpPosition);
				interactionObject.EFIIBMACMDD.parent = effector.bone;
				effector.bone.position = position;
				pickUpOnPostFBBIK = false;
			}
		}
	}

	public InteractionEffector(FullBodyBipedEffector HPPGPPIBCAA)
	{
		effectorType = HPPGPPIBCAA;
	}

	private void HCMFPKEGPIA(Transform IIHMKDNGOAA)
	{
		pickUpPosition = IIHMKDNGOAA.InverseTransformPoint(effector.position);
		pickUpRotation = Quaternion.Inverse(interactionSystem.transform.rotation) * effector.rotation;
		pickUpOnPostFBBIK = true;
		pickedUp = true;
		Rigidbody component = interactionObject.EFIIBMACMDD.GetComponent<Rigidbody>();
		if (component != null)
		{
			if (!component.isKinematic)
			{
				component.isKinematic = true;
			}
			Collider component2 = IIHMKDNGOAA.GetComponent<Collider>();
			if (component2 != null)
			{
				Collider[] componentsInChildren = interactionObject.EFIIBMACMDD.GetComponentsInChildren<Collider>();
				foreach (Collider collider in componentsInChildren)
				{
					if (!collider.isTrigger && collider.enabled)
					{
						Physics.IgnoreCollision(component2, collider);
					}
				}
			}
		}
		if (interactionSystem.OnInteractionPickUp != null)
		{
			interactionSystem.OnInteractionPickUp(effectorType, interactionObject);
		}
	}

	public void DIJEBFFMCGA(InteractionSystem JKPDMCKIHCL)
	{
		interactionSystem = JKPDMCKIHCL;
		effector = JKPDMCKIHCL.PLCPKFDFEGJ.solver.MFLOGMKLINF(effectorType);
		poser = effector.bone.GetComponent<Poser>();
		DJGODJNKDIP();
	}
}
