using System;
using System.Runtime.CompilerServices;
using Framework.Model;
using UnityEngine;

public sealed class BFGCODNAJDP : global::OPNHILNJIEI<DBFGHELJNNC>
{
	private bool HIIKPFLCGLO;

	private HKJCODMELDP GNBHJGCDPDF;

	private Vector3 BDLEMANEMFK;

	private bool KDGLKHAOJML;

	private bool HCKMLKPIMHO;

	private bool PKCNMBIFFJD;

	private void FHFOONFHJNI()
	{
		if (HIIKPFLCGLO && !HCKMLKPIMHO && !GFKBKBMMPCO.OPANPGNLFND.LMJMCAKBHAD && GFKBKBMMPCO.OPANPGNLFND.ICPENDHLJIM.GGEJODHACKI && GNBHJGCDPDF != null)
		{
			AnimatorStateInfo animatorStateInfo = LFPPIPOANDF.KANFNBPGIFB();
			string text = GNBHJGCDPDF.IDNLCMNEKCO();
			bool num = animatorStateInfo.IsName(text) && animatorStateInfo.normalizedTime > 0.9f && text != EGKLCIMIGDP.NCKJMBBKBOL.LOutWallUltraSkill.ToString() && text != EGKLCIMIGDP.NCKJMBBKBOL.ROutWallUltraSkill.ToString();
			bool flag = animatorStateInfo.IsName(EGKLCIMIGDP.NCKJMBBKBOL.UltraSkill_God.ToString()) && animatorStateInfo.normalizedTime > 0.9f;
			if (num || flag)
			{
				HCKMLKPIMHO = true;
				OGAHJJLDFAI.JILALONNJLE.ACPDBHOHOEF?.JAGENCAIHDA(OGAHJJLDFAI.JILALONNJLE.KHEOJPKDDPJ.IKWeightTransitionDuration);
			}
		}
	}

	protected override void HEDCNIKFCDC()
	{
		HIIKPFLCGLO = false;
		KDGLKHAOJML = false;
		HCKMLKPIMHO = false;
		PKCNMBIFFJD = false;
		BDLEMANEMFK = ((OGAHJJLDFAI.JILALONNJLE != null) ? OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF : Vector3.forward);
		DBFCEIALMJL(GFKBKBMMPCO.OPANPGNLFND);
		GNBHJGCDPDF = DFPLNKHHGFI(GFKBKBMMPCO.OPANPGNLFND);
		GFKBKBMMPCO.OPANPGNLFND.LDFLGEGOBLD.PHEDOGCMFHH();
	}

	private void KECAMAIPFKI(IPCJELAACNL IPGDKGJKDNO)
	{
		if (!KDGLKHAOJML && IPGDKGJKDNO.LNGBPCJJEHJ && IPGDKGJKDNO.ICPENDHLJIM.AJFMCPGENHO && OGAHJJLDFAI is GEDOJPFMCMG lHNLBNABPBD && OGAHJJLDFAI.JILALONNJLE != null)
		{
			CMIMKNOKCHM.DHAPMENFHNJ(IPGDKGJKDNO.LLECENAFMBE, IPGDKGJKDNO.ICPENDHLJIM, OGAHJJLDFAI.JILALONNJLE, lHNLBNABPBD);
			CMIMKNOKCHM.MPCMKMCEECO(OGAHJJLDFAI, IPGDKGJKDNO.LLECENAFMBE, IPGDKGJKDNO.ICPENDHLJIM, OGAHJJLDFAI.GPNEDNDNELJ);
			KDGLKHAOJML = true;
		}
	}

	private void DBFCEIALMJL(IPCJELAACNL IPGDKGJKDNO)
	{
		LFPPIPOANDF.HOFNHGOGACB("OnFight", IMBDBDFDNLH: true);
		Vector3 vector = IPGDKGJKDNO.LLECENAFMBE.JNJPFNCPPEP.BLHBGEOOKFB();
		Vector3 vector2 = OGAHJJLDFAI.JILALONNJLE.MPJKALMKEDE(PIMILFHPNJI.ChestNode).OPADFCOKLIM - vector;
		float y = vector2.y;
		vector2.y = 0f;
		float magnitude = vector2.magnitude;
		float iMBDBDFDNLH = Mathf.Atan(y / magnitude) * 57.29578f;
		LFPPIPOANDF.MGHDDJJGMBG("_AimDir_Ver", iMBDBDFDNLH);
	}

