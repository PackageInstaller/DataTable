using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ENCAPHDBIHF : PFBMJGNNMAN
{
	[CompilerGenerated]
	private sealed class JGOFPDPBKOH
	{
		public uint grassID;

		public ENCAPHDBIHF _003C_003E4__this;

		internal void OCJKNHKBCID(object data)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(grassID, out var PLJIMODMACH))
			{
				PLJIMODMACH.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.CloseGrassPreView));
				_003C_003E4__this.EDNKANPAGIK.Remove(grassID);
			}
		}

		public JGOFPDPBKOH()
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
	private sealed class CCHAECPBFNF
	{
		public uint id;

		internal void IGPAOEEDEAB(object data)
		{
			DMAIBPDOCDD.BCGHGKINAJC?.OAOBOJFHLNE(id, ECACABAAFDJ: true);
		}

		public CCHAECPBFNF()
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
	private sealed class POMPNLKCKIC
	{
		public Vector3 showPos;

		public POMPNLKCKIC()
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

		internal void OLFCHHICIIL(object data)
		{
			LKODBJLPIEC lKODBJLPIEC = DMAIBPDOCDD.NBAOPNIFJJL.NKPLDDEDIKP();
			lKODBJLPIEC.OFODMNLFFGO(showPos);
			DMAIBPDOCDD.NBAOPNIFJJL.ALKPHMHCNPG(90036u, lKODBJLPIEC);
		}
	}

	[CompilerGenerated]
	private CPOIJOJMMMB MCJOOMBHAPD__BackingField;

	[CompilerGenerated]
	private int JCJGKLIIJFB__BackingField;

	[CompilerGenerated]
	private Material IOPGBMGMBAN__BackingField;

	private Dictionary<uint, List<AJKNCHEJGEA>> EDNKANPAGIK = new Dictionary<uint, List<AJKNCHEJGEA>>();

	public CPOIJOJMMMB NAILPGLBENA
	{
		[CompilerGenerated]
		get
		{
			return MCJOOMBHAPD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MCJOOMBHAPD__BackingField = value;
		}
	}

	public int IOOPFNBJGCM
	{
		[CompilerGenerated]
		get
		{
			return JCJGKLIIJFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCJGKLIIJFB__BackingField = value;
		}
	}

	public Material PFKNFHBABOH
	{
		[CompilerGenerated]
		get
		{
			return IOPGBMGMBAN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOPGBMGMBAN__BackingField = value;
		}
	}

	public override void NICOKPIEMHN()
	{
		foreach (List<AJKNCHEJGEA> value in EDNKANPAGIK.Values)
		{
			foreach (AJKNCHEJGEA item in value)
			{
				item.OFCHJEBIIKP();
			}
		}
		APCFNMEIDEM.NIJCKENBIHJ();
		if (NAILPGLBENA != null)
		{
			NAILPGLBENA.BGEOHDGJPOC();
		}
		NAILPGLBENA = null;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PFKNFHBABOH);
		PFKNFHBABOH = null;
	}

	public void LCOLCNNLBEB(uint ALKJNMKIMJB, List<uint> GAPOKEMFKGJ, uint BKCKLIKMNFI)
	{
		JGOFPDPBKOH CS_0024_003C_003E8__locals15 = new JGOFPDPBKOH();
		CS_0024_003C_003E8__locals15.grassID = ALKJNMKIMJB;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		if (!GAPOKEMFKGJ.Contains(BKCKLIKMNFI))
		{
			BKCKLIKMNFI = GAPOKEMFKGJ.get_Item(0);
		}
		if (!EDNKANPAGIK.TryGetValue(CS_0024_003C_003E8__locals15.grassID, out var value))
		{
			value = new List<AJKNCHEJGEA>();
			EDNKANPAGIK.Add(CS_0024_003C_003E8__locals15.grassID, value);
		}
		ushort num = OEOECJDKKGM.PNLPOAPCPPF(BKCKLIKMNFI);
		ushort num2 = OEOECJDKKGM.MGPCLHCKCHA(BKCKLIKMNFI);
		float num3 = (float)LKPKEOCIFAI.FNDKCHDODEH.PGPEHLCDBOG[0] * 0.001f;
		float num4 = (float)LKPKEOCIFAI.FNDKCHDODEH.PGPEHLCDBOG[1] * 0.001f;
		float num5 = (float)LKPKEOCIFAI.FNDKCHDODEH.PGPEHLCDBOG[2] * 0.001f;
		float num6 = (float)LKPKEOCIFAI.FNDKCHDODEH.PGPEHLCDBOG[3] * 0.001f;
		float num7 = 0f;
		using (List<uint>.Enumerator enumerator = GAPOKEMFKGJ.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CCHAECPBFNF CS_0024_003C_003E8__locals11 = new CCHAECPBFNF();
				CS_0024_003C_003E8__locals11.id = enumerator.Current;
				POMPNLKCKIC CS_0024_003C_003E8__locals12 = new POMPNLKCKIC();
				ushort num8 = OEOECJDKKGM.PNLPOAPCPPF(CS_0024_003C_003E8__locals11.id);
				ushort num9 = OEOECJDKKGM.MGPCLHCKCHA(CS_0024_003C_003E8__locals11.id);
				int num10 = Mathf.Abs(num - num8) + Mathf.Abs(num2 - num9);
				float num11 = num5 + num6 * (float)num10;
				AJKNCHEJGEA item = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num11, (object data) =>
				{
					DMAIBPDOCDD.BCGHGKINAJC?.OAOBOJFHLNE(CS_0024_003C_003E8__locals11.id, ECACABAAFDJ: true);
				});
				value.Add(item);
				float pBJNMIALFIJ = num3 + num4 * (float)num10;
				CS_0024_003C_003E8__locals12.showPos = DKJAJHIHMBN.OHHFMIKLOGE((short)num8, (short)num9);
				AJKNCHEJGEA item2 = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object data) =>
				{
					LKODBJLPIEC lKODBJLPIEC = DMAIBPDOCDD.NBAOPNIFJJL.NKPLDDEDIKP();
					lKODBJLPIEC.OFODMNLFFGO(CS_0024_003C_003E8__locals12.showPos);
					DMAIBPDOCDD.NBAOPNIFJJL.ALKPHMHCNPG(90036u, lKODBJLPIEC);
				});
				value.Add(item2);
				if (num11 > num7)
				{
					num7 = num11;
				}
			}
		}
		AJKNCHEJGEA item3 = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num7, (object data) =>
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(CS_0024_003C_003E8__locals15.grassID, out var PLJIMODMACH))
			{
				PLJIMODMACH.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.CloseGrassPreView));
				CS_0024_003C_003E8__locals15._003C_003E4__this.EDNKANPAGIK.Remove(CS_0024_003C_003E8__locals15.grassID);
			}
		});
		value.Add(item3);
	}

	public override void FLEEKHBILKG()
	{
		PFKNFHBABOH = Singleton<JIHMNDGPNMF>.Instance.MDOFIDEIOGB("CombatChrList2ItemV2_ImgAvatar_Desaturation");
		IOOPFNBJGCM = Shader.PropertyToID("_Desaturation");
		PFKNFHBABOH.SetFloat(IOOPFNBJGCM, 1f);
		NAILPGLBENA = new CPOIJOJMMMB(0);
		NAILPGLBENA.BPIJHEJIFIL();
	}

	public override void GHPCAEGMIMN()
	{
	}
}
