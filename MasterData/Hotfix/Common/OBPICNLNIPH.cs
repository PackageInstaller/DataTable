using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class OBPICNLNIPH : MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private int AIMMMIGKNBF__BackingField;

	[CompilerGenerated]
	private int HMDMIBJLLIB__BackingField;

	public List<int> OHGDONBPBHF = new List<int>();

	private int JAOMMAENAMF;

	public int ELGMPCGNBGK
	{
		[CompilerGenerated]
		get
		{
			return AIMMMIGKNBF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AIMMMIGKNBF__BackingField = value;
		}
	}

	public int DFFOBEMHCJD
	{
		[CompilerGenerated]
		get
		{
			return HMDMIBJLLIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HMDMIBJLLIB__BackingField = value;
		}
	}

	public bool CAKMFFFADLF => JAOMMAENAMF >= ELGMPCGNBGK;

	public void OAFNIKACLBG(int CCFNJIAIHMB)
	{
		JAOMMAENAMF += CCFNJIAIHMB;
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<NFMCDFNIIKC>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, JOMKBOEFPFI(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public NFMCDFNIIKC JOMKBOEFPFI(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new NFMCDFNIIKC
		{
			ELGMPCGNBGK = ELGMPCGNBGK,
			DFFOBEMHCJD = DFFOBEMHCJD,
			OHGDONBPBHF = MLJAAIOBKGA.JFMHLCOKBOA(OHGDONBPBHF),
			JAOMMAENAMF = JAOMMAENAMF
		};
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		ELGMPCGNBGK = 0;
		DFFOBEMHCJD = 0;
		HNHBCCDGDDP.CNCPCIANMPM<List<int>, int>(OHGDONBPBHF);
		OHGDONBPBHF = null;
		JAOMMAENAMF = 0;
	}

	public void Clear()
	{
		ELGMPCGNBGK = 0;
		DFFOBEMHCJD = 0;
		OHGDONBPBHF.Clear();
	}

	public void PKBKGFGNFBL(string FCMKJABEDAA)
	{
		if (string.IsNullOrEmpty(FCMKJABEDAA))
		{
			return;
		}
		string[] array = FCMKJABEDAA.Split('-');
		if (array.Length < 3)
		{
			return;
		}
		if (int.TryParse(array[0], out var result))
		{
			ELGMPCGNBGK = result;
		}
		if (int.TryParse(array[1], out var result2))
		{
			DFFOBEMHCJD = result2;
		}
		OHGDONBPBHF.Clear();
		string[] array2 = array[2].Split(',');
		for (int i = 0; i < array2.Length; i++)
		{
			if (int.TryParse(array2[i], out var result3))
			{
				OHGDONBPBHF.Add(result3);
			}
		}
	}

	protected void KDDHKNKGMEJ(in NFMCDFNIIKC ILCDBNKMGLN, EEOOCJKKFLF MLJAAIOBKGA)
	{
		ELGMPCGNBGK = ILCDBNKMGLN.ELGMPCGNBGK;
		DFFOBEMHCJD = ILCDBNKMGLN.DFFOBEMHCJD;
		List<int> oHGDONBPBHF = MLJAAIOBKGA.HMAHCAJJIFG<List<int>, int>(ILCDBNKMGLN.OHGDONBPBHF);
		OHGDONBPBHF = oHGDONBPBHF;
		JAOMMAENAMF = ILCDBNKMGLN.JAOMMAENAMF;
	}
}
