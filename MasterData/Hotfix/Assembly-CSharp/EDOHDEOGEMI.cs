using System;
using UnityEngine;

public class EDOHDEOGEMI
{
	private Vector2 JMJJBFDCOGM;

	private float CNKLLFILANN;

	private float APCJPJPNJGI;

	private float AOLBGNIFEDI;

	private float JNGGOBFJDBK;

	public EDOHDEOGEMI(float FGFJOLCACLE, float IPOKJLIHCIO, float NJMFAFGLCED, float OJLPLMFIJGM)
	{
		JMJJBFDCOGM = new Vector2(FGFJOLCACLE * 0.5f, IPOKJLIHCIO * 0.5f);
		CNKLLFILANN = JMJJBFDCOGM.x * NJMFAFGLCED;
		APCJPJPNJGI = JMJJBFDCOGM.y * OJLPLMFIJGM;
		AOLBGNIFEDI = CNKLLFILANN * CNKLLFILANN;
		JNGGOBFJDBK = APCJPJPNJGI * APCJPJPNJGI;
	}

	public static Vector2 ICBODGDJLFO(Vector3 BBCCIOKIIAP)
	{
		Vector3 vector = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 normalized = (BBCCIOKIIAP - vector).normalized;
		Vector3 vector2 = Quaternion.AngleAxis(-45f, Vector3.up) * normalized;
		return new Vector2(vector2.x, vector2.z);
	}

	private float DENINNKOOBJ(float PFCFHCMPJDB, float GPBFIIBJOOK, float PNBPKKLHCFL)
	{
		//IL_0003: Invalid comparison between Unknown and F8
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ > (double)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/<< (int)/*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)/*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public (Vector3 screenPos, float angleZ) HHOHPHEFKBK(Vector3 BBCCIOKIIAP, Vector3 IGMLPMEPABC, bool CMMBEKKGNOP)
	{
		Vector2 to = ICBODGDJLFO(BBCCIOKIIAP);
		Vector2 vector;
		if (to.x != 0f)
		{
			float num = to.y / to.x;
			float num2 = num * num;
			float num3 = Mathf.Sqrt(AOLBGNIFEDI * JNGGOBFJDBK / (JNGGOBFJDBK + AOLBGNIFEDI * num2));
			num3 *= to.x / Math.Abs(to.x);
			float y = num * num3;
			vector = new Vector2(num3, y);
		}
		else
		{
			vector = new Vector2(0f, APCJPJPNJGI);
		}
		Vector2 vector2 = JMJJBFDCOGM + vector;
		float item = Vector2.SignedAngle(Vector2.right, to);
		IGMLPMEPABC = new Vector3(vector2.x, vector2.y, IGMLPMEPABC.z);
		return (screenPos: IGMLPMEPABC, angleZ: item);
	}

	public bool PDCEPMPBDBB(Vector3 IGMLPMEPABC)
	{
		Vector2 vector = new Vector2(IGMLPMEPABC.x - JMJJBFDCOGM.x, IGMLPMEPABC.y - JMJJBFDCOGM.y);
		float num = DENINNKOOBJ(AOLBGNIFEDI, JNGGOBFJDBK, vector.x);
		return vector.y * vector.y > num;
	}
}
