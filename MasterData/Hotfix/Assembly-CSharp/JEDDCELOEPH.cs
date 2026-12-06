using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class JEDDCELOEPH
{
	[Flags]
	public enum JEEDBIGHHOM
	{
		Strategy = 0,
		Standard = 1,
		Performance = 2,
		Auto = Standard | Performance
	}

	private struct KPADCIJEOMF
	{
		public HCMEGELGGDA IOJPEFJHEJM;

		public bool NMBFAHLNFFF;
	}

	public class OHDCBPIAPNM : HGIFCJABNKJ
	{
		private HGIFCJABNKJ HNIDLHNGBOO
		{
			get
			{
				foreach (HGIFCJABNKJ item in HLIPHBIPNJE.LIOKOINNJAN)
				{
					if (item.GDOKHMHOCKH == DOIAAKIFOEE.HGIFCJABNKJ)
					{
						return item;
					}
				}
				return null;
			}
		}

		public override JFJNGOIGKHF PGMDKDCJLPH => HNIDLHNGBOO.PGMDKDCJLPH;

		public OHDCBPIAPNM(JEEDBIGHHOM GDOKHMHOCKH, JEDDCELOEPH HLIPHBIPNJE, global::EGPLJDNJKAD<HGIFCJABNKJ> DPCPNOJGPBI, params CLFPKNOMCEK[] BJFADKFHDDO)
			: base(GDOKHMHOCKH, HLIPHBIPNJE, DPCPNOJGPBI, BJFADKFHDDO)
		{
		}

		public override Vector3 CFPDNAKDNKH()
		{
			return HNIDLHNGBOO.CFPDNAKDNKH();
		}

		public override Vector3 LBJAPELKOGO()
		{
			return HNIDLHNGBOO.LBJAPELKOGO();
		}

		public override float FPHJHJENBMM()
		{
			return HNIDLHNGBOO.FPHJHJENBMM();
		}

		public override void IIEHAIHDCMG(bool KDDEMBMFIMA = false)
		{
		}
	}

	public abstract class CLFPKNOMCEK : global::LKIEDBJHDOG<HGIFCJABNKJ>
	{
		public struct BFLDDELJFPN
		{
			public MLGCBFDMNPA LBAGFFMFJLC;

			public HOOKCBGHHLC LKALAAJENMF;

			public NCNLJOAEJGK NDAJIJLLPDN;

			public KKKHLGEPPEJ MHFFPNFFNCH;

			public NCNLJOAEJGK IEELGIJIDAL;

			public KKKHLGEPPEJ OOEOKCLOBGC;

			public NCNLJOAEJGK KBDLEIHBHMF;

			public GEDOJPFMCMG NCBMNAPEMPA;

			public bool MADLLECGCEL;

			public bool GHEKAGPMNAE;
		}

		protected GameObject HPNEGFGKGCA;

		protected CinemachineVirtualCamera AIMBMNHBDAE;

		protected HGIFCJABNKJ DOOKJHKEONF;

		protected JEDDCELOEPH OGAHJJLDFAI;

		protected global::HNKLHDJFJJL<HGIFCJABNKJ> INEKKKBCCKI;

		[CompilerGenerated]
		private BBBBFBEABIE FPFNNKOOJNM__BackingField = BBBBFBEABIE.None;

		private float NGICJILIONC;

		protected virtual bool CCGAOAFHPAG => true;

		protected virtual bool IFFBMACOKKC
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		protected virtual bool BDDMFIDHNCE
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		protected virtual bool OFBPCIJCCGC => true;

		protected virtual bool NNGAIMJMPGI
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		protected virtual bool NGEJGKENPEA => true;

		public CinemachineVirtualCamera BDBNOABOLEK => AIMBMNHBDAE;

		public BBBBFBEABIE GOKCGCDKNEI
		{
			[CompilerGenerated]
			get
			{
				return FPFNNKOOJNM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FPFNNKOOJNM__BackingField = value;
			}
		}

		public float PCALPBONCLB => NGICJILIONC;

		protected static void IBKDIDFBOLH(Transform FJLLOAMPHBK, bool DOPNDNCHIAB)
		{
			if (FJLLOAMPHBK != null)
			{
				PositionConstraint component = FJLLOAMPHBK.GetComponent<PositionConstraint>();
				if (component != null)
				{
					component.enabled = DOPNDNCHIAB;
				}
			}
		}

		public virtual void GBFEFEANGBB(bool ECACABAAFDJ)
		{
			if (HPNEGFGKGCA != null)
			{
				HPNEGFGKGCA.SetActive(DOOKJHKEONF.ECACABAAFDJ);
			}
			if (!ECACABAAFDJ)
			{
				OGAHJJLDFAI.LDGCLGPFLEM.EEHGPPELAGH();
			}
			else
			{
				GCCHOKFHAOF();
			}
		}

		protected virtual bool KBCCCEFMONG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			return true;
		}

		protected void MKPIHHGMKLH(GameObject BPNAMLNEDMJ)
		{
			OGAHJJLDFAI.NAEKGNCGDNN.MKPIHHGMKLH(BPNAMLNEDMJ);
		}

		protected void CKKJOBCDHEA()
		{
			if (DOOKJHKEONF.ECACABAAFDJ && AIMBMNHBDAE != null)
			{
				if (OGAHJJLDFAI.MOAJPNJBOCC != GOKCGCDKNEI)
				{
					OGAHJJLDFAI.MOAJPNJBOCC = GOKCGCDKNEI;
					Singleton<MessageSystemEx>.Instance.SendMessage(221011u, GOKCGCDKNEI);
				}
				JBKMDNNBMBO();
			}
		}

		protected void HNGGOIIHFAG(bool NMBFAHLNFFF, HCMEGELGGDA IOJPEFJHEJM)
		{
			if (IOJPEFJHEJM != null)
			{
				OGAHJJLDFAI.HNGGOIIHFAG(NMBFAHLNFFF, IOJPEFJHEJM);
			}
		}

		protected GameObject MKJAGHBNNEC(string LPDEJPJJGNE, int KLJHBFBJJOE)
		{
			return OGAHJJLDFAI.NAEKGNCGDNN.MKJAGHBNNEC(LPDEJPJJGNE, KLJHBFBJJOE);
		}

		protected unsafe PositionConstraint KINLHOPGGPC(Transform NMMILDIJDLE, string LOFOELMBDBM, Transform OFMLLOIPFCD)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Invalid comparison between Unknown and F8
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Invalid comparison between Unknown and I4
			//IL_006b: Invalid comparison between Unknown and I8
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF0*/;
			}
			if (/*Error near IL_0039: Stack underflow*/ == /*Error near IL_0039: Stack underflow*/)
			{
				if ((double)/*Error near IL_0044: Stack underflow*/ == 1.4755792120706528E-148)
				{
					if (/*Error near IL_0046: Stack underflow*/ != /*Error near IL_0046: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0046: Unknown opcode: 0xB1*/;
				}
				if (/*Error near IL_005c: Stack underflow*/ >= /*Error near IL_005c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005f: Stack underflow*/ <= /*Error near IL_005d: Stack underflow*/% /*Error near IL_005d: Stack underflow*/)
				{
					/*Error near IL_0036: Unknown opcode: 0x24*/;
				}
				if ((int)/*Error near IL_0064: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_006a: Stack underflow*/ >= (int)(*(short*)(nint)/*Error near IL_0065: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_006d: Stack underflow*/ < checked((long)/*Error near IL_006b: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0072: Stack underflow*/ == /*Error near IL_0072: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0074: Stack underflow*/ >= /*Error near IL_0074: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0075: Stack underflow*// /*Error near IL_0075: Stack underflow*/;
				/*Error near IL_0075: Unknown opcode: 0xE6*/;
			}
			if (/*Error near IL_0073: Stack underflow*/ > /*Error near IL_0073: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0078: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0079: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0079: Read out of bounds.*/;
		}

		protected void CFKGNJFCCFB(GameObject BJNGHCLFJAL)
		{
			HPNEGFGKGCA = BJNGHCLFJAL;
			AIMBMNHBDAE = HPNEGFGKGCA.GetComponentInChildren<CinemachineVirtualCamera>();
			HPNEGFGKGCA.SetActive(DOOKJHKEONF.ECACABAAFDJ);
			if (AIMBMNHBDAE.GetCinemachineComponent(CinemachineCore.Stage.Body) == null && AIMBMNHBDAE.GetCinemachineComponent(CinemachineCore.Stage.Aim) == null)
			{
				Transform transform = OGAHJJLDFAI.NKAPEHMHMDB.transform;
				Transform transform2 = AIMBMNHBDAE.transform;
				transform2.position = transform.position;
				transform2.rotation = transform.rotation;
			}
			CinemachinePitchClamper cinemachinePitchClamper = AIMBMNHBDAE.gameObject.GetComponent<CinemachinePitchClamper>();
			if (cinemachinePitchClamper == null)
			{
				cinemachinePitchClamper = AIMBMNHBDAE.gameObject.AddComponent<CinemachinePitchClamper>();
			}
			cinemachinePitchClamper.DDPPCKBJBHN(OGAHJJLDFAI);
			if (OGAHJJLDFAI.DMBKHOAOEOP)
			{
				LensSettings lens = AIMBMNHBDAE.m_Lens;
				lens.FarClipPlane = LKPKEOCIFAI.FNDKCHDODEH.CKODGFNJLAB;
				AIMBMNHBDAE.m_Lens = lens;
			}
			CameraStyleMark component = AIMBMNHBDAE.GetComponent<CameraStyleMark>();
			if (component != null)
			{
				GOKCGCDKNEI = component.style;
			}
			else
			{
				Debug.LogError("镜头预设" + HPNEGFGKGCA.name + "没有挂载CameraStyleMark！");
			}
			CKKJOBCDHEA();
		}

		protected void KDBEGGHAILI(HCMEGELGGDA IOJPEFJHEJM)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				OGAHJJLDFAI.LDGCLGPFLEM.KDBEGGHAILI(IOJPEFJHEJM);
			}
		}

		private void JBKMDNNBMBO()
		{
			if (CCGAOAFHPAG)
			{
				bool dOPNDNCHIAB = GOKCGCDKNEI == BBBBFBEABIE.God;
				FIDIEHGJHFE(dOPNDNCHIAB);
			}
		}

		protected void KGCOGMDECMJ(bool KOIOGLNOFPH, Vector3 OPADFCOKLIM, float KKLLNAOJDIL, int MOOIAKONNFG)
		{
			if (DOOKJHKEONF.ECACABAAFDJ && (KOIOGLNOFPH || OGAHJJLDFAI.LDGCLGPFLEM.DPOCHKMMPEO))
			{
				OGAHJJLDFAI.LDGCLGPFLEM.DJMPOMGLPKE(OPADFCOKLIM, KKLLNAOJDIL, MOOIAKONNFG);
			}
		}

		public virtual void BMPPMCJCGEL()
		{
		}

		protected void NALDFHCKPEN(CinemachineVirtualCamera JPDDBAMIMMD, CinemachineVirtualCamera BAHGHPODEMI, bool PBLOBLCNMEI)
		{
			OGAHJJLDFAI.PKHHJLKMFLJ.GNCKOBHHAAF(JPDDBAMIMMD, BAHGHPODEMI, PBLOBLCNMEI);
		}

		protected void OLNPEIPPGDB(bool ECACABAAFDJ)
		{
			if (DOOKJHKEONF.ECACABAAFDJ && OGAHJJLDFAI.LGIHIEICDHG != null)
			{
				OGAHJJLDFAI.LGIHIEICDHG.active = ECACABAAFDJ;
			}
		}

		public abstract void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD);

		protected virtual void MPMHOBJJMGN(CLFPKNOMCEK PPDCFMMNJGJ)
		{
		}

		protected void OBOONDNMPED<TState>(object LCHDHKPOFMB = null) where TState : global::LKIEDBJHDOG<HGIFCJABNKJ>
		{
			TState val = INEKKKBCCKI.OBOONDNMPED<TState>(LCHDHKPOFMB);
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableCameraLog))
			{
				if (DOOKJHKEONF.ECACABAAFDJ)
				{
					LoggerHelper.Info($"[CameraSystem] {DOOKJHKEONF.GDOKHMHOCKH}Mode ChangeState form {GetType()} to <color=red>{typeof(TState)}</color> frameCount = {Time.frameCount}");
				}
				else
				{
					LoggerHelper.Info($"[CameraSystem]<color=#787878> {DOOKJHKEONF.GDOKHMHOCKH}Mode ChangeState form {GetType()} to {typeof(TState)} frameCount = {Time.frameCount}</color>");
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(622u, val);
			MPMHOBJJMGN(val as CLFPKNOMCEK);
		}

		protected void FAAEJELHCGO(List<Collider> HCPEGCJLEOB)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				OGAHJJLDFAI.LDGCLGPFLEM.CJCIEPMHMND(HCPEGCJLEOB, NMBFAHLNFFF: true);
			}
		}

		protected void FIDIEHGJHFE(bool DOPNDNCHIAB)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				OGAHJJLDFAI.LDGCLGPFLEM.FIDIEHGJHFE(DOPNDNCHIAB);
			}
		}

		protected void AMIOPOCIMFE(bool ECACABAAFDJ, Transform IEELGIJIDAL = null, float KKLLNAOJDIL = 0f)
		{
			if (OGAHJJLDFAI.MOAJPNJBOCC == BBBBFBEABIE.TPS && LKPKEOCIFAI.CJBBBNEDPJE.JDDACDPACHN)
			{
				if (ECACABAAFDJ)
				{
					Singleton<GHGCBIIEHFO>.Instance.AGFEKFLCIOG(IEELGIJIDAL, KKLLNAOJDIL + 1f);
				}
				else
				{
					Singleton<GHGCBIIEHFO>.Instance.BDMMMHKKKOJ();
				}
			}
		}

		protected void BONBMBNGIGH(bool DOPNDNCHIAB)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = DOPNDNCHIAB;
			}
		}

		protected void CMNKFLHOKFK(bool DOPNDNCHIAB)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				OGAHJJLDFAI.CMNKFLHOKFK(DOPNDNCHIAB);
			}
		}

		protected bool OOHBFOJPOMD(BFLDDELJFPN CHLOOJCBMLD)
		{
			if (CHLOOJCBMLD.MADLLECGCEL)
			{
				return true;
			}
			HOOKCBGHHLC.MBGFNIEAKDI mBGFNIEAKDI = CNCNIMPHOAM.GBEAMJMIDGG(CHLOOJCBMLD.LKALAAJENMF);
			bool num = mBGFNIEAKDI == HOOKCBGHHLC.MBGFNIEAKDI.eHighMelee || mBGFNIEAKDI == HOOKCBGHHLC.MBGFNIEAKDI.eLowMelee;
			bool flag = false;
			if (CHLOOJCBMLD.NCBMNAPEMPA is CIEPPHHPGIP cIEPPHHPGIP)
			{
				flag = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(cIEPPHHPGIP.JPDJEPKCAOE) is MJDGGFCLNLM;
			}
			if (num)
			{
				return (CHLOOJCBMLD.NCBMNAPEMPA is MJDGGFCLNLM) | flag;
			}
			PFCALOHBMDJ oNPBCOBKFAG = new PFCALOHBMDJ(CHLOOJCBMLD.NDAJIJLLPDN, CHLOOJCBMLD.MHFFPNFFNCH);
			PFCALOHBMDJ cGPKBOLDIDH = new PFCALOHBMDJ(CHLOOJCBMLD.IEELGIJIDAL, CHLOOJCBMLD.OOEOKCLOBGC);
			OMHNPBGLHOD AANIMENFGDB = default;
			PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			HCEJBJJELAC iODBNOAGLBD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
			NCNLJOAEJGK nCNLJOAEJGK = CNCNIMPHOAM.LOKPADHCJKD(mCFCFONAKIL, iODBNOAGLBD, CHLOOJCBMLD.LBAGFFMFJLC.PHOLBPNDNGM, CHLOOJCBMLD.LBAGFFMFJLC.NKGFNBPBCGI<FHFLFCAJMLJ>(), oNPBCOBKFAG, cGPKBOLDIDH, CHLOOJCBMLD.LKALAAJENMF, CHLOOJCBMLD.KBDLEIHBHMF, CHLOOJCBMLD.LKALAAJENMF.HALKACEDFEP, ref AANIMENFGDB, null, JHEMHIPNCMC: true, (PLAPAAOAAGG?)null);
			if (nCNLJOAEJGK == null || nCNLJOAEJGK.GPNEDNDNELJ == CHLOOJCBMLD.NDAJIJLLPDN.GPNEDNDNELJ || !nCNLJOAEJGK.HIIPEIBDAAI(CHLOOJCBMLD.IEELGIJIDAL) || !nCNLJOAEJGK.MFACEHFKONL(CHLOOJCBMLD.IEELGIJIDAL))
			{
				if (!(((nCNLJOAEJGK != null && LAPHFPGPNCG.KMICKBIIGBN(mCFCFONAKIL, nCNLJOAEJGK, CHLOOJCBMLD.IEELGIJIDAL, mBGFNIEAKDI)) || CHLOOJCBMLD.NCBMNAPEMPA is MJDGGFCLNLM) | flag))
				{
					return CHLOOJCBMLD.GHEKAGPMNAE;
				}
				return true;
			}
			return true;
		}

		protected new void POKNMPLHGLK(int EBIKBKEKOHI, global::MKDDICDOMJM<HGIFCJABNKJ> HDHFMFLADDJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		protected void FAAEJELHCGO(params GEDOJPFMCMG[] LAOCNDJGLHF)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				foreach (GEDOJPFMCMG iOJPEFJHEJM in LAOCNDJGLHF)
				{
					OGAHJJLDFAI.LDGCLGPFLEM.CJCIEPMHMND(iOJPEFJHEJM, NMBFAHLNFFF: true);
				}
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			if (PPDCFMMNJGJ != null && PPDCFMMNJGJ is CLFPKNOMCEK { NNGAIMJMPGI: false })
			{
				if (AIMBMNHBDAE != null && FFFGAJGEOLP != null)
				{
					DOOKJHKEONF.JHHCDCPEHGA = AIMBMNHBDAE.transform.position;
				}
				if (HPNEGFGKGCA != null)
				{
					MKPIHHGMKLH(HPNEGFGKGCA);
					HPNEGFGKGCA = null;
				}
			}
			if (PPDCFMMNJGJ != null && DOOKJHKEONF != null && DOOKJHKEONF.ECACABAAFDJ && OGAHJJLDFAI != null && OGAHJJLDFAI.LDGCLGPFLEM != null)
			{
				OGAHJJLDFAI.LDGCLGPFLEM.EEHGPPELAGH();
			}
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			NGICJILIONC += LPEDLCHNPJK;
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				BMPPMCJCGEL();
				JBKMDNNBMBO();
				OGAHJJLDFAI.LDGCLGPFLEM.MMBGGAAFHCF();
			}
		}

		public override void OONPKLNIDAK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
		{
			base.OONPKLNIDAK(FFFGAJGEOLP);
			if (HPNEGFGKGCA != null)
			{
				MKPIHHGMKLH(HPNEGFGKGCA);
				HPNEGFGKGCA = null;
			}
		}

		protected void KAIDDJKKLGA(Vector3 DKGMOEBPAEL, int BJEEFAMCJLI)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				OGAHJJLDFAI.LDGCLGPFLEM.AMOILJHFIGE(DKGMOEBPAEL, BJEEFAMCJLI);
			}
		}

		protected virtual void KKKPJAHDADK()
		{
		}

		protected void IMHBIDPMKNF(bool KOIOGLNOFPH, bool PPNMBFDNBPB, params FDJALNLHPJL[] LLALOKAAKJH)
		{
			if (DOOKJHKEONF.ECACABAAFDJ && (KOIOGLNOFPH || OGAHJJLDFAI.LDGCLGPFLEM.DPOCHKMMPEO))
			{
				OGAHJJLDFAI.LDGCLGPFLEM.IMHBIDPMKNF(PPNMBFDNBPB, LLALOKAAKJH);
			}
		}

		protected void AGEIBKKELLI(bool ECACABAAFDJ)
		{
			if (DOOKJHKEONF.ECACABAAFDJ && OGAHJJLDFAI.KCALMONAFDP != null)
			{
				OGAHJJLDFAI.KCALMONAFDP.SetActive(ECACABAAFDJ);
			}
		}

		protected void FAAEJELHCGO(GEDOJPFMCMG IOJPEFJHEJM)
		{
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				OGAHJJLDFAI.LDGCLGPFLEM.CJCIEPMHMND(IOJPEFJHEJM, NMBFAHLNFFF: true);
			}
		}

		protected void POKNMPLHGLK(uint EBIKBKEKOHI, global::MKDDICDOMJM<HGIFCJABNKJ> HDHFMFLADDJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		protected void EOIOBLAMGKJ(Transform NBKOHMKKJII)
		{
			if (NBKOHMKKJII != null)
			{
				OGAHJJLDFAI.KPNLCLHMLGE(NBKOHMKKJII);
			}
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
		{
			OGAHJJLDFAI = FFFGAJGEOLP.GIHKAGKCKEL.HLIPHBIPNJE;
			DOOKJHKEONF = FFFGAJGEOLP.GIHKAGKCKEL;
			INEKKKBCCKI = FFFGAJGEOLP;
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			OGAHJJLDFAI.DICNEOHKDLC.gameObject.SetActive(value: false);
			POKNMPLHGLK(711u, KBCCCEFMONG);
		}

		private void GCCHOKFHAOF()
		{
			OLNPEIPPGDB(IFFBMACOKKC);
			AGEIBKKELLI(BDDMFIDHNCE);
			BONBMBNGIGH(OFBPCIJCCGC);
			CMNKFLHOKFK(NGEJGKENPEA);
			CKKJOBCDHEA();
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				KKKPJAHDADK();
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			NGICJILIONC = 0f;
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			if (!NNGAIMJMPGI)
			{
				GCCHOKFHAOF();
			}
			else if (FFFGAJGEOLP.LHGGJCBBHBA is CLFPKNOMCEK cLFPKNOMCEK)
			{
				HPNEGFGKGCA = cLFPKNOMCEK.HPNEGFGKGCA;
				AIMBMNHBDAE = cLFPKNOMCEK.AIMBMNHBDAE;
				cLFPKNOMCEK.HPNEGFGKGCA = null;
				cLFPKNOMCEK.AIMBMNHBDAE = null;
			}
		}
	}

	public static int JLCBALOGKHE = 3;

	public static int LLNNCAOGNGA = 2;

	public static AnimationCurve IBFCHBKGGMM;

	private HashSet<uint> CEAIHOFKPCB = new HashSet<uint>();

	[CompilerGenerated]
	private StageSide BBGIIKNIHKG__BackingField;

	[CompilerGenerated]
	private HNOIJIAPLAD AHNBLDPOPOL__BackingField;

	[CompilerGenerated]
	private HGIFCJABNKJ DNGDDBJCANO__BackingField;

	private List<HGIFCJABNKJ> LIOKOINNJAN = new List<HGIFCJABNKJ>();

	[CompilerGenerated]
	private Camera MCCEJAPNKPF__BackingField;

	[CompilerGenerated]
	private CinemachineBrain OBBCAAIDOAF__BackingField;

	[CompilerGenerated]
	private CameraOcclusion BAPAKBOHOJD__BackingField;

	private bool MNDFMKFFHNN;

	[CompilerGenerated]
	private KGKGCEPHPHG ONJMOJBPGML__BackingField;

	[CompilerGenerated]
	private TextureOverlay FIHOJFJJAND__BackingField;

	[CompilerGenerated]
	private MotionBlur BAELCLGBDEC__BackingField;

	[CompilerGenerated]
	private GameObject GGACAMPFFDE__BackingField;

	private CameraSpaceConstraints KLCLJFDFMKH;

	private global::KKIIOKCLJGM<CKLCIDDLJEG> BFIAIGLBEEF = new global::KKIIOKCLJGM<CKLCIDDLJEG>();

	[CompilerGenerated]
	private BBBBFBEABIE HJELIGFONIB__BackingField = BBBBFBEABIE.God;

	[CompilerGenerated]
	private bool CIEMKFHDEAO__BackingField;

	[CompilerGenerated]
	private int COAFJMMJOKN__BackingField;

	[CompilerGenerated]
	private bool NOCADBFBANM__BackingField = true;

	[CompilerGenerated]
	private bool JILLLFGJHMK__BackingField;

	public BFDJGJKNIJN HGMNHDGNFJH;

	protected TrackBlend PKHHJLKMFLJ;

	protected FLJEKFHPFPE NAEKGNCGDNN;

	private static CinemachineBlenderSettings HEPJPCJGOKO;

	private static CameraStateBlenderSettings BKHJIAKBIBJ;

	public FEDOLCEDOMD AGAHDICJJGL;

	public float KFLPOEDMLIK;

	public float GEAPKCOIAEN;

	private GameObject FHEBEMOBDLO;

	[CompilerGenerated]
	private CustomizeCameraParam BDLCODOOOJH__BackingField;

	private readonly List<KPADCIJEOMF> GEJANIPKEAP = new List<KPADCIJEOMF>(4);

	private int LNMLCLDNBHK;

	public StageSide EEDOJHNLKID
	{
		[CompilerGenerated]
		get
		{
			return BBGIIKNIHKG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBGIIKNIHKG__BackingField = value;
		}
	}

	public HNOIJIAPLAD PLIAKPIMEOB
	{
		[CompilerGenerated]
		get
		{
			return AHNBLDPOPOL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHNBLDPOPOL__BackingField = value;
		}
	}

	public HGIFCJABNKJ DGHAPLOIMPJ
	{
		[CompilerGenerated]
		get
		{
			return DNGDDBJCANO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNGDDBJCANO__BackingField = value;
		}
	}

	public Camera NKAPEHMHMDB
	{
		[CompilerGenerated]
		get
		{
			return MCCEJAPNKPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCCEJAPNKPF__BackingField = value;
		}
	}

	public CinemachineBrain MFKCCCJIMFF
	{
		[CompilerGenerated]
		get
		{
			return OBBCAAIDOAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OBBCAAIDOAF__BackingField = value;
		}
	}

	public CameraOcclusion LDGCLGPFLEM
	{
		[CompilerGenerated]
		get
		{
			return BAPAKBOHOJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BAPAKBOHOJD__BackingField = value;
		}
	}

	protected KGKGCEPHPHG BGNAONJKIMA
	{
		[CompilerGenerated]
		get
		{
			return ONJMOJBPGML__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ONJMOJBPGML__BackingField = value;
		}
	}

	protected TextureOverlay LGIHIEICDHG
	{
		[CompilerGenerated]
		get
		{
			return FIHOJFJJAND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FIHOJFJJAND__BackingField = value;
		}
	}

	public MotionBlur MEGMDLKBABI
	{
		[CompilerGenerated]
		get
		{
			return BAELCLGBDEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BAELCLGBDEC__BackingField = value;
		}
	}

	protected GameObject KCALMONAFDP
	{
		[CompilerGenerated]
		get
		{
			return GGACAMPFFDE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGACAMPFFDE__BackingField = value;
		}
	}

	public bool NGLHAAOAOPG
	{
		get
		{
			if (!MNDFMKFFHNN)
			{
				return Singleton<OGNDAJIEOHA>.Instance.NPKHNPLPEAI;
			}
			return true;
		}
	}

	public BBBBFBEABIE MOAJPNJBOCC
	{
		[CompilerGenerated]
		get
		{
			return HJELIGFONIB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HJELIGFONIB__BackingField = value;
		}
	}

	public bool DEKFDKHELHK
	{
		[CompilerGenerated]
		get
		{
			return CIEMKFHDEAO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CIEMKFHDEAO__BackingField = value;
		}
	}

	public int FFPDDGIEAMO
	{
		[CompilerGenerated]
		get
		{
			return COAFJMMJOKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			COAFJMMJOKN__BackingField = value;
		}
	}

	public bool OPBNFJNEACK
	{
		[CompilerGenerated]
		get
		{
			return NOCADBFBANM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NOCADBFBANM__BackingField = value;
		}
	}

	public bool DMBKHOAOEOP
	{
		[CompilerGenerated]
		get
		{
			return JILLLFGJHMK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JILLLFGJHMK__BackingField = value;
		}
	}

	public bool EHLGANKEMHA => PKHHJLKMFLJ.gameObject.activeSelf;

	public bool ECDPDKONEDC => MFKCCCJIMFF.IsBlending;

	public float OGODLFNDGNI
	{
		get
		{
			if (!(KLCLJFDFMKH != null))
			{
				return 100f;
			}
			return (float)KLCLJFDFMKH.HeightConstraints;
		}
	}

	public CustomizeCameraParam ONJJNIKLOPA
	{
		[CompilerGenerated]
		get
		{
			return BDLCODOOOJH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDLCODOOOJH__BackingField = value;
		}
	}

	protected Image DICNEOHKDLC
	{
		get
		{
			if (FHEBEMOBDLO == null)
			{
				FHEBEMOBDLO = Singleton<JIHMNDGPNMF>.Instance.NCMNDICMHNH("VirtualCameraMask");
			}
			return FHEBEMOBDLO.GetComponent<Image>();
		}
	}

	public void FGDINFFJPHK(JEEDBIGHHOM GDOKHMHOCKH)
	{
		if (DGHAPLOIMPJ != null && DGHAPLOIMPJ.GDOKHMHOCKH == GDOKHMHOCKH)
		{
			return;
		}
		foreach (HGIFCJABNKJ item in LIOKOINNJAN)
		{
			if (item.GDOKHMHOCKH == GDOKHMHOCKH && item.INKLLJLDMCA)
			{
				return;
			}
		}
		foreach (HGIFCJABNKJ item2 in LIOKOINNJAN)
		{
			item2.ECACABAAFDJ = item2.GDOKHMHOCKH == GDOKHMHOCKH;
			if (item2.ECACABAAFDJ)
			{
				DGHAPLOIMPJ = item2;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(220000u, GDOKHMHOCKH);
		FNHHJLNCDCI fNHHJLNCDCI = Singleton<OGNDAJIEOHA>.Instance.FNHHJLNCDCI;
		if (fNHHJLNCDCI != null && fNHHJLNCDCI.CEJHGHDMNPM && DOIAAKIFOEE.MEADEDBENEP)
		{
			HGMNHDGNFJH?.ABDJHMBFMBN(GDOKHMHOCKH != JEEDBIGHHOM.Auto || fNHHJLNCDCI.HJCPNBLECMN);
		}
	}

	private void IGMMBFIHMAB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FGDINFFJPHK(Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI);
	}

	private void CMNKFLHOKFK(bool DOPNDNCHIAB)
	{
		BFIAIGLBEEF.ABDJHMBFMBN(DOPNDNCHIAB, CKLCIDDLJEG.CameraState);
		if (KLCLJFDFMKH != null)
		{
			KLCLJFDFMKH.enabled = BFIAIGLBEEF.IMBDBDFDNLH;
		}
	}

	protected void POKNMPLHGLK(uint EBIKBKEKOHI)
	{
		if (!CEAIHOFKPCB.Contains(EBIKBKEKOHI))
		{
			Singleton<MessageSystemEx>.Instance.AddListener(EBIKBKEKOHI, EEKHCFIHBEP);
			CEAIHOFKPCB.Add(EBIKBKEKOHI);
		}
	}

	private void KKAKDPNDGNC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MNDFMKFFHNN = false;
	}

	private void IAOIBMPNHMJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((bool)DKMPBDOFJNA.NGKDJOAJPGD)
		{
			CinemachineBrain cinemachineBrain = GMLDMELEHEO();
			cinemachineBrain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
			cinemachineBrain.m_CustomBlends = null;
		}
		foreach (HGIFCJABNKJ item in LIOKOINNJAN)
		{
			switch (item.GDOKHMHOCKH)
			{
			case JEEDBIGHHOM.Performance:
				item.FFFGAJGEOLP.OBOONDNMPED<DMAJDMHELOE>();
				break;
			case JEEDBIGHHOM.Standard:
				throw new NotSupportedException("已废弃的相机模式Standard");
			case JEEDBIGHHOM.Strategy:
				item.FFFGAJGEOLP.OBOONDNMPED<DGFKOJNELBK>();
				break;
			case JEEDBIGHHOM.Auto:
				item.FFFGAJGEOLP.OBOONDNMPED<GJMNOPEPGDJ>();
				break;
			}
		}
	}

	public void OHCMACLEIAB(bool ECACABAAFDJ, float NCAKKBGLALN)
	{
		KFLPOEDMLIK = 0f;
		GEAPKCOIAEN = 0f;
		MMJCJHGDHGJ.DGGKOILCEBJ(DICNEOHKDLC, NCAKKBGLALN);
		DICNEOHKDLC.gameObject.SetActive(ECACABAAFDJ);
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101038u, PPCJBEMCCFP);
		Singleton<MessageSystemEx>.Instance.AddListener(101039u, KKAKDPNDGNC);
		Singleton<MessageSystemEx>.Instance.AddListener(101047u, BIKMNCNHMFM);
		Singleton<MessageSystemEx>.Instance.AddListener(101051u, BIKMNCNHMFM);
		Singleton<MessageSystemEx>.Instance.AddListener(101052u, IGMMBFIHMAB);
		Singleton<MessageSystemEx>.Instance.AddListener(546u, IGMMBFIHMAB);
		Singleton<MessageSystemEx>.Instance.AddListener(221028u, IONGHLLKLAC);
		Singleton<MessageSystemEx>.Instance.AddListener(221044u, IAOIBMPNHMJ);
		Singleton<MessageSystemEx>.Instance.AddListener(221052u, JGMOMELKBDI);
		Singleton<MessageSystemEx>.Instance.AddListener(101167u, BEPCPGMHMJE);
	}

	public void HJJBLEHPIIF(CustomizeCameraParam BLBAOLKJKLI)
	{
		ONJJNIKLOPA = BLBAOLKJKLI;
		foreach (HGIFCJABNKJ item in LIOKOINNJAN)
		{
			item?.PGMDKDCJLPH?.HJJBLEHPIIF(BLBAOLKJKLI);
		}
		BFIAIGLBEEF.ABDJHMBFMBN(BLBAOLKJKLI == null, CKLCIDDLJEG.SubStage);
		if (KLCLJFDFMKH != null)
		{
			KLCLJFDFMKH.enabled = BFIAIGLBEEF.IMBDBDFDNLH;
		}
	}

	private void PPCJBEMCCFP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MNDFMKFFHNN = true;
	}

	private void EEKHCFIHBEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (HGIFCJABNKJ item in LIOKOINNJAN)
		{
			item.OBMNGKAELJJ(IHIJNGMLPPK);
		}
	}

	private void HNGGOIIHFAG(bool NMBFAHLNFFF, HCMEGELGGDA IOJPEFJHEJM)
	{
		for (int i = 0; i < GEJANIPKEAP.Count; i++)
		{
			KPADCIJEOMF value = GEJANIPKEAP.get_Item(i);
			if (value.IOJPEFJHEJM.GPNEDNDNELJ == IOJPEFJHEJM.GPNEDNDNELJ)
			{
				value.NMBFAHLNFFF = NMBFAHLNFFF;
				GEJANIPKEAP.set_Item(i, value);
				return;
			}
		}
		GEJANIPKEAP.Add(new KPADCIJEOMF
		{
			NMBFAHLNFFF = NMBFAHLNFFF,
			IOJPEFJHEJM = IOJPEFJHEJM
		});
	}

	private void BIKMNCNHMFM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (HGIFCJABNKJ item in LIOKOINNJAN)
		{
			item.IIEHAIHDCMG(KDDEMBMFIMA: true);
		}
	}

	public void GCOIBHGFMOC()
	{
		OFCHJEBIIKP();
		if (LDGCLGPFLEM != null)
		{
			LDGCLGPFLEM.GCOIBHGFMOC();
			UnityEngine.Object.Destroy(LDGCLGPFLEM);
			LDGCLGPFLEM = null;
		}
		if (KLCLJFDFMKH != null)
		{
			KLCLJFDFMKH.enabled = false;
		}
		if (HEPJPCJGOKO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(HEPJPCJGOKO);
		}
		if (BKHJIAKBIBJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BKHJIAKBIBJ);
		}
		if (PKHHJLKMFLJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PKHHJLKMFLJ.gameObject);
			PKHHJLKMFLJ = null;
		}
		if (FHEBEMOBDLO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FHEBEMOBDLO);
		}
		BFIAIGLBEEF.GGMBBFPLMHH();
		Singleton<KOLEMNJJNGK>.Instance.JNCFMOADJPB();
		HGMNHDGNFJH = null;
	}

	public void Update()
	{
		float aANEOANGHGB = ((LNMLCLDNBHK == Time.frameCount) ? 0f : Time.unscaledDeltaTime);
		foreach (HGIFCJABNKJ item in LIOKOINNJAN)
		{
			item?.Update(Time.deltaTime, aANEOANGHGB);
		}
		LNMLCLDNBHK = Time.frameCount;
		if (KFLPOEDMLIK != 0f && GEAPKCOIAEN < KFLPOEDMLIK)
		{
			GEAPKCOIAEN += Time.deltaTime;
			if (!DICNEOHKDLC.gameObject.activeSelf)
			{
				DICNEOHKDLC.gameObject.SetActive(value: true);
			}
			switch (AGAHDICJJGL)
			{
			case FEDOLCEDOMD.FadeIn:
				MMJCJHGDHGJ.DGGKOILCEBJ(DICNEOHKDLC, GEAPKCOIAEN / KFLPOEDMLIK);
				break;
			case FEDOLCEDOMD.FadeOut:
				MMJCJHGDHGJ.DGGKOILCEBJ(DICNEOHKDLC, 1f - GEAPKCOIAEN / KFLPOEDMLIK);
				break;
			}
		}
		if (GEJANIPKEAP.Count > 0)
		{
			foreach (KPADCIJEOMF item2 in GEJANIPKEAP)
			{
				if (!item2.IOJPEFJHEJM.KHJNDMJFLDB)
				{
					Singleton<INILNBIPACN>.Instance.ELGKIGONGIA(item2.IOJPEFJHEJM.GPNEDNDNELJ, !item2.NMBFAHLNFFF);
					item2.IOJPEFJHEJM.KJJPACNHDDO(NDFEHLFMKEE.ShowInTPS, !item2.NMBFAHLNFFF);
				}
			}
			GEJANIPKEAP.Clear();
		}
		LDGCLGPFLEM.Update();
	}

	private void ALFCODKNEDA()
	{
		foreach (uint item in CEAIHOFKPCB)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(item, EEKHCFIHBEP);
		}
		CEAIHOFKPCB.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(101038u, PPCJBEMCCFP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101039u, KKAKDPNDGNC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101047u, BIKMNCNHMFM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101051u, BIKMNCNHMFM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101052u, IGMMBFIHMAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5001213u, IGMMBFIHMAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221028u, IONGHLLKLAC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221044u, IAOIBMPNHMJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221052u, JGMOMELKBDI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101167u, BEPCPGMHMJE);
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC, HNOIJIAPLAD DMLAAAJAFLL, Camera NBKOHMKKJII)
	{
		int dHGMFPJDFNG = ((DMLAAAJAFLL.IMBIMBAHBLL.Count > 0) ? DMLAAAJAFLL.IMBIMBAHBLL[0] : 0);
		LPGHBBNLIFA(LBAGFFMFJLC, DMLAAAJAFLL, NBKOHMKKJII, dHGMFPJDFNG);
	}

	public void IONGHLLKLAC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		APGPNMKLKHB pGNGAOJMPEF = IHIJNGMLPPK.NGKDJOAJPGD as APGPNMKLKHB;
		Singleton<KOLEMNJJNGK>.Instance.IONGHLLKLAC(pGNGAOJMPEF);
	}

	private void KPNLCLHMLGE(Transform NBKOHMKKJII)
	{
		if (KLCLJFDFMKH != null)
		{
			KLCLJFDFMKH.IIJBCACEADA(NBKOHMKKJII);
		}
	}

	public void OFCHJEBIIKP()
	{
		ALFCODKNEDA();
		foreach (HGIFCJABNKJ item in LIOKOINNJAN)
		{
			item.KDJGOAOGOLM();
		}
		LIOKOINNJAN.Clear();
	}

	private void BEPCPGMHMJE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (HGIFCJABNKJ item in LIOKOINNJAN)
		{
			switch (item.GDOKHMHOCKH)
			{
			case JEEDBIGHHOM.Performance:
				item.FFFGAJGEOLP.OBOONDNMPED<GGFKEGDIFBK>();
				break;
			case JEEDBIGHHOM.Strategy:
				item.FFFGAJGEOLP.OBOONDNMPED<GGFKEGDIFBK>();
				break;
			case JEEDBIGHHOM.Auto:
				item.FFFGAJGEOLP.OBOONDNMPED<GGFKEGDIFBK>();
				break;
			}
		}
	}

	public void NJKDDNEAFPC()
	{
		DEKFDKHELHK = true;
	}

	public void LPGHBBNLIFA(INNEPKDCCGK LBAGFFMFJLC, HNOIJIAPLAD DMLAAAJAFLL, Camera NBKOHMKKJII, int DHGMFPJDFNG, bool MGIFEAFGHJH = true, bool MNFFBNLMJNO = false)
	{
		MLGCBFDMNPA obj = LBAGFFMFJLC as MLGCBFDMNPA;
		GHGIAPGPBJC gHGIAPGPBJC = LBAGFFMFJLC.NKGFNBPBCGI<GHGIAPGPBJC>();
		gHGIAPGPBJC.CIFJFDBJCHA(this);
		FFPDDGIEAMO = DHGMFPJDFNG;
		OPBNFJNEACK = MGIFEAFGHJH;
		NKAPEHMHMDB = NBKOHMKKJII;
		PLIAKPIMEOB = DMLAAAJAFLL;
		DMBKHOAOEOP = MNFFBNLMJNO;
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.NCMNDICMHNH("BlendAsset/TrackBlend");
		gameObject.SetActive(value: false);
		gameObject.transform.SetParent(Singleton<KOLEMNJJNGK>.Instance.GLBFMEOGCKC);
		PKHHJLKMFLJ = gameObject.GetComponent<TrackBlend>();
		KLCLJFDFMKH = NKAPEHMHMDB.GetComponent<CameraSpaceConstraints>();
		if (KLCLJFDFMKH == null)
		{
			KLCLJFDFMKH = NKAPEHMHMDB.gameObject.AddComponent<CameraSpaceConstraints>();
		}
		KLCLJFDFMKH.border = new List<Vector3>(16);
		foreach (KeyValuePair<int, PJMCJFAEDFP> item in obj.JINMJKMEGOE.BGNEONNDOFN)
		{
			KLCLJFDFMKH.border.AddRange(item.Value.CPCJEDKOENG);
		}
		if (DMLAAAJAFLL.JEJKDIPAFBO < 0.0010000000474974513)
		{
			KLCLJFDFMKH.HeightConstraints = LKPKEOCIFAI.CAHFMCNKGKL.FNMICDLAOAC;
		}
		else
		{
			KLCLJFDFMKH.HeightConstraints = DMLAAAJAFLL.JEJKDIPAFBO;
		}
		EEDOJHNLKID = LBAGFFMFJLC.LEADNIFHFPD.PLPMIMIMGCB;
		BGNAONJKIMA = LBAGFFMFJLC.NKGFNBPBCGI<KGKGCEPHPHG>();
		Volume component = NKAPEHMHMDB.GetComponent<Volume>();
		if (component != null)
		{
			foreach (VolumeComponent component2 in component.profile.components)
			{
				if (component2 is TextureOverlay iMBDBDFDNLH)
				{
					LGIHIEICDHG = iMBDBDFDNLH;
				}
				else if (component2 is MotionBlur iMBDBDFDNLH2)
				{
					MEGMDLKBABI = iMBDBDFDNLH2;
				}
			}
		}
		Transform transform = NKAPEHMHMDB.transform.Find("ProFlareSetup");
		if (transform != null)
		{
			KCALMONAFDP = transform.gameObject;
		}
		else
		{
			Debug.LogWarningFormat("当前场景并未配置镜头眩光效果，请确认MainCamera节点下是否存在ProFlareSetup！");
		}
		LDGCLGPFLEM = NBKOHMKKJII.transform.GetComponent<CameraOcclusion>();
		LDGCLGPFLEM.DLHBLAMJJOJ(gHGIAPGPBJC);
		NAEKGNCGDNN = Singleton<KOLEMNJJNGK>.Instance;
		MFKCCCJIMFF = NKAPEHMHMDB.gameObject.GetComponent<CinemachineBrain>();
		Singleton<KOLEMNJJNGK>.Instance.GHOIMFHFKNO();
		MBOEHPHDNFD dPCPNOJGPBI = new MBOEHPHDNFD();
		HGIFCJABNKJ hGIFCJABNKJ = new HGIFCJABNKJ(JEEDBIGHHOM.Strategy, this, dPCPNOJGPBI, Singleton<KOLEMNJJNGK>.Instance.DPFLFOIPJMG);
		hGIFCJABNKJ.Start<DGFKOJNELBK>();
		LIOKOINNJAN.Add(hGIFCJABNKJ);
		HGIFCJABNKJ hGIFCJABNKJ2 = new HGIFCJABNKJ(JEEDBIGHHOM.Performance, this, dPCPNOJGPBI, Singleton<KOLEMNJJNGK>.Instance.DAELKFIHHAH);
		hGIFCJABNKJ2.Start<DMAJDMHELOE>();
		LIOKOINNJAN.Add(hGIFCJABNKJ2);
		OHDCBPIAPNM oHDCBPIAPNM = new OHDCBPIAPNM(JEEDBIGHHOM.Auto, this, dPCPNOJGPBI, Singleton<KOLEMNJJNGK>.Instance.JACMDNJDDGP);
		oHDCBPIAPNM.Start<GJMNOPEPGDJ>();
		LIOKOINNJAN.Add(oHDCBPIAPNM);
		HJOMJBKODMC();
		FGDINFFJPHK(Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI);
		Singleton<MessageSystemEx>.Instance.SendMessage(622u, DGHAPLOIMPJ.FFFGAJGEOLP.LNIBOOHEIAD);
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableCameraLog);
		FNHHJLNCDCI fNHHJLNCDCI = Singleton<OGNDAJIEOHA>.Instance.FNHHJLNCDCI;
		if (fNHHJLNCDCI != null && fNHHJLNCDCI.CEJHGHDMNPM)
		{
			FNHHJLNCDCI.IDFCAKOPLBE iDFCAKOPLBE = fNHHJLNCDCI.DIOIFHDNCBH;
			HGMNHDGNFJH = new BFDJGJKNIJN
			{
				JEKKLONAJKK = DOIAAKIFOEE.MEADEDBENEP,
				HPHDIAGFFEM = iDFCAKOPLBE.CKJKEOBCBPG,
				KDCFLMKOKDM = iDFCAKOPLBE.INPPOOGDNOC,
				CJOGNLFGMLC = iDFCAKOPLBE.JDBGDGCFKLN,
				GDIKNNPEMLL = iDFCAKOPLBE.PKEAOKDFOCI
			};
		}
		else
		{
			HGMNHDGNFJH = new BFDJGJKNIJN
			{
				JEKKLONAJKK = false
			};
		}
	}

	public void KAFPFDGJLDE(HGIFCJABNKJ BDBIDPNAHNJ)
	{
		if (DGHAPLOIMPJ != null && BDBIDPNAHNJ.GDOKHMHOCKH == Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI && DGHAPLOIMPJ.GDOKHMHOCKH != BDBIDPNAHNJ.GDOKHMHOCKH)
		{
			FGDINFFJPHK(Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI);
		}
	}

	private void JGMOMELKBDI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((bool)DKMPBDOFJNA.PGLIFEADPLM)
		{
			KLCLJFDFMKH.MHDBAOKJGKF();
		}
		else
		{
			KLCLJFDFMKH.NFKDIADNMBF();
		}
	}

	public static void CEHCBAIKIII()
	{
		CinemachineBrain cinemachineBrain = GMLDMELEHEO();
		HEPJPCJGOKO = (CinemachineBlenderSettings)Singleton<JIHMNDGPNMF>.Instance.FLLEGILJMCA("BlendAsset/CameraBlends");
		cinemachineBrain.m_CustomBlends = HEPJPCJGOKO;
		BKHJIAKBIBJ = (CameraStateBlenderSettings)Singleton<JIHMNDGPNMF>.Instance.FLLEGILJMCA("BlendAsset/CameraStateBlenderSettings");
		cinemachineBrain.m_DefaultBlend = BKHJIAKBIBJ.m_DefaultBlend;
		IBFCHBKGGMM = BKHJIAKBIBJ.m_GodTransitionCurve;
	}

	public static CinemachineBrain GMLDMELEHEO()
	{
		CinemachineBrain cinemachineBrain = NKKIJGDCLGA.NKAPEHMHMDB.gameObject.GetComponent<CinemachineBrain>();
		if (cinemachineBrain == null)
		{
			cinemachineBrain = NKKIJGDCLGA.NKAPEHMHMDB.gameObject.AddComponent<CinemachineBrain>();
		}
		return cinemachineBrain;
	}

	public void HAFPJHHHENN(float CCKHCDELPPB, FEDOLCEDOMD PMKMHMOLIID)
	{
		KFLPOEDMLIK = CCKHCDELPPB;
		AGAHDICJJGL = PMKMHMOLIID;
		GEAPKCOIAEN = 0f;
	}
}
