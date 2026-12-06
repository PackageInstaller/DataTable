using RootMotion.FinalIK;
using UnityEngine;

namespace GF.DarKov;

public class DarkovAimIK : AimIK
{
	private const string NNDGIGLCFHM = "瞄准模式";

	private const string HCKIODOIFJF = "人形参数";

	private const string OKMLNJADNJL = "机械参数";

	private const string MOJGHNDLBEO = "调试绘制";

	[SerializeField]
	private MHGEPBNMPMB _aimMode;

	[SerializeField]
	[Tooltip("叠加在胸点上的竖直偏移，作为本单位射向与 IK 的起算点(ResolveFireOrigin)。枪口远高于胸点的单位(如炮台)填正值，默认 0")]
	private float _referenceHeightOffset;

	[Tooltip("叠加到瞄准轴上的局部偏移，用于微调据枪姿态")]
	public Vector3 localOffset = Vector3.zero;

	[Tooltip("可选。运行时由 DarKovAniCtrl 自动指向模型根，一般无需手填")]
	public Transform axisReference;

	[Tooltip("水平回转轴，绕垂直轴旋转，带动其下全部结构")]
	[SerializeField]
	private Transform _yawBone;

	[SerializeField]
	[Tooltip("可选。俯仰轴，绕水平轴旋转；留空则由旋转骨兼任，整体一起俯仰")]
	private Transform _pitchBone;

	[Tooltip("左=俯角下限(负)，右=仰角上限(正)。收得过紧的表现是「够不到目标」，易被误判为 IK 失效")]
	[PMDFLGNELHJ(-90f, 90f)]
	[SerializeField]
	private Vector2 _pitchLimit = new Vector2(-30f, 60f);

	[JDIMOFDFJIA]
	private Vector2 ALDBEOJCCIF;

	private Quaternion DCJLKAHOOFM;

	private Quaternion NNDEAEMLJDN;

	private bool JDBCDOPJAMJ;

	private Transform FJNMICMAKKB;

	private Transform CECLJHLLMMI;

	[SerializeField]
	private bool _drawAxis = true;

	[SerializeField]
	private bool _drawBoneChain = true;

	[SerializeField]
	private float _axisLength = 0.8f;

	[SerializeField]
	private float _bonePointRadius = 0.03f;

	[SerializeField]
	private Color _expectedAxisColor = Color.cyan;

	[SerializeField]
	private Color _solverAxisColor = Color.yellow;

	[SerializeField]
	private Color _targetDirColor = Color.red;

	[SerializeField]
	private Color _boneChainColor = Color.green;

	[SerializeField]
	private Color _solverTransformColor = Color.white;

	[SerializeField]
	private Color _axisReferenceColor = Color.magenta;

	[Min(0.01f)]
	[SerializeField]
	private float _minPresentationDistance = 2f;

	private NOIBENINIII CBFBNLOCKPD;

	private BAGDELDIAIK PJAFLKIDDDL;

	private int NOHJDFHNGGH = -1;

	private Transform GLEDAANHGFK;

	private Vector3 FLJBDPCFMJK;

	private Vector3 GAILBJKIKLJ = Vector3.zero;

	private bool PCNKEKDPFCG;

	public MHGEPBNMPMB IKJCAIJICPN => _aimMode;

	public float BBAKBLGEPLO => _referenceHeightOffset;

	public void KAINGOKEHKN()
	{
		PCNKEKDPFCG = false;
		KJJAPHDEFDD();
	}

	private bool MNOAECKBLOA(Transform IMAAKOFGIHN)
	{
		bool flag = FJNMICMAKKB == _yawBone && CECLJHLLMMI == IMAAKOFGIHN;
		if (JDBCDOPJAMJ & flag)
		{
			return true;
		}
		if (JDBCDOPJAMJ)
		{
			if (FJNMICMAKKB != null)
			{
				FJNMICMAKKB.localRotation = DCJLKAHOOFM;
			}
			if (CECLJHLLMMI != null && CECLJHLLMMI != FJNMICMAKKB)
			{
				CECLJHLLMMI.localRotation = NNDEAEMLJDN;
			}
		}
		DCJLKAHOOFM = _yawBone.localRotation;
		NNDEAEMLJDN = IMAAKOFGIHN.localRotation;
		FJNMICMAKKB = _yawBone;
		CECLJHLLMMI = IMAAKOFGIHN;
		JDBCDOPJAMJ = true;
		return true;
	}

	public void IMGPIIBLGLK()
	{
		JDBCDOPJAMJ = false;
	}

