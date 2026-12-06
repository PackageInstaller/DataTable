using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Cinemachine;

[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
[AddComponentMenu("")]
[SaveDuringPlay]
public class GFGroupComposer : CinemachineComposer
{
	[Tooltip("The bounding box of the targets should occupy this amount of the screen space.  1 means fill the whole screen.  0.5 means fill half the screen, etc.")]
	[Space]
	public float m_GroupFramingSize = 0.8f;

	[Range(0f, 20f)]
	[Tooltip("How aggressively the camera tries to frame the group. Small numbers are more responsive, rapidly adjusting the camera to keep the group in the frame.  Larger numbers give a more heavy slowly responding camera.")]
	public float m_FrameDamping = 0.5f;

	[Tooltip("The maximum distance toward the target that this behaviour is allowed to move the camera.")]
	public float m_MaxDollyIn = 5000f;

	[Tooltip("The maximum distance away the target that this behaviour is allowed to move the camera.")]
	public float m_MaxDollyOut = 5000f;

	[Tooltip("Set this to limit how close to the target the camera can get.")]
	public float m_MinimumDistance = 1f;

	[Tooltip("Set this to limit how far from the target the camera can get.")]
	public float m_MaximumDistance = 5000f;

	[Tooltip("If adjusting Orthographic Size, will not set it lower than this.")]
	public float m_MinimumOrthoSize = 1f;

	[Tooltip("If adjusting Orthographic Size, will not set it higher than this.")]
	public float m_MaximumOrthoSize = 5000f;

	public float MaxPosY = 1000f;

	public float MinPosY;

	private float AMILBMBINAP;

	private float BCHAPBBPAFH;

	[CompilerGenerated]
	private Bounds BNGABCPKIFD__BackingField;

	[CompilerGenerated]
	private Matrix4x4 GDIIJCGNGLP__BackingField;

	[CompilerGenerated]
	private Matrix4x4 BPECCLNOFAB__BackingField;

	[CompilerGenerated]
	private Vector3 AHCJFKIFFKI__BackingField;

	[CompilerGenerated]
	private Vector3 APOFILDDAEA__BackingField;

	public Bounds HNMCFIDOBIG
	{
		[CompilerGenerated]
		get
		{
			return BNGABCPKIFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNGABCPKIFD__BackingField = value;
		}
	}

	public Matrix4x4 KHANDMNCJJE
	{
		[CompilerGenerated]
		get
		{
			return GDIIJCGNGLP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GDIIJCGNGLP__BackingField = value;
		}
	}

	public Matrix4x4 LLHJANOKBPJ
	{
		[CompilerGenerated]
		get
		{
			return BPECCLNOFAB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPECCLNOFAB__BackingField = value;
		}
	}

	public Vector3 NLOBKICNOEP
	{
		[CompilerGenerated]
		get
		{
			return AHCJFKIFFKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHCJFKIFFKI__BackingField = value;
		}
	}

	public Vector3 JHHCDCPEHGA
	{
		[CompilerGenerated]
		get
		{
			return APOFILDDAEA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APOFILDDAEA__BackingField = value;
		}
	}

	public override void MutateCameraState(ref CameraState HMEADPFGPBP, float PHLIBECGKMO)
	{
		ICinemachineTargetGroup abstractLookAtTargetGroup = AbstractLookAtTargetGroup;
		if (abstractLookAtTargetGroup == null)
		{
			base.MutateCameraState(ref HMEADPFGPBP, PHLIBECGKMO);
			return;
		}
		if (!IsValid || !HMEADPFGPBP.HasLookAt)
		{
			AMILBMBINAP = 0f;
			BCHAPBBPAFH = 0f;
			return;
		}
		bool orthographic = HMEADPFGPBP.Lens.Orthographic;
		bool flag = !orthographic;
		Vector3 referenceUp = HMEADPFGPBP.ReferenceUp;
		Vector3 EGEMEOOKDLE = HMEADPFGPBP.RawPosition;
		Vector3 referenceLookAt = HMEADPFGPBP.ReferenceLookAt;
		Vector3 vector = referenceLookAt - EGEMEOOKDLE;
		float magnitude = vector.magnitude;
		if (magnitude < 0.0001f)
		{
			return;
		}
		vector /= magnitude;
		KHANDMNCJJE = Matrix4x4.TRS(EGEMEOOKDLE, Quaternion.LookRotation(vector, referenceUp), Vector3.one);
		Bounds viewSpaceBoundingBox;
		if (orthographic)
		{
			viewSpaceBoundingBox = abstractLookAtTargetGroup.GetViewSpaceBoundingBox(KHANDMNCJJE);
			referenceLookAt = KHANDMNCJJE.MultiplyPoint3x4(viewSpaceBoundingBox.center);
			vector = (referenceLookAt - EGEMEOOKDLE).normalized;
			KHANDMNCJJE = Matrix4x4.TRS(EGEMEOOKDLE, Quaternion.LookRotation(vector, referenceUp), Vector3.one);
			viewSpaceBoundingBox = (HNMCFIDOBIG = abstractLookAtTargetGroup.GetViewSpaceBoundingBox(KHANDMNCJJE));
		}
		else
		{
			viewSpaceBoundingBox = PMFNMFIELLK(abstractLookAtTargetGroup as CinemachineTargetGroup, KHANDMNCJJE, HMEADPFGPBP.Lens.FieldOfView, out EGEMEOOKDLE, out var MEEPBPJJGMN);
			LLHJANOKBPJ = KHANDMNCJJE;
			KHANDMNCJJE = Matrix4x4.TRS(EGEMEOOKDLE, Quaternion.LookRotation(vector, referenceUp), Vector3.one);
			referenceLookAt = (NLOBKICNOEP = KHANDMNCJJE.MultiplyPoint3x4(new Vector3(0f, 0f, MEEPBPJJGMN)));
			JHHCDCPEHGA = EGEMEOOKDLE;
			HMEADPFGPBP.PositionCorrection += EGEMEOOKDLE - HMEADPFGPBP.RawPosition;
			HNMCFIDOBIG = viewSpaceBoundingBox;
		}
		float z = viewSpaceBoundingBox.extents.z;
		if (orthographic)
		{
			float num = BJDEIPHMKND(viewSpaceBoundingBox.size / m_GroupFramingSize);
			num = Mathf.Clamp(num / 2f, m_MinimumOrthoSize, m_MaximumOrthoSize);
			if (PHLIBECGKMO >= 0f && VirtualCamera.PreviousStateIsValid)
			{
				num = BCHAPBBPAFH + VirtualCamera.DetachedLookAtTargetDamp(num - BCHAPBBPAFH, m_FrameDamping, PHLIBECGKMO);
			}
			BCHAPBBPAFH = num;
			LensSettings lens = HMEADPFGPBP.Lens;
			lens.OrthographicSize = Mathf.Clamp(num, m_MinimumOrthoSize, m_MaximumOrthoSize);
			HMEADPFGPBP.Lens = lens;
		}
		else
		{
			float num = BJDEIPHMKND(HNMCFIDOBIG.size / m_GroupFramingSize);
			if (flag)
			{
				float value = Mathf.Clamp(z + num / (2f * Mathf.Tan(HMEADPFGPBP.Lens.FieldOfView * ((float)Math.PI / 180f) / 2f)), z + m_MinimumDistance, z + m_MaximumDistance) - Vector3.Distance(JHHCDCPEHGA, referenceLookAt);
				value = Mathf.Clamp(value, 0f - m_MaxDollyIn, m_MaxDollyOut);
				if (PHLIBECGKMO >= 0f && VirtualCamera.PreviousStateIsValid)
				{
					float initial = value - AMILBMBINAP;
					initial = VirtualCamera.DetachedLookAtTargetDamp(initial, m_FrameDamping, PHLIBECGKMO);
					value = AMILBMBINAP + initial;
				}
				AMILBMBINAP = value;
				HMEADPFGPBP.PositionCorrection -= vector * value;
			}
		}
		HMEADPFGPBP.ReferenceLookAt = GetLookAtPointAndSetTrackedPoint(referenceLookAt, HMEADPFGPBP.ReferenceUp, PHLIBECGKMO);
		base.MutateCameraState(ref HMEADPFGPBP, PHLIBECGKMO);
		Vector3 correctedPosition = HMEADPFGPBP.CorrectedPosition;
		if (correctedPosition.y > MaxPosY)
		{
			float num2 = Mathf.Abs((correctedPosition.y - MaxPosY) / vector.y);
			HMEADPFGPBP.PositionCorrection += vector * num2;
		}
		else if (correctedPosition.y < MinPosY)
		{
			float num3 = Mathf.Abs((correctedPosition.y - MinPosY) / vector.y);
			HMEADPFGPBP.PositionCorrection -= vector * num3;
		}
	}

	public override float GetMaxDampTime()
	{
		return Mathf.Max(base.GetMaxDampTime(), m_FrameDamping);
	}

	private static Bounds PMFNMFIELLK(CinemachineTargetGroup NLNIODAMACF, Matrix4x4 BLFLOMDMKJH, float LNCKHOIOCCK, out Vector3 EGEMEOOKDLE, out float MEEPBPJJGMN)
	{
		Matrix4x4 inverse = BLFLOMDMKJH.inverse;
		bool flag = false;
		Vector2 zero = Vector2.zero;
		float num = LNCKHOIOCCK * ((float)Math.PI / 180f) * 0.5f;
		Vector2 vector = new Vector2(Mathf.Cos(num), Mathf.Sin(num));
		Vector2 vector2 = new Vector2(0f - vector.y, vector.x);
		Vector2 vector3 = new Vector2(vector.x, 0f - vector.y);
		Vector2 vector4 = new Vector2(vector3.y, 0f - vector3.x);
		Vector3 vector5 = Vector2.zero;
		Vector3 vector6 = Vector2.zero;
		Bounds result = new Bounds(inverse.MultiplyPoint3x4(NLNIODAMACF.BoundingBox.center), Vector3.zero);
		for (int i = 0; i < NLNIODAMACF.m_Targets.Length; i++)
		{
			BoundingSphere weightedBoundsForMember = NLNIODAMACF.GetWeightedBoundsForMember(i);
			Vector3 vector7 = inverse.MultiplyPoint3x4(weightedBoundsForMember.position + Vector3.up * weightedBoundsForMember.radius);
			result.Encapsulate(new Bounds(vector7, weightedBoundsForMember.radius * 2f * Vector3.one));
			Vector3 vector8 = vector7 + new Vector3(0f, 1f, -1f) * weightedBoundsForMember.radius;
			Vector3 vector9 = vector7 + new Vector3(0f, -1f, -1f) * weightedBoundsForMember.radius;
			float num2 = vector8.z * vector2.x + vector8.y * vector2.y;
			float num3 = vector9.z * vector4.x + vector9.y * vector4.y;
			if (!flag)
			{
				flag = true;
				zero.x = num3;
				zero.y = num2;
				vector5 = vector8;
				vector6 = vector9;
				continue;
			}
			if (num3 > zero.x)
			{
				zero.x = num3;
				vector6 = vector9;
			}
			if (num2 > zero.y)
			{
				zero.y = num2;
				vector5 = vector8;
			}
		}
		Vector2 vector10 = new Vector2(vector5.z, vector5.y) - vector * (vector.x * vector5.z + vector.y * vector5.y);
		Vector2 vector11 = new Vector2(vector6.z, vector6.y) - vector3 * (vector3.x * vector6.z + vector3.y * vector6.y);
		float num4 = Mathf.Sin(num * 2f);
		Vector2 vector12 = vector3 * (Mathf.Sign(0f - zero.y) * vector10.magnitude / num4) + vector * (Mathf.Sign(0f - zero.x) * vector11.magnitude / num4);
		EGEMEOOKDLE = new Vector3(result.center.x, vector12.y, vector12.x);
		MEEPBPJJGMN = result.center.z - vector12.x;
		EGEMEOOKDLE = BLFLOMDMKJH.MultiplyPoint3x4(EGEMEOOKDLE);
		return result;
	}

	private void OnValidate()
	{
		m_GroupFramingSize = Mathf.Max(0.001f, m_GroupFramingSize);
		m_MaxDollyIn = Mathf.Max(0f, m_MaxDollyIn);
		m_MaxDollyOut = Mathf.Max(0f, m_MaxDollyOut);
		m_MinimumDistance = Mathf.Max(0f, m_MinimumDistance);
		m_MaximumDistance = Mathf.Max(m_MinimumDistance, m_MaximumDistance);
		m_MinimumOrthoSize = Mathf.Max(0.01f, m_MinimumOrthoSize);
		m_MaximumOrthoSize = Mathf.Max(m_MinimumOrthoSize, m_MaximumOrthoSize);
	}

	private float BJDEIPHMKND(Vector2 JDABNELODFK)
	{
		return Mathf.Max(Mathf.Max(0.0001f, JDABNELODFK.x) / VcamState.Lens.Aspect, Mathf.Max(0.0001f, JDABNELODFK.y));
	}
}
