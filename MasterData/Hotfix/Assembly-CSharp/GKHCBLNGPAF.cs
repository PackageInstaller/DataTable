using GF2.FixedMath;

public sealed class GKHCBLNGPAF : PFOHOGPEOAD
{
	public GKHCBLNGPAF(EECGILIAIAN FBDAJJHBKAD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (-78 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void PGOBNPCMNHA()
	{
		OJMGDPAPKNL?.BMIHLKDEJDB();
	}

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		EECGILIAIAN oJMGDPAPKNL = OJMGDPAPKNL;
		if (oJMGDPAPKNL != null && AJDMEJFJFGD.OCKEEMGEBEL(JDNMKPCKAOB, oJMGDPAPKNL, out var IEELGIJIDAL))
		{
			fixV3 fixV4 = IEELGIJIDAL.BMPKMJAHGJB;
			fix64 jNMGEKPDOCF = fixV3.CBMMNJHIOLH(fixV4, oJMGDPAPKNL.BMPKMJAHGJB);
			if (fix64.FNCJFNAMCBH(oJMGDPAPKNL.KBFDMDANLKF, jNMGEKPDOCF))
			{
				oJMGDPAPKNL.NDNNLKKPBPP();
			}
			else if (fix64.EADCAHOAADH(oJMGDPAPKNL.BALBOPDPDHC, jNMGEKPDOCF))
			{
				oJMGDPAPKNL.BMIHLKDEJDB();
				if (IEELGIJIDAL.FLLNDMIMMII)
				{
					oJMGDPAPKNL.KAHOPLOEHCI(IEELGIJIDAL.EAAJCAGDKEI, fixV4, fix64.MEKONCAOKFG(2));
					return KJDPLLNIBGE.SUCC;
				}
				fixV3 fixV5 = fixV3.LIPKFHHPDOF(oJMGDPAPKNL.BMPKMJAHGJB, fixV4);
				fixV5.y = fix64.Zero;
				fixV3 gJJFBIJAIKD = (fix64.GJFPPBMKEJA(fixV5.magnitude, fix64.MEKONCAOKFG(0.01f)) ? fixV4 : fixV3.PFGINIDOEPH(fixV4, fixV3.EPKDOJLJKKD(fixV5.normalized, fix64.MEKONCAOKFG(2))));
				if (oJMGDPAPKNL.JBFJDGEMACG(gJJFBIJAIKD, out var PLDNADKNAIA))
				{
					oJMGDPAPKNL.HCDHNKEKEDC(PLDNADKNAIA);
				}
				else
				{
					oJMGDPAPKNL.HCDHNKEKEDC(fixV4);
				}
			}
			else
			{
				oJMGDPAPKNL.NDNNLKKPBPP();
			}
		}
		return KJDPLLNIBGE.SUCC;
	}
}
