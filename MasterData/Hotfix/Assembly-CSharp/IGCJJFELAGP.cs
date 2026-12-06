using System.Collections.Generic;
using UnityEngine;

public static class IGCJJFELAGP
{
	private static List<string> LCHJLFHHBEM = new List<string>(10);

	private static List<int> MJCHLLBBKIF = new List<int>(10);

	private static List<long> JFNALKGJKFF = new List<long>(10);

	public static void EPGKIGJBKOF(this string IMBDBDFDNLH, List<int> HHMLDMAPCHM, char CBJPOOKDGBN = ';', bool DBAFOIJIEJH = true)
	{
		if (HHMLDMAPCHM == null)
		{
			return;
		}
		if (DBAFOIJIEJH)
		{
			HHMLDMAPCHM.Clear();
		}
		if (!string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			PPFFPNFJBPA.BCOENDIHMAE.CMAAAGGFBDD(IMBDBDFDNLH, CBJPOOKDGBN);
			int num = PPFFPNFJBPA.BCOENDIHMAE.PLOJGEPEHHL();
			for (int i = 0; i < num; i++)
			{
				HHMLDMAPCHM.Add(PPFFPNFJBPA.BCOENDIHMAE.FCIIPMMABOG());
			}
		}
	}

	public static void LJBBJGOLBLG(this string IMBDBDFDNLH, List<float> PLDNADKNAIA, char CBJPOOKDGBN = ';', bool DBAFOIJIEJH = true)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		if (DBAFOIJIEJH)
		{
			PLDNADKNAIA.Clear();
		}
		if (!string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			PPFFPNFJBPA.BCOENDIHMAE.CMAAAGGFBDD(IMBDBDFDNLH, CBJPOOKDGBN);
			int num = PPFFPNFJBPA.BCOENDIHMAE.PLOJGEPEHHL();
			for (int i = 0; i < num; i++)
			{
				PLDNADKNAIA.Add(PPFFPNFJBPA.BCOENDIHMAE.IGECNKAPJMG());
			}
		}
	}

	public static Vector3 DABFGEAIMIC(this string IMBDBDFDNLH, char CBJPOOKDGBN = ',')
	{
		PPFFPNFJBPA.BCOENDIHMAE.CMAAAGGFBDD(IMBDBDFDNLH, CBJPOOKDGBN);
		if (PPFFPNFJBPA.BCOENDIHMAE.PLOJGEPEHHL() < 3)
		{
			Debug.LogError("string解析到Vector3失败：" + IMBDBDFDNLH);
			return Vector2.zero;
		}
		return new Vector3(PPFFPNFJBPA.BCOENDIHMAE.IGECNKAPJMG(), PPFFPNFJBPA.BCOENDIHMAE.IGECNKAPJMG(), PPFFPNFJBPA.BCOENDIHMAE.IGECNKAPJMG());
	}

	public static global::KJOPGEHAFOL<uint, uint> LJPJPKFIFMM(this string IMBDBDFDNLH, params char[] LAJKLCODPNO)
	{
		PPFFPNFJBPA.BCOENDIHMAE.CMAAAGGFBDD(IMBDBDFDNLH, LAJKLCODPNO);
		if (PPFFPNFJBPA.BCOENDIHMAE.PLOJGEPEHHL() < 2)
		{
			Debug.LogError("string解析到DataGroup失败：" + IMBDBDFDNLH);
			return default;
		}
		string iNDFEGPJJLP = PPFFPNFJBPA.BCOENDIHMAE.FOOBNEKMGOP();
		string iNDFEGPJJLP2 = PPFFPNFJBPA.BCOENDIHMAE.FOOBNEKMGOP();
		return new global::KJOPGEHAFOL<uint, uint>
		{
			JJHIEGJDPCP = iNDFEGPJJLP.KBPCOLMMOPB(),
			IMBDBDFDNLH = iNDFEGPJJLP2.KBPCOLMMOPB()
		};
	}

	public static void HGGNJNBKPCG(this string IMBDBDFDNLH, List<string> PLDNADKNAIA, char CBJPOOKDGBN = ';', bool GCKPICGHAPN = true, bool DBAFOIJIEJH = true)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		if (DBAFOIJIEJH)
		{
			PLDNADKNAIA.Clear();
		}
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return;
		}
		PPFFPNFJBPA.BCOENDIHMAE.CMAAAGGFBDD(IMBDBDFDNLH, CBJPOOKDGBN);
		int num = PPFFPNFJBPA.BCOENDIHMAE.PLOJGEPEHHL();
		for (int i = 0; i < num; i++)
		{
			string text = PPFFPNFJBPA.BCOENDIHMAE.FOOBNEKMGOP();
			if (!GCKPICGHAPN || !string.IsNullOrEmpty(text))
			{
				PLDNADKNAIA.Add(text);
			}
		}
	}

	public static List<string> IOKOMNJMABB(this string IMBDBDFDNLH, char CBJPOOKDGBN = ';', bool GCKPICGHAPN = true)
	{
		LCHJLFHHBEM.Clear();
		IMBDBDFDNLH.HGGNJNBKPCG(LCHJLFHHBEM, CBJPOOKDGBN, GCKPICGHAPN);
		return LCHJLFHHBEM;
	}

	public static List<int> HCBMJLBMIHD(this string IMBDBDFDNLH, char CBJPOOKDGBN = ';', bool GCKPICGHAPN = true)
	{
		MJCHLLBBKIF.Clear();
		IMBDBDFDNLH.EPGKIGJBKOF(MJCHLLBBKIF, CBJPOOKDGBN);
		return MJCHLLBBKIF;
	}

	public static List<long> ELGCIJDINDD(this string IMBDBDFDNLH, char CBJPOOKDGBN = ';')
	{
		JFNALKGJKFF.Clear();
		IMBDBDFDNLH.DBBGOBMJOJA(JFNALKGJKFF, CBJPOOKDGBN);
		return JFNALKGJKFF;
	}

	public unsafe static void NILCEHMLLAG(this string IMBDBDFDNLH, List<long> PLDNADKNAIA, char CBJPOOKDGBN = ';', bool DBAFOIJIEJH = true)
	{
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023->IL0023: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
					{
						if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/% /*Error near IL_0009: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						((short[])/*Error near IL_0010: Stack underflow*/)[/*Error near IL_0010: Stack underflow*/] = 4;
						if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
						{
							if (/*Error near IL_0017: Stack underflow*/ == /*Error near IL_0017: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0018: Unknown opcode: 0xBB*/;
						}
						if (/*Error near IL_0047: Stack underflow*/ >= /*Error near IL_0047: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						checked
						{
							_ = /*Error near IL_0049: Stack underflow*/- IMBDBDFDNLH;
							_ = 5;
							/*Error: End of method reached without returning.*/;
						}
					}
					goto IL_0038;
				}
			}
			else
			{
				if ((int)/*Error near IL_0022: Stack underflow*/ > ((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(double*)(nint)/*Error near IL_0023: Stack underflow*/;
			}
		}
		else if (/*Error near IL_0023: Stack underflow*/ > /*Error near IL_0023: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0027: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0025: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_003F val = /*Error near IL_0028: Stack underflow*/% /*Error near IL_0028: Stack underflow*/;
		if ((int)/*Error near IL_002c: Stack underflow*/ <= (int)((short[])val)[val])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0031: Stack underflow*/ == /*Error near IL_0031: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0036: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0038: Stack underflow*/ != /*Error near IL_0038: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0038;
		IL_0038:
		/*Error near IL_0038: Invalid calli metadata token*/;
	}

	public unsafe static void DBBGOBMJOJA(this string IMBDBDFDNLH, List<long> HHMLDMAPCHM, char CBJPOOKDGBN = ';', bool DBAFOIJIEJH = true)
	{
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023->IL0023: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
					{
						if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/% /*Error near IL_0009: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						((short[])/*Error near IL_0010: Stack underflow*/)[/*Error near IL_0010: Stack underflow*/] = 4;
						if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
						{
							if (/*Error near IL_0017: Stack underflow*/ == /*Error near IL_0017: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0018: Unknown opcode: 0xBB*/;
						}
						if (/*Error near IL_0047: Stack underflow*/ >= /*Error near IL_0047: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						checked
						{
							_ = /*Error near IL_0049: Stack underflow*/- IMBDBDFDNLH;
							_ = 5;
							/*Error: End of method reached without returning.*/;
						}
					}
					goto IL_0038;
				}
			}
			else
			{
				if ((int)/*Error near IL_0022: Stack underflow*/ > ((int[])/*Error near IL_0020: Stack underflow*/)[/*Error near IL_0020: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(double*)(nint)/*Error near IL_0023: Stack underflow*/;
			}
		}
		else if (/*Error near IL_0023: Stack underflow*/ > /*Error near IL_0023: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0027: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0025: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_003F val = /*Error near IL_0028: Stack underflow*/% /*Error near IL_0028: Stack underflow*/;
		if ((int)/*Error near IL_002c: Stack underflow*/ <= (int)((short[])val)[val])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0031: Stack underflow*/ == /*Error near IL_0031: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0036: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0038: Stack underflow*/ != /*Error near IL_0038: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0038;
		IL_0038:
		/*Error near IL_0038: Invalid calli metadata token*/;
	}

	public static Vector2 FDJLOAALOAF(this string IMBDBDFDNLH, char CBJPOOKDGBN = ',')
	{
		PPFFPNFJBPA.BCOENDIHMAE.CMAAAGGFBDD(IMBDBDFDNLH, CBJPOOKDGBN);
		if (PPFFPNFJBPA.BCOENDIHMAE.PLOJGEPEHHL() < 2)
		{
			Debug.LogError("string解析到Vector2失败：" + IMBDBDFDNLH);
			return Vector2.zero;
		}
		return new Vector2(PPFFPNFJBPA.BCOENDIHMAE.IGECNKAPJMG(), PPFFPNFJBPA.BCOENDIHMAE.IGECNKAPJMG());
	}
}
