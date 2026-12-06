using System.Collections.Generic;
using CommonFrameWork;

public class IMHKHKJKNML
{
	public ulong FJLPDJOIEAI;

	public long BILAIJGNGMJ;

	public long GCFEAHMKBHJ;

	public long ACLFFPLJFPC;

	public List<FBJLNPJIBGI> MDPGAJEBAFH = new List<FBJLNPJIBGI>();

	public long CKNNKBDAMGL
	{
		get
		{
			if (GCFEAHMKBHJ <= 0)
			{
				return 0L;
			}
			return ACLFFPLJFPC - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		}
	}

	public void GJHBENFIHGD(MOMFBGBNCDD PAPJDGEPNMB, JAHFLAFPBBB DMLAAAJAFLL, bool LBPHALIGJNP)
	{
		if (MDPGAJEBAFH == null)
		{
			return;
		}
		FBJLNPJIBGI fBJLNPJIBGI = new FBJLNPJIBGI(PAPJDGEPNMB, DMLAAAJAFLL, LBPHALIGJNP);
		for (int i = 0; i < MDPGAJEBAFH.Count; i++)
		{
			if (MDPGAJEBAFH.get_Item(i).IHCHOJFOAAJ == DMLAAAJAFLL.BJHIGAPDGBP)
			{
				MDPGAJEBAFH.set_Item(i, fBJLNPJIBGI);
				return;
			}
		}
		MDPGAJEBAFH.Add(fBJLNPJIBGI);
		if (MDPGAJEBAFH.Count >= LKPKEOCIFAI.NFHGNKKDPII.BEOPJGGFMAA)
		{
			MDPGAJEBAFH.RemoveAt(0);
		}
	}

	public void DOADGCPCFBC()
	{
		if (MDPGAJEBAFH == null || MDPGAJEBAFH.Count <= 0)
		{
			return;
		}
		for (int num = MDPGAJEBAFH.Count - 1; num >= 0; num--)
		{
			FBJLNPJIBGI fBJLNPJIBGI = MDPGAJEBAFH.get_Item(num);
			if (num == 0)
			{
				fBJLNPJIBGI.DLLEMJCBPAK = true;
			}
			else
			{
				FBJLNPJIBGI fBJLNPJIBGI2 = MDPGAJEBAFH.get_Item(num - 1);
				if (fBJLNPJIBGI != null && fBJLNPJIBGI2 != null)
				{
					fBJLNPJIBGI.DLLEMJCBPAK = fBJLNPJIBGI.LMPKNNDBFFF - fBJLNPJIBGI2.LMPKNNDBFFF >= PDAFHONNGIH.HPCFMDOFCAN;
				}
			}
		}
	}

	public void JOMGMCKELHP(DPBKGPPDIGP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			FJLPDJOIEAI = DMLAAAJAFLL.EEKPIJAHOFK;
			BILAIJGNGMJ = DKPKAKAEJLO.MCCCOHMANDK(DMLAAAJAFLL.LPBBOMOBDHP) / 1000;
		}
	}

	public void AHIEABPIIEP()
	{
		if (MDPGAJEBAFH == null)
		{
			return;
		}
		foreach (FBJLNPJIBGI item in MDPGAJEBAFH)
		{
			item.LBPHALIGJNP = true;
		}
	}

	public IMHKHKJKNML(DPBKGPPDIGP DMLAAAJAFLL)
	{
		JOMGMCKELHP(DMLAAAJAFLL);
		DOADGCPCFBC();
	}

	public void HAILLDEDAFC(JAHFLAFPBBB DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		GJHBENFIHGD(MOMFBGBNCDD.Private, DMLAAAJAFLL, DMLAAAJAFLL.CLMHKIKNFKA);
		RolePublicCmdData rolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(FJLPDJOIEAI);
		if (rolePublicCmdData != null)
		{
			if (DMLAAAJAFLL.LCBBKGPGDGG > rolePublicCmdData.PAHMNOCIJAG)
			{
				rolePublicCmdData.PAHMNOCIJAG = DMLAAAJAFLL.LCBBKGPGDGG;
			}
			if (!DMLAAAJAFLL.CLMHKIKNFKA)
			{
				rolePublicCmdData.NOCMOPPGCKH++;
			}
		}
		DOADGCPCFBC();
	}

	public void CGIJCHIFFBK(PEKMCNBFOAJ DMLAAAJAFLL, bool GBDIEGOIIHH = true)
	{
		if (GBDIEGOIIHH)
		{
			MDPGAJEBAFH.Clear();
		}
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		if (DMLAAAJAFLL.DIIELFEDCEA != null)
		{
			foreach (JAHFLAFPBBB item in DMLAAAJAFLL.DIIELFEDCEA)
			{
				GJHBENFIHGD(MOMFBGBNCDD.Private, item, LBPHALIGJNP: true);
			}
		}
		if (DMLAAAJAFLL.BAKCKLPILJC != null)
		{
			foreach (JAHFLAFPBBB item2 in DMLAAAJAFLL.BAKCKLPILJC)
			{
				GJHBENFIHGD(MOMFBGBNCDD.Private, item2, LBPHALIGJNP: false);
			}
		}
		MDPGAJEBAFH.Sort((FBJLNPJIBGI x, FBJLNPJIBGI y) => x.LMPKNNDBFFF.CompareTo(y.LMPKNNDBFFF));
	}
}
