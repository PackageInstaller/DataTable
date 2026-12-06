using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class TouchWalls : MonoBehaviour
{
	[Serializable]
	public class EffectorLink
	{
		public bool enabled = true;

		public FullBodyBipedEffector effectorType;

		public InteractionObject interactionObject;

		public Transform spherecastFrom;

		public float spherecastRadius = 0.1f;

		public float minDistance = 0.3f;

		public float distanceMlp = 1f;

		public LayerMask touchLayers;

		public float lerpSpeed = 10f;

		public float minSwitchTime = 0.2f;

		public float releaseDistance = 0.4f;

		public bool sliding;

		private Vector3 raycastDirectionLocal;

		private float raycastDistance;

		private bool inTouch;

		private RaycastHit hit;

		private Vector3 targetPosition;

		private Quaternion targetRotation;

		private bool initiated;

		private float nextSwitchTime;

		private float speedF;

		public void Update(InteractionSystem JKPDMCKIHCL)
		{
			if (!initiated)
			{
				return;
			}
			Vector3 vector = spherecastFrom.TransformDirection(raycastDirectionLocal);
			hit.point = spherecastFrom.position + vector;
			bool flag = OLPIHJDIKMA(vector);
			if (!inTouch)
			{
				if (flag && Time.time > nextSwitchTime)
				{
					interactionObject.transform.parent = null;
					JKPDMCKIHCL.ELEADFNHLHE(effectorType, interactionObject, HLJOCLGBCMH: true);
					nextSwitchTime = Time.time + minSwitchTime / JKPDMCKIHCL.speed;
					targetPosition = hit.point;
					targetRotation = Quaternion.LookRotation(-hit.normal);
					interactionObject.transform.position = targetPosition;
					interactionObject.transform.rotation = targetRotation;
				}
			}
			else
			{
				if (!flag)
				{
					LPCBGGMBKJG(JKPDMCKIHCL);
				}
				else if (!JKPDMCKIHCL.GABIINNFGKN(effectorType) || sliding)
				{
					targetPosition = hit.point;
					targetRotation = Quaternion.LookRotation(-hit.normal);
				}
				if (Vector3.Distance(interactionObject.transform.position, hit.point) > releaseDistance)
				{
					if (flag)
					{
						targetPosition = hit.point;
						targetRotation = Quaternion.LookRotation(-hit.normal);
					}
					else
					{
						LPCBGGMBKJG(JKPDMCKIHCL);
					}
				}
			}
			float b = ((!inTouch || (JKPDMCKIHCL.GABIINNFGKN(effectorType) && interactionObject.transform.position == targetPosition)) ? 0f : 1f);
			speedF = Mathf.Lerp(speedF, b, Time.deltaTime * 3f * JKPDMCKIHCL.speed);
			float t = Time.deltaTime * lerpSpeed * speedF * JKPDMCKIHCL.speed;
			interactionObject.transform.position = Vector3.Lerp(interactionObject.transform.position, targetPosition, t);
			interactionObject.transform.rotation = Quaternion.Slerp(interactionObject.transform.rotation, targetRotation, t);
		}

		public void DIJEBFFMCGA(InteractionSystem JKPDMCKIHCL)
		{
			raycastDirectionLocal = spherecastFrom.InverseTransformDirection(interactionObject.transform.position - spherecastFrom.position);
			raycastDistance = Vector3.Distance(spherecastFrom.position, interactionObject.transform.position);
			JKPDMCKIHCL.OnInteractionStart = (InteractionSystem.KOHCGGALAHG)Delegate.Combine(JKPDMCKIHCL.OnInteractionStart, new InteractionSystem.KOHCGGALAHG(FEALHGLDJAL));
			JKPDMCKIHCL.OnInteractionResume = (InteractionSystem.KOHCGGALAHG)Delegate.Combine(JKPDMCKIHCL.OnInteractionResume, new InteractionSystem.KOHCGGALAHG(EENJCOGKMDO));
			JKPDMCKIHCL.OnInteractionStop = (InteractionSystem.KOHCGGALAHG)Delegate.Combine(JKPDMCKIHCL.OnInteractionStop, new InteractionSystem.KOHCGGALAHG(KIOLIDGNJJA));
			hit.normal = Vector3.forward;
			targetPosition = interactionObject.transform.position;
			targetRotation = interactionObject.transform.rotation;
			initiated = true;
		}

		private void FEALHGLDJAL(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP)
		{
			if (HPPGPPIBCAA == effectorType && !(BJIKAOBMKOP != interactionObject))
			{
				inTouch = true;
			}
		}

		private void KIOLIDGNJJA(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (this != null)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error near IL_0012: Invalid branch target*/;
		}

		public void BGEOHDGJPOC(InteractionSystem JKPDMCKIHCL)
		{
			if (initiated)
			{
				JKPDMCKIHCL.OnInteractionStart = (InteractionSystem.KOHCGGALAHG)Delegate.Remove(JKPDMCKIHCL.OnInteractionStart, new InteractionSystem.KOHCGGALAHG(FEALHGLDJAL));
				JKPDMCKIHCL.OnInteractionResume = (InteractionSystem.KOHCGGALAHG)Delegate.Remove(JKPDMCKIHCL.OnInteractionResume, new InteractionSystem.KOHCGGALAHG(EENJCOGKMDO));
				JKPDMCKIHCL.OnInteractionStop = (InteractionSystem.KOHCGGALAHG)Delegate.Remove(JKPDMCKIHCL.OnInteractionStop, new InteractionSystem.KOHCGGALAHG(KIOLIDGNJJA));
			}
		}

		private bool OLPIHJDIKMA(Vector3 MAFGBGEHLBJ)
		{
			if (!enabled)
			{
				return false;
			}
			bool result = Physics.SphereCast(spherecastFrom.position, spherecastRadius, MAFGBGEHLBJ, out hit, raycastDistance * distanceMlp, touchLayers);
			if (hit.distance < minDistance)
			{
				result = false;
			}
			return result;
		}

		private void EENJCOGKMDO(FullBodyBipedEffector HPPGPPIBCAA, InteractionObject BJIKAOBMKOP)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (this != null)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error near IL_0012: Invalid branch target*/;
		}

		private void LPCBGGMBKJG(InteractionSystem JKPDMCKIHCL)
		{
			interactionObject.transform.parent = JKPDMCKIHCL.transform;
			nextSwitchTime = Time.time + minSwitchTime / JKPDMCKIHCL.speed;
			if (JKPDMCKIHCL.GABIINNFGKN(effectorType))
			{
				JKPDMCKIHCL.PKBCKJJBJNI(effectorType);
				return;
			}
			speedF = 0f;
			targetPosition = hit.point;
			targetRotation = Quaternion.LookRotation(-hit.normal);
		}
	}

	public InteractionSystem interactionSystem;

	public EffectorLink[] effectorLinks;

	private void Start()
	{
		EffectorLink[] array = effectorLinks;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DIJEBFFMCGA(interactionSystem);
		}
	}

	private void FixedUpdate()
	{
		for (int i = 0; i < effectorLinks.Length; i++)
		{
			effectorLinks[i].Update(interactionSystem);
		}
	}

	private void OnDestroy()
	{
		if (interactionSystem != null)
		{
			for (int i = 0; i < effectorLinks.Length; i++)
			{
				effectorLinks[i].BGEOHDGJPOC(interactionSystem);
			}
		}
	}
}
