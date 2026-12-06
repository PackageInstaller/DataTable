using System;
using System.Collections.Generic;
using DarkSpace;
using FogOfWarRenderer;
using UnityEngine;

public class BBAGBMPPMHN : PFBMJGNNMAN
{
	private GameObject BBLOPAJPBAO;

	private bool FPGNOJEDGCI;

	private Dictionary<BoxCollider2D, BCDLNCIFJNA> FLMHLMIJBFF;

	private Dictionary<int, BoxCollider2D> HECMOAMEMNL;

	private const float PNGPCEDGIJF = 0.5f;

	private const float HKFCNIBPLED = 1.5f;

	private const float PGKPGDFIGKE = 2.9999f;

	private const float HGPDCGKEJPJ = 3.0001f;

	private const float LMDNNFLPHID = 3.5f;

	private const float ELEBDGNCFFA = 4.5f;

	private List<BoxCollider2D> LKHFLDJLDHN;

	private GameObject COEKNPOFALO;

	private GameObject JNPFHNJHMHK;

	private GameObject BCHNFLLNCNC;

	private GameObject ACKLCAPHHGA;

	private GameObject HOKEBFLBFHI;

	private const float MCFKHPFHPEI = (float)Math.PI;

	private static int EHPHBCNLCPD = 128;

	public static global::CBJBMMNFNCJ<List<IMCPGEEEGPK>> CELBFAJHPFO = new global::CBJBMMNFNCJ<List<IMCPGEEEGPK>>(EHPHBCNLCPD);

	private Dictionary<int, bool> OKGAEHGKPPG;

	private static List<ViewConeController> DHDMMNMDLCP;

	private bool IDFIGKLONGH;

	private BoxCollider2D NEAHAHLLJIN;