	private void BINNNEECKDJ()
	{
		if (_yawBone == null || solver.target == null || solver.IKPositionWeight <= 0f)
		{
			return;
		}
		Transform transform = ((_pitchBone != null) ? _pitchBone : _yawBone);
		if (MNOAECKBLOA(transform))
		{
			_yawBone.localRotation = DCJLKAHOOFM;
			if (transform != _yawBone)
			{
				transform.localRotation = NNDEAEMLJDN;
			}
			Vector3 up = base.transform.up;
			Vector3 position = solver.target.position;
			solver.IKPosition = position;
			Vector3 vector = position - transform.position;
			Vector3 vector2 = Vector3.ProjectOnPlane(vector, up);
			Vector3 vector3 = Vector3.ProjectOnPlane(base.transform.forward, up);
			if (!(vector2.sqrMagnitude < 1E-06f) && !(vector3.sqrMagnitude < 1E-06f))
			{
				float num = Vector3.SignedAngle(vector3, vector2, up);
				_yawBone.rotation = Quaternion.AngleAxis(num, up) * _yawBone.rotation;
				Vector3 normalized = Vector3.Cross(vector2, up).normalized;
				float value = Vector3.SignedAngle(vector2, vector, normalized);
				value = Mathf.Clamp(value, _pitchLimit.x, _pitchLimit.y);
				transform.rotation = Quaternion.AngleAxis(value, normalized) * transform.rotation;
				ALDBEOJCCIF = new Vector2(num, value);
			}
		}
	}

	private void DOOACALMBAM()
	{
		if (!(GLEDAANHGFK == null))
		{
			if (solver.target == GLEDAANHGFK)
			{
				solver.target = null;
			}
			GameObject obj = GLEDAANHGFK.gameObject;
			GLEDAANHGFK = null;
			if (Application.isPlaying)
			{
				Object.Destroy(obj);
			}
			else
			{
				Object.DestroyImmediate(obj);
			}
		}
	}

	private void IDEKJEJLNCP()
	{
		FLJBDPCFMJK = Vector3.zero;
	}

	public void INNFGFHDKOB(NOIBENINIII AGFOOEIJDHF)
	{
		DOOACALMBAM();
		PJAFLKIDDDL = null;
		NOHJDFHNGGH = -1;
		CBFBNLOCKPD = AGFOOEIJDHF;
		IDEKJEJLNCP();
	}

	public void DOKCDGPHAEA(BAGDELDIAIK PKKMABMNIMI)
	{
		PJAFLKIDDDL = null;
		NOHJDFHNGGH = -1;
		if (!isActiveAndEnabled || ANONFFFAHIH.EJCBMNDMHIE)
		{
			PKKMABMNIMI.NOLOHKKKDAO(0f);
			return;
		}
		KGADBPEOJDC();
		PKKMABMNIMI.NOLOHKKKDAO(0f);
		PEDJIJHHONO();
		PJAFLKIDDDL = PKKMABMNIMI;
		NOHJDFHNGGH = Time.frameCount;
	}

	public void EJPDJBONGBO()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/!= 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OnDestroy()
	{
		DOOACALMBAM();
	}

	protected override void KGADBPEOJDC()
	{
		if (!ANONFFFAHIH.EJCBMNDMHIE)
		{
			base.KGADBPEOJDC();
		}
	}

	private void HGOMHPDKLBL()
	{
		NCLDPPBFPJH nCLDPPBFPJH = CBFBNLOCKPD?.OONPPDDLLNL;
		Transform transform = CBFBNLOCKPD?.MNBPAODDDJG?.AEDJMLFFOEH;
		Transform transform2 = nCLDPPBFPJH?.IOKNADIGOCO;
		if (transform == null || transform2 == null || solver.target == null || (solver.target != transform2 && solver.target != GLEDAANHGFK) || solver.IKPositionWeight <= 0f)
		{
			IDEKJEJLNCP();
			return;
		}
		Vector3 vector = nCLDPPBFPJH.PDPJEBNNALI();
		bool flag = nCLDPPBFPJH.BILGOMPLKKC(out var NJLELAOLJLP);
		Vector3? vector2 = (flag ? NJLELAOLJLP.KKGEHCPMFDC : nCLDPPBFPJH.LOOIMDFIKCO);
		if (CBFBNLOCKPD.LCJGEJKPIFD != null)
		{
			IEANCIBLDBM iEANCIBLDBM = CBFBNLOCKPD.JOHAFKBDFPB;
			if (iEANCIBLDBM != null && iEANCIBLDBM.LBIIOCDFILL())
			{
				vector2 = null;
			}
		}
		Vector3 vector3 = vector2 ?? vector;
		Vector3 vector4 = (flag ? NJLELAOLJLP.NLNIOFKGBOH : nCLDPPBFPJH.FGLMLPNDGIK());
		if (LAAJGIMJFAC.KHJMECKLPGG(vector) && LAAJGIMJFAC.KHJMECKLPGG(vector3) && LAAJGIMJFAC.HCDJGOPBEKF(vector4))
		{
			Vector3 position = LAAJGIMJFAC.DMFFFOGCHHM(vector, vector3, vector2.HasValue, vector4, transform.forward, _minPresentationDistance, ref FLJBDPCFMJK, 5f, !flag);
			if (GLEDAANHGFK == null)
			{
				GLEDAANHGFK = new GameObject("IKPresentationTarget").transform;
				GLEDAANHGFK.SetParent(transform, worldPositionStays: false);
			}
			GLEDAANHGFK.position = position;
			solver.target = GLEDAANHGFK;
		}
	}

