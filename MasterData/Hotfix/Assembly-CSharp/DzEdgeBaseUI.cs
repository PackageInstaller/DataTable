using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DzEdgeBaseUI : MonoBehaviour
{
	protected BDMBBEEBBJP PLJIMODMACH;

	private bool LHHHJDPMPDP;

	[CompilerGenerated]
	private readonly Vector3 DFCILHADOEL__BackingField = Vector3.left;

	protected Vector2 ACEDCBDGEDK;

	protected float ACCGGGPIHAM;

	protected float FMDHHEJLPML;

	protected float PFCFHCMPJDB;

	protected float GPBFIIBJOOK;

	protected bool INLOMAPDNAH;

	protected RectTransform AGFOOEIJDHF;

	protected virtual Vector3 HNOFFPNGLDF
	{
		[CompilerGenerated]
		get
		{
			return DFCILHADOEL__BackingField;
		}
	}

	protected virtual float NJMFAFGLCED => (float)LKPKEOCIFAI.FNDKCHDODEH.JJLEAMGNHPC;

	protected virtual float OJLPLMFIJGM => (float)LKPKEOCIFAI.FNDKCHDODEH.DPNNHMCMDHK;

	protected Camera NPDMJDHNAMK
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	private void IOCFEPDKJMF()
	{
		ACEDCBDGEDK = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		if (!LHHHJDPMPDP)
		{
			LHHHJDPMPDP = true;
			ACCGGGPIHAM = ACEDCBDGEDK.x * NJMFAFGLCED;
			FMDHHEJLPML = ACEDCBDGEDK.y * OJLPLMFIJGM;
			PFCFHCMPJDB = ACCGGGPIHAM * ACCGGGPIHAM;
			GPBFIIBJOOK = FMDHHEJLPML * FMDHHEJLPML;
		}
	}

	protected virtual void FAMCGCDDACA()
	{
		Vector3 vector = PLJIMODMACH.COAJIAIFHLN.EHHBOIHKAOJ;
		Vector3 vector2 = DMAIBPDOCDD.CNEGNMJOJDI.IDIFDAKBCOE.WorldToScreenPoint(vector);
		bool flag = JLMBBOHMKON();
		if (!flag.Equals(INLOMAPDNAH))
		{
			IBOILHENDFI(flag);
			INLOMAPDNAH = flag;
		}
		if (!flag)
		{
			Vector3 vector3 = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI;
			Vector3 normalized = (vector - vector3).normalized;
			Vector3 vector4 = Quaternion.AngleAxis(-45f, Vector3.up) * normalized;
			Vector2 to = new Vector2(vector4.x, vector4.z);
			Vector2 zero = Vector2.zero;
			if (to.x != 0f)
			{
				float num = to.y / to.x;
				float num2 = num * num;
				float num3 = Mathf.Sqrt(PFCFHCMPJDB * GPBFIIBJOOK / (GPBFIIBJOOK + PFCFHCMPJDB * num2));
				num3 *= to.x / Math.Abs(to.x);
				float y = num * num3;
				zero = new Vector2(num3, y);
			}
			else
			{
				zero = new Vector2(0f, FMDHHEJLPML);
			}
			Vector2 vector5 = ACEDCBDGEDK + zero;
			float pFOFDJHFBLE = Vector2.SignedAngle(HNOFFPNGLDF, to);
			IEHFGCONEJO(pFOFDJHFBLE);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: new Vector3(vector5.x, vector5.y, vector2.z), rect: AGFOOEIJDHF.parent as RectTransform, cam: NPDMJDHNAMK, localPoint: out var localPoint);
			AGFOOEIJDHF.anchoredPosition = localPoint;
		}
	}

	protected virtual bool JLMBBOHMKON()
	{
		return MMJCJHGDHGJ.EJNPKDAADCL(PLJIMODMACH.COAJIAIFHLN.NNIKPDKALCI);
	}

	protected virtual void IBOILHENDFI(bool APILLHCGNJF)
	{
		AGFOOEIJDHF.localScale = (APILLHCGNJF ? Vector3.zero : Vector3.one);
	}

	protected virtual void IEHFGCONEJO(float PFOFDJHFBLE)
	{
	}

	private void LateUpdate()
	{
		if (PLJIMODMACH != null)
		{
			FAMCGCDDACA();
		}
	}

	public virtual void PJFNFLFBFJI(BDMBBEEBBJP JENCAPAELCK)
	{
		PLJIMODMACH = JENCAPAELCK;
		AGFOOEIJDHF = transform as RectTransform;
		IOCFEPDKJMF();
		gameObject.SetActive(value: true);
		INLOMAPDNAH = true;
		transform.localScale = Vector3.zero;
	}
}
