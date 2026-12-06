using UnityEngine;

public class DMKAGLOIINC
{
	private Vector3[] OGLGHCEFPKL;

	private Vector2[] NHCJLEBDEOP;

	private Vector2[] PEAOOPCAHIF;

	private Vector3[] AGEFFNLIMBA;

	public void LPGHBBNLIFA()
	{
		OGLGHCEFPKL = new Vector3[8];
		NHCJLEBDEOP = new Vector2[3];
		PEAOOPCAHIF = new Vector2[3];
		AGEFFNLIMBA = new Vector3[2];
	}

	public void FKBEHNIDJED()
	{
		NHCJLEBDEOP = null;
		PEAOOPCAHIF = null;
		OGLGHCEFPKL = null;
	}

	public bool DNNAFAGLMKF(Matrix4x4 JNHILKOEFHC, Matrix4x4 HOODMGAHMMA, NDJIBPPAONH FFBOCGJCKJN, Vector3 KHIHAPIHNOD, Vector3 HJPBJBPGMGJ, Matrix4x4 JBACCDNMNNB, Matrix4x4 KIADOLDFFHC, NDJIBPPAONH BOADLECCCCD, Vector3 GDMEDIGIDML, Vector3 FDPGLKEJAGH)
	{
		switch (FFBOCGJCKJN)
		{
		case NDJIBPPAONH.Cube:
			switch (BOADLECCCCD)
			{
			case NDJIBPPAONH.Cube:
				if (DIGFCGFIGAD(JNHILKOEFHC, HOODMGAHMMA, KHIHAPIHNOD, HJPBJBPGMGJ, JBACCDNMNNB, KIADOLDFFHC, GDMEDIGIDML, FDPGLKEJAGH))
				{
					return true;
				}
				break;
			case NDJIBPPAONH.Sphere:
				if (JLAAFDIDBKJ(JBACCDNMNNB.MultiplyPoint(Vector3.zero), FDPGLKEJAGH.x, HOODMGAHMMA, KHIHAPIHNOD, HJPBJBPGMGJ))
				{
					return true;
				}
				break;
			case NDJIBPPAONH.Cylinder:
				Debug.LogError("待补充");
				return false;
			case NDJIBPPAONH.Pyramid:
				if (GCFMEEIDCDO(JBACCDNMNNB, KIADOLDFFHC, GDMEDIGIDML, FDPGLKEJAGH.x, FDPGLKEJAGH.y, FDPGLKEJAGH.z, JNHILKOEFHC, HOODMGAHMMA, KHIHAPIHNOD, HJPBJBPGMGJ))
				{
					return true;
				}
				break;
			case NDJIBPPAONH.Sector:
				Debug.LogError("待补充");
				return false;
			case NDJIBPPAONH.Line:
				AGEFFNLIMBA[0] = JBACCDNMNNB.MultiplyPoint(GDMEDIGIDML);
				AGEFFNLIMBA[1] = JBACCDNMNNB.MultiplyPoint(FDPGLKEJAGH);
				if (AOMHBJMBCFA(AGEFFNLIMBA, HOODMGAHMMA, KHIHAPIHNOD, HJPBJBPGMGJ))
				{
					return true;
				}
				break;
			case NDJIBPPAONH.Capsule:
				Debug.LogError("待补充");
				return false;
			}
			break;
		case NDJIBPPAONH.Sphere:
			if (BOADLECCCCD == NDJIBPPAONH.Cube && JLAAFDIDBKJ(JNHILKOEFHC.MultiplyPoint(Vector3.zero), HJPBJBPGMGJ.x, KIADOLDFFHC, GDMEDIGIDML, FDPGLKEJAGH))
			{
				return true;
			}
			return false;
		case NDJIBPPAONH.Cylinder:
			Debug.LogError("待补充");
			return false;
		case NDJIBPPAONH.Pyramid:
			switch (BOADLECCCCD)
			{
			case NDJIBPPAONH.Cube:
				if (GCFMEEIDCDO(JNHILKOEFHC, HOODMGAHMMA, KHIHAPIHNOD, HJPBJBPGMGJ.x, HJPBJBPGMGJ.y, HJPBJBPGMGJ.z, JBACCDNMNNB, KIADOLDFFHC, GDMEDIGIDML, FDPGLKEJAGH))
				{
					return true;
				}
				break;
			case NDJIBPPAONH.Sphere:
				if (MMJEICBNJKF(JNHILKOEFHC, HOODMGAHMMA, KHIHAPIHNOD, HJPBJBPGMGJ.x, HJPBJBPGMGJ.y, HJPBJBPGMGJ.z, JBACCDNMNNB.MultiplyPoint(Vector3.zero), FDPGLKEJAGH.x))
				{
					return true;
				}
				break;
			}
			break;
		case NDJIBPPAONH.Sector:
			Debug.LogError("待补充");
			return false;
		case NDJIBPPAONH.Line:
			AGEFFNLIMBA[0] = JNHILKOEFHC.MultiplyPoint(KHIHAPIHNOD);
			AGEFFNLIMBA[1] = JNHILKOEFHC.MultiplyPoint(HJPBJBPGMGJ);
			switch (BOADLECCCCD)
			{
			case NDJIBPPAONH.Cube:
				if (AOMHBJMBCFA(AGEFFNLIMBA, KIADOLDFFHC, GDMEDIGIDML, FDPGLKEJAGH))
				{
					return true;
				}
				break;
			case NDJIBPPAONH.Sphere:
				if (PJCAIABHBJL(AGEFFNLIMBA, JBACCDNMNNB.MultiplyPoint(Vector3.zero), FDPGLKEJAGH.x))
				{
					return true;
				}
				break;
			}
			break;
		case NDJIBPPAONH.Capsule:
			Debug.LogError("待补充");
			return false;
		}
		return false;
	}

