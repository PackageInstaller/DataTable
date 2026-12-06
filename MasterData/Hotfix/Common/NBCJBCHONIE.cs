using System.Collections.Generic;

internal class NBCJBCHONIE : MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private List<OBPICNLNIPH> KFGLOOFGBBJ = new List<OBPICNLNIPH>();

	public void DKPANOILMCH(int JDIOPLGDMBD)
	{
		foreach (OBPICNLNIPH item in KFGLOOFGBBJ)
		{
			if (item.DFFOBEMHCJD == 1)
			{
				if (item.OHGDONBPBHF.Contains(JDIOPLGDMBD))
				{
					item.OAFNIKACLBG(1);
				}
			}
			else
			{
				if (item.DFFOBEMHCJD != 2)
				{
					continue;
				}
				foreach (int item2 in item.OHGDONBPBHF)
				{
					NBIJMFMOKDC dataById = LKPKEOCIFAI.EHCEKFPMFGO.GetDataById(item2);
					if (dataById != null && dataById.MFDKMONHEBG.Contains((uint)JDIOPLGDMBD))
					{
						item.OAFNIKACLBG(1);
					}
				}
			}
		}
	}

	public DMIHOIMAJLC BNABKLCIJGA(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new DMIHOIMAJLC
		{
			KFGLOOFGBBJ = MLJAAIOBKGA.JFMHLCOKBOA(KFGLOOFGBBJ)
		};
	}

	public bool OHDKHHNHFCH(int JDIOPLGDMBD)
	{
		foreach (OBPICNLNIPH item in KFGLOOFGBBJ)
		{
			if (item.DFFOBEMHCJD == 1)
			{
				if (item.OHGDONBPBHF.Contains(JDIOPLGDMBD))
				{
					return !item.CAKMFFFADLF;
				}
			}
			else
			{
				if (item.DFFOBEMHCJD != 2)
				{
					continue;
				}
				foreach (int item2 in item.OHGDONBPBHF)
				{
					NBIJMFMOKDC dataById = LKPKEOCIFAI.EHCEKFPMFGO.GetDataById(item2);
					if (dataById != null && dataById.MFDKMONHEBG.Contains((uint)JDIOPLGDMBD))
					{
						return !item.CAKMFFFADLF;
					}
				}
			}
		}
		return true;
	}

	public void Clear()
	{
		foreach (OBPICNLNIPH item in KFGLOOFGBBJ)
		{
			item.Clear();
		}
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, BNABKLCIJGA(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.CNCPCIANMPM<List<OBPICNLNIPH>, OBPICNLNIPH>(KFGLOOFGBBJ);
		KFGLOOFGBBJ = null;
	}

	public void PKBKGFGNFBL(string FCMKJABEDAA)
	{
		string[] array = FCMKJABEDAA.Split(';');
		foreach (string fCMKJABEDAA in array)
		{
			OBPICNLNIPH oBPICNLNIPH = new OBPICNLNIPH();
			oBPICNLNIPH.PKBKGFGNFBL(fCMKJABEDAA);
			KFGLOOFGBBJ.Add(oBPICNLNIPH);
		}
	}

	protected void KDDHKNKGMEJ(in DMIHOIMAJLC AKDCKBCOINC, EEOOCJKKFLF MLJAAIOBKGA)
	{
		List<OBPICNLNIPH> kFGLOOFGBBJ = MLJAAIOBKGA.HMAHCAJJIFG<List<OBPICNLNIPH>, OBPICNLNIPH>(AKDCKBCOINC.KFGLOOFGBBJ);
		KFGLOOFGBBJ = kFGLOOFGBBJ;
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<DMIHOIMAJLC>(ICHKEFEMKFB), MLJAAIOBKGA);
	}
}
