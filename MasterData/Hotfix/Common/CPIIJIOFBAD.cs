using System;
using System.Runtime.CompilerServices;

internal abstract class CPIIJIOFBAD : MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
{
	public enum LOBAGCEGNPP
	{
		OnBefore,
		OnExecute,
		OnAfter,
		OnFinish
	}

	protected JHIPCCLDIPC MLIILGAIONG;

	[CompilerGenerated]
	private bool JCJECDHKKEE__BackingField;

	[CompilerGenerated]
	private LOBAGCEGNPP MJONLMIOLMB__BackingField;

	private bool HIHMJFGMGLJ;

	public bool EJAOJFFKCMA;

	protected INNEPKDCCGK PEIMNEINELE;

	public bool DAPAHAIKKIH
	{
		[CompilerGenerated]
		get
		{
			return JCJECDHKKEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCJECDHKKEE__BackingField = value;
		}
	}

	public LOBAGCEGNPP JOFKANPGNHN
	{
		[CompilerGenerated]
		get
		{
			return MJONLMIOLMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MJONLMIOLMB__BackingField = value;
		}
	}

	public INNEPKDCCGK IMGJCKONECM => PEIMNEINELE;

	public virtual Type EAAAGOGGHNG()
	{
		return GetType();
	}

	public virtual void FFIDFLAAFHN()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void DGFCIHCNDKP()
	{
		MLIILGAIONG.LLFPMFNNBDF.JCPFBGLPIPG(this);
	}

	protected virtual void PICGGALIAHN()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void EINGCHBDPBP()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<OOLEAKJDHNL>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void GGMDPHLNJHN()
	{
		DGFCIHCNDKP();
	}

	protected void KDDHKNKGMEJ(in OOLEAKJDHNL IIGBGIIOMLP, EEOOCJKKFLF MLJAAIOBKGA)
	{
		MLIILGAIONG = MLJAAIOBKGA.DIIELFEDCEA<JHIPCCLDIPC>(IIGBGIIOMLP.MLIILGAIONG);
		DAPAHAIKKIH = IIGBGIIOMLP.DAPAHAIKKIH;
		JOFKANPGNHN = (LOBAGCEGNPP)IIGBGIIOMLP.JOFKANPGNHN;
		HIHMJFGMGLJ = IIGBGIIOMLP.HIHMJFGMGLJ;
		EJAOJFFKCMA = IIGBGIIOMLP.EJAOJFFKCMA;
		PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(IIGBGIIOMLP.PEIMNEINELE);
	}

	private void FHHCFKKGLNE(string POIMLONDDND)
	{
		if (this == null || (!(this is EAJEFCADBGJ) && !(this is EJCMFMBDAFM) && !(this is KCBJIGJALOC)))
		{
			string text = PEGMNNNIFLG();
			if (string.IsNullOrEmpty(text))
			{
				NKPCJIMOOLG.GNFCOGGNDKE($"StageIdx:{MLIILGAIONG.APKALADMIMI.IOPMDMKCJOD.OKDJILPKGKL} [BattleCommand] {GetType().Name}  {POIMLONDDND}");
				return;
			}
			NKPCJIMOOLG.GNFCOGGNDKE($"StageIdx:{MLIILGAIONG.APKALADMIMI.IOPMDMKCJOD.OKDJILPKGKL} [BattleCommand] {GetType().Name} {POIMLONDDND}  {text}");
		}
	}

	public unsafe virtual string PEGMNNNIFLG()
	{
		_ = *(double*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public virtual bool JLLNDKCPGDC()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	protected virtual void MBPBPAEKNDL()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public OOLEAKJDHNL PMHKDLBKCCE(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new OOLEAKJDHNL
		{
			MLIILGAIONG = MLJAAIOBKGA.DCNPFJFDNCK(MLIILGAIONG),
			DAPAHAIKKIH = DAPAHAIKKIH,
			JOFKANPGNHN = (int)JOFKANPGNHN,
			HIHMJFGMGLJ = HIHMJFGMGLJ,
			EJAOJFFKCMA = EJAOJFFKCMA,
			PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE)
		};
	}

	public virtual void IIODICFOGAD(MOGOBNBKANE CKIABKIPBBL)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void Clear()
	{
		MLIILGAIONG = null;
		HIHMJFGMGLJ = false;
		PEIMNEINELE = null;
		DAPAHAIKKIH = false;
		JOFKANPGNHN = LOBAGCEGNPP.OnBefore;
		EJAOJFFKCMA = false;
	}

	public virtual void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC)
	{
		DAPAHAIKKIH = false;
		JOFKANPGNHN = LOBAGCEGNPP.OnBefore;
		PEIMNEINELE = LBAGFFMFJLC;
		MLIILGAIONG = LBAGFFMFJLC.EDAKGPGPHHA as JHIPCCLDIPC;
		HIHMJFGMGLJ = false;
		EJAOJFFKCMA = false;
	}

	protected virtual void HKHGHMMEJDE()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public abstract void NALMLFBHNBK();

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, PMHKDLBKCCE(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public void KHMECGPMGIE()
	{
		if (JLLNDKCPGDC())
		{
			MBPBPAEKNDL();
		}
		else
		{
			OOOCNMJACCF();
		}
		JOFKANPGNHN++;
	}

	protected virtual void JMAFJODCKPD()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void IBFNLPOKECA()
	{
		if (JLLNDKCPGDC())
		{
			if (HIHMJFGMGLJ)
			{
				FHHCFKKGLNE("Execute");
			}
			NFFBAGPNLOF nFFBAGPNLOF = MLIILGAIONG.CHOJENMFDCM;
			if (nFFBAGPNLOF == NFFBAGPNLOF.Restore)
			{
				GGMDPHLNJHN();
			}
			else
			{
				DGFCIHCNDKP();
			}
			DAPAHAIKKIH = true;
		}
		else
		{
			if (HIHMJFGMGLJ)
			{
				FHHCFKKGLNE("Can't Execute");
			}
			JMAFJODCKPD();
		}
		JOFKANPGNHN++;
	}

	public CPIIJIOFBAD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public void GBCPEPBFPKM()
	{
		if (JLLNDKCPGDC())
		{
			HKHGHMMEJDE();
		}
		else
		{
			PICGGALIAHN();
		}
		JOFKANPGNHN++;
	}

	public virtual void BFJGNCPCCGM()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.OHBIFCKAMBO(MLIILGAIONG);
		MLIILGAIONG = null;
		DAPAHAIKKIH = false;
		JOFKANPGNHN = LOBAGCEGNPP.OnBefore;
		HIHMJFGMGLJ = false;
		EJAOJFFKCMA = false;
		PEIMNEINELE = null;
	}

	protected virtual void OOOCNMJACCF()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
