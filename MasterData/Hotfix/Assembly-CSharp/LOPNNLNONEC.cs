using System;
using System.Runtime.CompilerServices;
using UnityEngine;

internal class LOPNNLNONEC
{
	internal static float NJAIMJGEIAF(Vector3 PLBJLNMMDCI, Vector3[] ODKPJDPIGOE)
	{
		return (OFIJEOGLOIF(PLBJLNMMDCI, ODKPJDPIGOE) - PLBJLNMMDCI).sqrMagnitude;
	}

	internal static void DAEKIIKLCLC(Matrix4x4 PBININKJMHO, Vector3 FPCBBCBABEO, float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL, ref Vector3[] PLDNADKNAIA)
	{
		BJGIMEKDPIF(FPCBBCBABEO, DMDHHKAKIGL, HFDPEPLOOGA, GNOCJFGCECL, ref PLDNADKNAIA);
		for (int i = 0; i < PLDNADKNAIA.Length; i++)
		{
			PLDNADKNAIA[i] = PBININKJMHO.MultiplyPoint(PLDNADKNAIA[i]);
		}
	}

	internal static bool EAEGJOAEPDI(Vector3[] ODKPJDPIGOE, ECBINNIIHPJ AINAKKLMPEA, float POJHNNDPAJI, Vector3 MICLJJNHJEA, ref Vector3 CDDENBGIPKG)
	{
		Vector3 vector = ODKPJDPIGOE[1] - ODKPJDPIGOE[0];
		switch (AINAKKLMPEA)
		{
		case ECBINNIIHPJ.X:
		{
			float num5 = ODKPJDPIGOE[1].y - vector.y / vector.x * (ODKPJDPIGOE[1].x - POJHNNDPAJI);
			float num6 = ODKPJDPIGOE[1].z - vector.z / vector.x * (ODKPJDPIGOE[1].x - POJHNNDPAJI);
			if (Mathf.Abs(num5) <= MICLJJNHJEA.y / 2f && Mathf.Abs(num6) <= MICLJJNHJEA.z / 2f)
			{
				CDDENBGIPKG = new Vector3(POJHNNDPAJI, num5, num6);
				return true;
			}
			break;
		}
		case ECBINNIIHPJ.Y:
		{
			float num3 = ODKPJDPIGOE[1].x - vector.x / vector.y * (ODKPJDPIGOE[1].y - POJHNNDPAJI);
			float num4 = ODKPJDPIGOE[1].z - vector.z / vector.y * (ODKPJDPIGOE[1].y - POJHNNDPAJI);
			if (Mathf.Abs(num3) <= MICLJJNHJEA.x / 2f && Mathf.Abs(num4) <= MICLJJNHJEA.z / 2f)
			{
				CDDENBGIPKG = new Vector3(num3, POJHNNDPAJI, num4);
				return true;
			}
			break;
		}
		default:
		{
			float num = ODKPJDPIGOE[1].x - vector.x / vector.z * (ODKPJDPIGOE[1].z - POJHNNDPAJI);
			float num2 = ODKPJDPIGOE[1].y - vector.y / vector.z * (ODKPJDPIGOE[1].z - POJHNNDPAJI);
			if (Mathf.Abs(num) <= MICLJJNHJEA.x / 2f && Mathf.Abs(num2) <= MICLJJNHJEA.y / 2f)
			{
				CDDENBGIPKG = new Vector3(num, num2, POJHNNDPAJI);
				return true;
			}
			break;
		}
		}
		return false;
	}

