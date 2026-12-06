using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

public class LookAtIKFixer : MonoBehaviour
{
	public GameObject character;

	public Transform brainTransform;

	public Transform targetTransform;

	public Transform charNearTargetTransform;

	public float followDuration = 0.3f;

	private Vector3 EBMEGHBMKNP = Vector3.zero;

	public float transitionFadeTime = 0.3f;

	[Range(0f, 1f)]
	public float lookAtRange = 0.5f;

	private bool BGHODADDIBB;

	public MorphController morphController;

	public Vector3 idleChestForward;

	public Vector3 idleHeadForward;

	private bool LENKKEIGNGP;

	[CompilerGenerated]
	private bool PEICBIKEPAM__BackingField = true;

	private LookAtIK PAFJKMAEENJ;

	private float JGAGCLLNMPE;

	private FixLookAtInitialPosition MADODMJGIJN;

	public bool MEPKDJMPKCO
	{
		get
		{
			return BGHODADDIBB;
		}
		set
		{
			BGHODADDIBB = value;
		}
	}

	public bool ADNGDECPLIP
	{
		get
		{
			return LENKKEIGNGP;
		}
		set
		{
			LENKKEIGNGP = value;
		}
	}

	public bool AFMOMHOKFHJ
	{
		[CompilerGenerated]
		get
		{
			return PEICBIKEPAM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PEICBIKEPAM__BackingField = value;
		}
	}

	private Vector3 DHFEAGKDCNN(Vector3 IBNENBGLHPN, Vector3 HBCENBONOPD, float MKLGCENPBKL)
	{
		return Vector3.SmoothDamp(IBNENBGLHPN, HBCENBONOPD, ref EBMEGHBMKNP, MKLGCENPBKL);
	}

	private void LateUpdate()
	{
		if (ADNGDECPLIP && MADODMJGIJN != null && PAFJKMAEENJ != null)
		{
			float num = Mathf.Clamp01(PAFJKMAEENJ.solver.IKPositionWeight);
			if (!Mathf.Approximately(num, 0f))
			{
				MADODMJGIJN.EFHJKEHIPMM(num);
			}
		}
	}

	private void Update()
	{
		if (AFMOMHOKFHJ && !(PAFJKMAEENJ == null) && !(targetTransform == null) && !(brainTransform == null) && !(charNearTargetTransform == null) && !(character == null))
		{
			if (MEPKDJMPKCO)
			{
				PAFJKMAEENJ.solver.IKPositionWeight = Mathf.SmoothDamp(PAFJKMAEENJ.solver.IKPositionWeight, 1f, ref JGAGCLLNMPE, transitionFadeTime);
			}
			else
			{
				PAFJKMAEENJ.solver.IKPositionWeight = Mathf.SmoothDamp(PAFJKMAEENJ.solver.IKPositionWeight, 0f, ref JGAGCLLNMPE, transitionFadeTime);
			}
			Vector3 forward = brainTransform.forward;
			Vector3 vector = brainTransform.position - charNearTargetTransform.position;
			Vector3 hBCENBONOPD = ((!(Vector3.Dot(-forward, idleChestForward) < lookAtRange)) ? vector : (idleHeadForward * vector.magnitude));
			Vector3 iBNENBGLHPN = targetTransform.position - charNearTargetTransform.position;
			Vector3 position = charNearTargetTransform.position + DHFEAGKDCNN(iBNENBGLHPN, hBCENBONOPD, followDuration);
			targetTransform.position = position;
		}
	}

	private void Start()
	{
		PAFJKMAEENJ = GetComponent<LookAtIK>();
		MADODMJGIJN = GetComponent<FixLookAtInitialPosition>();
	}

	private void OnEnable()
	{
		morphController = GetComponent<MorphController>();
		if (morphController != null)
		{
			morphController.enabled = true;
		}
	}

	private void OnDisable()
	{
		if (morphController != null)
		{
			morphController.enabled = false;
		}
	}
}
