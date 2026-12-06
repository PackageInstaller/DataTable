using Cinemachine;
using UnityEngine;
using UnityEngine.Animations;

public class ManualRotationFollowConstraint : MonoBehaviour
{
	public enum DKBHGJEIFNF
	{
		Full,
		YOnly
	}

	public enum PNAPPCMGIAF
	{
		LateUpdate,
		CinemachineCameraUpdated
	}

	public enum IDCDGLNLEAN
	{
		SourceIdentityTargetRotation,
		CaptureCurrent,
		ExplicitQuaternion
	}

	[SerializeField]
	private Transform source;

	[SerializeField]
	private DKBHGJEIFNF axisMode;

	[SerializeField]
	private PNAPPCMGIAF updateMode;

	[SerializeField]
	private IDCDGLNLEAN offsetMode;

	[SerializeField]
	private Vector3 sourceIdentityTargetEuler = Vector3.zero;

	[SerializeField]
	private Quaternion explicitQuaternionOffset = Quaternion.identity;

	[SerializeField]
	private CinemachineBrain filterBrain;

	[SerializeField]
	private Camera filterOutputCamera;

	[SerializeField]
	private bool disableLegacyRotationConstraintOnSetup;

	[SerializeField]
	private bool warnWhenNoCinemachineFilter = true;

	private Transform DBJOIDADKOE;

	private Quaternion OJMNJBPNIAA = Quaternion.identity;

	private bool COFHCDJNCKI;

	private bool CHFELLIMLPL;

	private bool LMCOKOHJLLM;

	private void PFPOIFKOLFF()
	{
		if (!CHFELLIMLPL)
		{
			CinemachineCore.CameraUpdatedEvent.AddListener(LDCAKOKDCCM);
			CHFELLIMLPL = true;
		}
	}

	private void OnDisable()
	{
		HKCMMDGJNFI();
	}

	private bool BOCLEHBIAJH(CinemachineBrain KPOAKJLILBO)
	{
		if (filterBrain != null)
		{
			return KPOAKJLILBO == filterBrain;
		}
		if (filterOutputCamera != null)
		{
			if (KPOAKJLILBO != null)
			{
				return KPOAKJLILBO.OutputCamera == filterOutputCamera;
			}
			return false;
		}
		if (warnWhenNoCinemachineFilter && !LMCOKOHJLLM)
		{
			Debug.LogWarning("ManualRotationFollowConstraint on " + name + " has no Cinemachine filter. It will accept all CameraUpdatedEvent callbacks.", this);
			LMCOKOHJLLM = true;
		}
		return true;
	}

	public void IALJMPCAFBC()
	{
		IALJMPCAFBC(source);
	}

	private void IALJMPCAFBC(Transform OFMLLOIPFCD)
	{
		if (!(OFMLLOIPFCD == null))
		{
			if (DBJOIDADKOE == null)
			{
				DBJOIDADKOE = transform;
			}
			if (axisMode == DKBHGJEIFNF.YOnly)
			{
				DAFEJJEHMIJ(OFMLLOIPFCD);
			}
			else
			{
				DBJOIDADKOE.rotation = OFMLLOIPFCD.rotation * AMOHBDEAJPD();
			}
		}
	}

	private void LDCAKOKDCCM(CinemachineBrain KPOAKJLILBO)
	{
		if (BOCLEHBIAJH(KPOAKJLILBO))
		{
			Transform transform = source;
			if (transform == null && KPOAKJLILBO != null && KPOAKJLILBO.OutputCamera != null)
			{
				transform = KPOAKJLILBO.OutputCamera.transform;
			}
			IALJMPCAFBC(transform);
		}
	}

	private void NJFGKBJBCPP()
	{
		if (isActiveAndEnabled)
		{
			if (updateMode == PNAPPCMGIAF.CinemachineCameraUpdated)
			{
				PFPOIFKOLFF();
			}
			else
			{
				HKCMMDGJNFI();
			}
		}
	}

	private void IOENJKPNLID()
	{
		COFHCDJNCKI = false;
		if (offsetMode == IDCDGLNLEAN.CaptureCurrent)
		{
			PIGADCBDAGB();
		}
	}

	public void GIKFJDMKIJP(Transform JMGECENOAFN, DKBHGJEIFNF OLNGCMFFCOM, PNAPPCMGIAF AHKNHDPJNKJ, Quaternion MKEMAJFGGCH, CinemachineBrain KODIBFBGKCO = null, Camera CPPCEHHBPOM = null, bool HIBENNLNHEE = false, bool DHLPDGCONAB = true)
	{
		source = JMGECENOAFN;
		axisMode = OLNGCMFFCOM;
		updateMode = AHKNHDPJNKJ;
		offsetMode = IDCDGLNLEAN.ExplicitQuaternion;
		explicitQuaternionOffset = MKEMAJFGGCH;
		filterBrain = KODIBFBGKCO;
		filterOutputCamera = CPPCEHHBPOM;
		disableLegacyRotationConstraintOnSetup = HIBENNLNHEE;
		MHICPAJHNMM(null);
		IOENJKPNLID();
		NJFGKBJBCPP();
		if (DHLPDGCONAB)
		{
			IALJMPCAFBC();
		}
	}

