using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

internal class HNIAENKEGEN : NBHGBMOLMBH, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private sealed class OLKJEGJKKIO
	{
		public StringBuilder sb;

		public HNIAENKEGEN _003C_003E4__this;

		internal void GDAAHCEAJBA(int item, int idx)
		{
			sb.Append(item);
			if (idx < _003C_003E4__this.MNLOBDNHMLN.Count - 1)
			{
				sb.Append('|');
			}
		}

		public OLKJEGJKKIO()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	public List<int> MNLOBDNHMLN = new List<int>();

	public ulong NFFKJPBFJEF;

	public long NPHKMPIIDPM;

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<BCLCBAAOPIH>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	protected override PJMGLJMCBAL AAEKKHJGJPG()
	{
		return PJMGLJMCBAL.HandleTargetBuffResult;
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.CNCPCIANMPM<List<int>, int>(MNLOBDNHMLN);
		MNLOBDNHMLN = null;
		NFFKJPBFJEF = 0uL;
		NPHKMPIIDPM = 0L;
	}

	public override string JBGCBJKFMMD(JHIPCCLDIPC JGKAHBPHPFO)
	{
		OLKJEGJKKIO CS_0024_003C_003E8__locals7 = new OLKJEGJKKIO();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.sb = JGKAHBPHPFO.CPMBOCBABCN.NOADEBEKHEE;
		CS_0024_003C_003E8__locals7.sb.Clear();
		MNLOBDNHMLN.BIGIHOBPKKB((int item, int idx) =>
		{
			CS_0024_003C_003E8__locals7.sb.Append(item);
			if (idx < CS_0024_003C_003E8__locals7._003C_003E4__this.MNLOBDNHMLN.Count - 1)
			{
				CS_0024_003C_003E8__locals7.sb.Append('|');
			}
		});
		return $"\r\nBuffIds:{CS_0024_003C_003E8__locals7.sb}\r\nBuffType:{NFFKJPBFJEF}\r\nBuffClassId:{NPHKMPIIDPM}\r\n";
	}

	protected override void FJMPDHPGCLH()
	{
		MNLOBDNHMLN.Clear();
		NFFKJPBFJEF = 0uL;
		NPHKMPIIDPM = 0L;
	}

	protected void KDDHKNKGMEJ(in BCLCBAAOPIH HODHKHJEODO, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in HODHKHJEODO.NDLNINNCHLP, MLJAAIOBKGA);
		List<int> mNLOBDNHMLN = MLJAAIOBKGA.HMAHCAJJIFG<List<int>, int>(HODHKHJEODO.MNLOBDNHMLN);
		MNLOBDNHMLN = mNLOBDNHMLN;
		NFFKJPBFJEF = HODHKHJEODO.NFFKJPBFJEF;
		NPHKMPIIDPM = HODHKHJEODO.NPHKMPIIDPM;
	}

	public BCLCBAAOPIH FPIKHGHIPJA(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new BCLCBAAOPIH
		{
			NDLNINNCHLP = LBMDIGEHIGH(MLJAAIOBKGA),
			MNLOBDNHMLN = MLJAAIOBKGA.JFMHLCOKBOA(MNLOBDNHMLN),
			NFFKJPBFJEF = NFFKJPBFJEF,
			NPHKMPIIDPM = NPHKMPIIDPM
		};
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, FPIKHGHIPJA(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}
}
