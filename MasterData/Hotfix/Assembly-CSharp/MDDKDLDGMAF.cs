using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class MDDKDLDGMAF
{
	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(5u, KHFOLKKKOBI);
		Singleton<MessageSystemEx>.Instance.AddListener(101091u, JFIOILFDFNN);
		Singleton<MessageSystemEx>.Instance.AddListener(101092u, HOHPKMPEHGI);
		Singleton<MessageSystemEx>.Instance.AddListener(17u, HGBMJNFABGF);
	}

	private void KHFOLKKKOBI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101035u, IHIJNGMLPPK.PGLIFEADPLM, IHIJNGMLPPK.NGKDJOAJPGD);
	}

	private void HGBMJNFABGF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HCMEGELGGDA hCMEGELGGDA = IHIJNGMLPPK.PGLIFEADPLM as HCMEGELGGDA;
		FGGLNBCJEKL fGGLNBCJEKL = Singleton<OGNDAJIEOHA>.Instance.NBIBKCPKFHF<FGGLNBCJEKL>();
		if (fGGLNBCJEKL != null && fGGLNBCJEKL.JCAIGNJFKBG != null && hCMEGELGGDA is MJDGGFCLNLM)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101035u, hCMEGELGGDA.GPNEDNDNELJ, new FIOKIIDPEKG(hCMEGELGGDA.NKANNPFMAFO));
		}
	}

	private void HOHPKMPEHGI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NMCPDIPBJFD nMCPDIPBJFD = (NMCPDIPBJFD)IHIJNGMLPPK.PGLIFEADPLM;
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(nMCPDIPBJFD.NNABKFKCLGO);
		if (hCMEGELGGDA != null)
		{
			if (!hCMEGELGGDA.JMPMDLNJKKJ())
			{
				Debug.LogWarning($"Heal跳字被阻挡 原因是角色 {hCMEGELGGDA.GPNEDNDNELJ} 被隐藏");
				return;
			}
			if (nMCPDIPBJFD.ONDEJCJNEJL)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101035u, nMCPDIPBJFD.NNABKFKCLGO, new NAOADOAELOM(nMCPDIPBJFD.NNABKFKCLGO, hCMEGELGGDA.NKANNPFMAFO, (int)nMCPDIPBJFD.DNKINNAGKKE, nMCPDIPBJFD.KEHIBFEAHNA, nMCPDIPBJFD.LFEDGMHCEJM));
				return;
			}
			ILFNDHOCCMF content = new ILFNDHOCCMF(nMCPDIPBJFD.NNABKFKCLGO, nMCPDIPBJFD.GFOOCHEGJGC, hCMEGELGGDA.NKANNPFMAFO, (int)nMCPDIPBJFD.GLJALHMCHHP, nMCPDIPBJFD.KEHIBFEAHNA, nMCPDIPBJFD.LFEDGMHCEJM);
			Singleton<MessageSystemEx>.Instance.SendMessage(101035u, nMCPDIPBJFD.NNABKFKCLGO, content);
		}
	}

	public void BCFPBHNMAOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(5u, KHFOLKKKOBI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101091u, JFIOILFDFNN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101092u, HOHPKMPEHGI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(17u, HGBMJNFABGF);
	}

	private void JFIOILFDFNN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DCMHJHEFLHK dCMHJHEFLHK = (DCMHJHEFLHK)IHIJNGMLPPK.PGLIFEADPLM;
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(dCMHJHEFLHK.NNABKFKCLGO);
		if (gEDOJPFMCMG != null)
		{
			if (!gEDOJPFMCMG.JMPMDLNJKKJ())
			{
				Debug.LogWarning($"Damage跳字被阻挡 原因是角色 {gEDOJPFMCMG.GPNEDNDNELJ} 被隐藏");
				return;
			}
			if (dCMHJHEFLHK.ONDEJCJNEJL)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101035u, dCMHJHEFLHK.NNABKFKCLGO, new OJPEHCOGHBB(dCMHJHEFLHK.NNABKFKCLGO, gEDOJPFMCMG.NKANNPFMAFO, dCMHJHEFLHK.KEHIBFEAHNA, dCMHJHEFLHK.LCGJNNIJAIP, (int)dCMHJHEFLHK.KHCPNIKBHAL, dCMHJHEFLHK.PNJBKICKDLH, dCMHJHEFLHK.DPILJOAINDL, dCMHJHEFLHK.GELINCIAEHE, dCMHJHEFLHK.JHBIEEJNNOI));
				return;
			}
			NELHEHHKMCH content = new NELHEHHKMCH(dCMHJHEFLHK.NNABKFKCLGO, dCMHJHEFLHK.GFOOCHEGJGC, gEDOJPFMCMG.NKANNPFMAFO, dCMHJHEFLHK.KEHIBFEAHNA, dCMHJHEFLHK.LCGJNNIJAIP, (int)dCMHJHEFLHK.KHCPNIKBHAL, dCMHJHEFLHK.PNJBKICKDLH, dCMHJHEFLHK.DPILJOAINDL, dCMHJHEFLHK.GELINCIAEHE, dCMHJHEFLHK.JHBIEEJNNOI);
			Singleton<MessageSystemEx>.Instance.SendMessage(101035u, dCMHJHEFLHK.NNABKFKCLGO, content);
		}
	}

	public MDDKDLDGMAF()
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
