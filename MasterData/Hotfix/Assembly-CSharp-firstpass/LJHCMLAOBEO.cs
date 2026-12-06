using System;
using RootMotion.Dynamics;
using UnityEngine;

public static class LJHCMLAOBEO
{
	public static Vector3 COIFNAJFIID(Vector3 DOKKDIHOJPD, Vector3 KMOJHANEFCL)
	{
		return (KMOJHANEFCL - DOKKDIHOJPD) / Time.fixedDeltaTime;
	}

	public static bool DJIDODAADCF(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, CapsuleCollider FGHGAABMICG, float CNIPLFHPOHE)
	{
		return DJIDODAADCF(FPCBBCBABEO, MAFGBGEHLBJ, FGHGAABMICG.transform.position, FGHGAABMICG.transform.rotation, FGHGAABMICG.center, FGHGAABMICG.radius, FGHGAABMICG.height, FGHGAABMICG.direction, CNIPLFHPOHE);
	}

	public static bool DJIDODAADCF(Vector3 EAILDJMBLML, Vector3 NLEHNENFBDG, Vector3 CAFMBBBFEBD, Vector3 OFNOAAEFOMH, float PFLFJKALFKA)
	{
		Vector3 vector = OFNOAAEFOMH - CAFMBBBFEBD;
		Vector3 vector2 = EAILDJMBLML - CAFMBBBFEBD;
		float num = Vector3.Dot(vector, vector);
		float num2 = Vector3.Dot(vector, NLEHNENFBDG);
		float num3 = Vector3.Dot(vector, vector2);
		float num4 = Vector3.Dot(NLEHNENFBDG, vector2);
		float num5 = Vector3.Dot(vector2, vector2);
		float num6 = num - num2 * num2;
		float num7 = num * num4 - num3 * num2;
		float num8 = num * num5 - num3 * num3 - PFLFJKALFKA * PFLFJKALFKA * num;
		float num9 = num7 * num7 - num6 * num8;
		if ((double)num9 >= 0.0)
		{
			float num10 = (0f - num7 - Mathf.Sqrt(num9)) / num6;
			float num11 = num3 + num10 * num2;
			if (num11 > 0f && num11 < num)
			{
				return num10 > 0f;
			}
			Vector3 vector3 = ((num11 <= 0f) ? vector2 : (EAILDJMBLML - OFNOAAEFOMH));
			num7 = Vector3.Dot(NLEHNENFBDG, vector3);
			num8 = Vector3.Dot(vector3, vector3) - PFLFJKALFKA * PFLFJKALFKA;
			num9 = num7 * num7 - num8;
			if (num9 > 0f)
			{
				return 0f - num7 - Mathf.Sqrt(num9) > 0f;
			}
		}
		return false;
	}

	public static Vector3 AONNNFJDCEJ(Vector3 PPLHHICJGDE, Vector3 DGKMJHGJFND)
	{
		Quaternion quaternion = Quaternion.FromToRotation(PPLHHICJGDE, DGKMJHGJFND);
		float angle = 0f;
		Vector3 axis = Vector3.zero;
		quaternion.ToAngleAxis(out angle, out axis);
		return angle * axis * ((float)Math.PI / 180f) / Time.fixedDeltaTime;
	}

	public static void KNMBBIFCGOB(Rigidbody JEOBKKJDPFE, Vector3 PPLHHICJGDE, Vector3 DGKMJHGJFND, ForceMode MOCDKIJHNII)
	{
		Vector3 vector = COIFNAJFIID(PPLHHICJGDE, DGKMJHGJFND);
		vector -= JEOBKKJDPFE.velocity;
		switch (MOCDKIJHNII)
		{
		case ForceMode.Acceleration:
			JEOBKKJDPFE.AddForce(vector / Time.fixedDeltaTime, MOCDKIJHNII);
			break;
		case ForceMode.Force:
		{
			Vector3 force2 = vector / Time.fixedDeltaTime;
			force2 *= JEOBKKJDPFE.mass;
			JEOBKKJDPFE.AddForce(force2, MOCDKIJHNII);
			break;
		}
		case ForceMode.Impulse:
		{
			Vector3 force = vector;
			force *= JEOBKKJDPFE.mass;
			JEOBKKJDPFE.AddForce(force, MOCDKIJHNII);
			break;
		}
		case ForceMode.VelocityChange:
			JEOBKKJDPFE.AddForce(vector, MOCDKIJHNII);
			break;
		case (ForceMode)3:
		case (ForceMode)4:
			break;
		}
	}