	private void OHAMJBJDOID()
	{
		if (!_drawBoneChain || solver.bones == null || solver.bones.Length == 0)
		{
			return;
		}
		float num = Mathf.Max(0.005f, _bonePointRadius);
		Gizmos.color = _boneChainColor;
		for (int i = 0; i < solver.bones.Length; i++)
		{
			IKSolver.Bone bone = solver.bones[i];
			if (bone == null || bone.transform == null)
			{
				continue;
			}
			Vector3 position = bone.transform.position;
			Gizmos.DrawSphere(position, num);
			if (i < solver.bones.Length - 1)
			{
				IKSolver.Bone bone2 = solver.bones[i + 1];
				if (bone2 != null && bone2.transform != null)
				{
					Gizmos.DrawLine(position, bone2.transform.position);
				}
			}
		}
		if (solver.transform != null)
		{
			Gizmos.color = _solverTransformColor;
			Gizmos.DrawSphere(solver.transform.position, num * 1.15f);
			IKSolver.Bone bone3 = solver.bones[solver.bones.Length - 1];
			if (bone3 != null && bone3.transform != null && bone3.transform != solver.transform)
			{
				Gizmos.DrawLine(bone3.transform.position, solver.transform.position);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (_drawAxis && solver != null && !(solver.transform == null))
		{
			float num = Mathf.Max(0.01f, _axisLength);
			KJJAPHDEFDD();
			Vector3 vector = solver.transform.TransformDirection(GAILBJKIKLJ).normalized;
			if (vector.sqrMagnitude < 0.0001f)
			{
				vector = solver.transform.forward;
			}
			Vector3 vector2 = solver.transform.TransformDirection(solver.axis).normalized;
			if (vector2.sqrMagnitude < 0.0001f)
			{
				vector2 = solver.transform.forward;
			}
			Vector3 position = solver.transform.position;
			OHAMJBJDOID();
			Gizmos.color = _expectedAxisColor;
			Gizmos.DrawLine(position, position + vector * num);
			Gizmos.DrawSphere(position + vector * num, Mathf.Max(0.005f, _bonePointRadius * 0.8f));
			Gizmos.color = _solverAxisColor;
			Gizmos.DrawLine(position, position + vector2 * num);
			Gizmos.DrawSphere(position + vector2 * num, Mathf.Max(0.005f, _bonePointRadius));
			Vector3 vector3 = solver.IKPosition - position;
			if (vector3.sqrMagnitude > 0.0001f)
			{
				Gizmos.color = _targetDirColor;
				Gizmos.DrawLine(position, solver.IKPosition);
				Gizmos.DrawSphere(solver.IKPosition, Mathf.Max(0.0075f, _bonePointRadius * 1.35f));
				Gizmos.DrawLine(position, position + vector3.normalized * num);
				Gizmos.DrawSphere(position + vector3.normalized * num, Mathf.Max(0.005f, _bonePointRadius * 0.8f));
			}
			if (axisReference != null)
			{
				Gizmos.color = _axisReferenceColor;
				Gizmos.DrawSphere(axisReference.position, Mathf.Max(0.005f, _bonePointRadius));
				Gizmos.DrawLine(position, axisReference.position);
				Gizmos.DrawLine(axisReference.position, axisReference.position + axisReference.forward.normalized * num * 0.75f);
			}
		}
	}

	protected override void PEDJIJHHONO()
	{
		if (ANONFFFAHIH.EJCBMNDMHIE)
		{
			return;
		}
		BAGDELDIAIK bAGDELDIAIK = ((NOHJDFHNGGH == Time.frameCount) ? PJAFLKIDDDL : null);
		PJAFLKIDDDL = null;
		NOHJDFHNGGH = -1;
		if (bAGDELDIAIK != null)
		{
			KGADBPEOJDC();
			bAGDELDIAIK.NOLOHKKKDAO(0f);
		}
		HGOMHPDKLBL();
		if (_aimMode == MHGEPBNMPMB.Mechanical)
		{
			BINNNEECKDJ();
			return;
		}
		KAINGOKEHKN();
		solver.axis = GAILBJKIKLJ;
		if (!solver.initiated)
		{
			MDOINGLALGO();
		}
		if (solver.initiated)
		{
			base.PEDJIJHHONO();
		}
	}

	private void KJJAPHDEFDD()
	{
		if (!PCNKEKDPFCG && solver != null && !(solver.transform == null))
		{
			Vector3 vector = Vector3.zero;
			if (axisReference != null)
			{
				vector = solver.transform.InverseTransformDirection(transform.forward);
			}
			if (vector.sqrMagnitude < 0.0001f)
			{
				vector = Vector3.forward;
			}
			GAILBJKIKLJ = (vector.normalized + localOffset).normalized;
			PCNKEKDPFCG = true;
		}
	}
}
