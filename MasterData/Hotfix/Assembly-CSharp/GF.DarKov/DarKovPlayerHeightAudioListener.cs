using Cinemachine;
using CriWare;
using UnityEngine;

namespace GF.DarKov;

public class DarKovPlayerHeightAudioListener : CriAtomListener
{
	public float heightOffset;

	private const float LNPPHELLPIL = 0.0001f;

	private Camera NOBOLIFIBCB;

	private CriAtomListener PCNOGPDLDGO;

	private bool BNCMCPKCOOD;

	private bool CLFBJPDOPAN;

	private bool DDCEIIGCNGG;

	private bool PLOOOEBJIFM;

	private int FBFOGHAHNAE;

	private float EBKONDAHMFG;

	private float EHEBOKAAAEN;

	private Vector3 FEEBONNBANC;

	private Vector3 FFNOPKEKAEN;

	public override void CriInternalLateUpdate()
	{
	}

	private Vector3 MKHMHKNJBIN(Camera NBKOHMKKJII)
	{
		Vector3 position = NBKOHMKKJII.transform.position;
		Vector3 forward = NBKOHMKKJII.transform.forward;
		PMNDGJJMIOH pMNDGJJMIOH = PHLALMOHEID.NJDAHKKCOKB;
		if (pMNDGJJMIOH == null || pMNDGJJMIOH.AGKLHECLKBL == null || !KHJMECKLPGG(heightOffset) || Mathf.Abs(forward.y) < 0.0001f)
		{
			return position;
		}
		float num = pMNDGJJMIOH.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI.y + heightOffset;
		float num2 = (num - position.y) / forward.y;
		if (!KHJMECKLPGG(num) || !KHJMECKLPGG(num2) || num2 < 0f)
		{
			return position;
		}
		Vector3 vector = position + forward * num2;
		if (!KHJMECKLPGG(vector))
		{
			return position;
		}
		return vector;
	}

	private void MJCBGPNJAEB()
	{
		if (!BNCMCPKCOOD || !isActive || nativeListener == null)
		{
			return;
		}
		Vector3 vector = MKHMHKNJBIN(NOBOLIFIBCB);
		transform.SetPositionAndRotation(vector, NOBOLIFIBCB.transform.rotation);
		float time = Time.time;
		if (DDCEIIGCNGG && FBFOGHAHNAE != Time.frameCount)
		{
			FFNOPKEKAEN = FEEBONNBANC;
			EHEBOKAAAEN = EBKONDAHMFG;
			PLOOOEBJIFM = true;
		}
		float num = time - EHEBOKAAAEN;
		Vector3 iMBDBDFDNLH = Vector3.zero;
		if (PLOOOEBJIFM && KHJMECKLPGG(num) && num > 0f)
		{
			iMBDBDFDNLH = (vector - FFNOPKEKAEN) / num;
			if (!KHJMECKLPGG(iMBDBDFDNLH))
			{
				iMBDBDFDNLH = Vector3.zero;
			}
		}
		DDCEIIGCNGG = true;
		FBFOGHAHNAE = Time.frameCount;
		EBKONDAHMFG = time;
		FEEBONNBANC = vector;
		Vector3 forward = NOBOLIFIBCB.transform.forward;
		Vector3 up = NOBOLIFIBCB.transform.up;
		nativeListener.SetPosition(vector.x, vector.y, vector.z);
		nativeListener.SetVelocity(iMBDBDFDNLH.x, iMBDBDFDNLH.y, iMBDBDFDNLH.z);
		nativeListener.SetOrientation(forward.x, forward.y, forward.z, up.x, up.y, up.z);
		nativeListener.Update();
	}

	internal void MOHBCBPFHOK(Camera NBKOHMKKJII)
	{
		if (!GFHDCDNOHOJ(NBKOHMKKJII) || !CriAtomPlugin.IsLibraryInitialized())
		{
			GPEJFPNDJJG();
		}
		else if (BNCMCPKCOOD)
		{
			if (!isActive)
			{
				FFCKABEEGJN();
			}
			else if (!(NOBOLIFIBCB == NBKOHMKKJII))
			{
				NOBOLIFIBCB = NBKOHMKKJII;
				FFCKABEEGJN();
				MJCBGPNJAEB();
			}
		}
		else
		{
			NOBOLIFIBCB = NBKOHMKKJII;
			CriAtomListener component = NBKOHMKKJII.GetComponent<CriAtomListener>();
			PCNOGPDLDGO = ((component != null && component.isActive) ? component : null);
			transform.SetPositionAndRotation(MKHMHKNJBIN(NBKOHMKKJII), NBKOHMKKJII.transform.rotation);
			FFCKABEEGJN();
			BNCMCPKCOOD = true;
			enabled = true;
			ActivateListener();
			MJCBGPNJAEB();
		}
	}

