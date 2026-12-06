using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MEFBBDFELBG : NIDNNLOIEEE, KHGLMFEDMKD
{
	[CompilerGenerated]
	private sealed class CBGJBBIDDAG
	{
		public uint id;

		public MEFBBDFELBG _003C_003E4__this;

		public CBGJBBIDDAG()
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

		internal void ANHEKKKAAME()
		{
			_003C_003E4__this.FLNNCAMGFBO(id);
		}
	}

	private readonly Dictionary<uint, bool> BEAHEDLPEKL = new Dictionary<uint, bool>();

	private bool IAJNPALBMHO;

	private bool JOBNFBJPGFK;

	private bool LOPIAIPFIMD;

	private void CGIHIPMLBFG()
	{
		if (LOPIAIPFIMD || JOBNFBJPGFK)
		{
			return;
		}
		foreach (bool value in BEAHEDLPEKL.Values)
		{
			if (!value)
			{
				return;
			}
		}
		LOPIAIPFIMD = true;
		DNCPDCJEAIG.GCOIBHGFMOC();
	}

	private void GMOGCOOJMGK()
	{
		JOBNFBJPGFK = true;
		uint[] array = DNCPDCJEAIG.GLCLDNGPOBP?.PJOFGPJCPND;
		if (array != null && DNCPDCJEAIG.GPOLBJDHLIF != null)
		{
			uint[] array2 = array;
			foreach (uint id in array2)
			{
				CBGJBBIDDAG CS_0024_003C_003E8__locals8 = new CBGJBBIDDAG();
				CS_0024_003C_003E8__locals8._003C_003E4__this = this;
				CS_0024_003C_003E8__locals8.id = id;
				if (!BEAHEDLPEKL.ContainsKey(CS_0024_003C_003E8__locals8.id))
				{
					BEAHEDLPEKL.set_Item(CS_0024_003C_003E8__locals8.id, false);
					if (DNCPDCJEAIG.GPOLBJDHLIF.ELIHPHPCLJL(CS_0024_003C_003E8__locals8.id, () =>
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.FLNNCAMGFBO(CS_0024_003C_003E8__locals8.id);
					}) != KHMCKKAAMOF.Success)
					{
						BEAHEDLPEKL.Remove(CS_0024_003C_003E8__locals8.id);
					}
				}
			}
		}
		JOBNFBJPGFK = false;
		CGIHIPMLBFG();
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		DNCPDCJEAIG.COAJIAIFHLN.EDIEEOPCNLN(DNCPDCJEAIG.GLCLDNGPOBP.BMPKMJAHGJB, IDPCGPNFNAE.Client);
		DNCPDCJEAIG.COAJIAIFHLN.JANPNHLNOEB(DNCPDCJEAIG.GLCLDNGPOBP.MBBACMGANGM.eulerAngles.y, IDPCGPNFNAE.Client);
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		if (!LOPIAIPFIMD && !IAJNPALBMHO)
		{
			IAJNPALBMHO = true;
			GMOGCOOJMGK();
		}
	}

	private void FLNNCAMGFBO(uint CMIJCFHPPEM)
	{
		BEAHEDLPEKL.set_Item(CMIJCFHPPEM, true);
		CGIHIPMLBFG();
	}
}
