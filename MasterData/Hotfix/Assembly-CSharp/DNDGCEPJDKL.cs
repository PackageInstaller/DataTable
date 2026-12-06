using System.Runtime.CompilerServices;
using GF.DarKov.AVG;
using UI.MultiPlatform;
using XLua.LuaUiBind;

public sealed class DNDGCEPJDKL : PMGFNCDEIDC
{
	public sealed class LIGPCNNPECB : BDFKKLCPFGI
	{
		public int EMJFPDEDCPB
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public LIGPCNNPECB()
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

		public void LKOLLIOIEBI()
		{
		}
	}

	[CompilerGenerated]
	private DarKovAVGDebugOverlay MGINAADAIJF__BackingField;

	public override int EMJFPDEDCPB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string AJGKFGJFPIE => "ES/AVG/DarKovAVGPanel.prefab";

	public DarKovAVGDebugOverlay JDJDMGCJHON
	{
		[CompilerGenerated]
		get
		{
			return MGINAADAIJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MGINAADAIJF__BackingField = value;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		JDJDMGCJHON?.BNMIMODLHDJ();
		base.CBNHIAGIGNK();
	}

	protected override void IMMBAAMFMKB()
	{
		PBCNACDDGOE(DMAIBPDOCDD.FGBACJJCFIB.GLEPBHJEDJM);
		base.IMMBAAMFMKB();
	}

	protected override void FAGHHFMMNLH()
	{
		if (DMAIBPDOCDD.FGBACJJCFIB != null)
		{
			DMAIBPDOCDD.FGBACJJCFIB.AMEBOANIGOC += PBCNACDDGOE;
		}
	}

	private void PBCNACDDGOE(DHGFHPBEKHN.CBDILAGHPPG GDOKHMHOCKH)
	{
		if (!(MFAEDABLJDB == null))
		{
			JNPNBDMGFKB.JEJPLLIPMBJ bGIDBEKAOGA = ((GDOKHMHOCKH == DHGFHPBEKHN.CBDILAGHPPG.Mobile) ? JNPNBDMGFKB.JEJPLLIPMBJ.Mobile : JNPNBDMGFKB.JEJPLLIPMBJ.PC);
			UIElementSwitch[] componentsInChildren = MFAEDABLJDB.GetComponentsInChildren<UIElementSwitch>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].GGKJCGLJEKO(bGIDBEKAOGA);
			}
			UIResizeAdapter[] componentsInChildren2 = MFAEDABLJDB.GetComponentsInChildren<UIResizeAdapter>(includeInactive: true);
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].GGKJCGLJEKO(bGIDBEKAOGA);
			}
			UIEventSwitcher[] componentsInChildren3 = MFAEDABLJDB.GetComponentsInChildren<UIEventSwitcher>(includeInactive: true);
			for (int i = 0; i < componentsInChildren3.Length; i++)
			{
				componentsInChildren3[i].GGKJCGLJEKO(bGIDBEKAOGA);
			}
			JDJDMGCJHON?.PBCNACDDGOE(GDOKHMHOCKH);
		}
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JDJDMGCJHON = DarKovAVGDebugOverlay.OFCOCHELHCL(MFAEDABLJDB);
		PBCNACDDGOE(DMAIBPDOCDD.FGBACJJCFIB.GLEPBHJEDJM);
	}

	protected override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		JDJDMGCJHON?.BNMIMODLHDJ();
		base.FALCDMCOLAO(KOIOGLNOFPH);
	}

	public DNDGCEPJDKL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEB*/;
	}

	protected override void OONPKLNIDAK()
	{
		if (DMAIBPDOCDD.FGBACJJCFIB != null)
		{
			DMAIBPDOCDD.FGBACJJCFIB.AMEBOANIGOC -= PBCNACDDGOE;
		}
	}

	protected override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		PBCNACDDGOE(DMAIBPDOCDD.FGBACJJCFIB.GLEPBHJEDJM);
		base.OHFINPJHGHO(LAPECPONGPF);
	}

	protected override void FJDKBFGJDJG()
	{
		if (JDJDMGCJHON == null)
		{
			JDJDMGCJHON = DarKovAVGDebugOverlay.OFCOCHELHCL(MFAEDABLJDB);
		}
		PBCNACDDGOE(DMAIBPDOCDD.FGBACJJCFIB.GLEPBHJEDJM);
	}
}