	public static void ADMCPDEOJGC(Rigidbody JEOBKKJDPFE, Quaternion BBJGFGJHING, ForceMode MOCDKIJHNII)
	{
		Vector3 vector = KEHBMHANFIM(JEOBKKJDPFE.rotation, BBJGFGJHING);
		vector -= JEOBKKJDPFE.angularVelocity;
		switch (MOCDKIJHNII)
		{
		case ForceMode.Acceleration:
			JEOBKKJDPFE.AddTorque(vector / Time.fixedDeltaTime, MOCDKIJHNII);
			break;
		case ForceMode.Force:
		{
			Vector3 NECKPKCEBJM2 = vector / Time.fixedDeltaTime;
			KOGOAHBFGPF(ref NECKPKCEBJM2, JEOBKKJDPFE.rotation, JEOBKKJDPFE.inertiaTensor);
			JEOBKKJDPFE.AddTorque(NECKPKCEBJM2, MOCDKIJHNII);
			break;
		}
		case ForceMode.Impulse:
		{
			Vector3 NECKPKCEBJM = vector;
			KOGOAHBFGPF(ref NECKPKCEBJM, JEOBKKJDPFE.rotation, JEOBKKJDPFE.inertiaTensor);
			JEOBKKJDPFE.AddTorque(NECKPKCEBJM, MOCDKIJHNII);
			break;
		}
		case ForceMode.VelocityChange:
			JEOBKKJDPFE.AddTorque(vector, MOCDKIJHNII);
			break;
		case (ForceMode)3:
		case (ForceMode)4:
			break;
		}
	}

	public static void LDOHDJNPGPH(Rigidbody JEOBKKJDPFE, int PACLIKDJLDF, out Vector3 OPADFCOKLIM, out Quaternion LLKOLAIIBDB, Vector3 GKLIAEHJENM, float IKHJIKDELOK, float GJFPADLBILB)
	{
		OPADFCOKLIM = JEOBKKJDPFE.position;
		LLKOLAIIBDB = JEOBKKJDPFE.rotation;
		Vector3 BIMLBBMNGDF = JEOBKKJDPFE.velocity;
		Vector3 KIHMIFMLIAF = JEOBKKJDPFE.angularVelocity;
		for (int i = 0; i < PACLIKDJLDF; i++)
		{
			LDOHDJNPGPH(ref OPADFCOKLIM, ref LLKOLAIIBDB, ref BIMLBBMNGDF, ref KIHMIFMLIAF, GKLIAEHJENM, IKHJIKDELOK, GJFPADLBILB);
		}
	}

	public static void LDOHDJNPGPH(Rigidbody JEOBKKJDPFE, int PACLIKDJLDF, out Vector3 OPADFCOKLIM, out Quaternion LLKOLAIIBDB)
	{
		LDOHDJNPGPH(JEOBKKJDPFE, PACLIKDJLDF, out OPADFCOKLIM, out LLKOLAIIBDB, Physics.gravity, JEOBKKJDPFE.drag, JEOBKKJDPFE.angularDrag);
	}

	public static void LDOHDJNPGPH(ref Vector3 OPADFCOKLIM, ref Quaternion LLKOLAIIBDB, ref Vector3 BIMLBBMNGDF, ref Vector3 KIHMIFMLIAF, Vector3 GKLIAEHJENM, float IKHJIKDELOK, float GJFPADLBILB)
	{
		BIMLBBMNGDF += GKLIAEHJENM * Time.fixedDeltaTime;
		BIMLBBMNGDF -= BIMLBBMNGDF * IKHJIKDELOK * Time.fixedDeltaTime;
		KIHMIFMLIAF -= KIHMIFMLIAF * GJFPADLBILB * Time.fixedDeltaTime;
		Vector3 vector = BIMLBBMNGDF * Time.fixedDeltaTime;
		Vector3 euler = KIHMIFMLIAF * Time.fixedDeltaTime * 57.29578f;
		OPADFCOKLIM += vector;
		LLKOLAIIBDB *= Quaternion.Euler(euler);
	}

