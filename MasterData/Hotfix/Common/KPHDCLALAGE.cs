using GF2.Battle.Meta;
using Google.Protobuf;

internal class KPHDCLALAGE : NFGOOAODNAJ, AGJJAJMOEEO, ADBLGNPIBCJ
{
	public override IMessage BLCBNGJBFCE()
	{
		/*Error: Read out of bounds.*/;
	}

	public BCCNJBJBIJG KJMLLNHIAJK(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new BCCNJBJBIJG
		{
			NDLNINNCHLP = KHJCIBEEPCJ(MLJAAIOBKGA)
		};
	}

	public KPHDCLALAGE()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)checked((ushort)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected void KDDHKNKGMEJ(in BCCNJBJBIJG KGIOAJJHPDF, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in KGIOAJJHPDF.NDLNINNCHLP, MLJAAIOBKGA);
	}

	public KPHDCLALAGE(EBNHJBHANAG EDLHCDFGJPN)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ == -117)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, KJMLLNHIAJK(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public void GNDBBDNDKLJ(COGIONIMADL DDFOOBHCPNI)
	{
		DDFOOBHCPNI.DGHIFOILNPO.AddRange(PMJIPDNODEG);
		PMJIPDNODEG.Clear();
		LGIPOMLLPNJ.EPMGGJIIBHF.NJKDEGHNFEJ(DDFOOBHCPNI);
	}

	public override void BDECGJIMBEJ(bool BBFPEDOOKGC = false)
	{
		if (JIDABMNBOIK.Count <= 0)
		{
			return;
		}
		PMJIPDNODEG.Clear();
		for (int i = 0; i < JIDABMNBOIK.Count; i++)
		{
			FBPDJGFLKBI fBPDJGFLKBI = JIDABMNBOIK.get_Item(i);
			if (OPGCMDDNGDC.INAMDLONNFF(PMJIPDNODEG, fBPDJGFLKBI))
			{
				continue;
			}
			switch (fBPDJGFLKBI.DPJMKGPJAKO)
			{
			case FOFIHBIOCMH.DirecterEvent:
			{
				FHOPIACNAFO fHOPIACNAFO = (FHOPIACNAFO)fBPDJGFLKBI;
				COGIONIMADL jEDFHGIPNAN = fHOPIACNAFO.JEDFHGIPNAN;
				fHOPIACNAFO.JEDFHGIPNAN = null;
				GNDBBDNDKLJ(jEDFHGIPNAN);
				break;
			}
			case FOFIHBIOCMH.Skill_Flag:
			{
				HIGBOIFKNBD hIGBOIFKNBD = (HIGBOIFKNBD)fBPDJGFLKBI;
				if (hIGBOIFKNBD.MJLOJFKOEED == HIGBOIFKNBD.IFEEHDMMGPE.SkillBefore_Begin)
				{
					KABLJCCACFP.Clear();
					i = OPGCMDDNGDC.OBEPFPCCOPN(this, i, out var DAPABOGOEPI);
					if (DAPABOGOEPI == null || !DAPABOGOEPI.FFLPOHGNOJL)
					{
						FMFLAGPJGJK();
						break;
					}
					COGIONIMADL cOGIONIMADL = OPGCMDDNGDC.FDEDHGBBMEJ<COGIONIMADL>();
					OEHOEIKKKMH oEHOEIKKKMH = (cOGIONIMADL.CMGGLHPABHK = OPGCMDDNGDC.FDEDHGBBMEJ<OEHOEIKKKMH>());
					oEHOEIKKKMH.GGCNAAFDMME = Unique.MEKONCAOKFG(hIGBOIFKNBD.NJKOCBDBFND);
					oEHOEIKKKMH.PIHCOFLJBDH = (int)hIGBOIFKNBD.ABMEBBLJBCA;
					oEHOEIKKKMH.IMEHFOJFKKB = DAPABOGOEPI;
					cOGIONIMADL.BNFMIPDHKBK = hIGBOIFKNBD.OKDJILPKGKL;
					GNDBBDNDKLJ(cOGIONIMADL);
					FMFLAGPJGJK();
				}
				break;
			}
			default:
				NKPCJIMOOLG.HCACLDKOOCC($"未能正确处理的Msg:{fBPDJGFLKBI.DPJMKGPJAKO}");
				break;
			}
		}
		if (PMJIPDNODEG.Count > 0)
		{
			COGIONIMADL cOGIONIMADL2 = OPGCMDDNGDC.FDEDHGBBMEJ<COGIONIMADL>();
			cOGIONIMADL2.HMFHPGBIONJ = OPGCMDDNGDC.FDEDHGBBMEJ<JAGOCPPCGHH>();
			cOGIONIMADL2.BNFMIPDHKBK = LGIPOMLLPNJ.APKALADMIMI.IOPMDMKCJOD.OKDJILPKGKL;
			GNDBBDNDKLJ(cOGIONIMADL2);
		}
		LGIPOMLLPNJ.EPMGGJIIBHF.PADJHECFOCO(BBFPEDOOKGC);
		DMPGCNHOOGN();
	}

	private void FMFLAGPJGJK()
	{
		if (KABLJCCACFP.Count <= 0)
		{
			return;
		}
		foreach (COGIONIMADL item in KABLJCCACFP)
		{
			GNDBBDNDKLJ(item);
		}
		KABLJCCACFP.Clear();
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ == -120)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<BCCNJBJBIJG>(ICHKEFEMKFB), MLJAAIOBKGA);
	}
}
