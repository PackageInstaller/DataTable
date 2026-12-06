using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public static class GMEBKEBIJED
{
	[CompilerGenerated]
	private sealed class OHCNJJFLPFK
	{
		public Action<string, string> onAddItem;

		internal void KGANCACMLIH(string name, EAJDIHKOENN attribute)
		{
			onAddItem(name, JKFAFHBLBPI(attribute.KDJCJGALJNF, attribute.EDBCMBNFHAN, attribute.EPNLOMLHANN, attribute.GILJCABHHDL));
		}

		public OHCNJJFLPFK()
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

	[CompilerGenerated]
	private sealed class CCNGDLOAGEG
	{
		public Action<string, string> onAddItem;

		public CCNGDLOAGEG()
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

		internal void EHCDGMDPHMA(string name, EAJDIHKOENN attribute)
		{
			onAddItem(name, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)attribute.KDJCJGALJNF, attribute.EDBCMBNFHAN));
		}
	}

	[CompilerGenerated]
	private sealed class DJIEJGGPGOI
	{
		public Action<string, string> onAddItem;

		internal void KDIHFABMMAO(string name, EAJDIHKOENN attribute)
		{
			onAddItem(name, DJBENMNMKPB(attribute.KDJCJGALJNF, attribute.EPNLOMLHANN, attribute.GILJCABHHDL));
		}

		public DJIEJGGPGOI()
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

	public static string JKFAFHBLBPI(uint KJIHJJBIAOP, int KILAIOOFKHM, uint OOCLKNAEDCK, uint ILDEBEKHMED)
	{
		string text = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)KJIHJJBIAOP, KILAIOOFKHM);
		string text2 = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)KJIHJJBIAOP, (int)OOCLKNAEDCK) + " ~ " + MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)KJIHJJBIAOP, (int)ILDEBEKHMED);
		return text + "  [" + text2 + "]";
	}

	public static bool NNCENNLDIHO(NJEDNGHNLKB OIAPNLFMIFI)
	{
		IReadOnlyList<EAJDIHKOENN> readOnlyList = LFNPAAAIMGF.JLMICOGNMBA(FGLHINAGEOC(OIAPNLFMIFI));
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (MHJIIPMGNOD.BLIHCIBNHFD(LKPKEOCIFAI.JOADBBHMNJO.GetDataById(readOnlyList.get_Item(i).KDJCJGALJNF), readOnlyList.get_Item(i).EDBCMBNFHAN))
			{
				return true;
			}
		}
		return false;
	}

	public static void HNIKOAAJFJB(NJEDNGHNLKB OIAPNLFMIFI, List<MHJIIPMGNOD.KHCACHCHBKD> IHGGDAAAJIO)
	{
		if (IHGGDAAAJIO != null)
		{
			IReadOnlyList<EAJDIHKOENN> readOnlyList = LFNPAAAIMGF.JLMICOGNMBA(FGLHINAGEOC(OIAPNLFMIFI));
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				MHJIIPMGNOD.BEIODNBKGJK(IHGGDAAAJIO, (int)readOnlyList.get_Item(i).KDJCJGALJNF, readOnlyList.get_Item(i).EDBCMBNFHAN);
			}
		}
	}

	public static void FGIHBDFGENI(NJEDNGHNLKB OIAPNLFMIFI, Action<string, string> IDFAEONNABM)
	{
		OHCNJJFLPFK CS_0024_003C_003E8__locals3 = new OHCNJJFLPFK();
		CS_0024_003C_003E8__locals3.onAddItem = IDFAEONNABM;
		if (CS_0024_003C_003E8__locals3.onAddItem != null)
		{
			LONMINGCBPI(OIAPNLFMIFI, (string name, EAJDIHKOENN attribute) =>
			{
				CS_0024_003C_003E8__locals3.onAddItem(name, JKFAFHBLBPI(attribute.KDJCJGALJNF, attribute.EDBCMBNFHAN, attribute.EPNLOMLHANN, attribute.GILJCABHHDL));
			});
		}
	}

	public static void DKGCDJIHIHL(NJEDNGHNLKB OIAPNLFMIFI, Action<string, string> IDFAEONNABM)
	{
		DJIEJGGPGOI CS_0024_003C_003E8__locals3 = new DJIEJGGPGOI();
		CS_0024_003C_003E8__locals3.onAddItem = IDFAEONNABM;
		if (CS_0024_003C_003E8__locals3.onAddItem != null)
		{
			LONMINGCBPI(OIAPNLFMIFI, (string name, EAJDIHKOENN attribute) =>
			{
				CS_0024_003C_003E8__locals3.onAddItem(name, DJBENMNMKPB(attribute.KDJCJGALJNF, attribute.EPNLOMLHANN, attribute.GILJCABHHDL));
			});
		}
	}

	public static ulong FGLHINAGEOC(NJEDNGHNLKB OIAPNLFMIFI)
	{
		return OIAPNLFMIFI?.ABDIEBIMDKP?.PDOLPJECFBP ?? 0;
	}

	public static void APAPPMJPGKH(NJEDNGHNLKB JLMKEKKGPFB, Dictionary<int, int> DAKKHPHIBPH)
	{
		if (JLMKEKKGPFB != null && DAKKHPHIBPH != null)
		{
			IReadOnlyList<EAJDIHKOENN> readOnlyList = LFNPAAAIMGF.JLMICOGNMBA(FGLHINAGEOC(JLMKEKKGPFB));
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				int key = (int)readOnlyList.get_Item(i).KDJCJGALJNF;
				long num = (long)(DAKKHPHIBPH.TryGetValue(key, out var value) ? value : 0) + (long)readOnlyList.get_Item(i).EDBCMBNFHAN;
				DAKKHPHIBPH.set_Item(key, (int)((num > int.MaxValue) ? int.MaxValue : num));
			}
		}
	}

	public static string DJBENMNMKPB(uint KJIHJJBIAOP, uint OOCLKNAEDCK, uint ILDEBEKHMED)
	{
		return MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)KJIHJJBIAOP, (int)OOCLKNAEDCK) + "-" + MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)KJIHJJBIAOP, (int)ILDEBEKHMED);
	}

	private static void LONMINGCBPI(NJEDNGHNLKB OIAPNLFMIFI, Action<string, EAJDIHKOENN> LFAGHBDJNGO)
	{
		if (LFAGHBDJNGO == null)
		{
			return;
		}
		IReadOnlyList<EAJDIHKOENN> readOnlyList = LFNPAAAIMGF.JLMICOGNMBA(FGLHINAGEOC(OIAPNLFMIFI));
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			EAJDIHKOENN arg = readOnlyList.get_Item(i);
			HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(arg.KDJCJGALJNF);
			if (MHJIIPMGNOD.BLIHCIBNHFD(dataById, arg.EDBCMBNFHAN))
			{
				string arg2 = ((dataById.LNCOPPOEFLL != null) ? dataById.LNCOPPOEFLL.EFBNCCHMFCE : string.Empty);
				LFAGHBDJNGO(arg2, arg);
			}
		}
	}

	public static void LEBJLIKJHGK(NJEDNGHNLKB OIAPNLFMIFI, Action<string, string> IDFAEONNABM)
	{
		CCNGDLOAGEG CS_0024_003C_003E8__locals3 = new CCNGDLOAGEG();
		CS_0024_003C_003E8__locals3.onAddItem = IDFAEONNABM;
		if (CS_0024_003C_003E8__locals3.onAddItem != null)
		{
			LONMINGCBPI(OIAPNLFMIFI, (string name, EAJDIHKOENN attribute) =>
			{
				CS_0024_003C_003E8__locals3.onAddItem(name, MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)attribute.KDJCJGALJNF, attribute.EDBCMBNFHAN));
			});
		}
	}
}