	public static bool DJIDODAADCF(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, Vector3 PNFMKIOGIAD, Quaternion DPNKOKMMPOF, Vector3 DMPBPIDGCGN, float CNEHAIADCPN, float ECNIIELOLDJ, int DMHBLBJIPCD, float NLEPJEHDPIN)
	{
		float num = CNEHAIADCPN;
		float num2 = Mathf.Max(num, ECNIIELOLDJ);
		num *= NLEPJEHDPIN;
		float num3 = num2 * NLEPJEHDPIN;
		Vector3 vector = DPNKOKMMPOF * DMHBLBJIPCD switch
		{
			1 => Vector3.up, 
			0 => Vector3.right, 
			_ => Vector3.forward, 
		};
		float num4 = num3 * 0.5f - num;
		Vector3 vector2 = vector * num4;
		Vector3 vector3 = PNFMKIOGIAD + DPNKOKMMPOF * DMPBPIDGCGN * NLEPJEHDPIN;
		Vector3 cAFMBBBFEBD = vector3 - vector2;
		Vector3 oFNOAAEFOMH = vector3 + vector2;
		return DJIDODAADCF(FPCBBCBABEO, MAFGBGEHLBJ, cAFMBBBFEBD, oFNOAAEFOMH, num);
	}

	public static Vector3 CMNEFCLCCFP(Rigidbody[] LFDNBCMNLGP)
	{
		Vector3 zero = Vector3.zero;
		float num = 0f;
		for (int i = 0; i < LFDNBCMNLGP.Length; i++)
		{
			if (LFDNBCMNLGP[i].gameObject.activeInHierarchy)
			{
				zero += LFDNBCMNLGP[i].worldCenterOfMass * LFDNBCMNLGP[i].mass;
				num += LFDNBCMNLGP[i].mass;
			}
		}
		return zero / num;
	}

	public static Vector3 PBBDBCDGDIN(Quaternion FIJGKDJFAMF, Quaternion LLKOLAIIBDB, float PHLIBECGKMO)
	{
		Quaternion quaternion = LLKOLAIIBDB * Quaternion.Inverse(FIJGKDJFAMF);
		float angle = 0f;
		Vector3 axis = Vector3.zero;
		quaternion.ToAngleAxis(out angle, out axis);
		if (float.IsNaN(axis.x))
		{
			return Vector3.zero;
		}
		if (float.IsInfinity(axis.x))
		{
			return Vector3.zero;
		}
		angle *= (float)Math.PI / 180f;
		angle /= PHLIBECGKMO;
		angle = KHMMPHLJJLJ.CLKNNHLIFHM(angle);
		return axis * angle;
	}

	public static Vector3 PKAOBJMMAJM(Vector3 MICLJJNHJEA, float DANDNFKPJKD)
	{
		float num = MICLJJNHJEA.x * MICLJJNHJEA.x;
		float num2 = MICLJJNHJEA.y * MICLJJNHJEA.y;
		float num3 = MICLJJNHJEA.z * MICLJJNHJEA.z;
		float num4 = 1f / 12f * DANDNFKPJKD;
		return new Vector3(num4 * (num2 + num3), num4 * (num + num3), num4 * (num + num2));
	}

	public static void ADMCPDEOJGC(Rigidbody JEOBKKJDPFE, Vector3 PPLHHICJGDE, Vector3 DGKMJHGJFND, ForceMode MOCDKIJHNII)
	{
		Vector3 vector = AONNNFJDCEJ(PPLHHICJGDE, DGKMJHGJFND);
		vector -= JEOBKKJDPFE.angularVelocity;
		switch (MOCDKIJHNII)
		{
		case ForceMode.Acceleration:
			JEOBKKJDPFE.AddTorque(vector / Time.fixedDeltaTime, MOCDKIJHNII);
			break;
		case ForceMode.Force:
		{
			Vector3 NECKPKCEBJM2 = vector / Time.fixedDeltaTime;
			KOGOAHBFGPF(ref NECKPKCEBJM2, JEOBKKJDPFE.rotation, JEOBKKJDPFE.inertiaTensor);
			JEOBKKJDPFE.AddTorque(NECKPKCEBJM2, MOCDKIJHNII);
			break;
		}
		case ForceMode.Impulse:
		{
			Vector3 NECKPKCEBJM = vector;
			KOGOAHBFGPF(ref NECKPKCEBJM, JEOBKKJDPFE.rotation, JEOBKKJDPFE.inertiaTensor);
			JEOBKKJDPFE.AddTorque(NECKPKCEBJM, MOCDKIJHNII);
			break;
		}
		case ForceMode.VelocityChange:
			JEOBKKJDPFE.AddTorque(vector, MOCDKIJHNII);
			break;
		case (ForceMode)3:
		case (ForceMode)4:
			break;
		}
	}

