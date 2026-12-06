using System;
using System.Collections.Generic;
using System.Linq;
using GF2.Battle.Meta;

internal class BKGLONHCGGC : CKANNGAJHFO, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private int[] PBDPMGGFNDL;

	public JOAELPHKOEA PHEFOEKMIHO(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new JOAELPHKOEA
		{
			NDLNINNCHLP = DMLOENMLFBJ(MLJAAIOBKGA),
			PBDPMGGFNDL = MLJAAIOBKGA.NBJAIIHOMJG(PBDPMGGFNDL)
		};
	}

	public BKGLONHCGGC()
	{
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<JOAELPHKOEA>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public BKGLONHCGGC(INNEPKDCCGK LBAGFFMFJLC, IBNMKMMAJFP IFECDOAOHEK)
		: base(LBAGFFMFJLC, IFECDOAOHEK)
	{
		string[] array = IFECDOAOHEK.FJOHFBDLKDH.Split(CKANNGAJHFO.ELFKEBPIJPM)[0].Split(CKANNGAJHFO.PEEMHCPJLHL);
		PBDPMGGFNDL = new int[array.Length];
		for (int i = 0; i < PBDPMGGFNDL.Length; i++)
		{
			PBDPMGGFNDL[i] = int.Parse(array[i]);
		}
	}

	public override void BHJJHABHLIL()
	{
		base.BHJJHABHLIL();
		if (PBDPMGGFNDL == null || PBDPMGGFNDL.Length == 0 || !(GIHKAGKCKEL is BNCMNAHLCEL { MJNNGLFAFCE: var hashSet } bNCMNAHLCEL))
		{
			return;
		}
		int[] pBDPMGGFNDL = PBDPMGGFNDL;
		foreach (int hJDDMJMPIJF in pBDPMGGFNDL)
		{
			List<KPMGCBPIFBH> list = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
			MLIILGAIONG.IDHPIPJFOED.NNMAFAKBGFH(list, StageSide.NAN, hJDDMJMPIJF);
			if (list == null)
			{
				continue;
			}
			List<long> other = ((IEnumerable<KPMGCBPIFBH>)list).Select((Func<KPMGCBPIFBH, long>)((KPMGCBPIFBH battleObject) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 5)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			})).ToList();
			global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(list);
			hashSet.IntersectWith(other);
			foreach (long item in hashSet)
			{
				MLIILGAIONG.BLPGGOBBDBB.GPFNPGOJCMO(new Unique(item));
			}
		}
		bNCMNAHLCEL.GNFPEANEOML();
	}

	protected void KDDHKNKGMEJ(in JOAELPHKOEA PGPKHMCADFK, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in PGPKHMCADFK.NDLNINNCHLP, MLJAAIOBKGA);
		PBDPMGGFNDL = MLJAAIOBKGA.DILACAFPPLJ<int>(PGPKHMCADFK.PBDPMGGFNDL);
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.HLLDFDHEBDH(PBDPMGGFNDL);
		PBDPMGGFNDL = null;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, PHEFOEKMIHO(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}
}
