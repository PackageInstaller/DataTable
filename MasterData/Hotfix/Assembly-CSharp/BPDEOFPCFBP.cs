using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public abstract class BPDEOFPCFBP : KMBHCBGEHHO
{
	protected APGPNMKLKHB DBCBOILGDLI;

	protected BCAIJOKJOAN DOFLPEKGPAH;

	protected PlayableDirector EFNDAKEGJKM;

	private SkillVirtualCameraAgent EBDEMDMMCBO;

	protected bool JNOCIHPGCFD;

	private float DNDEEMEMPLJ;

	private Vector3 ANFLFJOIKMM;

	private bool KJCGPOIFECE;

	private Vector3 GKNFCFLDIGK;

	private Vector3 FCIGMJKGOIF;

	protected bool GPPEAKFEKBB;

	private PJBHFIBBAGC FNJACEPLPOH;

	private List<long> KHHIIPMGPDF = new List<long>();

	private bool LGBFONBAFJA;

	private Camera.GateFitMode ONFOENHPHAL;

	protected override bool NGEJGKENPEA
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override bool OFBPCIJCCGC => GOKCGCDKNEI == BBBBFBEABIE.God;

	protected override void KKKPJAHDADK()
	{
		//IL_0010: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: starg 212 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000b: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0012: Stack underflow*/ != (nint)19)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ <= /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001e: Stack underflow*/ == /*Error near IL_001e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001e: Unknown opcode: 0x77*/;
		}
		_ = 5;
		/*Error near IL_0022: starg 214 (out-of-bounds)*/;
		if (/*Error near IL_0026: Stack underflow*/ >= /*Error near IL_0026: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void EJJEANEGLFD(APGPNMKLKHB DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.MOOCPNCFOND != 0 && HPAFCLOADNP is HCMEGELGGDA hCMEGELGGDA)
		{
			CNCNIMPHOAM.GBEAMJMIDGG(EEHCHIFFHAA);
			KKKHLGEPPEJ oOEOKCLOBGC = ((CBIJMMCFJHF == null || !(CBIJMMCFJHF is HCMEGELGGDA hCMEGELGGDA2)) ? KKKHLGEPPEJ.Stand : hCMEGELGGDA2.JJFJOECBHPM);
			bool gHEKAGPMNAE = Vector3.Angle(Vector3.ProjectOnPlane(DJBLFJKCJLB - HPAFCLOADNP.AEMIODFJKKJ.BMPKMJAHGJB, Vector3.up), DJBLFJKCJLB - HPAFCLOADNP.AEMIODFJKKJ.BMPKMJAHGJB) > (float)LKPKEOCIFAI.CAHFMCNKGKL.FJMGJBGJMOF;
			BFLDDELJFPN cHLOOJCBMLD = new BFLDDELJFPN
			{
				LBAGFFMFJLC = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM,
				NDAJIJLLPDN = HPAFCLOADNP.BHHDFGNPJGE,
				MHFFPNFFNCH = hCMEGELGGDA.JJFJOECBHPM,
				KBDLEIHBHMF = HPAFCLOADNP.HCPKAHOHHNO,
				LKALAAJENMF = EEHCHIFFHAA,
				IEELGIJIDAL = ((CBIJMMCFJHF == null) ? Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HENIFNGPLIL(DJBLFJKCJLB) : CBIJMMCFJHF.BHHDFGNPJGE),
				OOEOKCLOBGC = oOEOKCLOBGC,
				NCBMNAPEMPA = HPAFCLOADNP,
				MADLLECGCEL = GPPEAKFEKBB,
				GHEKAGPMNAE = gHEKAGPMNAE
			};
			if (OOHBFOJPOMD(cHLOOJCBMLD))
			{
				DMLAAAJAFLL = HOMJKCMHFCE.PHJGHEGGGIH(DMLAAAJAFLL.MOOCPNCFOND);
			}
		}
		bool flag = DMLAAAJAFLL.PAPJDGEPNMB == 20;
		if (flag || DOOKJHKEONF.ECACABAAFDJ)
		{
			int kLJHBFBJJOE = (flag ? 3 : 0);
			string lPDEJPJJGNE = DMLAAAJAFLL.JOKHGFMKLHL[0];
			CFKGNJFCCFB(MKJAGHBNNEC(lPDEJPJJGNE, kLJHBFBJJOE));
			if (flag)
			{
				EBDEMDMMCBO = HPNEGFGKGCA.GetComponentInChildren<SkillVirtualCameraAgent>();
				bool dOPNDNCHIAB = NGEJGKENPEA;
				if (EBDEMDMMCBO != null)
				{
					FHCBHIKEEMO(EBDEMDMMCBO);
					dOPNDNCHIAB = EBDEMDMMCBO.cameraSpaceConstraints;
				}
				CMNKFLHOKFK(dOPNDNCHIAB);
			}
			else
			{
				Debug.LogError($"CameraData id = {DMLAAAJAFLL.IHCHOJFOAAJ} 配置了一个预期外技能镜头类型{DMLAAAJAFLL.PAPJDGEPNMB}，请检查配置是否正确！");
			}
		}
		if (DOOKJHKEONF.ECACABAAFDJ && GOKCGCDKNEI == BBBBFBEABIE.TPS)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: true, HPAFCLOADNP as HCMEGELGGDA);
		}
	}

	private bool KFELAEDADIH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		int mKLGCENPBKL = (int)((float)(LCHDHKPOFMB as DNJBEJGCEKM).JOKJKBCBJAG("Duration") / EBCJIPKAPGO.HLBOKFABCKD());
		CLGFHNMEGBK(mKLGCENPBKL);
		return true;
	}

	private bool CIFIBFPGDAI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		GEDOJPFMCMG gEDOJPFMCMG = ((DNJBEJGCEKM)KADMGCKFHND).JOKJKBCBJAG("SkillAttacker") as GEDOJPFMCMG;
		if (KHHIIPMGPDF.Contains(gEDOJPFMCMG.GPNEDNDNELJ))
		{
			KHHIIPMGPDF.Remove(gEDOJPFMCMG.GPNEDNDNELJ);
			return true;
		}
		if (FNJACEPLPOH != null)
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableCameraLog);
			return true;
		}
		ALFBEKMJHKK(KADMGCKFHND);
		return true;
	}

	protected abstract void KJCEGIBJODD(Vector3 BDBHDMGKBIC, Vector3 AFEANGCIHIP, float MKLGCENPBKL);

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
	}

	private bool AKHPEJCILNB(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		int num = (int)dNJBEJGCEKM.PGLIFEADPLM;
		LKPKEOCIFAI.HCHDPELNDEK.GetDataById(num);
		if ((bool)dNJBEJGCEKM.JOKJKBCBJAG("WatchEnemy"))
		{
			MKOIOAEECMH mKOIOAEECMH = ((dNJBEJGCEKM.JOKJKBCBJAG("BornPerformance") is FHIDFFIPLAC fHIDFFIPLAC) ? ((MKOIOAEECMH)fHIDFFIPLAC.PEHPKKFOKGN) : MKOIOAEECMH.kNone);
			Vector3 iFGBNJHLALG = (Vector3)dNJBEJGCEKM.NGKDJOAJPGD;
			switch (mKOIOAEECMH)
			{
			case MKOIOAEECMH.kNone:
				BJBDBCAIEIH(new MLOFHDJOLMI(iFGBNJHLALG, MPMAPCFLIBO.BMPKMJAHGJB, JHBBPNBNKPH: false, OGAHJJLDFAI.MOAJPNJBOCC == BBBBFBEABIE.TPS));
				break;
			case MKOIOAEECMH.kNoeffect:
				BJBDBCAIEIH(new MLOFHDJOLMI(iFGBNJHLALG, MPMAPCFLIBO.BMPKMJAHGJB, JHBBPNBNKPH: false, OGAHJJLDFAI.MOAJPNJBOCC == BBBBFBEABIE.TPS));
				break;
			case MKOIOAEECMH.kAirborne:
				BJBDBCAIEIH(new MLOFHDJOLMI(iFGBNJHLALG, MPMAPCFLIBO.BMPKMJAHGJB, JHBBPNBNKPH: false, OGAHJJLDFAI.MOAJPNJBOCC == BBBBFBEABIE.TPS));
				break;
			case MKOIOAEECMH.kRun:
			{
				long[] array = (long[])dNJBEJGCEKM.JOKJKBCBJAG("RoleIDs");
				Vector3[] array2 = dNJBEJGCEKM.JOKJKBCBJAG("BornPoints") as Vector3[];
				List<HCMEGELGGDA> list = new List<HCMEGELGGDA>(array.Length);
				int num2 = 0;
				Vector3 vector = Vector3.zero;
				float num3 = (float)LKPKEOCIFAI.CAHFMCNKGKL.HNDPCIJJDFC * 1.8f;
				long[] array3 = array;
				foreach (long bJHIGAPDGBP in array3)
				{
					if (num2 <= 0 || !((array2[num2] - vector).magnitude > num3))
					{
						HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(bJHIGAPDGBP);
						if (hCMEGELGGDA != null)
						{
							list.Add(hCMEGELGGDA);
							vector = array2[num2];
							num2++;
						}
					}
				}
				ICBOKIJCIAD(list);
				break;
			}
			}
		}
		return true;
	}

	protected void HOLGFBPDHMM(Vector3 HIBJHKBGELE)
	{
		ANFLFJOIKMM = HIBJHKBGELE;
		JNOCIHPGCFD = true;
		DNDEEMEMPLJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.OEBGPMJPIKI;
	}

	protected void IBKDIDFBOLH(bool IMBDBDFDNLH)
	{
		if (MPMAPCFLIBO != null && MPMAPCFLIBO.BIMLIPCAPBJ != null)
		{
			PositionConstraint component = MPMAPCFLIBO.BIMLIPCAPBJ.GetComponent<PositionConstraint>();
			if (component != null)
			{
				component.enabled = IMBDBDFDNLH;
			}
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		FFFGAJGEOLP.GIHKAGKCKEL.INKLLJLDMCA = true;
		FNJACEPLPOH = null;
		DNJBEJGCEKM dNJBEJGCEKM = (DNJBEJGCEKM)LCHDHKPOFMB;
		MPCNKJNKGOL(dNJBEJGCEKM);
		GPPEAKFEKBB = (bool)dNJBEJGCEKM.JOKJKBCBJAG("ForceCompatibleMode");
		DBCBOILGDLI = (APGPNMKLKHB)dNJBEJGCEKM.JOKJKBCBJAG("SkillCameraData");
		DOFLPEKGPAH = (BCAIJOKJOAN)dNJBEJGCEKM.JOKJKBCBJAG("SkillOutCoverState");
		List<long> list = dNJBEJGCEKM.JOKJKBCBJAG("SkillCameraBatch") as List<long>;
		KHHIIPMGPDF.Clear();
		if (list != null)
		{
			KHHIIPMGPDF.AddRange(list);
		}
		EJJEANEGLFD(DBCBOILGDLI);
		if (HPNEGFGKGCA != null)
		{
			CameraShootHelper component = HPNEGFGKGCA.GetComponent<CameraShootHelper>();
			if (component != null)
			{
				component.isSameHeight = HPAFCLOADNP.BHHDFGNPJGE.HIIPEIBDAAI(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HENIFNGPLIL(DJBLFJKCJLB));
				component.outCoverState = DOFLPEKGPAH;
				component.MPCNKJNKGOL();
			}
		}
		BONBMBNGIGH(OFBPCIJCCGC);
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		bool dOPNDNCHIAB = false;
		if (EBDEMDMMCBO != null)
		{
			dOPNDNCHIAB = EBDEMDMMCBO.cameraSpaceConstraints;
		}
		CMNKFLHOKFK(dOPNDNCHIAB);
		IBKDIDFBOLH(GOKCGCDKNEI == BBBBFBEABIE.TPS);
	}

	public override void BMPPMCJCGEL()
	{
		if (!DOOKJHKEONF.ECACABAAFDJ || (!(INEKKKBCCKI.LHGGJCBBHBA is JEDDCELOEPH.CLFPKNOMCEK { GOKCGCDKNEI: not BBBBFBEABIE.God }) && OGAHJJLDFAI.MFKCCCJIMFF.IsBlending) || CBIJMMCFJHF == null || CBIJMMCFJHF.AEMIODFJKKJ == null || !(CBIJMMCFJHF.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC))
		{
			return;
		}
		PNKNHPBGGFG pNKNHPBGGFG = bOJFGPGNBNC.MPJKALMKEDE(PIMILFHPNJI.NameplateNode);
		if (HPAFCLOADNP == null || HPAFCLOADNP.AEMIODFJKKJ == null || !(HPAFCLOADNP.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC2))
		{
			return;
		}
		PNKNHPBGGFG pNKNHPBGGFG2 = bOJFGPGNBNC2.MPJKALMKEDE(PIMILFHPNJI.ChestNode);
		if (DBCBOILGDLI.PAPJDGEPNMB != 20)
		{
			return;
		}
		if (GOKCGCDKNEI == BBBBFBEABIE.TPS)
		{
			if (pNKNHPBGGFG != null)
			{
				IMHBIDPMKNF(true, false, new FDJALNLHPJL(AIMBMNHBDAE.transform.position, pNKNHPBGGFG.OPADFCOKLIM, KBEBLHEANKM.GKFGONPJJND()));
			}
			if (pNKNHPBGGFG2 != null)
			{
				IMHBIDPMKNF(true, false, new FDJALNLHPJL(AIMBMNHBDAE.transform.position, pNKNHPBGGFG2.OPADFCOKLIM, KBEBLHEANKM.KEJONMBAMFM()));
			}
		}
		else if (pNKNHPBGGFG != null)
		{
			IMHBIDPMKNF(true, false, new FDJALNLHPJL(AIMBMNHBDAE.transform.position, pNKNHPBGGFG.OPADFCOKLIM, KBEBLHEANKM.KEJONMBAMFM()));
		}
	}

	protected abstract void ONIOCHBDGJL(Vector3 OPADFCOKLIM);

	private bool LNCFPOICPIB(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		GEDOJPFMCMG gEDOJPFMCMG = (KADMGCKFHND as DNJBEJGCEKM).PGLIFEADPLM as GEDOJPFMCMG;
		if (HPAFCLOADNP == gEDOJPFMCMG)
		{
			ONIOCHBDGJL(gEDOJPFMCMG.AEMIODFJKKJ.BMPKMJAHGJB);
		}
		return true;
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (EFNDAKEGJKM != null && DOOKJHKEONF.ECACABAAFDJ && FNJACEPLPOH != null && !FNJACEPLPOH.Update())
		{
			FNJACEPLPOH = null;
		}
		NHJMCHLENFO();
	}

	private void NHJMCHLENFO()
	{
		if (JNOCIHPGCFD)
		{
			DNDEEMEMPLJ -= Time.deltaTime;
			if (DNDEEMEMPLJ <= 0f)
			{
				OCNHCBKIDNK();
				ONIOCHBDGJL(ANFLFJOIKMM);
			}
		}
	}

	protected abstract void CLGFHNMEGBK(int MKLGCENPBKL);

	protected abstract void BJBDBCAIEIH(MLOFHDJOLMI NMICOJODFHM);

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
	{
		OCNHCBKIDNK();
		if (EFNDAKEGJKM != null && KJCGPOIFECE && DOOKJHKEONF.ECACABAAFDJ)
		{
			OGAHJJLDFAI.OHCMACLEIAB(ECACABAAFDJ: false, 0f);
		}
		if (DOOKJHKEONF.ECACABAAFDJ && GOKCGCDKNEI == BBBBFBEABIE.TPS)
		{
			HNGGOIIHFAG(NMBFAHLNFFF: false, HPAFCLOADNP as HCMEGELGGDA);
		}
		if (PPDCFMMNJGJ != null)
		{
			IBKDIDFBOLH(IMBDBDFDNLH: false);
		}
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		FFFGAJGEOLP.GIHKAGKCKEL.INKLLJLDMCA = false;
		FNJACEPLPOH = null;
	}

	private bool NIFOIDENHAG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		DNJBEJGCEKM obj = KADMGCKFHND as DNJBEJGCEKM;
		GEDOJPFMCMG gEDOJPFMCMG = obj.PGLIFEADPLM as GEDOJPFMCMG;
		CBECIGCMOBD cBECIGCMOBD = obj.NGKDJOAJPGD as CBECIGCMOBD;
		if (cBECIGCMOBD.BCMPMEJIKCC == cBECIGCMOBD.KOLJIPGDAKL - 1 && KHHIIPMGPDF.Count == 0)
		{
			Vector3 oPADFCOKLIM = gEDOJPFMCMG.AEMIODFJKKJ.BMPKMJAHGJB;
			if (gEDOJPFMCMG is HDNNIADDKFP && cBECIGCMOBD.JJPDIFGCGDP.LLECENAFMBE.JNJPFNCPPEP.GPNEDNDNELJ > 0)
			{
				oPADFCOKLIM = cBECIGCMOBD.JJPDIFGCGDP.LLECENAFMBE.JNJPFNCPPEP.BLHBGEOOKFB();
			}
			if (HPAFCLOADNP.GPNEDNDNELJ == cBECIGCMOBD.JJPDIFGCGDP.LLECENAFMBE.OLGAMPAGFCE || HPAFCLOADNP is AKFJNFHECHA)
			{
				ONIOCHBDGJL(oPADFCOKLIM);
			}
		}
		return true;
	}

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		if (GOKCGCDKNEI == BBBBFBEABIE.TPS)
		{
			HNGGOIIHFAG(ECACABAAFDJ, HPAFCLOADNP as HCMEGELGGDA);
		}
		base.GBFEFEANGBB(ECACABAAFDJ);
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221016u, KFELAEDADIH);
		POKNMPLHGLK(603u, AKHPEJCILNB);
		POKNMPLHGLK(221025u, CIFIBFPGDAI);
		POKNMPLHGLK(41u, NIFOIDENHAG);
		POKNMPLHGLK(83u, LNCFPOICPIB);
		POKNMPLHGLK(607u, OLNOLHMFOKP);
	}

	protected abstract void ALFBEKMJHKK(object LCHDHKPOFMB);

	private void OCNHCBKIDNK()
	{
		JNOCIHPGCFD = false;
		DNDEEMEMPLJ = 0f;
	}

	protected bool OLNOLHMFOKP(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (JNOCIHPGCFD)
		{
			OCNHCBKIDNK();
			DNJBEJGCEKM obj = KADMGCKFHND as DNJBEJGCEKM;
			Vector3 aFEANGCIHIP = (Vector3)obj.PGLIFEADPLM;
			float mKLGCENPBKL = (int)obj.NGKDJOAJPGD;
			KJCEGIBJODD(ANFLFJOIKMM, aFEANGCIHIP, mKLGCENPBKL);
		}
		return true;
	}

	protected abstract void ICBOKIJCIAD(List<HCMEGELGGDA> LAOCNDJGLHF);
}