	public void PDCMDINCBIN(Transform JMGECENOAFN, DKBHGJEIFNF OLNGCMFFCOM, PNAPPCMGIAF AHKNHDPJNKJ, CinemachineBrain KODIBFBGKCO = null, Camera CPPCEHHBPOM = null, bool HIBENNLNHEE = false, bool DHLPDGCONAB = true)
	{
		source = JMGECENOAFN;
		axisMode = OLNGCMFFCOM;
		updateMode = AHKNHDPJNKJ;
		offsetMode = IDCDGLNLEAN.CaptureCurrent;
		filterBrain = KODIBFBGKCO;
		filterOutputCamera = CPPCEHHBPOM;
		disableLegacyRotationConstraintOnSetup = HIBENNLNHEE;
		MHICPAJHNMM(null);
		PIGADCBDAGB();
		NJFGKBJBCPP();
		if (DHLPDGCONAB)
		{
			IALJMPCAFBC();
		}
	}

	private void OnEnable()
	{
		DBJOIDADKOE = transform;
		NJFGKBJBCPP();
		IALJMPCAFBC();
	}

	private void LateUpdate()
	{
		if (updateMode == PNAPPCMGIAF.LateUpdate)
		{
			IALJMPCAFBC();
		}
	}

	private void MHICPAJHNMM(RotationConstraint GAPFEGMDNMM)
	{
		if (disableLegacyRotationConstraintOnSetup)
		{
			if (GAPFEGMDNMM == null)
			{
				GAPFEGMDNMM = GetComponent<RotationConstraint>();
			}
			if (GAPFEGMDNMM != null)
			{
				GAPFEGMDNMM.constraintActive = false;
			}
		}
	}

	private void Awake()
	{
		DBJOIDADKOE = transform;
		IOENJKPNLID();
	}

	public void NKNEIOMHCII(Transform JMGECENOAFN, DKBHGJEIFNF OLNGCMFFCOM, PNAPPCMGIAF AHKNHDPJNKJ, Vector3 NLJNFDIPPBC, CinemachineBrain KODIBFBGKCO = null, Camera CPPCEHHBPOM = null, bool HIBENNLNHEE = false, bool DHLPDGCONAB = true)
	{
		source = JMGECENOAFN;
		axisMode = OLNGCMFFCOM;
		updateMode = AHKNHDPJNKJ;
		offsetMode = IDCDGLNLEAN.SourceIdentityTargetRotation;
		sourceIdentityTargetEuler = NLJNFDIPPBC;
		filterBrain = KODIBFBGKCO;
		filterOutputCamera = CPPCEHHBPOM;
		disableLegacyRotationConstraintOnSetup = HIBENNLNHEE;
		MHICPAJHNMM(null);
		IOENJKPNLID();
		NJFGKBJBCPP();
		if (DHLPDGCONAB)
		{
			IALJMPCAFBC();
		}
	}

	private void HKCMMDGJNFI()
	{
		if (CHFELLIMLPL)
		{
			CinemachineCore.CameraUpdatedEvent.RemoveListener(LDCAKOKDCCM);
			CHFELLIMLPL = false;
		}
	}

	private void DAFEJJEHMIJ(Transform OFMLLOIPFCD)
	{
		Vector3 eulerAngles = AMOHBDEAJPD().eulerAngles;
		eulerAngles.y = OFMLLOIPFCD.eulerAngles.y + eulerAngles.y;
		DBJOIDADKOE.rotation = Quaternion.Euler(eulerAngles);
	}

	private void PIGADCBDAGB()
	{
		if (source == null)
		{
			OJMNJBPNIAA = Quaternion.identity;
			COFHCDJNCKI = false;
		}
		else
		{
			OJMNJBPNIAA = Quaternion.Inverse(source.rotation) * transform.rotation;
			COFHCDJNCKI = true;
		}
	}

	private Quaternion AMOHBDEAJPD()
	{
		switch (offsetMode)
		{
		case IDCDGLNLEAN.CaptureCurrent:
			if (!COFHCDJNCKI)
			{
				PIGADCBDAGB();
			}
			return OJMNJBPNIAA;
		case IDCDGLNLEAN.ExplicitQuaternion:
			return explicitQuaternionOffset;
		default:
			return Quaternion.Euler(sourceIdentityTargetEuler);
		}
	}

	public void PGPOOPHHKOE(Transform JMGECENOAFN, RotationConstraint GAPFEGMDNMM, DKBHGJEIFNF OLNGCMFFCOM, PNAPPCMGIAF AHKNHDPJNKJ, CinemachineBrain KODIBFBGKCO = null, Camera CPPCEHHBPOM = null, bool HIBENNLNHEE = true, bool DHLPDGCONAB = true)
	{
		source = JMGECENOAFN;
		axisMode = OLNGCMFFCOM;
		updateMode = AHKNHDPJNKJ;
		offsetMode = IDCDGLNLEAN.SourceIdentityTargetRotation;
		sourceIdentityTargetEuler = ((GAPFEGMDNMM != null) ? GAPFEGMDNMM.rotationAtRest : transform.eulerAngles);
		filterBrain = KODIBFBGKCO;
		filterOutputCamera = CPPCEHHBPOM;
		disableLegacyRotationConstraintOnSetup = HIBENNLNHEE;
		MHICPAJHNMM(GAPFEGMDNMM);
		IOENJKPNLID();
		NJFGKBJBCPP();
		if (DHLPDGCONAB)
		{
			IALJMPCAFBC();
		}
	}
}
