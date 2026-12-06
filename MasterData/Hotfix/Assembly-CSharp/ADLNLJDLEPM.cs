using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ADLNLJDLEPM : LDKFEHFNOOF
{
	[CompilerGenerated]
	private sealed class MFJJHIIDGEA
	{
		public List<int> maskList;

		public bool isWhiteList;

		internal void GNJCGCGFCGO(KCHKPBIFPHK manager)
		{
			List<CFLBLKFNEDD> list = manager.PLIJPGBLGFH();
			if (list.Count > 1)
			{
				list.get_Item(1).EFCHGDCELCG(maskList, isWhiteList);
			}
		}

		public MFJJHIIDGEA()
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
	private readonly int AJAADCLEFPD__BackingField;

	protected Action<KCHKPBIFPHK> BOCNKIKGKLH;

	public int CBJOFFMMNJP
	{
		[CompilerGenerated]
		get
		{
			return AJAADCLEFPD__BackingField;
		}
	}

	public static ADLNLJDLEPM OFEIFPEDEIF(List<int> DOMOLGOEOKJ, bool ADEACCHKJMC)
	{
		MFJJHIIDGEA CS_0024_003C_003E8__locals4 = new MFJJHIIDGEA();
		CS_0024_003C_003E8__locals4.maskList = DOMOLGOEOKJ;
		CS_0024_003C_003E8__locals4.isWhiteList = ADEACCHKJMC;
		return new ADLNLJDLEPM
		{
			BOCNKIKGKLH = (KCHKPBIFPHK manager) =>
			{
				List<CFLBLKFNEDD> list = manager.PLIJPGBLGFH();
				if (list.Count > 1)
				{
					list.get_Item(1).EFCHGDCELCG(CS_0024_003C_003E8__locals4.maskList, CS_0024_003C_003E8__locals4.isWhiteList);
				}
			}
		};
	}

	public static ADLNLJDLEPM IDPOHOMOINJ()
	{
		return new ADLNLJDLEPM
		{
			BOCNKIKGKLH = (KCHKPBIFPHK manager) =>
			{
				List<CFLBLKFNEDD> list = manager.PLIJPGBLGFH();
				if (list.Count > 1)
				{
					for (int i = 1; i < list.Count; i++)
					{
						list.get_Item(i).HPJINMPKBEM(NMBFAHLNFFF: false);
					}
				}
			}
		};
	}

	public bool GPLALFMHHMK(AICIHMLHBCF PAPJDGEPNMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 47;
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void BCAPDAOGDPO(KCHKPBIFPHK FMIMJPGEAEL)
	{
		BOCNKIKGKLH?.Invoke(FMIMJPGEAEL);
	}

	public ADLNLJDLEPM()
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

	public static ADLNLJDLEPM DGKAONGALLC()
	{
		return new ADLNLJDLEPM
		{
			BOCNKIKGKLH = (KCHKPBIFPHK manager) =>
			{
				List<CFLBLKFNEDD> list = manager.PLIJPGBLGFH();
				if (list.Count > 2)
				{
					for (int i = 2; i < list.Count; i++)
					{
						list.get_Item(i).HPJINMPKBEM(NMBFAHLNFFF: false);
					}
				}
			}
		};
	}
}