	private void MKEONDAMMFI(SortedList<float, List<IMCPGEEEGPK>> EBPEKLLPNOB, Dictionary<BoxCollider2D, float> KPMNKENBIMB, BoxCollider2D KILFPECINGN, IMCPGEEEGPK IMBDBDFDNLH, SectorFieldOfViewData JPDKANOECHK)
	{
		if (NKGACJKNPJE(IMBDBDFDNLH.IKCBLHCEDCG, NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position), JPDKANOECHK.forward, JPDKANOECHK.degrees, JPDKANOECHK.radius))
		{
			if (!KPMNKENBIMB.ContainsKey(KILFPECINGN))
			{
				KPMNKENBIMB.Add(KILFPECINGN, IMBDBDFDNLH.PDEGCNKGNBH);
				EBPEKLLPNOB.Add(IMBDBDFDNLH.PDEGCNKGNBH, CELBFAJHPFO.KIOMHMGBHLJ());
			}
			EBPEKLLPNOB.get_Item(KPMNKENBIMB.get_Item(KILFPECINGN)).Add(IMBDBDFDNLH);
		}
	}

	public override void FLEEKHBILKG()
	{
	}

	public override void NICOKPIEMHN()
	{
	}

	private bool MJAMHAIJNPO(Vector2 MAFGBGEHLBJ, SortedList<float, Vector2> IGMNPEPHBNG, bool FMFBCELAOPP, SectorFieldOfViewData JPDKANOECHK, SortedList<float, List<IMCPGEEEGPK>> EBPEKLLPNOB, Dictionary<BoxCollider2D, float> KPMNKENBIMB, IKJNLJPBELE DCNCKLOKFJM, float DMFAPCGPKMK)
	{
		bool result = false;
		Vector2 origin = NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position);
		RaycastHit2D raycastHit2D = Physics2D.Raycast(origin, MAFGBGEHLBJ, JPDKANOECHK.radius, DCNCKLOKFJM.KAHOHJDMKAM);
		if ((DCNCKLOKFJM.HNNOHDIPACO & BCDLNCIFJNA.Highland) != 0 && (bool)raycastHit2D && NEAHAHLLJIN == null && FLMHLMIJBFF.get_Item((BoxCollider2D)raycastHit2D.collider) == BCDLNCIFJNA.Highland)
		{
			NEAHAHLLJIN = (BoxCollider2D)raycastHit2D.collider;
			NEAHAHLLJIN.enabled = false;
			raycastHit2D = Physics2D.Raycast(origin, MAFGBGEHLBJ, JPDKANOECHK.radius, DCNCKLOKFJM.KAHOHJDMKAM);
		}
		if ((bool)raycastHit2D)
		{
			if ((FLMHLMIJBFF.get_Item((BoxCollider2D)raycastHit2D.collider) & DCNCKLOKFJM.HNNOHDIPACO) != 0)
			{
				AEAMPJKALLA(MAFGBGEHLBJ, (BoxCollider2D)raycastHit2D.collider, raycastHit2D.point, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
			}
			result = true;
			if (!LKHFLDJLDHN.Contains((BoxCollider2D)raycastHit2D.collider))
			{
				if (FMFBCELAOPP)
				{
					NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(MAFGBGEHLBJ, DMFAPCGPKMK), raycastHit2D.point, JPDKANOECHK);
				}
				LKHFLDJLDHN.Add((BoxCollider2D)raycastHit2D.collider);
				ACCCDJOMHJJ(IGMNPEPHBNG, (BoxCollider2D)raycastHit2D.collider, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK);
			}
			else
			{
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(MAFGBGEHLBJ, DMFAPCGPKMK), raycastHit2D.point, JPDKANOECHK);
			}
		}
		return result;
	}

	public void IMKPMMMANNF(ViewConeController NNHDAJBDKJJ)
	{
		if (DHDMMNMDLCP != null)
		{
			DHDMMNMDLCP.Add(NNHDAJBDKJJ);
		}
	}

	private void ACCCDJOMHJJ(SortedList<float, Vector2> IGMNPEPHBNG, BoxCollider2D KILFPECINGN, SectorFieldOfViewData JPDKANOECHK, SortedList<float, List<IMCPGEEEGPK>> EBPEKLLPNOB, Dictionary<BoxCollider2D, float> KPMNKENBIMB, IKJNLJPBELE DCNCKLOKFJM, float DMFAPCGPKMK)
	{
		bool flag = false;
		if ((FLMHLMIJBFF.get_Item(KILFPECINGN) & DCNCKLOKFJM.HNNOHDIPACO) != 0)
		{
			flag = true;
		}
		Bounds bounds = KILFPECINGN.bounds;
		Vector2 vector = bounds.max - bounds.min;
		Vector2 vector2 = bounds.min;
		Vector2 vector3 = vector2 + new Vector2(0f, vector.y);
		Vector2 vector4 = vector2 + vector;
		Vector2 vector5 = vector2 + new Vector2(vector.x, 0f);
		float num = 1E-05f;
		float radius = JPDKANOECHK.radius;
		Vector2 vector6 = NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position);
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (NNKLHDCPBEO(vector2, vector3, vector6))
		{
			flag2 = true;
			Vector2 vector7 = vector2 - vector6;
			Vector2 vector8 = vector3 - vector6;
			float f = Mathf.Atan2(vector7.y, vector7.x) - num;
			float f2 = Mathf.Atan2(vector8.y, vector8.x) + num;
			Vector2 mAFGBGEHLBJ = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
			Vector2 mAFGBGEHLBJ2 = new Vector2(Mathf.Cos(f2), Mathf.Sin(f2));
			if (EMGILPNGLLL(mAFGBGEHLBJ, radius, (vector2 - vector6).magnitude, IGMNPEPHBNG, KILFPECINGN, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
			{
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector2, vector6, DMFAPCGPKMK), vector2, JPDKANOECHK);
				if (flag)
				{
					AEAMPJKALLA((vector2 - vector6).normalized, KILFPECINGN, vector2, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
				}
			}
			if (EMGILPNGLLL(mAFGBGEHLBJ2, radius, (vector3 - vector6).magnitude, IGMNPEPHBNG, KILFPECINGN, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
			{
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector3, vector6, DMFAPCGPKMK), vector3, JPDKANOECHK);
				if (flag)
				{
					AEAMPJKALLA((vector3 - vector6).normalized, KILFPECINGN, vector3, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
				}
			}
		}
		if (NNKLHDCPBEO(vector3, vector4, vector6))
		{
			Vector2 vector9 = vector3 - vector6;
			Vector2 vector10 = vector4 - vector6;
			float f3 = Mathf.Atan2(vector9.y, vector9.x) - num;
			float f4 = Mathf.Atan2(vector10.y, vector10.x) + num;
			Vector2 mAFGBGEHLBJ3 = new Vector2(Mathf.Cos(f3), Mathf.Sin(f3));
			Vector2 mAFGBGEHLBJ4 = new Vector2(Mathf.Cos(f4), Mathf.Sin(f4));
			flag3 = true;
			if (!flag2 && EMGILPNGLLL(mAFGBGEHLBJ3, radius, (vector3 - vector6).magnitude, IGMNPEPHBNG, KILFPECINGN, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
			{
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector3, vector6, DMFAPCGPKMK), vector3, JPDKANOECHK);
				if (flag)
				{
					AEAMPJKALLA((vector3 - vector6).normalized, KILFPECINGN, vector3, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
				}
			}
			if (EMGILPNGLLL(mAFGBGEHLBJ4, radius, (vector4 - vector6).magnitude, IGMNPEPHBNG, KILFPECINGN, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
			{
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector4, vector6, DMFAPCGPKMK), vector4, JPDKANOECHK);
				if (flag)
				{
					AEAMPJKALLA((vector4 - vector6).normalized, KILFPECINGN, vector4, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
				}
			}
		}
		if (NNKLHDCPBEO(vector4, vector5, vector6))
		{
			Vector2 vector11 = vector4 - vector6;
			Vector2 vector12 = vector5 - vector6;
			float f5 = Mathf.Atan2(vector11.y, vector11.x) - num;
			float f6 = Mathf.Atan2(vector12.y, vector12.x) + num;
			Vector2 mAFGBGEHLBJ5 = new Vector2(Mathf.Cos(f5), Mathf.Sin(f5));
			Vector2 mAFGBGEHLBJ6 = new Vector2(Mathf.Cos(f6), Mathf.Sin(f6));
			flag4 = true;
			if (!flag3 && EMGILPNGLLL(mAFGBGEHLBJ5, radius, (vector4 - vector6).magnitude, IGMNPEPHBNG, KILFPECINGN, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
			{
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector4, vector6, DMFAPCGPKMK), vector4, JPDKANOECHK);
				if (flag)
				{
					AEAMPJKALLA((vector4 - vector6).normalized, KILFPECINGN, vector4, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
				}
			}
			if (EMGILPNGLLL(mAFGBGEHLBJ6, radius, (vector5 - vector6).magnitude, IGMNPEPHBNG, KILFPECINGN, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
			{
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector5, vector6, DMFAPCGPKMK), vector5, JPDKANOECHK);
				if (flag)
				{
					AEAMPJKALLA((vector5 - vector6).normalized, KILFPECINGN, vector5, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
				}
			}
		}
		if (!NNKLHDCPBEO(vector5, vector2, vector6))
		{
			return;
		}
		Vector2 vector13 = vector5 - vector6;
		Vector2 vector14 = vector2 - vector6;
		float f7 = Mathf.Atan2(vector13.y, vector13.x) - num;
		float f8 = Mathf.Atan2(vector14.y, vector14.x) + num;
		Vector2 mAFGBGEHLBJ7 = new Vector2(Mathf.Cos(f7), Mathf.Sin(f7));
		Vector2 mAFGBGEHLBJ8 = new Vector2(Mathf.Cos(f8), Mathf.Sin(f8));
		if (!flag4 && EMGILPNGLLL(mAFGBGEHLBJ7, radius, (vector5 - vector6).magnitude, IGMNPEPHBNG, KILFPECINGN, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
		{
			NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector5, vector6, DMFAPCGPKMK), vector5, JPDKANOECHK);
			if (flag)
			{
				AEAMPJKALLA((vector5 - vector6).normalized, KILFPECINGN, vector5, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
			}
		}
		if (!flag2 && EMGILPNGLLL(mAFGBGEHLBJ8, radius, (vector2 - vector6).magnitude, IGMNPEPHBNG, KILFPECINGN, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
		{
			NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector2, vector6, DMFAPCGPKMK), vector2, JPDKANOECHK);
			if (flag)
			{
				AEAMPJKALLA((vector2 - vector6).normalized, KILFPECINGN, vector2, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
			}
		}
	}

	private float NHFGIKBCGPO(Vector2 PLBJLNMMDCI, Vector2 ACEDCBDGEDK, float DMFAPCGPKMK)
	{
		Vector2 vector = PLBJLNMMDCI - ACEDCBDGEDK;
		float num = Mathf.Atan2(vector.y, vector.x);
		num -= DMFAPCGPKMK;
		if (num > (float)Math.PI)
		{
			num -= (float)Math.PI * 2f;
		}
		else if (num < -(float)Math.PI)
		{
			num += (float)Math.PI * 2f;
		}
		return num;
	}

	private void AEAMPJKALLA(Vector2 MAFGBGEHLBJ, BoxCollider2D KILFPECINGN, Vector2 BGHOPCMLLBE, SectorFieldOfViewData JPDKANOECHK, SortedList<float, List<IMCPGEEEGPK>> EBPEKLLPNOB, Dictionary<BoxCollider2D, float> KPMNKENBIMB, IKJNLJPBELE DCNCKLOKFJM, SortedList<float, Vector2> IGMNPEPHBNG, float DMFAPCGPKMK)
	{
		Vector2 vector = NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position);
		float radius = JPDKANOECHK.radius;
		RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, MAFGBGEHLBJ, radius, DCNCKLOKFJM.DMFBCPJPMIE);
		Vector2 nCHKIBFDPHJ;
		if ((bool)raycastHit2D)
		{
			nCHKIBFDPHJ = raycastHit2D.point;
			if (!LKHFLDJLDHN.Contains((BoxCollider2D)raycastHit2D.collider))
			{
				LKHFLDJLDHN.Add((BoxCollider2D)raycastHit2D.collider);
				ACCCDJOMHJJ(IGMNPEPHBNG, (BoxCollider2D)raycastHit2D.collider, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK);
			}
		}
		else
		{
			nCHKIBFDPHJ = vector + MAFGBGEHLBJ * radius;
		}
		MKEONDAMMFI(EBPEKLLPNOB, KPMNKENBIMB, KILFPECINGN, new IMCPGEEEGPK(NHFGIKBCGPO(MAFGBGEHLBJ, DMFAPCGPKMK), BGHOPCMLLBE, nCHKIBFDPHJ), JPDKANOECHK);
	}

	public int PNHIGIOOBFM()
	{
		foreach (KeyValuePair<int, bool> item in OKGAEHGKPPG)
		{
			if (!item.Value)
			{
				OKGAEHGKPPG.set_Item(item.Key, true);
				return item.Key;
			}
		}
		Debug.LogError("视锥Mask数组溢出！");
		return 0;
	}

	private bool EMGILPNGLLL(Vector2 MAFGBGEHLBJ, float MEEPBPJJGMN, float EHNOGIIAPOK, SortedList<float, Vector2> IGMNPEPHBNG, BoxCollider2D GKCOOEMIICB, SectorFieldOfViewData JPDKANOECHK, SortedList<float, List<IMCPGEEEGPK>> EBPEKLLPNOB, Dictionary<BoxCollider2D, float> KPMNKENBIMB, IKJNLJPBELE DCNCKLOKFJM, float DMFAPCGPKMK)
	{
		bool result = true;
		Vector2 vector = NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position);
		RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, MAFGBGEHLBJ, MEEPBPJJGMN, DCNCKLOKFJM.KAHOHJDMKAM);
		if ((bool)raycastHit2D)
		{
			if (raycastHit2D.collider == GKCOOEMIICB)
			{
				return true;
			}
			if (!(raycastHit2D.distance > EHNOGIIAPOK))
			{
				if ((FLMHLMIJBFF.get_Item((BoxCollider2D)raycastHit2D.collider) & DCNCKLOKFJM.HNNOHDIPACO) != 0)
				{
					AEAMPJKALLA(MAFGBGEHLBJ, (BoxCollider2D)raycastHit2D.collider, raycastHit2D.point, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
				}
				return false;
			}
			NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(MAFGBGEHLBJ, DMFAPCGPKMK), raycastHit2D.point, JPDKANOECHK);
			if ((FLMHLMIJBFF.get_Item((BoxCollider2D)raycastHit2D.collider) & DCNCKLOKFJM.HNNOHDIPACO) != 0)
			{
				AEAMPJKALLA(MAFGBGEHLBJ, (BoxCollider2D)raycastHit2D.collider, raycastHit2D.point, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, IGMNPEPHBNG, DMFAPCGPKMK);
			}
			if (!LKHFLDJLDHN.Contains((BoxCollider2D)raycastHit2D.collider))
			{
				LKHFLDJLDHN.Add((BoxCollider2D)raycastHit2D.collider);
				ACCCDJOMHJJ(IGMNPEPHBNG, (BoxCollider2D)raycastHit2D.collider, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK);
			}
		}
		else
		{
			NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(MAFGBGEHLBJ, DMFAPCGPKMK), vector + MAFGBGEHLBJ * MEEPBPJJGMN, JPDKANOECHK);
		}
		return result;
	}

	public override void GHPCAEGMIMN()
	{
	}

	private void NHHGKABENKK(SortedList<float, Vector2> LFDMOFIHHII, float BEHMKEPMCJI, Vector2 HIBJHKBGELE, SectorFieldOfViewData JPDKANOECHK)
	{
		if (!LFDMOFIHHII.ContainsKey(BEHMKEPMCJI) && NKGACJKNPJE(HIBJHKBGELE, NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position), JPDKANOECHK.forward, JPDKANOECHK.degrees, JPDKANOECHK.radius))
		{
			LFDMOFIHHII.Add(BEHMKEPMCJI, HIBJHKBGELE);
		}
	}

	private void CIBGKACACCC(Vector3 OEKBDIEELED)
	{
		if (!GameRoot.Instance.isActiveAndEnabled)
		{
			return;
		}
		foreach (ViewConeController item in DHDMMNMDLCP)
		{
			item.OHIPJMGCOBA(OEKBDIEELED);
		}
	}

	public void HHHHPEIDBFM(ViewConeController NNHDAJBDKJJ)
	{
		if (DHDMMNMDLCP != null && DHDMMNMDLCP.Contains(NNHDAJBDKJJ))
		{
			DHDMMNMDLCP.Remove(NNHDAJBDKJJ);
		}
	}

	public void HIJMPFJOEDO(Vector2 HIBJHKBGELE, Color DEMILDDLMBN, float KLCPEBDGJAM = 1f)
	{
		Debug.DrawLine(NCIDDKFILON.KBACPJLPIFC(HIBJHKBGELE), NCIDDKFILON.KBACPJLPIFC(HIBJHKBGELE) + Vector3.up * KLCPEBDGJAM, DEMILDDLMBN, 10f);
	}

	private bool NNKLHDCPBEO(Vector2 DHJCDCCAMOA, Vector2 MMDAOCFNNBE, Vector2 OPADFCOKLIM)
	{
		Vector3 lhs = NCIDDKFILON.KBACPJLPIFC((MMDAOCFNNBE - DHJCDCCAMOA).normalized);
		Vector3 rhs = NCIDDKFILON.KBACPJLPIFC((OPADFCOKLIM - DHJCDCCAMOA).normalized);
		return Vector3.Cross(lhs, rhs).y < 0f;
	}

	public void LPGHBBNLIFA(GameObject[] FLCIJOBIGGA)
	{
		BBLOPAJPBAO = DarkGameRoot.Ins.DzObstacleRoot;
		BBLOPAJPBAO.transform.position = Vector3.zero;
		FLMHLMIJBFF = new Dictionary<BoxCollider2D, BCDLNCIFJNA>(2048);
		HECMOAMEMNL = new Dictionary<int, BoxCollider2D>(256);
		LKHFLDJLDHN = new List<BoxCollider2D>(64);
		DHDMMNMDLCP = new List<ViewConeController>(128);
		COEKNPOFALO = DarkGameRoot.Ins.DzObstacleNodeArr[0];
		JNPFHNJHMHK = DarkGameRoot.Ins.DzObstacleNodeArr[1];
		BCHNFLLNCNC = DarkGameRoot.Ins.DzObstacleNodeArr[2];
		ACKLCAPHHGA = DarkGameRoot.Ins.DzObstacleNodeArr[3];
		HOKEBFLBFHI = DarkGameRoot.Ins.DzObstacleNodeArr[4];
		if (BBLOPAJPBAO.layer != 0)
		{
			BBLOPAJPBAO.layer = 0;
		}
		if (COEKNPOFALO.layer != 1)
		{
			COEKNPOFALO.layer = 1;
		}
		if (JNPFHNJHMHK.layer != 2)
		{
			JNPFHNJHMHK.layer = 2;
		}
		if (BCHNFLLNCNC.layer != 3)
		{
			BCHNFLLNCNC.layer = 3;
		}
		if (ACKLCAPHHGA.layer != 4)
		{
			ACKLCAPHHGA.layer = 4;
		}
		if (HOKEBFLBFHI.layer != 5)
		{
			HOKEBFLBFHI.layer = 5;
		}
		for (int i = 0; i < ViewConeController.m_PoolCapacity; i++)
		{
			ViewConeController.m_Vector2FloatDicPool.GCOIBHGFMOC(new SortedList<float, Vector2>(512));
		}
		for (int j = 0; j < EHPHBCNLCPD; j++)
		{
			CELBFAJHPFO.GCOIBHGFMOC(new List<IMCPGEEEGPK>(128));
		}
		List<BoxCollider>[] array = new List<BoxCollider>[FLCIJOBIGGA.Length];
		int num = 0;
		for (int k = 0; k < FLCIJOBIGGA.Length; k++)
		{
			array[k] = new List<BoxCollider>(FLCIJOBIGGA[k].GetComponentsInChildren<BoxCollider>());
			num += array[k].Count;
		}
		List<BoxCollider>[] array2 = array;
		foreach (List<BoxCollider> list in array2)
		{
			for (int num2 = list.Count - 1; num2 > -1; num2--)
			{
				if (list.get_Item(num2).bounds.max.y < 0.5f)
				{
					list.RemoveAt(num2);
					num--;
				}
			}
		}
		List<BoxCollider> list2 = new List<BoxCollider>(num * 2);
		array2 = array;
		foreach (List<BoxCollider> collection in array2)
		{
			list2.AddRange(collection);
		}
		BoxCollider2D[] components = BBLOPAJPBAO.GetComponents<BoxCollider2D>();
		for (int l = 0; l < components.Length; l++)
		{
			UnityEngine.Object.Destroy(components[l]);
		}
		Bounds dFADCJIPDON = default;
		foreach (BoxCollider item in list2)
		{
			dFADCJIPDON.SetMinMax(item.bounds.min, item.bounds.max);
			IEANGECODNM(dFADCJIPDON);
		}
		OKGAEHGKPPG = new Dictionary<int, bool>(20);
		for (int m = 0; m < 6; m++)
		{
			int num3 = 1 << m;
			for (int n = 1; n < 6 - m; n++)
			{
				int num4 = num3 << n;
				for (int num5 = 1; num5 < 6 - n - m; num5++)
				{
					int num6 = num4 << num5;
					OKGAEHGKPPG.Add((num3 + num4 + num6) * 2, value: false);
				}
			}
		}
		FPGNOJEDGCI = true;
	}

	public void LCPGNIADBGG(int IHCHOJFOAAJ, Bounds DFADCJIPDON)
	{
		if (HECMOAMEMNL.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value.size = NCIDDKFILON.FHIHKGKIGPO(DFADCJIPDON.size);
			value.offset = NCIDDKFILON.FHIHKGKIGPO(DFADCJIPDON.center);
			value.enabled = true;
			CIBGKACACCC(DFADCJIPDON.center);
		}
		else
		{
			value = IEANGECODNM(DFADCJIPDON);
			HECMOAMEMNL.Add(IHCHOJFOAAJ, value);
			CIBGKACACCC(DFADCJIPDON.center);
		}
	}

	public BBAGBMPPMHN()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0004: Stack underflow*/)[0 - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private BoxCollider2D IEANGECODNM(Bounds DFADCJIPDON)
	{
		BCDLNCIFJNA value;
		BoxCollider2D boxCollider2D;
		if (DFADCJIPDON.max.y < 1.5f)
		{
			value = BCDLNCIFJNA.Half;
			boxCollider2D = KHBKEOHKOMC(DFADCJIPDON, COEKNPOFALO);
		}
		else if (DFADCJIPDON.max.y < 2.9999f)
		{
			value = BCDLNCIFJNA.Full;
			boxCollider2D = KHBKEOHKOMC(DFADCJIPDON, BBLOPAJPBAO);
		}
		else if (DFADCJIPDON.max.y < 3.0001f)
		{
			value = BCDLNCIFJNA.Highland;
			boxCollider2D = KHBKEOHKOMC(DFADCJIPDON, JNPFHNJHMHK);
		}
		else if (DFADCJIPDON.max.y < 3.5f)
		{
			value = BCDLNCIFJNA.HighlandWall;
			boxCollider2D = KHBKEOHKOMC(DFADCJIPDON, BCHNFLLNCNC);
		}
		else if (DFADCJIPDON.max.y < 4.5f)
		{
			value = BCDLNCIFJNA.HighlandHalf;
			boxCollider2D = KHBKEOHKOMC(DFADCJIPDON, ACKLCAPHHGA);
		}
		else
		{
			value = BCDLNCIFJNA.HighlandFull;
			boxCollider2D = KHBKEOHKOMC(DFADCJIPDON, HOKEBFLBFHI);
		}
		FLMHLMIJBFF.Add(boxCollider2D, value);
		return boxCollider2D;
	}

	private BoxCollider2D KHBKEOHKOMC(Bounds DFADCJIPDON, GameObject OLHOLPKHIEI)
	{
		BoxCollider2D boxCollider2D = OLHOLPKHIEI.AddComponent<BoxCollider2D>();
		boxCollider2D.hideFlags = HideFlags.HideInInspector;
		boxCollider2D.size = NCIDDKFILON.FHIHKGKIGPO(DFADCJIPDON.size);
		boxCollider2D.offset = NCIDDKFILON.FHIHKGKIGPO(DFADCJIPDON.center);
		return boxCollider2D;
	}

	private void IILOIJIGHFO(Bounds DFADCJIPDON, Color DEMILDDLMBN, float KLCPEBDGJAM = 0f)
	{
		Vector2 vector = DFADCJIPDON.max - DFADCJIPDON.min;
		Vector2 vector2 = DFADCJIPDON.min;
		Vector2 aCCGGGPIHAM = vector2 + new Vector2(vector.x, 0f);
		Vector2 aCCGGGPIHAM2 = vector2 + vector;
		Vector2 aCCGGGPIHAM3 = vector2 + new Vector2(0f, vector.y);
		Debug.DrawLine(NCIDDKFILON.KBACPJLPIFC(vector2) + Vector3.up * KLCPEBDGJAM, NCIDDKFILON.KBACPJLPIFC(aCCGGGPIHAM) + Vector3.up * KLCPEBDGJAM, DEMILDDLMBN);
		Debug.DrawLine(NCIDDKFILON.KBACPJLPIFC(aCCGGGPIHAM) + Vector3.up * KLCPEBDGJAM, NCIDDKFILON.KBACPJLPIFC(aCCGGGPIHAM2) + Vector3.up * KLCPEBDGJAM, DEMILDDLMBN);
		Debug.DrawLine(NCIDDKFILON.KBACPJLPIFC(aCCGGGPIHAM2) + Vector3.up * KLCPEBDGJAM, NCIDDKFILON.KBACPJLPIFC(aCCGGGPIHAM3) + Vector3.up * KLCPEBDGJAM, DEMILDDLMBN);
		Debug.DrawLine(NCIDDKFILON.KBACPJLPIFC(aCCGGGPIHAM3) + Vector3.up * KLCPEBDGJAM, NCIDDKFILON.KBACPJLPIFC(vector2) + Vector3.up * KLCPEBDGJAM, DEMILDDLMBN);
	}

	private float NHFGIKBCGPO(Vector2 ACCPPFCJFKG, float DMFAPCGPKMK)
	{
		float num = Mathf.Atan2(ACCPPFCJFKG.y, ACCPPFCJFKG.x);
		num -= DMFAPCGPKMK;
		if (num > (float)Math.PI)
		{
			num -= (float)Math.PI * 2f;
		}
		else if (num < -(float)Math.PI)
		{
			num += (float)Math.PI * 2f;
		}
		return num;
	}

	public void PMPMMIOBJKJ(SortedList<float, Vector2> IGMNPEPHBNG, List<Vector2> LLALOKAAKJH, SectorFieldOfViewData JPDKANOECHK, SortedList<float, List<IMCPGEEEGPK>> EBPEKLLPNOB, Dictionary<BoxCollider2D, float> KPMNKENBIMB, IKJNLJPBELE DCNCKLOKFJM, float DMFAPCGPKMK, List<bool> OJPOGBNGIIA, bool KBOOOINDDGB)
	{
		if (!FPGNOJEDGCI)
		{
			return;
		}
		LKHFLDJLDHN.Clear();
		IGMNPEPHBNG.Clear();
		bool fMFBCELAOPP = false;
		for (int i = (KBOOOINDDGB ? 1 : 0); i < LLALOKAAKJH.Count; i++)
		{
			Vector2 vector = LLALOKAAKJH.get_Item(i);
			if (i == 0 || i == LLALOKAAKJH.Count - 1)
			{
				fMFBCELAOPP = true;
			}
			OJPOGBNGIIA.set_Item(i, true);
			if (!MJAMHAIJNPO(vector.normalized, IGMNPEPHBNG, fMFBCELAOPP, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
			{
				OJPOGBNGIIA.set_Item(i, false);
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector, DMFAPCGPKMK), NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position) + vector, JPDKANOECHK);
			}
		}
		for (int j = ((!KBOOOINDDGB) ? 1 : 0); j < LLALOKAAKJH.Count; j++)
		{
			Vector2 vector2 = LLALOKAAKJH.get_Item(j);
			if (j == 0 || j == LLALOKAAKJH.Count - 1)
			{
				fMFBCELAOPP = true;
				if (!MJAMHAIJNPO(vector2.normalized, IGMNPEPHBNG, fMFBCELAOPP, JPDKANOECHK, EBPEKLLPNOB, KPMNKENBIMB, DCNCKLOKFJM, DMFAPCGPKMK))
				{
					NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector2, DMFAPCGPKMK), NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position) + vector2, JPDKANOECHK);
				}
			}
			else if (!OJPOGBNGIIA.get_Item(j))
			{
				NHHGKABENKK(IGMNPEPHBNG, NHFGIKBCGPO(vector2, DMFAPCGPKMK), NCIDDKFILON.FHIHKGKIGPO(JPDKANOECHK.position) + vector2, JPDKANOECHK);
			}
		}
		if (NEAHAHLLJIN != null)
		{
			NEAHAHLLJIN.enabled = true;
			NEAHAHLLJIN = null;
		}
	}

	private bool NKGACJKNPJE(Vector2 PLBJLNMMDCI, Vector2 ACEDCBDGEDK, Vector2 KJHBGFCCFCE, float DHGMFPJDFNG, float KKLLNAOJDIL)
	{
		if (Vector2.Dot((PLBJLNMMDCI - ACEDCBDGEDK).normalized, KJHBGFCCFCE) + 1E-05f > Mathf.Cos((float)Math.PI / 180f * DHGMFPJDFNG * 0.5f))
		{
			return (PLBJLNMMDCI - ACEDCBDGEDK).magnitude < KKLLNAOJDIL + 1E-05f;
		}
		return false;
	}

	public void IGPCKALGAFM(int IHCHOJFOAAJ, Bounds DFADCJIPDON)
	{
		if (HECMOAMEMNL.TryGetValue(IHCHOJFOAAJ, out var value) && value.enabled)
		{
			value.enabled = false;
			CIBGKACACCC(DFADCJIPDON.center);
		}
	}

	public void INKOACKKBMN(int LGBKMADJNPD)
	{
		OKGAEHGKPPG.set_Item(LGBKMADJNPD, false);
	}
}
