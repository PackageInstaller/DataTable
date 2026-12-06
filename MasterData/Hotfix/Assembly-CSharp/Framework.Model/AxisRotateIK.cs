using CommonFrameWork;
using UnityEngine;

namespace Framework.Model;

[DefaultExecutionOrder(9997)]
public class AxisRotateIK : MonoBehaviour
{
	[SerializeField]
	private Transform Target;

	[SerializeField]
	private Transform RotateTransform;

	[SerializeField]
	[Range(0f, 1f)]
	private float Weight;

	private EIHDBNODNHE NCMBBBNHGMC;

	public Axis m_RotateAxis;

	private Vector3 ECCCMGHEHLC;

	private Vector3[] CBFMOBNHDID = new Vector3[3]
	{
		Vector3.right,
		Vector3.forward,
		Vector3.up
	};

	private Vector3 LMIOINEHBON;

	[Range(0f, 1f)]
	private float BCMHIKPKEPE;

	private Vector3 HBGBLFPPGHN;

	private Vector3 FIJGKDJFAMF;

	public void JAGENCAIHDA(float MKLGCENPBKL = 0.25f)
	{
		if (MKLGCENPBKL > 0f && Target != null)
		{
			JLDODGDMNFG(0f, KOIOGLNOFPH: false, MKLGCENPBKL);
		}
		else
		{
			FMIFFBLGHPL(0f);
		}
	}

	public void JLDODGDMNFG(float IMBDBDFDNLH, bool KOIOGLNOFPH = false, float MKLGCENPBKL = 0.25f, DLKCFCPAFPC PAPJDGEPNMB = DLKCFCPAFPC.linear)
	{
		if (KOIOGLNOFPH || NCMBBBNHGMC == null || !Mathf.Approximately(NCMBBBNHGMC.BHPNAHLMIHE, IMBDBDFDNLH) || NCMBBBNHGMC.MKLGCENPBKL - NCMBBBNHGMC.GFALIFMFPKC > MKLGCENPBKL)
		{
			NCMBBBNHGMC = new EIHDBNODNHE(Weight, Mathf.Clamp01(IMBDBDFDNLH), MKLGCENPBKL, PAPJDGEPNMB);
		}
	}

	private void Awake()
	{
		HBGBLFPPGHN = RotateTransform.localEulerAngles;
		Target = new GameObject("AxisRotataeIK_target").transform;
		Target.SetParent(transform);
	}

	private void LateUpdate()
	{
		if (Target != null && Weight > 0.01f)
		{
			if (Vector3.SqrMagnitude(LMIOINEHBON - Target.position) > 0.7f || !Mathf.Approximately(Weight, BCMHIKPKEPE))
			{
				BBMGOEKILDN(RotateTransform, Target.position, CBFMOBNHDID[(int)m_RotateAxis]);
				LMIOINEHBON = Target.position;
				BCMHIKPKEPE = Weight;
			}
			else
			{
				RotateTransform.localEulerAngles = FIJGKDJFAMF;
			}
		}
	}

	private void OnDestroy()
	{
		NCMBBBNHGMC = null;
		Object.Destroy(Target);
	}

	public void FMIFFBLGHPL(float HKBKMKOIBMD)
	{
		Weight = HKBKMKOIBMD;
	}

	public void MLCBIPNBJLE(Vector3 HIBJHKBGELE)
	{
		Target.position = HIBJHKBGELE;
	}

	private void BBMGOEKILDN(Transform OCFPBMHKNFO, Vector3 GPHDCFACILF, Vector3 AFLKHJEBHCL)
	{
		Quaternion rotation = OCFPBMHKNFO.rotation;
		Vector3 vector = GPHDCFACILF - OCFPBMHKNFO.position;
		Vector3 vector2 = OCFPBMHKNFO.rotation * AFLKHJEBHCL;
		Vector3 normalized = Vector3.Cross(vector2, vector).normalized;
		float angle = Vector3.Angle(vector2, vector) * Weight;
		OCFPBMHKNFO.rotation = Quaternion.AngleAxis(angle, normalized) * rotation;
		switch (m_RotateAxis)
		{
		case Axis.X:
			FIJGKDJFAMF = new Vector3(OCFPBMHKNFO.localEulerAngles.x, HBGBLFPPGHN.y, HBGBLFPPGHN.z);
			OCFPBMHKNFO.localEulerAngles = FIJGKDJFAMF;
			break;
		case Axis.Y:
			FIJGKDJFAMF = new Vector3(HBGBLFPPGHN.x, OCFPBMHKNFO.localEulerAngles.y, HBGBLFPPGHN.z);
			OCFPBMHKNFO.localEulerAngles = FIJGKDJFAMF;
			break;
		case Axis.Z:
			FIJGKDJFAMF = new Vector3(HBGBLFPPGHN.x, HBGBLFPPGHN.y, OCFPBMHKNFO.localEulerAngles.z);
			OCFPBMHKNFO.localEulerAngles = FIJGKDJFAMF;
			break;
		}
	}

	private void Update()
	{
		if (NCMBBBNHGMC != null)
		{
			NCMBBBNHGMC.Update(Time.deltaTime);
			Weight = NCMBBBNHGMC.IMBDBDFDNLH;
			if (NCMBBBNHGMC.OGLKPEKPCIA)
			{
				NCMBBBNHGMC = null;
			}
		}
	}

	public void MLCBIPNBJLE(HBLOAPNMMHD IEELGIJIDAL)
	{
		if (IEELGIJIDAL.NLCEOGLCJCH == KJJGJOKJEMG.eRole)
		{
			HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(IEELGIJIDAL.GPNEDNDNELJ);
			Target.position = hCMEGELGGDA.JEMOHMDKCNI.HFGLPCNFDFP().position;
		}
		else if (IEELGIJIDAL.NLCEOGLCJCH == KJJGJOKJEMG.eBodyPart)
		{
			BOJFGPGNBNC fPGEFLMBLHH = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(IEELGIJIDAL.GPNEDNDNELJ).AEMIODFJKKJ as BOJFGPGNBNC;
			Target.position = fPGEFLMBLHH.HFGLPCNFDFP().position;
		}
		else
		{
			NCNLJOAEJGK nCNLJOAEJGK = IEELGIJIDAL.MIBCJKCDMDG();
			Target.position = nCNLJOAEJGK.DNDDFBCEICN;
		}
	}
}
