using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;

public class HDDEPLKMLNG : MHBKGGJEDMD
{
	[CompilerGenerated]
	private sealed class IBGECDEPBMD
	{
		public AVG3DEngine engine;

		internal void LAJGNBNIEFM(object o)
		{
			engine?.HFHHKHIGFJG?.FGJHIAONHGO();
		}

		public IBGECDEPBMD()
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
	private sealed class LJNDEPENADL
	{
		public HDDEPLKMLNG _003C_003E4__this;

		public AVG3DEngine engine;

		internal void PBDHIEBFAMA(object o)
		{
			_003C_003E4__this.IHGCDFJBBCJ = false;
			engine?.HFHHKHIGFJG?.FGJHIAONHGO();
		}

		public LJNDEPENADL()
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

	public AVG3DCommand_AutoEndPageAfterSeconds JAAHCGEBCBA;

	public float CBLNCPEECJP = 3f;

	private bool IHGCDFJBBCJ;

	private uint AOANGEHNGDM;

	private AJKNCHEJGEA OCHADNCAFEJ;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
		if (OCHADNCAFEJ != null)
		{
			OCHADNCAFEJ.OFCHJEBIIKP();
		}
		OCHADNCAFEJ = null;
		IHGCDFJBBCJ = false;
	}

	public override void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
		IBGECDEPBMD CS_0024_003C_003E8__locals5 = new IBGECDEPBMD();
		CS_0024_003C_003E8__locals5.engine = KABEFJGNOMD;
		base.EKELMLFAEFL(CS_0024_003C_003E8__locals5.engine);
		if (CBLNCPEECJP <= 0f)
		{
			CS_0024_003C_003E8__locals5.engine?.HFHHKHIGFJG?.FGJHIAONHGO();
		}
		else if (CS_0024_003C_003E8__locals5.engine.HFHHKHIGFJG.OFCHBADIANN == AVG3DPage.LMCAAGHBGLK.WaitInputBrPage)
		{
			IHGCDFJBBCJ = true;
			AOANGEHNGDM = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			OCHADNCAFEJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CBLNCPEECJP, (object o) =>
			{
				CS_0024_003C_003E8__locals5.engine?.HFHHKHIGFJG?.FGJHIAONHGO();
			});
		}
	}

	public override void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
		base.FANBMNGPLKC(KABEFJGNOMD);
		if (OCHADNCAFEJ != null)
		{
			OCHADNCAFEJ.OFCHJEBIIKP();
			OCHADNCAFEJ = null;
			CBLNCPEECJP -= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - AOANGEHNGDM;
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		LJNDEPENADL CS_0024_003C_003E8__locals8 = new LJNDEPENADL();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.engine = KABEFJGNOMD;
		if (base.KOKDAPHLDLA(CS_0024_003C_003E8__locals8.engine))
		{
			return true;
		}
		if (CS_0024_003C_003E8__locals8.engine.HFHHKHIGFJG.OFCHBADIANN == AVG3DPage.LMCAAGHBGLK.None)
		{
			return false;
		}
		if (CS_0024_003C_003E8__locals8.engine.HFHHKHIGFJG.OFCHBADIANN == AVG3DPage.LMCAAGHBGLK.SendChar)
		{
			return true;
		}
		if (CS_0024_003C_003E8__locals8.engine.HFHHKHIGFJG.OFCHBADIANN == AVG3DPage.LMCAAGHBGLK.WaitInputBrPage)
		{
			if (IHGCDFJBBCJ)
			{
				return true;
			}
			IHGCDFJBBCJ = true;
			AOANGEHNGDM = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			OCHADNCAFEJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CBLNCPEECJP, (object o) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.IHGCDFJBBCJ = false;
				CS_0024_003C_003E8__locals8.engine?.HFHHKHIGFJG?.FGJHIAONHGO();
			});
		}
		return true;
	}

	public HDDEPLKMLNG(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			JAAHCGEBCBA = KILDIENPFIK as AVG3DCommand_AutoEndPageAfterSeconds;
			CBLNCPEECJP = JAAHCGEBCBA.waitSeconds;
			IHGCDFJBBCJ = false;
		}
	}
}