	public unsafe override void PGOBNPCMNHA()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and Obj
		//IL_0013->IL0013: Incompatible stack heights: 2 vs 0
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			short num = (short)/*Error near IL_0003: Stack underflow*/;
			/*OpCode not supported: DebugBreak*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ != num)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ == /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0010: Stack underflow*/) < Unsafe.As<@null, UIntPtr>(ref null))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			_ = 8;
			/*OpCode not supported: DebugBreak*/;
		}
		*(_003F*)(nint)/*Error near IL_0014: Stack underflow*/ = /*Error near IL_0014: Stack underflow*/;
		if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
		GNBHJGCDPDF?.KBIEPEIGKDF();
	}

	private void AOALJCOICFG()
	{
		if (LFPPIPOANDF.OIGOFJGGCIM())
		{
			AnimatorTransitionInfo animatorTransitionInfo = LFPPIPOANDF.BANHLIMPBEM();
			if (animatorTransitionInfo.IsUserName("Skill"))
			{
				Vector3 a = OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF;
				float normalizedTime = animatorTransitionInfo.normalizedTime;
				OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF = Vector3.Slerp(a, BDLEMANEMFK, normalizedTime);
			}
		}
	}

	protected unsafe override void CPBMNOHGBKN()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and Obj
		//IL_0013->IL0013: Incompatible stack heights: 2 vs 0
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			short num = (short)/*Error near IL_0003: Stack underflow*/;
			/*OpCode not supported: DebugBreak*/;
			if ((int)/*Error near IL_0006: Stack underflow*/ != num)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ == /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ > /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0010: Stack underflow*/) < Unsafe.As<@null, UIntPtr>(ref null))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			_ = 8;
			/*OpCode not supported: DebugBreak*/;
		}
		*(_003F*)(nint)/*Error near IL_0014: Stack underflow*/ = /*Error near IL_0014: Stack underflow*/;
		if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HPEMFOAJBLD()
	{
		IPCJELAACNL oPANPGNLFND = GFKBKBMMPCO.OPANPGNLFND;
		FBEBMCGNPJG fBEBMCGNPJG = oPANPGNLFND.LDFLGEGOBLD;
		if (fBEBMCGNPJG.NBBCEBBBOCP)
		{
			MHIOJJOMPLN();
			return;
		}
		if (!HIIKPFLCGLO)
		{
			if (!fBEBMCGNPJG.EMDFNCPPNFH)
			{
				return;
			}
			KECAMAIPFKI(oPANPGNLFND);
			oPANPGNLFND.ICPENDHLJIM.PADJHECFOCO(GNBHJGCDPDF);
			HIIKPFLCGLO = true;
		}
		if (fBEBMCGNPJG.GKIOBFHCBPH)
		{
			oPANPGNLFND.ICPENDHLJIM.FANBMNGPLKC();
			return;
		}
		oPANPGNLFND.ICPENDHLJIM.EKELMLFAEFL();
		GNBHJGCDPDF?.Update();
		FHFOONFHJNI();
		AOALJCOICFG();
		oPANPGNLFND.ICPENDHLJIM.Update(Time.deltaTime, Time.unscaledTime);
		if (oPANPGNLFND.ICPENDHLJIM.CHBHOPHEGHL)
		{
			MHIOJJOMPLN();
		}
	}

	private HKJCODMELDP DFPLNKHHGFI(IPCJELAACNL IPGDKGJKDNO)
	{
		ENCNFDNCNNN eNCNFDNCNNN = OGAHJJLDFAI.JILALONNJLE;
		if (eNCNFDNCNNN == null)
		{
			return null;
		}
		NKHLABCOKNA nKHLABCOKNA = IPGDKGJKDNO.LLECENAFMBE;
		Vector3 vector = eNCNFDNCNNN.BMPKMJAHGJB;
		if (IPGDKGJKDNO.ICPENDHLJIM.EIEELJCBMID == CJCAPLFODIM.FaceTargetFromGird && OGAHJJLDFAI.BHHDFGNPJGE != null)
		{
			vector = OGAHJJLDFAI.BHHDFGNPJGE.DNDDFBCEICN;
		}
		BDLEMANEMFK = nKHLABCOKNA.JNJPFNCPPEP.BLHBGEOOKFB() - vector;
		BDLEMANEMFK.y = 0f;
		if (BDLEMANEMFK.magnitude < 0.8f)
		{
			BDLEMANEMFK = eNCNFDNCNNN.KEDKDBNFCJF;
		}
		int iEGDPHANAFN = ((IPGDKGJKDNO.ICPENDHLJIM.IEGDPHANAFN == null || IPGDKGJKDNO.ICPENDHLJIM.IEGDPHANAFN.Count <= 0) ? 1 : IPGDKGJKDNO.ICPENDHLJIM.IEGDPHANAFN.get_Item(0));
		BCAIJOKJOAN bCAIJOKJOAN = GFKBKBMMPCO.BCAIJOKJOAN;
		bool dJHJGLKFJNF = bCAIJOKJOAN == BCAIJOKJOAN.kOutLeft || bCAIJOKJOAN == BCAIJOKJOAN.kOutRight;
		return new HKJCODMELDP(new HKJCODMELDP.PIOFOJOIFEB
		{
			JILALONNJLE = eNCNFDNCNNN,
			BCAIJOKJOAN = bCAIJOKJOAN,
			POKJCIPCKFO = IPGDKGJKDNO.ICPENDHLJIM.GGEJODHACKI,
			IEGDPHANAFN = iEGDPHANAFN,
			JDOPGAGHHKH = IPGDKGJKDNO.ICPENDHLJIM.JDOPGAGHHKH,
			DJHJGLKFJNF = dJHJGLKFJNF,
			KLHEPILPGDE = nKHLABCOKNA.JNJPFNCPPEP.OMJJNPEFEEO(OGAHJJLDFAI.BHHDFGNPJGE.GPNEDNDNELJ),
			KGNKCJJPFLB = BDLEMANEMFK,
			FEBPCKKCJFN = GFKBKBMMPCO.EAGDOBAAMHM,
			NFDLMEPOJMO = Array.Empty<long>(),
			NJKOCBDBFND = OGAHJJLDFAI.GPNEDNDNELJ,
			OHJKGHHMONE = (nKHLABCOKNA.AMIFEELGCLH != GPHJIJCPCJP.eRoll && !FKMFKJHEBJL.LAMGAPAFOLM(nKHLABCOKNA.FOJAPDMNOAP)),
			NAMLFGPIBPA = IPGDKGJKDNO.ICPENDHLJIM.NAMLFGPIBPA,
			FCHCMHMHPPJ = nKHLABCOKNA.FCHCMHMHPPJ,
			PHGHEEJELJL = OGAHJJLDFAI.GLIOILHONEK
		});
	}

	private void OPDMOLFCEBK()
	{
		if (HIIKPFLCGLO && !PKCNMBIFFJD && !GFKBKBMMPCO.OPANPGNLFND.LMJMCAKBHAD)
		{
			if (GFKBKBMMPCO.OPANPGNLFND.ICPENDHLJIM.GGEJODHACKI && !HCKMLKPIMHO)
			{
				HCKMLKPIMHO = true;
				OGAHJJLDFAI.JILALONNJLE.ACPDBHOHOEF?.JAGENCAIHDA(OGAHJJLDFAI.JILALONNJLE.KHEOJPKDDPJ.IKWeightTransitionDuration);
			}
			CMIMKNOKCHM.FMIDNPPCOEE(OGAHJJLDFAI, GFKBKBMMPCO.OPANPGNLFND.ICPENDHLJIM, OGAHJJLDFAI.GPNEDNDNELJ, (BOJFGPGNBNC model) =>
			{
				float iKWeightTransitionDuration = model.KHEOJPKDDPJ.IKWeightTransitionDuration;
				model.ACPDBHOHOEF?.JAGENCAIHDA(iKWeightTransitionDuration);
				((GameObject)model.JLJJLHALGAD).GetComponent<AxisRotateIK>()?.JAGENCAIHDA(iKWeightTransitionDuration);
			});
			PKCNMBIFFJD = true;
		}
	}
}