	public bool JHMBPAIINNE(Vector3 KPPKGOHJOMF, float FBAFLOHPIEA, Vector3 DLHOJOJCMIC, float MJKHPKGCCHA)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -85;
		/*Error near IL_0004: Invalid branch target*/;
	}

	public bool DIGFCGFIGAD(Matrix4x4 CILBELJJCDC, Matrix4x4 DLOKPIDECMM, Vector3 DGPADNHIEKC, Vector3 LCFFOHKGDPJ, Matrix4x4 AHOBNAGGLGI, Matrix4x4 KIJAMOLLDKD, Vector3 LLAAGGAHPFE, Vector3 ELIHGDDCKOG, ref Vector3 CDDENBGIPKG)
	{
		return true;
	}

	public bool DNNAFAGLMKF(Matrix4x4 JNHILKOEFHC, Matrix4x4 HOODMGAHMMA, NDJIBPPAONH FFBOCGJCKJN, Vector3 KHIHAPIHNOD, Vector3 HJPBJBPGMGJ, Matrix4x4 JBACCDNMNNB, Matrix4x4 KIADOLDFFHC, NDJIBPPAONH BOADLECCCCD, Vector3 GDMEDIGIDML, Vector3 FDPGLKEJAGH, ref Vector3 PLBJLNMMDCI)
	{
		switch (FFBOCGJCKJN)
		{
		case NDJIBPPAONH.Cube:
			Debug.LogError("待补充");
			return false;
		case NDJIBPPAONH.Sphere:
			Debug.LogError("待补充");
			return false;
		case NDJIBPPAONH.Cylinder:
			Debug.LogError("待补充");
			return false;
		case NDJIBPPAONH.Pyramid:
			Debug.LogError("待补充");
			return false;
		case NDJIBPPAONH.Sector:
			Debug.LogError("待补充");
			return false;
		case NDJIBPPAONH.Line:
			AGEFFNLIMBA[0] = JBACCDNMNNB.MultiplyPoint(KHIHAPIHNOD);
			AGEFFNLIMBA[1] = JBACCDNMNNB.MultiplyPoint(HJPBJBPGMGJ);
			if (BOADLECCCCD == NDJIBPPAONH.Cube && AOMHBJMBCFA(AGEFFNLIMBA, JBACCDNMNNB, KIADOLDFFHC, GDMEDIGIDML, FDPGLKEJAGH, ref PLBJLNMMDCI))
			{
				return true;
			}
			break;
		case NDJIBPPAONH.Capsule:
			Debug.LogError("待补充");
			return false;
		}
		return false;
	}

	public bool AOMHBJMBCFA(Vector3[] ODKPJDPIGOE, Matrix4x4 DLOKPIDECMM, Vector3 DGPADNHIEKC, Vector3 LCFFOHKGDPJ)
	{
		Vector3 mICLJJNHJEA = new Vector3(LCFFOHKGDPJ.x, LCFFOHKGDPJ.y, LCFFOHKGDPJ.z);
		LOPNNLNONEC.AOAJFMEFIHF(DLOKPIDECMM, DGPADNHIEKC, ODKPJDPIGOE, ref NHCJLEBDEOP);
		PEAOOPCAHIF[0] = new Vector2((0f - LCFFOHKGDPJ.x) / 2f, LCFFOHKGDPJ.x / 2f);
		PEAOOPCAHIF[1] = new Vector2((0f - LCFFOHKGDPJ.y) / 2f, LCFFOHKGDPJ.y / 2f);
		PEAOOPCAHIF[2] = new Vector2((0f - LCFFOHKGDPJ.z) / 2f, LCFFOHKGDPJ.z / 2f);
		AGEFFNLIMBA[0] = DLOKPIDECMM.MultiplyPoint(ODKPJDPIGOE[0]) - DGPADNHIEKC;
		AGEFFNLIMBA[1] = DLOKPIDECMM.MultiplyPoint(ODKPJDPIGOE[1]) - DGPADNHIEKC;
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].x < PEAOOPCAHIF[i].x && NHCJLEBDEOP[i].y > PEAOOPCAHIF[i].x)
			{
				if (LOPNNLNONEC.EAEGJOAEPDI(AGEFFNLIMBA, (ECBINNIIHPJ)i, PEAOOPCAHIF[i].x, mICLJJNHJEA))
				{
					return true;
				}
				flag = true;
			}
			if (NHCJLEBDEOP[i].x < PEAOOPCAHIF[i].y && NHCJLEBDEOP[i].y > PEAOOPCAHIF[i].y)
			{
				if (LOPNNLNONEC.EAEGJOAEPDI(AGEFFNLIMBA, (ECBINNIIHPJ)i, PEAOOPCAHIF[i].y, mICLJJNHJEA))
				{
					return true;
				}
				flag = true;
			}
		}
		if (flag)
		{
			return false;
		}
		return true;
	}

	public bool GCFMEEIDCDO(Matrix4x4 EKODCHIBBLK, Matrix4x4 GDKJCKHCBGN, Vector3 EGFHELPOPOP, float DMDHHKAKIGL, float HFDPEPLOOGA, float GNOCJFGCECL, Matrix4x4 CILBELJJCDC, Matrix4x4 DLOKPIDECMM, Vector3 LCFFOHKGDPJ, ref Vector3 CDDENBGIPKG)
	{
		return true;
	}

	public bool MMJEICBNJKF(Matrix4x4 EKODCHIBBLK, Matrix4x4 GDKJCKHCBGN, Vector3 EGFHELPOPOP, float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL, Vector3 KPPKGOHJOMF, float FBAFLOHPIEA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool PJCAIABHBJL(Vector3[] ODKPJDPIGOE, Vector3 KPPKGOHJOMF, float FBAFLOHPIEA)
	{
		Vector3 vector = LOPNNLNONEC.OFIJEOGLOIF(KPPKGOHJOMF, ODKPJDPIGOE);
		if ((vector - KPPKGOHJOMF).sqrMagnitude > FBAFLOHPIEA * FBAFLOHPIEA)
		{
			return false;
		}
		if (!LOPNNLNONEC.ECICLIFCOEK(vector, ODKPJDPIGOE))
		{
			return false;
		}
		return true;
	}

	public bool JLAAFDIDBKJ(Vector3 KPPKGOHJOMF, float FBAFLOHPIEA, Matrix4x4 CILBELJJCDC, Matrix4x4 DLOKPIDECMM, Vector3 DGPADNHIEKC, Vector3 LCFFOHKGDPJ, ref Vector3 CDDENBGIPKG)
	{
		Vector3 vector = DLOKPIDECMM.MultiplyPoint(KPPKGOHJOMF) - DGPADNHIEKC;
		float num = LCFFOHKGDPJ.x / 2f;
		float num2 = LCFFOHKGDPJ.y / 2f;
		float num3 = LCFFOHKGDPJ.z / 2f;
		if (num + FBAFLOHPIEA >= Mathf.Abs(vector.x) && num2 + FBAFLOHPIEA >= Mathf.Abs(vector.y) && num3 + FBAFLOHPIEA >= Mathf.Abs(vector.z))
		{
			float num4 = Mathf.Sign(vector.x);
			float x = vector.x - num4 * (FBAFLOHPIEA - (num + FBAFLOHPIEA - vector.x * num4) / 2f);
			float num5 = Mathf.Sign(vector.y);
			float y = vector.y - num5 * (FBAFLOHPIEA - (num2 + FBAFLOHPIEA - vector.y * num5) / 2f);
			float num6 = Mathf.Sign(vector.z);
			float z = vector.z - num6 * (FBAFLOHPIEA - (num3 + FBAFLOHPIEA - vector.z * num6) / 2f);
			CDDENBGIPKG = CILBELJJCDC.MultiplyPoint(new Vector3(x, y, z) + DGPADNHIEKC);
			return true;
		}
		return true;
	}

	public bool GCFMEEIDCDO(Matrix4x4 EKODCHIBBLK, Matrix4x4 GDKJCKHCBGN, Vector3 EGFHELPOPOP, float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL, Matrix4x4 CILBELJJCDC, Matrix4x4 DLOKPIDECMM, Vector3 DGPADNHIEKC, Vector3 LCFFOHKGDPJ)
	{
		LOPNNLNONEC.DAEKIIKLCLC(EKODCHIBBLK, EGFHELPOPOP, HFDPEPLOOGA, GNOCJFGCECL, DMDHHKAKIGL, ref OGLGHCEFPKL);
		LOPNNLNONEC.AOAJFMEFIHF(DLOKPIDECMM, DGPADNHIEKC, OGLGHCEFPKL, ref NHCJLEBDEOP);
		LOPNNLNONEC.JDDJEGOADBI(DGPADNHIEKC, LCFFOHKGDPJ, ref OGLGHCEFPKL);
		LOPNNLNONEC.KACHBIGGHJG(OGLGHCEFPKL, ref PEAOOPCAHIF);
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
		}
		LOPNNLNONEC.LGJNLKDAPHA(CILBELJJCDC, DGPADNHIEKC, LCFFOHKGDPJ, ref OGLGHCEFPKL);
		LOPNNLNONEC.AOAJFMEFIHF(GDKJCKHCBGN, EGFHELPOPOP, OGLGHCEFPKL, ref NHCJLEBDEOP);
		LOPNNLNONEC.BJGIMEKDPIF(EGFHELPOPOP, HFDPEPLOOGA, GNOCJFGCECL, DMDHHKAKIGL, ref OGLGHCEFPKL);
		LOPNNLNONEC.KACHBIGGHJG(OGLGHCEFPKL, ref PEAOOPCAHIF);
		for (int j = 0; j < 3; j++)
		{
			if (NHCJLEBDEOP[j].x > PEAOOPCAHIF[j].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[j].y < PEAOOPCAHIF[j].x)
			{
				return false;
			}
		}
		return true;
	}

	public unsafe bool JLAAFDIDBKJ(Vector3 KPPKGOHJOMF, float FBAFLOHPIEA, Matrix4x4 DLOKPIDECMM, Vector3 DGPADNHIEKC, Vector3 LCFFOHKGDPJ)
	{
		//IL_0027: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0026: Stack underflow*/ >= /*Error near IL_0026: Stack underflow*/)
				{
					if ((long)/*Error near IL_0029: Stack underflow*/ >= checked((long)/*Error near IL_0027: Stack underflow*/))
					{
						if ((int)/*Error near IL_002e: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						_ = *(long*)(nint)/*Error near IL_002f: Stack underflow*/;
						/*Error near IL_002f: Unknown opcode: 0xFC*/;
					}
					/*Error near IL_005e: Not a type handle*/;
				}
				/*Error near IL_0037: Not a type handle*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
				{
					if ((int)/*Error near IL_000d: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(nint)/*Error near IL_0013: Stack underflow*/;
					/*Error near IL_0013: Not a type handle*/;
				}
				if (/*Error near IL_003d: Stack underflow*/ > /*Error near IL_003d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_003d: Unknown opcode: 0xF3*/;
			}
		}
		if (/*Error near IL_0041: Stack underflow*/ <= /*Error near IL_0041: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ushort)5;
		/*Error near IL_0043: Invalid branch target*/;
	}

	private void LJLJGLJCMNI(Matrix4x4 CILBELJJCDC, Vector3 DGPADNHIEKC, Vector3 LCFFOHKGDPJ, Matrix4x4 KIJAMOLLDKD, Vector3 LLAAGGAHPFE, Vector3 ELIHGDDCKOG, ref Vector3[] NPKKJJKBMFD, ref Vector2[] LENMHIKHNNI, ref Vector2[] NNDDLPPDIIN)
	{
		LOPNNLNONEC.LGJNLKDAPHA(CILBELJJCDC, DGPADNHIEKC, LCFFOHKGDPJ, ref NPKKJJKBMFD);
		LOPNNLNONEC.AOAJFMEFIHF(KIJAMOLLDKD, LLAAGGAHPFE, NPKKJJKBMFD, ref LENMHIKHNNI);
		LOPNNLNONEC.JDDJEGOADBI(DGPADNHIEKC, ELIHGDDCKOG, ref NPKKJJKBMFD);
		LOPNNLNONEC.KACHBIGGHJG(NPKKJJKBMFD, ref NNDDLPPDIIN);
	}

	public bool AOMHBJMBCFA(Vector3[] ODKPJDPIGOE, Matrix4x4 CILBELJJCDC, Matrix4x4 DLOKPIDECMM, Vector3 DGPADNHIEKC, Vector3 LCFFOHKGDPJ, ref Vector3 CDDENBGIPKG)
	{
		Vector3 mICLJJNHJEA = new Vector3(LCFFOHKGDPJ.x, LCFFOHKGDPJ.y, LCFFOHKGDPJ.z);
		LOPNNLNONEC.AOAJFMEFIHF(DLOKPIDECMM, DGPADNHIEKC, ODKPJDPIGOE, ref NHCJLEBDEOP);
		PEAOOPCAHIF[0] = new Vector2((0f - LCFFOHKGDPJ.x) / 2f, LCFFOHKGDPJ.x / 2f);
		PEAOOPCAHIF[1] = new Vector2((0f - LCFFOHKGDPJ.y) / 2f, LCFFOHKGDPJ.y / 2f);
		PEAOOPCAHIF[2] = new Vector2((0f - LCFFOHKGDPJ.z) / 2f, LCFFOHKGDPJ.z / 2f);
		AGEFFNLIMBA[0] = DLOKPIDECMM.MultiplyPoint(ODKPJDPIGOE[0]) - DGPADNHIEKC;
		AGEFFNLIMBA[1] = DLOKPIDECMM.MultiplyPoint(ODKPJDPIGOE[1]) - DGPADNHIEKC;
		Vector3 CDDENBGIPKG2 = Vector3.zero;
		float num = float.MaxValue;
		bool result = false;
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].x < PEAOOPCAHIF[i].x && NHCJLEBDEOP[i].y > PEAOOPCAHIF[i].x && LOPNNLNONEC.EAEGJOAEPDI(AGEFFNLIMBA, (ECBINNIIHPJ)i, PEAOOPCAHIF[i].x, mICLJJNHJEA, ref CDDENBGIPKG2))
			{
				result = true;
				float sqrMagnitude = (CDDENBGIPKG2 - AGEFFNLIMBA[0]).sqrMagnitude;
				if (sqrMagnitude <= num)
				{
					num = sqrMagnitude;
					CDDENBGIPKG = CDDENBGIPKG2;
				}
			}
			if (NHCJLEBDEOP[i].x < PEAOOPCAHIF[i].y && NHCJLEBDEOP[i].y > PEAOOPCAHIF[i].y && LOPNNLNONEC.EAEGJOAEPDI(AGEFFNLIMBA, (ECBINNIIHPJ)i, PEAOOPCAHIF[i].y, mICLJJNHJEA, ref CDDENBGIPKG2))
			{
				result = true;
				float sqrMagnitude2 = (CDDENBGIPKG2 - AGEFFNLIMBA[0]).sqrMagnitude;
				if (sqrMagnitude2 <= num)
				{
					num = sqrMagnitude2;
					CDDENBGIPKG = CDDENBGIPKG2;
				}
			}
		}
		CDDENBGIPKG = CILBELJJCDC.MultiplyPoint(CDDENBGIPKG);
		return result;
	}

	public bool PJCAIABHBJL(Vector3[] ODKPJDPIGOE, Vector3 KPPKGOHJOMF, float FBAFLOHPIEA, ref Vector3 CDDENBGIPKG)
	{
		Vector3 vector = LOPNNLNONEC.OFIJEOGLOIF(KPPKGOHJOMF, ODKPJDPIGOE);
		float sqrMagnitude = (vector - KPPKGOHJOMF).sqrMagnitude;
		if (sqrMagnitude > FBAFLOHPIEA * FBAFLOHPIEA)
		{
			return false;
		}
		if (!LOPNNLNONEC.ECICLIFCOEK(vector, ODKPJDPIGOE))
		{
			return false;
		}
		float num = Mathf.Sqrt(FBAFLOHPIEA * FBAFLOHPIEA - sqrMagnitude);
		Vector3 vector2 = vector - ODKPJDPIGOE[0];
		CDDENBGIPKG = ODKPJDPIGOE[0] + vector2 * num / vector2.sqrMagnitude;
		return true;
	}

	public bool MMJEICBNJKF(Matrix4x4 EKODCHIBBLK, Matrix4x4 GDKJCKHCBGN, Vector3 EGFHELPOPOP, float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL, Vector3 KPPKGOHJOMF, float FBAFLOHPIEA, ref Vector3 CDDENBGIPKG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public DMKAGLOIINC()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool DIGFCGFIGAD(Matrix4x4 CILBELJJCDC, Matrix4x4 DLOKPIDECMM, Vector3 DGPADNHIEKC, Vector3 LCFFOHKGDPJ, Matrix4x4 AHOBNAGGLGI, Matrix4x4 KIJAMOLLDKD, Vector3 LLAAGGAHPFE, Vector3 ELIHGDDCKOG)
	{
		LJLJGLJCMNI(CILBELJJCDC, DGPADNHIEKC, LCFFOHKGDPJ, KIJAMOLLDKD, LLAAGGAHPFE, ELIHGDDCKOG, ref OGLGHCEFPKL, ref NHCJLEBDEOP, ref PEAOOPCAHIF);
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
		}
		LJLJGLJCMNI(AHOBNAGGLGI, LLAAGGAHPFE, ELIHGDDCKOG, DLOKPIDECMM, DGPADNHIEKC, LCFFOHKGDPJ, ref OGLGHCEFPKL, ref NHCJLEBDEOP, ref PEAOOPCAHIF);
		for (int j = 0; j < 3; j++)
		{
			if (NHCJLEBDEOP[j].x > PEAOOPCAHIF[j].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[j].y < PEAOOPCAHIF[j].x)
			{
				return false;
			}
		}
		return true;
	}
}
