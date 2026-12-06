using Cinemachine;
using UnityEngine;

public class ManualTransformFollowConstraint : MonoBehaviour
{
	public enum NIMDNINABOJ
	{
		LateUpdate,
		CinemachineCameraUpdated
	}

	public enum POILKOOABFH
	{
		Explicit,
		CaptureCurrent,
		DeferredCaptureCurrent
	}

	[SerializeField]
	private Transform source;

	[SerializeField]
	private NIMDNINABOJ updateMode;

	[SerializeField]
	private POILKOOABFH offsetMode = POILKOOABFH.CaptureCurrent;

	[SerializeField]
	private Vector3 positionOffset;

	[SerializeField]
	private Quaternion rotationOffset = Quaternion.identity;

	[SerializeField]
	private CinemachineBrain filterBrain;

	[SerializeField]
	private Camera filterOutputCamera;

	private Transform GDLEOKDBOJD;

	private bool BKDPENOABCK;

	private bool CHFELLIMLPL;

	private bool LMCOKOHJLLM;

	public Transform FOGGPDJOKBP => source;

	public NIMDNINABOJ GFJBHLKCIAH => updateMode;

	public POILKOOABFH DIGHOOBELBB => offsetMode;

	public Vector3 CIJKGDLJJHE => positionOffset;

	public Quaternion NLOHHMDLMDA => rotationOffset;

	public bool LKCGMOBIELK => BKDPENOABCK;

	public void HPCCBMJOMHO()
	{
		HKCMMDGJNFI();
		source = null;
		filterBrain = null;
		filterOutputCamera = null;
		BKDPENOABCK = false;
		LMCOKOHJLLM = false;
	}

	public bool PIGADCBDAGB()
	{
		Transform transform = source;
		if (transform == null)
		{
			BKDPENOABCK = false;
			return false;
		}
		if (GDLEOKDBOJD == null)
		{
			GDLEOKDBOJD = base.transform;
		}
		positionOffset = transform.InverseTransformPoint(GDLEOKDBOJD.position);
		rotationOffset = Quaternion.Inverse(transform.rotation) * GDLEOKDBOJD.rotation;
		BKDPENOABCK = true;
		return true;
	}

	public void KFHLFDIAHNI(Transform JMGECENOAFN, NIMDNINABOJ AHKNHDPJNKJ, Vector3 MKONMOLNMOE, Quaternion LIOLAOBNMMC, CinemachineBrain KODIBFBGKCO = null, Camera CPPCEHHBPOM = null, bool DHLPDGCONAB = true)
	{
		OKKCCPOEPCF(JMGECENOAFN, AHKNHDPJNKJ, POILKOOABFH.Explicit, KODIBFBGKCO, CPPCEHHBPOM);
		positionOffset = MKONMOLNMOE;
		rotationOffset = LIOLAOBNMMC;
		BKDPENOABCK = true;
		NJFGKBJBCPP();
		if (DHLPDGCONAB)
		{
			KKCKOJDNHDD();
		}
	}

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB1*/;
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB1*/;
	}

	public void NCDCFBKBGBL(Transform JMGECENOAFN, NIMDNINABOJ AHKNHDPJNKJ, CinemachineBrain KODIBFBGKCO = null, Camera CPPCEHHBPOM = null)
	{
		OKKCCPOEPCF(JMGECENOAFN, AHKNHDPJNKJ, POILKOOABFH.DeferredCaptureCurrent, KODIBFBGKCO, CPPCEHHBPOM);
		NJFGKBJBCPP();
	}

	private bool BOCLEHBIAJH(CinemachineBrain KPOAKJLILBO)
	{
		bool flag = filterBrain != null;
		bool flag2 = filterOutputCamera != null;
		if (!flag && !flag2)
		{
			if (!LMCOKOHJLLM)
			{
				Debug.LogWarning("ManualTransformFollowConstraint on " + name + " has no Cinemachine filter; updates are skipped.", this);
				LMCOKOHJLLM = true;
			}
			return false;
		}
		if (!flag || !(KPOAKJLILBO == filterBrain))
		{
			if (flag2 && KPOAKJLILBO != null)
			{
				return KPOAKJLILBO.OutputCamera == filterOutputCamera;
			}
			return false;
		}
		return true;
	}

	private void LDCAKOKDCCM(CinemachineBrain KPOAKJLILBO)
	{
		if (BOCLEHBIAJH(KPOAKJLILBO))
		{
			KKCKOJDNHDD();
		}
	}

	private void NJFGKBJBCPP()
	{
		bool flag = filterBrain != null || filterOutputCamera != null;
		if ((isActiveAndEnabled && updateMode == NIMDNINABOJ.CinemachineCameraUpdated) & flag)
		{
			PFPOIFKOLFF();
		}
		else
		{
			HKCMMDGJNFI();
		}
	}

	private void Awake()
	{
		GDLEOKDBOJD = transform;
		KKPCKNHPMDJ();
	}

	private void KKPCKNHPMDJ()
	{
		BKDPENOABCK = offsetMode == POILKOOABFH.Explicit;
		if (offsetMode == POILKOOABFH.CaptureCurrent)
		{
			PIGADCBDAGB();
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

	private void OnEnable()
	{
		GDLEOKDBOJD = transform;
		NJFGKBJBCPP();
		if (updateMode == NIMDNINABOJ.LateUpdate)
		{
			KKCKOJDNHDD();
		}
	}

	public void KKCKOJDNHDD()
	{
		Transform transform = source;
		if (!(transform == null) && (BKDPENOABCK || PIGADCBDAGB()))
		{
			if (GDLEOKDBOJD == null)
			{
				GDLEOKDBOJD = base.transform;
			}
			Vector3 position = transform.TransformPoint(positionOffset);
			Quaternion rotation = transform.rotation * rotationOffset;
			GDLEOKDBOJD.SetPositionAndRotation(position, rotation);
		}
	}

	private void PFPOIFKOLFF()
	{
		if (!CHFELLIMLPL)
		{
			CinemachineCore.CameraUpdatedEvent.AddListener(LDCAKOKDCCM);
			CHFELLIMLPL = true;
		}
	}

	private void OKKCCPOEPCF(Transform JMGECENOAFN, NIMDNINABOJ AHKNHDPJNKJ, POILKOOABFH NHDCIMADEDL, CinemachineBrain KODIBFBGKCO, Camera CPPCEHHBPOM)
	{
		source = JMGECENOAFN;
		updateMode = AHKNHDPJNKJ;
		offsetMode = NHDCIMADEDL;
		filterBrain = KODIBFBGKCO;
		filterOutputCamera = CPPCEHHBPOM;
		BKDPENOABCK = false;
		LMCOKOHJLLM = false;
	}

	public void PDCMDINCBIN(Transform JMGECENOAFN, NIMDNINABOJ AHKNHDPJNKJ, CinemachineBrain KODIBFBGKCO = null, Camera CPPCEHHBPOM = null, bool DHLPDGCONAB = true)
	{
		OKKCCPOEPCF(JMGECENOAFN, AHKNHDPJNKJ, POILKOOABFH.CaptureCurrent, KODIBFBGKCO, CPPCEHHBPOM);
		PIGADCBDAGB();
		NJFGKBJBCPP();
		if (DHLPDGCONAB)
		{
			KKCKOJDNHDD();
		}
	}

	private void LateUpdate()
	{
		if (updateMode == NIMDNINABOJ.LateUpdate)
		{
			KKCKOJDNHDD();
		}
	}
}