	protected override void OnDisable()
	{
		bool bNCMCPKCOOD = BNCMCPKCOOD;
		BNCMCPKCOOD = false;
		if (CLFBJPDOPAN)
		{
			CinemachineCore.CameraUpdatedEvent.RemoveListener(EKKCDFECDOE);
			CLFBJPDOPAN = false;
		}
		FFCKABEEGJN();
		base.OnDisable();
		if (bNCMCPKCOOD)
		{
			KJOBHNKCLDC();
		}
		NOBOLIFIBCB = null;
		PCNOGPDLDGO = null;
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	protected override void OnEnable()
	{
		activateListenerOnEnable = false;
		base.OnEnable();
		CinemachineCore.CameraUpdatedEvent.AddListener(EKKCDFECDOE);
		CLFBJPDOPAN = true;
		if (!BNCMCPKCOOD)
		{
			isActive = false;
		}
	}

	internal void GPEJFPNDJJG()
	{
		enabled = false;
	}

	private static bool KHJMECKLPGG(Vector3 IMBDBDFDNLH)
	{
		if (KHJMECKLPGG(IMBDBDFDNLH.x) && KHJMECKLPGG(IMBDBDFDNLH.y))
		{
			return KHJMECKLPGG(IMBDBDFDNLH.z);
		}
		return false;
	}

	private void KJOBHNKCLDC()
	{
		if (!CriAtomPlugin.IsLibraryInitialized())
		{
			return;
		}
		Camera main = Camera.main;
		CriAtomListener criAtomListener = null;
		if (GFHDCDNOHOJ(main))
		{
			criAtomListener = main.GetComponent<CriAtomListener>();
			if (criAtomListener == null)
			{
				criAtomListener = main.gameObject.AddComponent<CriAtomListener>();
			}
		}
		else if (PCNOGPDLDGO != null && GFHDCDNOHOJ(PCNOGPDLDGO.GetComponent<Camera>()))
		{
			criAtomListener = PCNOGPDLDGO;
		}
		if (criAtomListener != null && criAtomListener != this && criAtomListener.isActiveAndEnabled)
		{
			criAtomListener.ActivateListener(exclusive: false);
		}
	}

	private void EKKCDFECDOE(CinemachineBrain KPOAKJLILBO)
	{
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		if (!BNCMCPKCOOD || KPOAKJLILBO == null || KPOAKJLILBO.OutputCamera != camera)
		{
			return;
		}
		if (!GFHDCDNOHOJ(camera) || !CriAtomPlugin.IsLibraryInitialized())
		{
			GPEJFPNDJJG();
			return;
		}
		if (!isActive)
		{
			FFCKABEEGJN();
			return;
		}
		if (NOBOLIFIBCB != camera)
		{
			NOBOLIFIBCB = camera;
			FFCKABEEGJN();
		}
		MJCBGPNJAEB();
	}

	internal static bool GFHDCDNOHOJ(Camera NBKOHMKKJII)
	{
		if (NBKOHMKKJII == null || !NBKOHMKKJII.isActiveAndEnabled)
		{
			return false;
		}
		Transform transform = NBKOHMKKJII.transform;
		Quaternion rotation = transform.rotation;
		if (KHJMECKLPGG(transform.position) && KHJMECKLPGG(transform.forward) && KHJMECKLPGG(transform.up) && KHJMECKLPGG(rotation.x) && KHJMECKLPGG(rotation.y) && KHJMECKLPGG(rotation.z))
		{
			return KHJMECKLPGG(rotation.w);
		}
		return false;
	}

	private void FFCKABEEGJN()
	{
		DDCEIIGCNGG = false;
		PLOOOEBJIFM = false;
	}
}