	public static Vector3 HBCMNKEAGKL(Rigidbody[] LFDNBCMNLGP)
	{
		Vector3 zero = Vector3.zero;
		float num = 0f;
		for (int i = 0; i < LFDNBCMNLGP.Length; i++)
		{
			if (LFDNBCMNLGP[i].gameObject.activeInHierarchy)
			{
				zero += LFDNBCMNLGP[i].velocity * LFDNBCMNLGP[i].mass;
				num += LFDNBCMNLGP[i].mass;
			}
		}
		return zero / num;
	}

	public static bool LIKEOKOLEDK(Vector3 FPCBBCBABEO, Vector3 MAFGBGEHLBJ, CapsuleCollider FGHGAABMICG)
	{
		return DJIDODAADCF(FPCBBCBABEO, MAFGBGEHLBJ, FGHGAABMICG.transform.position, FGHGAABMICG.transform.rotation, FGHGAABMICG.center, FGHGAABMICG.radius, FGHGAABMICG.height, FGHGAABMICG.direction, 1f);
	}

	public static Vector3 CMNEFCLCCFP(PuppetMaster FBDAJJHBKAD)
	{
		Vector3 zero = Vector3.zero;
		float num = 0f;
		for (int i = 0; i < FBDAJJHBKAD.muscles.Length; i++)
		{
			if (FBDAJJHBKAD.muscles[i].joint.gameObject.activeInHierarchy)
			{
				zero += FBDAJJHBKAD.muscles[i].rigidbody.worldCenterOfMass * FBDAJJHBKAD.muscles[i].rigidbody.mass;
				num += FBDAJJHBKAD.muscles[i].rigidbody.mass;
			}
		}
		return zero / num;
	}

	public static Vector3 KEHBMHANFIM(Quaternion DCHBOAKCDNL, Quaternion BBJGFGJHING)
	{
		Vector3 vector = Vector3.Cross(DCHBOAKCDNL * Vector3.forward, BBJGFGJHING * Vector3.forward);
		Vector3 vector2 = Vector3.Cross(DCHBOAKCDNL * Vector3.up, BBJGFGJHING * Vector3.up);
		float num = Quaternion.Angle(DCHBOAKCDNL, BBJGFGJHING);
		return Vector3.Normalize(vector + vector2) * num * ((float)Math.PI / 180f) / Time.fixedDeltaTime;
	}

	public static Vector3 NCINLJDPDMM(Vector3 NECKPKCEBJM, Vector3 AOFBMHNMJHP)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF3*/;
	}

	public static Quaternion IGJLLHDCPBO(ConfigurableJoint KKACALCKBHA)
	{
		Vector3 vector = Vector3.Cross(KKACALCKBHA.axis, KKACALCKBHA.secondaryAxis);
		Vector3 upwards = Vector3.Cross(vector, KKACALCKBHA.axis);
		return Quaternion.LookRotation(vector, upwards);
	}

	public static void MALCJJDLBHC(ref Vector3 NECKPKCEBJM, Quaternion LLKOLAIIBDB, Vector3 DCNCBGELFAM)
	{
		NECKPKCEBJM = LLKOLAIIBDB * NCINLJDPDMM(Quaternion.Inverse(LLKOLAIIBDB) * NECKPKCEBJM, DCNCBGELFAM);
	}

	public static void KOGOAHBFGPF(ref Vector3 NECKPKCEBJM, Quaternion LLKOLAIIBDB, Vector3 DCNCBGELFAM)
	{
		NECKPKCEBJM = LLKOLAIIBDB * Vector3.Scale(Quaternion.Inverse(LLKOLAIIBDB) * NECKPKCEBJM, DCNCBGELFAM);
	}
}
