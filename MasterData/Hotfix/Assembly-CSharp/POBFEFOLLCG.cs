using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class POBFEFOLLCG
{
	[CompilerGenerated]
	private sealed class NFAHNCNJCAO
	{
		public uint stageId;

		internal bool IHHLIPHDMHM(GIFHNBFCAPB s)
		{
			return s.GICFPAGICGE == stageId;
		}

		public NFAHNCNJCAO()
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
	private sealed class PGHNPANLCGI
	{
		public int triggerId;

		internal bool KKOBEJCCBFB(MEEEMHEENFP t)
		{
			return t.BJHIGAPDGBP == triggerId;
		}

		public PGHNPANLCGI()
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
	private sealed class IIMIEOKJGKH
	{
		public int configId;

		internal bool HGDIGHKGEFE(BOEIJKNDKFP a)
		{
			return a.EEIHHPDOLBF == configId;
		}

		public IIMIEOKJGKH()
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
	private sealed class JAEIGEIIOON
	{
		public uint key;

		public JAEIGEIIOON()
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

		internal bool EEBLFNLOHPL(CMJLLDJKDDI c)
		{
			return c.OMLJOLDNBOE == key;
		}
	}

	[CompilerGenerated]
	private sealed class HNOAMBGPOGA
	{
		public uint key;

		public HNOAMBGPOGA()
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

		internal bool CJMEGFJGKGP(KJPFOPPAKNP a)
		{
			return a.OMLJOLDNBOE == key;
		}
	}

	private IGPDHLJMFHF BIAFEDOHMAC;

	public POBFEFOLLCG(MIJJLCBJDGH GDOKHMHOCKH, object LCHDHKPOFMB)
	{
		switch (GDOKHMHOCKH)
		{
		case MIJJLCBJDGH.Editor:
			throw new NotSupportedException("Editor 模式仅在 Unity 编辑器中可用");
		case MIJJLCBJDGH.Runtime:
			BIAFEDOHMAC = new NOBDMCIDGEM();
			break;
		}
		BIAFEDOHMAC?.LPGHBBNLIFA(LCHDHKPOFMB);
	}

	public List<KJPFOPPAKNP> JGEMDBABKOO(uint PAPNJOHELJJ)
	{
		return BIAFEDOHMAC.AIJBELGACMJ(PAPNJOHELJJ);
	}

	public BOEIJKNDKFP PJOPLFMLOPC(uint PAPNJOHELJJ, int IMMJDDPMPDO)
	{
		IIMIEOKJGKH CS_0024_003C_003E8__locals2 = new IIMIEOKJGKH();
		CS_0024_003C_003E8__locals2.configId = IMMJDDPMPDO;
		return BIAFEDOHMAC.JNMEKBMBDDD(PAPNJOHELJJ).Find((BOEIJKNDKFP a) => a.EEIHHPDOLBF == CS_0024_003C_003E8__locals2.configId);
	}

	public POBFEFOLLCG(IGPDHLJMFHF EEIIDNHPNJB)
	{
		BIAFEDOHMAC = EEIIDNHPNJB;
	}

	public List<KJPFOPPAKNP> OENLHGPHAFG(uint PAPNJOHELJJ, MEEEMHEENFP MGECHKNIMJO)
	{
		if (MGECHKNIMJO == null || MGECHKNIMJO.KDBBDAPLNOJ == null)
		{
			return new List<KJPFOPPAKNP>();
		}
		List<KJPFOPPAKNP> list = BIAFEDOHMAC.AIJBELGACMJ(PAPNJOHELJJ);
		IList<uint> list2 = MGECHKNIMJO.KDBBDAPLNOJ;
		List<KJPFOPPAKNP> list3 = new List<KJPFOPPAKNP>();
		using IEnumerator<uint> enumerator = list2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			HNOAMBGPOGA CS_0024_003C_003E8__locals2 = new HNOAMBGPOGA();
			CS_0024_003C_003E8__locals2.key = enumerator.Current;
			KJPFOPPAKNP kJPFOPPAKNP = list.Find((KJPFOPPAKNP a) => a.OMLJOLDNBOE == CS_0024_003C_003E8__locals2.key);
			if (kJPFOPPAKNP != null)
			{
				list3.Add(kJPFOPPAKNP);
			}
		}
		return list3;
	}

	public string BJFLNCNIJFM()
	{
		return "";
	}

	public List<BOEIJKNDKFP> DPAMBCHCEKO(uint PAPNJOHELJJ)
	{
		return BIAFEDOHMAC.JNMEKBMBDDD(PAPNJOHELJJ);
	}

	public List<MEEEMHEENFP> FMBCMHKFOBP(uint PAPNJOHELJJ)
	{
		return BIAFEDOHMAC.DKKFNDHIAGJ(PAPNJOHELJJ);
	}

	public List<CMJLLDJKDDI> NNPICBABLIA(uint PAPNJOHELJJ, MEEEMHEENFP MGECHKNIMJO)
	{
		if (MGECHKNIMJO == null || MGECHKNIMJO.KGAFKDFJFHM == null)
		{
			return new List<CMJLLDJKDDI>();
		}
		List<CMJLLDJKDDI> list = BIAFEDOHMAC.DENFAAIBKDF(PAPNJOHELJJ);
		IList<uint> list2 = MGECHKNIMJO.KGAFKDFJFHM;
		List<CMJLLDJKDDI> list3 = new List<CMJLLDJKDDI>();
		using IEnumerator<uint> enumerator = list2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			JAEIGEIIOON CS_0024_003C_003E8__locals2 = new JAEIGEIIOON();
			CS_0024_003C_003E8__locals2.key = enumerator.Current;
			CMJLLDJKDDI cMJLLDJKDDI = list.Find((CMJLLDJKDDI c) => c.OMLJOLDNBOE == CS_0024_003C_003E8__locals2.key);
			if (cMJLLDJKDDI != null)
			{
				list3.Add(cMJLLDJKDDI);
			}
		}
		return list3;
	}

	public List<GIFHNBFCAPB> JBHBKLFMLLH()
	{
		return BIAFEDOHMAC.GPMMFOJHBHO();
	}

	public MEEEMHEENFP JMKKFPFHDNP(uint PAPNJOHELJJ, int NBLKKEKGAGC)
	{
		PGHNPANLCGI CS_0024_003C_003E8__locals2 = new PGHNPANLCGI();
		CS_0024_003C_003E8__locals2.triggerId = NBLKKEKGAGC;
		return BIAFEDOHMAC.DKKFNDHIAGJ(PAPNJOHELJJ).Find((MEEEMHEENFP t) => t.BJHIGAPDGBP == CS_0024_003C_003E8__locals2.triggerId);
	}

	public List<CMJLLDJKDDI> NIEFLBOJDNN(uint PAPNJOHELJJ)
	{
		return BIAFEDOHMAC.DENFAAIBKDF(PAPNJOHELJJ);
	}

	public GIFHNBFCAPB PHNKPIEFNDK(uint PAPNJOHELJJ)
	{
		NFAHNCNJCAO CS_0024_003C_003E8__locals2 = new NFAHNCNJCAO();
		CS_0024_003C_003E8__locals2.stageId = PAPNJOHELJJ;
		return BIAFEDOHMAC.GPMMFOJHBHO().Find((GIFHNBFCAPB s) => s.GICFPAGICGE == CS_0024_003C_003E8__locals2.stageId);
	}

	public void IDCMAAJPLON(IGPDHLJMFHF EEIIDNHPNJB)
	{
		BIAFEDOHMAC = EEIIDNHPNJB;
	}
}
