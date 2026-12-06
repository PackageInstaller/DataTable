using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class EHINDBAOPFL : FBPDJGFLKBI, MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private uint JKLFPFBLFCE__BackingField;

	[CompilerGenerated]
	private List<uint> KGAHOCOMIDD__BackingField = new List<uint>();

	[CompilerGenerated]
	private int CBOIHHKHJEP__BackingField;

	public uint KCLNHFELMPA
	{
		[CompilerGenerated]
		get
		{
			return JKLFPFBLFCE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JKLFPFBLFCE__BackingField = value;
		}
	}

	public List<uint> JODBEEPLJIB
	{
		[CompilerGenerated]
		get
		{
			return KGAHOCOMIDD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KGAHOCOMIDD__BackingField = value;
		}
	}

	public int BDECDKOIEJO
	{
		[CompilerGenerated]
		get
		{
			return CBOIHHKHJEP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CBOIHHKHJEP__BackingField = value;
		}
	}

	public FOFIHBIOCMH DPJMKGPJAKO => FOFIHBIOCMH.WeatherChange;

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		KCLNHFELMPA = 0u;
		HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(JODBEEPLJIB);
		JODBEEPLJIB = null;
		BDECDKOIEJO = 0;
	}

	public void OAIIEPEECLI()
	{
		OPGCMDDNGDC.KKPHANIKJLI(this);
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<AOPAEHBAPLK>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, KLPPMHDBDOG(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public void Clear()
	{
		KCLNHFELMPA = 0u;
		JODBEEPLJIB.Clear();
		BDECDKOIEJO = 0;
	}

	public AOPAEHBAPLK KLPPMHDBDOG(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new AOPAEHBAPLK
		{
			KCLNHFELMPA = KCLNHFELMPA,
			JODBEEPLJIB = MLJAAIOBKGA.JFMHLCOKBOA(JODBEEPLJIB),
			BDECDKOIEJO = BDECDKOIEJO
		};
	}

	protected void KDDHKNKGMEJ(in AOPAEHBAPLK IBNGAEIHAPE, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KCLNHFELMPA = IBNGAEIHAPE.KCLNHFELMPA;
		List<uint> iMBDBDFDNLH = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(IBNGAEIHAPE.JODBEEPLJIB);
		JODBEEPLJIB = iMBDBDFDNLH;
		BDECDKOIEJO = IBNGAEIHAPE.BDECDKOIEJO;
	}
}