	internal unsafe static void KACHBIGGHJG(Vector3[] MGGAMAAKFEI, ref Vector2[] PLDNADKNAIA)
	{
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_00a8: Invalid comparison between Unknown and I8
		//IL_0049: Invalid comparison between Unknown and F8
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I8
		//IL_015f: Expected Obj, but got F4
		//IL_015f: Invalid comparison between Unknown and I
		//IL_0167: Invalid comparison between Unknown and Ref
		//IL_0144: Invalid comparison between Unknown and F4
		//IL_00d8: Invalid comparison between Unknown and Ref
		//IL_0144: Invalid comparison between I4 and F4
		//IL_0122: Invalid comparison between Unknown and Ref
		//IL_00e9: Invalid comparison between Unknown and F8
		//IL_0133: Invalid comparison between Unknown and Ref
		//IL_007f->IL007f: Incompatible stack heights: 1 vs 0
		//IL_0169->IL019d: Incompatible stack heights: 0 vs 1
		//IL_0193->IL01ca: Incompatible stack heights: 0 vs 1
		//IL_0159->IL0159: Incompatible stack heights: 1 vs 0
		//IL_0122->IL0122: Incompatible stack heights: 2 vs 1
		//IL_019d->IL019d: Incompatible stack heights: 0 vs 1
		//IL_00eb->IL0122: Incompatible stack heights: 0 vs 1
		//IL_0125->IL0125: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			uint num = checked((uint)/*Error near IL_0002: Stack underflow*/);
			float num2 = default;
			if ((int)num2 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ == (int)num)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000f: Stack underflow*/ >= /*Error near IL_000f: Stack underflow*/)
			{
				if (/*Error near IL_0011: Stack underflow*/ >= /*Error near IL_0011: Stack underflow*/)
				{
					if ((int)/*Error near IL_0018: Stack underflow*/ > (int)checked((ushort)/*Error near IL_0013: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0018: Invalid field token*/;
				}
				if (/*Error near IL_0048: Stack underflow*/ != /*Error near IL_0048: Stack underflow*/)
				{
					/*Error near IL_008c: Invalid branch target*/;
				}
			}
			if ((double)/*Error near IL_004b: Stack underflow*/ >= (double)/*Error near IL_0049: Stack underflow*/)
			{
				goto IL_007f;
			}
			if (/*Error near IL_004d: Stack underflow*/ >= /*Error near IL_004d: Stack underflow*/)
			{
				_ = *(uint*)(nint)/*Error near IL_004e: Stack underflow*/;
				/*Error near IL_004e: Unknown opcode: 0x77*/;
			}
			if (/*Error near IL_0082: Stack underflow*/ <= /*Error near IL_0082: Stack underflow*/)
			{
				if (/*Error near IL_0084: Stack underflow*/ <= /*Error near IL_0084: Stack underflow*/)
				{
					/*Error near IL_0084: Unknown opcode: 0xBC*/;
				}
				if (/*Error near IL_00c4: Stack underflow*/ > /*Error near IL_00c4: Stack underflow*/)
				{
					if ((int)/*Error near IL_00c9: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_00ce: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					goto IL_00ce;
				}
				/*Error near IL_0101: Unknown opcode: 0x78*/;
			}
			if (/*Error near IL_00ba: Stack underflow*/ > /*Error near IL_00ba: Stack underflow*/)
			{
				goto IL_00ba;
			}
		}
		else
		{
			if (/*Error near IL_006d: Stack underflow*/ > /*Error near IL_006d: Stack underflow*/)
			{
				if (/*Error near IL_006f: Stack underflow*/ == /*Error near IL_006f: Stack underflow*/)
				{
					if (/*Error near IL_0074: Stack underflow*/ < /*Error near IL_0074: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0079: Stack underflow*/ >= /*Error near IL_0079: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_007b: Stack underflow*/ <= /*Error near IL_007b: Stack underflow*/)
					{
						if (/*Error near IL_007d: Stack underflow*/ != /*Error near IL_007d: Stack underflow*/)
						{
							/*Error near IL_007d: ldarg 118 (out-of-bounds)*/;
							goto IL_007f;
						}
						if (/*Error near IL_00c0: Stack underflow*/ > /*Error near IL_00c0: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_00c0: Not a type handle*/;
					}
					goto IL_00ae;
				}
				if (/*Error near IL_008d: Stack underflow*/ > /*Error near IL_008d: Stack underflow*/)
				{
					if ((long)(/*Error near IL_00c6: Stack underflow*/ >> (int)/*Error near IL_00c6: Stack underflow*/) <= 3997876192756174783L)
					{
						goto IL_010e;
					}
					if (/*Error near IL_00d5: Stack underflow*/ >= /*Error near IL_00d1: ldarga 42 (out-of-bounds)*/)
					{
						goto IL_0135;
					}
					if (/*Error near IL_00d7: Stack underflow*/ < /*Error near IL_00d7: Stack underflow*/)
					{
						goto IL_00d7;
					}
				}
				goto IL_008d;
			}
			if ((int)/*Error near IL_00a2: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_00a7: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_00aa: Stack underflow*/ < (long)checked((ulong)/*Error near IL_00a8: Stack underflow*/))
			{
				goto IL_00e1;
			}
			if ((int)/*Error near IL_00af: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_00b4: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_00b6: Stack underflow*/ > /*Error near IL_00b6: Stack underflow*/)
			{
				if (/*Error near IL_00f4: Stack underflow*/ >= /*Error near IL_00f4: Stack underflow*/)
				{
					/*Error near IL_00f4: Unknown opcode: 0xF2*/;
				}
				if (/*Error near IL_0145: Stack underflow*/ <= /*Error near IL_0145: Stack underflow*/)
				{
					if (/*Error near IL_0147: Stack underflow*/ <= /*Error near IL_0147: Stack underflow*/)
					{
						/*Error near IL_0147: Unknown opcode: 0xBC*/;
					}
					_ = *(uint*)(nint)/*Error near IL_0186: Stack underflow*/;
					/*Error near IL_0186: Unknown opcode: 0x77*/;
				}
				if (/*Error near IL_017e: Stack underflow*/ == /*Error near IL_017e: Stack underflow*/)
				{
					if ((int)/*Error near IL_0183: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0183: Invalid branch target*/;
				}
				/*Error near IL_01ae: Invalid branch target*/;
			}
			_ = 6;
			/*Error near IL_00b7: stloc 3 (out-of-bounds)*/;
			if (/*Error near IL_00ba: Stack underflow*/ > /*Error near IL_00ba: Stack underflow*/)
			{
				goto IL_00ba;
			}
		}
		if (/*Error near IL_00ec: Stack underflow*/ >= /*Error near IL_00ec: Stack underflow*/)
		{
			if (/*Error near IL_00ee: Stack underflow*/ > /*Error near IL_00ee: Stack underflow*/)
			{
				/*Error near IL_00ee: Unknown opcode: 0xBF*/;
			}
			goto IL_011e;
		}
		if (/*Error near IL_0121: Stack underflow*/ == /*Error near IL_0121: Stack underflow*/)
		{
			goto IL_0121;
		}
		goto IL_0139;
		IL_017b:
		/*Error near IL_017b: Unknown opcode: 0xBC*/;
		IL_00d7:
		if (!Unsafe.IsAddressGreaterThan(ref *(byte*)/*Error near IL_00da: Stack underflow*/, ref Unsafe.As<Vector2[], byte>(ref PLDNADKNAIA)))
		{
			goto IL_010e;
		}
		if ((int)/*Error near IL_00df: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_00e1: Stack underflow*/ == /*Error near IL_00e1: Stack underflow*/)
		{
			goto IL_00e1;
		}
		if (/*Error near IL_011a: Stack underflow*/ <= /*Error near IL_011a: Stack underflow*/)
		{
			if (/*Error near IL_011f: Stack underflow*/ <= /*Error near IL_011f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0121: Stack underflow*/ == /*Error near IL_0121: Stack underflow*/)
			{
				goto IL_0121;
			}
			goto IL_0139;
		}
		if (/*Error near IL_0155: Stack underflow*/ < /*Error near IL_0155: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0155;
		IL_0139:
		if ((int)/*Error near IL_013e: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (!((float)(int)/*Error near IL_013f: Stack underflow*/ < 6.8549303E-07f))
		{
			goto IL_0146;
		}
		goto IL_017b;
		IL_00e1:
		if (/*Error near IL_00e3: Stack underflow*/ > /*Error near IL_00e3: Stack underflow*/)
		{
			/*Error near IL_00e3: Not a type handle*/;
		}
		goto IL_0125;
		IL_019d:
		/*Error near IL_019d: Invalid branch target*/;
		IL_0155:
		if (/*Error near IL_015a: Stack underflow*/ > /*Error near IL_015a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_015c: Stack underflow*/ > /*Error near IL_015c: Stack underflow*/)
		{
			if ((int)/*Error near IL_0161: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0166: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			goto IL_0166;
		}
		goto IL_0190;
		IL_00ae:
		/*Error near IL_00ae: Invalid branch target*/;
		IL_00ce:
		if (/*Error near IL_00d0: Stack underflow*/ >= /*Error near IL_00d0: Stack underflow*/)
		{
			if (/*Error near IL_00d5: Stack underflow*/ > /*Error near IL_00d5: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_00d7: Stack underflow*/ >= /*Error near IL_00d7: Stack underflow*/)
			{
				goto IL_008d;
			}
			goto IL_00d7;
		}
		/*Error near IL_0106: Invalid metadata token*/;
		IL_0162:
		if (/*Error near IL_0164: Stack underflow*/ < /*Error near IL_0164: Stack underflow*/)
		{
			if (3852352538858095542L == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0173: Stack underflow*/ != 0)
			{
				goto IL_012e;
			}
			goto IL_0175;
		}
		if (/*Error near IL_01c9: Stack underflow*/ < /*Error near IL_01c9: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_01ca: Stack underflow*/;
			goto IL_01ca;
		}
		IL_012e:
		if (/*Error near IL_0130: Stack underflow*/ < /*Error near IL_0130: Stack underflow*/)
		{
			if (/*Error near IL_0132: Stack underflow*/ == /*Error near IL_0132: Stack underflow*/)
			{
				if (!((double)/*Error near IL_00eb: Stack underflow*/ >= (double)/*Error near IL_00e9: Stack underflow*/))
				{
					if (/*Error near IL_00ed: Stack underflow*/ == /*Error near IL_00ed: Stack underflow*/)
					{
						if (/*Error near IL_00ef: Stack underflow*/ <= /*Error near IL_00ef: Stack underflow*/)
						{
							if (/*Error near IL_00f4: Stack underflow*/ > /*Error near IL_00f4: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_00f4: Unknown opcode: 0xF2*/;
						}
						goto IL_00ae;
					}
					goto IL_011e;
				}
				goto IL_0122;
			}
			if (Unsafe.IsAddressGreaterThan(ref *(byte*)/*Error near IL_0135: Stack underflow*/, ref Unsafe.As<Vector2[], byte>(ref PLDNADKNAIA)))
			{
				goto IL_0135;
			}
			goto IL_0169;
		}
		goto IL_0190;
		IL_008d:
		if (/*Error near IL_0092: Stack underflow*/ < /*Error near IL_0092: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0095: Stack underflow*/ <= /*Error near IL_0095: Stack underflow*/)
		{
			/*Error near IL_0095: Invalid branch target*/;
		}
		goto IL_00ce;
		IL_0125:
		if (/*Error near IL_0127: Stack underflow*/ <= /*Error near IL_0127: Stack underflow*/)
		{
			goto IL_015d;
		}
		if (/*Error near IL_0129: Stack underflow*/ < /*Error near IL_0129: Stack underflow*/)
		{
			_ = *(float*)(nint)/*Error near IL_012a: Stack underflow*/;
			/*Error near IL_012a: Unknown opcode: 0xFC*/;
		}
		goto IL_0162;
		IL_0121:
		goto IL_0122;
		IL_0169:
		if ((int)/*Error near IL_016e: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0173: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0175: Stack underflow*/ != 0)
		{
			goto IL_012e;
		}
		goto IL_0175;
		IL_0166:
		if (Unsafe.IsAddressGreaterThan(ref *(byte*)/*Error near IL_0169: Stack underflow*/, ref Unsafe.As<Vector2[], byte>(ref PLDNADKNAIA)))
		{
			goto IL_0169;
		}
		goto IL_019d;
		IL_0175:
		/*Error near IL_0176: Invalid branch target*/;
		IL_0122:
		if (!Unsafe.IsAddressLessThan(ref *(byte*)/*Error near IL_0124: Stack underflow*/, ref Unsafe.As<Vector2[], byte>(ref PLDNADKNAIA)))
		{
			checked
			{
				_ = (ushort)/*Error near IL_0125: Stack underflow*/;
				goto IL_0125;
			}
		}
		goto IL_0162;
		IL_01ca:
		/*Error near IL_01ca: Unknown opcode: 0xC9*/;
		IL_010e:
		if ((int)/*Error near IL_0113: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0115: Stack underflow*/ == /*Error near IL_0115: Stack underflow*/)
		{
			if (/*Error near IL_0117: Stack underflow*/ > /*Error near IL_0117: Stack underflow*/)
			{
				/*Error near IL_0117: Unknown opcode: 0xF3*/;
			}
			goto IL_0159;
		}
		_ = *(float*)(nint)/*Error near IL_014d: Stack underflow*/;
		/*Error near IL_014d: Unknown opcode: 0xFC*/;
		IL_0146:
		if (/*Error near IL_014b: Stack underflow*/ <= /*Error near IL_014b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_014b: Invalid branch target*/;
		IL_0159:
		if (/*Error near IL_015b: Stack underflow*/ > /*Error near IL_015b: Stack underflow*/)
		{
			if (/*Error near IL_015d: Stack underflow*/ < /*Error near IL_015d: Stack underflow*/)
			{
				goto IL_015d;
			}
			if (/*Error near IL_0198: Stack underflow*/ < /*Error near IL_0198: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_019d: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			goto IL_019d;
		}
		if (/*Error near IL_0193: Stack underflow*/ <= /*Error near IL_0193: Stack underflow*/)
		{
			_ = *(long*)(nint)/*Error near IL_0194: Stack underflow*/;
			/*Error near IL_0194: Not a type handle*/;
		}
		goto IL_01ca;
		IL_015d:
		if ((nint)/*Error near IL_0161: Stack underflow*/ > (nint)((Array)(*(float*)(nint)/*Error near IL_015e: Stack underflow*/)).LongLength)
		{
			if ((int)/*Error near IL_0166: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			goto IL_0166;
		}
		if ((int)/*Error near IL_019c: Stack underflow*/ != 0)
		{
			goto IL_0155;
		}
		goto IL_019d;
		IL_00ba:
		/*Error near IL_00ba: Unknown opcode: 0xBF*/;
		IL_007f:
		if ((int)/*Error near IL_0084: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0084: Unknown opcode: 0xBC*/;
		IL_0135:
		if ((int)/*Error near IL_013a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_013f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (!((float)/*Error near IL_0146: Stack underflow*/ < 6.8549303E-07f))
		{
			goto IL_0146;
		}
		goto IL_017b;
		IL_0190:
		/*Error near IL_0190: Invalid branch target*/;
		IL_011e:
		if (/*Error near IL_0120: Stack underflow*/ >= /*Error near IL_0120: Stack underflow*/)
		{
			_ = 2;
			goto IL_0122;
		}
		if (/*Error near IL_0158: Stack underflow*/ == /*Error near IL_0158: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)/*Error near IL_0159: Stack underflow*/;
			goto IL_0159;
		}
	}

	internal static void LGJNLKDAPHA(Matrix4x4 PBININKJMHO, Vector3 MKEMAJFGGCH, Vector3 MICLJJNHJEA, ref Vector3[] PLDNADKNAIA)
	{
		JDDJEGOADBI(MKEMAJFGGCH, MICLJJNHJEA, ref PLDNADKNAIA);
		for (int i = 0; i < PLDNADKNAIA.Length; i++)
		{
			PLDNADKNAIA[i] = PBININKJMHO.MultiplyPoint(PLDNADKNAIA[i]);
		}
	}

	internal static Vector3 OFIJEOGLOIF(Vector3 PLBJLNMMDCI, Vector3[] ODKPJDPIGOE)
	{
		Vector3 vector = PLBJLNMMDCI - ODKPJDPIGOE[0];
		Vector3 onNormal = ODKPJDPIGOE[1] - ODKPJDPIGOE[0];
		Vector3 vector2 = Vector3.Project(vector, onNormal);
		return ODKPJDPIGOE[0] + vector2;
	}

	internal static bool EAEGJOAEPDI(Vector3[] ODKPJDPIGOE, ECBINNIIHPJ AINAKKLMPEA, float POJHNNDPAJI, Vector3 MICLJJNHJEA)
	{
		Vector3 vector = ODKPJDPIGOE[1] - ODKPJDPIGOE[0];
		switch (AINAKKLMPEA)
		{
		case ECBINNIIHPJ.X:
		{
			float f5 = ODKPJDPIGOE[1].y - vector.y / vector.x * (ODKPJDPIGOE[1].x - POJHNNDPAJI);
			float f6 = ODKPJDPIGOE[1].z - vector.z / vector.x * (ODKPJDPIGOE[1].x - POJHNNDPAJI);
			if (Mathf.Abs(f5) <= MICLJJNHJEA.y / 2f && Mathf.Abs(f6) <= MICLJJNHJEA.z / 2f)
			{
				return true;
			}
			break;
		}
		case ECBINNIIHPJ.Y:
		{
			float f3 = ODKPJDPIGOE[1].x - vector.x / vector.y * (ODKPJDPIGOE[1].y - POJHNNDPAJI);
			float f4 = ODKPJDPIGOE[1].z - vector.z / vector.y * (ODKPJDPIGOE[1].y - POJHNNDPAJI);
			if (Mathf.Abs(f3) <= MICLJJNHJEA.x / 2f && Mathf.Abs(f4) <= MICLJJNHJEA.z / 2f)
			{
				return true;
			}
			break;
		}
		default:
		{
			float f = ODKPJDPIGOE[1].x - vector.x / vector.z * (ODKPJDPIGOE[1].z - POJHNNDPAJI);
			float f2 = ODKPJDPIGOE[1].y - vector.y / vector.z * (ODKPJDPIGOE[1].z - POJHNNDPAJI);
			if (Mathf.Abs(f) <= MICLJJNHJEA.x / 2f && Mathf.Abs(f2) <= MICLJJNHJEA.y / 2f)
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	internal static void JDDJEGOADBI(Vector3 MKEMAJFGGCH, Vector3 MICLJJNHJEA, ref Vector3[] PLDNADKNAIA)
	{
		PLDNADKNAIA[0] = new Vector3(MICLJJNHJEA.x / 2f, MICLJJNHJEA.y / 2f, MICLJJNHJEA.z / 2f) + MKEMAJFGGCH;
		PLDNADKNAIA[1] = new Vector3(MICLJJNHJEA.x / 2f, MICLJJNHJEA.y / 2f, (0f - MICLJJNHJEA.z) / 2f) + MKEMAJFGGCH;
		PLDNADKNAIA[2] = new Vector3((0f - MICLJJNHJEA.x) / 2f, MICLJJNHJEA.y / 2f, (0f - MICLJJNHJEA.z) / 2f) + MKEMAJFGGCH;
		PLDNADKNAIA[3] = new Vector3((0f - MICLJJNHJEA.x) / 2f, MICLJJNHJEA.y / 2f, MICLJJNHJEA.z / 2f) + MKEMAJFGGCH;
		PLDNADKNAIA[4] = new Vector3(MICLJJNHJEA.x / 2f, (0f - MICLJJNHJEA.y) / 2f, MICLJJNHJEA.z / 2f) + MKEMAJFGGCH;
		PLDNADKNAIA[5] = new Vector3(MICLJJNHJEA.x / 2f, (0f - MICLJJNHJEA.y) / 2f, (0f - MICLJJNHJEA.z) / 2f) + MKEMAJFGGCH;
		PLDNADKNAIA[6] = new Vector3((0f - MICLJJNHJEA.x) / 2f, (0f - MICLJJNHJEA.y) / 2f, (0f - MICLJJNHJEA.z) / 2f) + MKEMAJFGGCH;
		PLDNADKNAIA[7] = new Vector3((0f - MICLJJNHJEA.x) / 2f, (0f - MICLJJNHJEA.y) / 2f, MICLJJNHJEA.z / 2f) + MKEMAJFGGCH;
	}

	internal static void AOAJFMEFIHF(Matrix4x4 NHNKBEBBCBC, Vector3 MKEMAJFGGCH, Vector3[] OBJHPBPDPCP, ref Vector2[] PLDNADKNAIA)
	{
		Vector3 vector = NHNKBEBBCBC.MultiplyPoint(OBJHPBPDPCP[0]);
		PLDNADKNAIA[0].x = (PLDNADKNAIA[0].y = vector.x);
		PLDNADKNAIA[1].x = (PLDNADKNAIA[1].y = vector.y);
		PLDNADKNAIA[2].x = (PLDNADKNAIA[2].y = vector.z);
		for (int i = 1; i < OBJHPBPDPCP.Length; i++)
		{
			Vector3 vector2 = NHNKBEBBCBC.MultiplyPoint(OBJHPBPDPCP[i]) - MKEMAJFGGCH;
			if (vector2.x < PLDNADKNAIA[0].x)
			{
				PLDNADKNAIA[0].x = vector2.x;
			}
			else if (vector2.x > PLDNADKNAIA[0].y)
			{
				PLDNADKNAIA[0].y = vector2.x;
			}
			if (vector2.y < PLDNADKNAIA[1].x)
			{
				PLDNADKNAIA[1].x = vector2.y;
			}
			else if (vector2.y > PLDNADKNAIA[1].y)
			{
				PLDNADKNAIA[1].y = vector2.y;
			}
			if (vector2.z < PLDNADKNAIA[2].x)
			{
				PLDNADKNAIA[2].x = vector2.z;
			}
			else if (vector2.z > PLDNADKNAIA[2].y)
			{
				PLDNADKNAIA[2].y = vector2.z;
			}
		}
	}

	internal static void BJGIMEKDPIF(Vector3 FPCBBCBABEO, float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL, ref Vector3[] PLDNADKNAIA)
	{
		float num = DMDHHKAKIGL * Mathf.Tan(HFDPEPLOOGA * ((float)Math.PI / 180f));
		float num2 = DMDHHKAKIGL * Mathf.Tan(GNOCJFGCECL * ((float)Math.PI / 180f));
		PLDNADKNAIA[0] = FPCBBCBABEO;
		PLDNADKNAIA[1] = FPCBBCBABEO;
		PLDNADKNAIA[2] = FPCBBCBABEO;
		PLDNADKNAIA[3] = FPCBBCBABEO;
		PLDNADKNAIA[4] = new Vector3(num, num2, DMDHHKAKIGL) + FPCBBCBABEO;
		PLDNADKNAIA[5] = new Vector3(num, 0f - num2, DMDHHKAKIGL) + FPCBBCBABEO;
		PLDNADKNAIA[6] = new Vector3(0f - num, num2, DMDHHKAKIGL) + FPCBBCBABEO;
		PLDNADKNAIA[7] = new Vector3(0f - num, 0f - num2, DMDHHKAKIGL) + FPCBBCBABEO;
	}

	internal static bool ECICLIFCOEK(Vector3 PLBJLNMMDCI, Vector3[] ODKPJDPIGOE)
	{
		Vector3 vector = PLBJLNMMDCI - ODKPJDPIGOE[0];
		Vector3 vector2 = ODKPJDPIGOE[1] - ODKPJDPIGOE[0];
		return (vector.normalized - vector2.normalized).sqrMagnitude < 1E-06f;
	}

	public LOPNNLNONEC()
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
}
