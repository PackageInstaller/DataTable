using System;
using System.Runtime.CompilerServices;

internal sealed class ADONEOCAMLI : MCPJCOOCLIM, IDisposable
{
	[CompilerGenerated]
	private sealed class PPEPBFJBGJC
	{
		public ADONEOCAMLI _003C_003E4__this;

		public long sessionId;

		internal void GIJNGMOMKCJ(PJMNKCIKCMK errorCode)
		{
			_003C_003E4__this.FHMKLLCPJHE.CJHECOEEACD(sessionId, errorCode);
		}

		public PPEPBFJBGJC()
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
	private sealed class NMGCHFFJAJN
	{
		public ADONEOCAMLI _003C_003E4__this;

		public long sessionId;

		public NMGCHFFJAJN()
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

		internal void OAEONFDOFJL(PJMNKCIKCMK result)
		{
			_003C_003E4__this.FHMKLLCPJHE.CJHECOEEACD(sessionId, result);
		}
	}

	private readonly AEOJHDPBNKM OJEAOALHMGF;

	private readonly OJMPPCCKDKK PPGBOBLGFPL;

	private readonly NOICFGJDEAB FHMKLLCPJHE;

	public bool CNLIKIMLMEE(AJJHPCKPHJO NJLELAOLJLP, out KMFPCHDNGGL EKKHGACDHMG)
	{
		return OJEAOALHMGF.PAKMIJALAHP(NJLELAOLJLP, out EKKHGACDHMG);
	}

	public ADONEOCAMLI(AEOJHDPBNKM FEHKHHFLPEO, OJMPPCCKDKK HFFEAMEKHOC, NOICFGJDEAB NFMNLAMKODL)
	{
		OJEAOALHMGF = FEHKHHFLPEO ?? throw new ArgumentNullException("planningService");
		PPGBOBLGFPL = HFFEAMEKHOC ?? throw new ArgumentNullException("dispatcher");
		FHMKLLCPJHE = NFMNLAMKODL ?? throw new ArgumentNullException("sessions");
	}

	public bool JHKENCPLKMG(AJJHPCKPHJO NJLELAOLJLP, Func<KMFPCHDNGGL, bool> APPBLKHGFLF, Action<PJDONNPMDHF> BLFLOMDMKJH, out KMFPCHDNGGL EKKHGACDHMG)
	{
		PPEPBFJBGJC CS_0024_003C_003E8__locals5 = new PPEPBFJBGJC();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (!OJEAOALHMGF.PAKMIJALAHP(NJLELAOLJLP, out EKKHGACDHMG))
		{
			return false;
		}
		if (APPBLKHGFLF != null && !APPBLKHGFLF(EKKHGACDHMG))
		{
			return false;
		}
		if (!FHMKLLCPJHE.DDIJJIGFKNO(EKKHGACDHMG, BLFLOMDMKJH, out CS_0024_003C_003E8__locals5.sessionId, out var _))
		{
			EKKHGACDHMG = KMFPCHDNGGL.PBEMJPCJMOD(AEEJGAHDLDJ.PendingConflict, EKKHGACDHMG.KKGEHCPMFDC, string.Empty);
			EKKHGACDHMG.BHJJHABHLIL = NJLELAOLJLP.BHJJHABHLIL;
			return false;
		}
		if (PPGBOBLGFPL.JHKENCPLKMG(EKKHGACDHMG, (PJMNKCIKCMK errorCode) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.FHMKLLCPJHE.CJHECOEEACD(CS_0024_003C_003E8__locals5.sessionId, errorCode);
		}))
		{
			return true;
		}
		FHMKLLCPJHE.PPFGILDGMPL(CS_0024_003C_003E8__locals5.sessionId);
		return false;
	}

	public void Dispose()
	{
		FHMKLLCPJHE.Dispose();
	}

	public bool KIBCGGKFNIB(KMFPCHDNGGL EKKHGACDHMG, Func<Action<PJMNKCIKCMK>, bool> FDCNIHBPOAJ, Action<PJDONNPMDHF> BLFLOMDMKJH)
	{
		NMGCHFFJAJN CS_0024_003C_003E8__locals5 = new NMGCHFFJAJN();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (EKKHGACDHMG.LOPKEJPFBGK == null || FDCNIHBPOAJ == null || !FHMKLLCPJHE.DDIJJIGFKNO(EKKHGACDHMG, BLFLOMDMKJH, out CS_0024_003C_003E8__locals5.sessionId, out var _))
		{
			return false;
		}
		if (FDCNIHBPOAJ((PJMNKCIKCMK result) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.FHMKLLCPJHE.CJHECOEEACD(CS_0024_003C_003E8__locals5.sessionId, result);
		}))
		{
			return true;
		}
		FHMKLLCPJHE.PPFGILDGMPL(CS_0024_003C_003E8__locals5.sessionId);
		return false;
	}
}
