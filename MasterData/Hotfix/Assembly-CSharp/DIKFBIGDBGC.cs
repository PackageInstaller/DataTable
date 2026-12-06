using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DIKFBIGDBGC
{
	private class ABNMGJNBIGB
	{
		private class BPMEINHDFFG
		{
			private HDNNIADDKFP DOCFHMMHMLI;

			private HDNNIADDKFP.BJNMEKJOMEP PIJBDEBFAAO;

			private GameObject EANLGNOHIBE;

			private Transform IANPMGOGFFG;

			private Transform MNHICBJOOJF;

			private Image HOFCDIINLMJ;

			private Text LOMFMCCBGIC;

			private AMJCAEGOCEK LANCJBAHIDA;

			private Transform MKJJLNOFNFI;

			private Transform KHAHDFAGOCJ;

			private SmoothMask ILEOOJPJHIO;

			private GFButton ILPBKNNDELC;

			public HDNNIADDKFP.BJNMEKJOMEP AMOOGBFOCCJ => PIJBDEBFAAO;

			public BPMEINHDFFG(HDNNIADDKFP KDMNOIHHLHH, HDNNIADDKFP.BJNMEKJOMEP PAICNDDONKG, GameObject IIHMKDNGOAA)
			{
				DOCFHMMHMLI = KDMNOIHHLHH;
				PIJBDEBFAAO = PAICNDDONKG;
				EANLGNOHIBE = IIHMKDNGOAA;
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				IANPMGOGFFG = component.GMBACJEEACH<Transform>("mTransCD");
				MNHICBJOOJF = component.GMBACJEEACH<Transform>("mGrpSkill");
				HOFCDIINLMJ = component.GMBACJEEACH<Image>("mIcon");
				LOMFMCCBGIC = component.GMBACJEEACH<Text>("mTextCD");
				MKJJLNOFNFI = component.GMBACJEEACH<Transform>("mTransProgress");
				KHAHDFAGOCJ = component.GMBACJEEACH<Transform>("mTransMax");
				KHAHDFAGOCJ.KJKHOEOBEPE(JLDANEKNAAH: false);
				MKJJLNOFNFI.KJKHOEOBEPE(JLDANEKNAAH: true);
				ILEOOJPJHIO = component.GMBACJEEACH<SmoothMask>("mProgessMask");
				ILPBKNNDELC = component.GMBACJEEACH<GFButton>("SkillBtn");
				ILPBKNNDELC.OFGHPEHAJFA(FJNHIPFPBME);
				LANCJBAHIDA = new AMJCAEGOCEK(component, PAICNDDONKG);
				if (PAICNDDONKG != null)
				{
					HOFCDIINLMJ.sprite = APCFNMEIDEM.IONNMOCOPEE(PAICNDDONKG.NPPAMLKFKNA.IMMLAELBCLA);
				}
				IANPMGOGFFG.KJKHOEOBEPE(JLDANEKNAAH: false);
				OOBMAFNFHCM();
				MNHICBJOOJF.KJKHOEOBEPE(PAICNDDONKG != null);
			}

			public void OGHKMCEACOB()
			{
				if (PIJBDEBFAAO != null)
				{
					LANCJBAHIDA.BLNADMDHGNK();
					bool flag = false;
					if (PIJBDEBFAAO.OGCCPIJNOAM == 0)
					{
						flag = true;
						ILEOOJPJHIO.FillAmount = 1f;
					}
					else
					{
						flag = PIJBDEBFAAO.MAHLCDNNBGM >= PIJBDEBFAAO.OGCCPIJNOAM;
						ILEOOJPJHIO.FillAmount = (float)PIJBDEBFAAO.MAHLCDNNBGM / (float)PIJBDEBFAAO.OGCCPIJNOAM;
					}
					KHAHDFAGOCJ.KJKHOEOBEPE(flag);
					MKJJLNOFNFI.KJKHOEOBEPE(!flag);
				}
			}

			public void HAEAEHMODKL()
			{
				if (PIJBDEBFAAO != null)
				{
					IANPMGOGFFG.KJKHOEOBEPE(PIJBDEBFAAO.EFIHLEPGFCE > 0);
					LOMFMCCBGIC.text = PIJBDEBFAAO.EFIHLEPGFCE.ToString();
				}
			}

			public void OOBMAFNFHCM()
			{
				OGHKMCEACOB();
				HAEAEHMODKL();
			}

			private void FJNHIPFPBME()
			{
				BFFHKLOFMKK.OKAPEKPKDFD oKAPEKPKDFD = new BFFHKLOFMKK.OKAPEKPKDFD();
				oKAPEKPKDFD.NJNHBOEMPFD = new List<BFFHKLOFMKK.MAKKONKEPNN>();
				for (uint num = 1u; num <= 3; num++)
				{
					HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP = DOCFHMMHMLI.GALGIEIMJPO(num);
					if (bJNMEKJOMEP != null && bJNMEKJOMEP.NPPAMLKFKNA != null)
					{
						BFFHKLOFMKK.MAKKONKEPNN mAKKONKEPNN = new BFFHKLOFMKK.MAKKONKEPNN();
						mAKKONKEPNN.MAHLCDNNBGM = bJNMEKJOMEP.MAHLCDNNBGM;
						mAKKONKEPNN.OGCCPIJNOAM = bJNMEKJOMEP.OGCCPIJNOAM;
						mAKKONKEPNN.HEEEOGDNPJA = bJNMEKJOMEP.NPPAMLKFKNA.IMMLAELBCLA;
						mAKKONKEPNN.APKDMNOIPMM = bJNMEKJOMEP.LGKKLODMJAM.BJHIGAPDGBP;
						mAKKONKEPNN.KJPJCLPDAMB = bJNMEKJOMEP.KJPJCLPDAMB;
						oKAPEKPKDFD.NJNHBOEMPFD.Add(mAKKONKEPNN);
					}
					else if (bJNMEKJOMEP == null && num == 1)
					{
						oKAPEKPKDFD.NJNHBOEMPFD.Add(null);
					}
				}
				oKAPEKPKDFD.OJCPHOACFJD = DOCFHMMHMLI.OJCPHOACFJD;
				oKAPEKPKDFD.ODCEBLHGCAF = DOCFHMMHMLI.GPNEDNDNELJ;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatSupportSkillDetailDialog, oKAPEKPKDFD, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}

			public void GCOIBHGFMOC()
			{
				if (EANLGNOHIBE != null)
				{
					Object.Destroy(EANLGNOHIBE);
				}
				LANCJBAHIDA = null;
			}
		}

		private HDNNIADDKFP DOCFHMMHMLI;

		private HDNNIADDKFP.BJNMEKJOMEP DKEHDMMGACE;

		private IMACBEIAMOK JMCIPLKBBGP;

		private GFButton ILPBKNNDELC;

		private GameObject EANLGNOHIBE;

		private Text BJBPDOCFOLL;

		private Image OFGOJFCNNOD;

		private Image KJMKAEACFMP;

		private Transform AOAPEFBDPDK;

		private Image BKOIDJAIBMC;

		private Transform EDMDHJHMHJP;

		private Text LOMFMCCBGIC;

		private Transform MNHICBJOOJF;

		private Transform KPNMDIJIAGM;

		private Transform KLDEEEAJAMB;

		private Transform PJIPFNMBINF;

		private Transform NELEHMHGCNB;

		private Transform CCAKPPJNDJJ;

		private ScrollListChild JEDPLBJIKAI;

		private AMJCAEGOCEK LANCJBAHIDA;

		private static readonly uint MDDCJLMABMM = 2u;

		private static readonly uint CBABHFDJJAF = 3u;

		private List<BPMEINHDFFG> OHDGGEKDJIB;

		private Animator KDCDCHKBIPJ;

		private static readonly string DCGJLPMKNIL = "UnlockStated";

		private static readonly string BLCLJJLJJIK = "LoopTip";

		private CanvasGroup BBIOOMDFPIA;

		private void AIFMGNPJFHN()
		{
			BJBPDOCFOLL.text = $"{DKEHDMMGACE.MAHLCDNNBGM}/{DKEHDMMGACE.OGCCPIJNOAM}";
			OFGOJFCNNOD.fillAmount = (float)DKEHDMMGACE.MAHLCDNNBGM / (float)DKEHDMMGACE.OGCCPIJNOAM;
			KJMKAEACFMP.fillAmount = (float)DKEHDMMGACE.MAHLCDNNBGM / (float)DKEHDMMGACE.OGCCPIJNOAM;
			bool flag = DKEHDMMGACE.MAHLCDNNBGM >= DKEHDMMGACE.OGCCPIJNOAM;
			AOAPEFBDPDK.KJKHOEOBEPE(flag);
			KDCDCHKBIPJ.SetBool(DCGJLPMKNIL, !flag);
			LANCJBAHIDA.BLNADMDHGNK();
		}

		private void FBDBFEKKMLF(GameObject BPNAMLNEDMJ)
		{
			if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
			{
				OPEIPCNLBGO(BPNAMLNEDMJ);
			}
		}

		private void OPEIPCNLBGO(GameObject BPNAMLNEDMJ)
		{
			JMCIPLKBBGP.FHIOEMANHCC.FPNPPHIPMGF(ECACABAAFDJ: false);
		}

		public void GCOIBHGFMOC()
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(97u, ACAJPLAHAOL);
			Singleton<MessageSystemEx>.Instance.RemoveListener(730u, AALALKGFFAI);
			Singleton<MessageSystemEx>.Instance.RemoveListener(731u, LDCDOPIAACE);
			Object.Destroy(EANLGNOHIBE);
			if (OHDGGEKDJIB != null)
			{
				foreach (BPMEINHDFFG item in OHDGGEKDJIB)
				{
					item.GCOIBHGFMOC();
				}
				OHDGGEKDJIB.Clear();
			}
			LANCJBAHIDA = null;
			Singleton<MessageSystemEx>.Instance.RemoveListener(5001235u, CKMIKMJJFOG);
		}

		private void GNLCCGDLPFK(GameObject BPHHALPPCME)
		{
			AHPGPGAOMJL(OMHMBAGNLEM: true);
		}

		private void AHPGPGAOMJL(bool OMHMBAGNLEM)
		{
			if (DKEHDMMGACE == null)
			{
				return;
			}
			HDNNIADDKFP.BJNMEKJOMEP dKEHDMMGACE = DKEHDMMGACE;
			if (Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
			{
				PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6052L).EIMFKKINHMG));
				return;
			}
			if (!dKEHDMMGACE.BOADNEOAFEF() || DKEHDMMGACE.EFIHLEPGFCE > 0)
			{
				PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6049L).EIMFKKINHMG));
				return;
			}
			if (dKEHDMMGACE.KJPJCLPDAMB < Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.OEOKGIFEJKG)
			{
				PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6050L).EIMFKKINHMG));
				return;
			}
			if (CNDKDPMJANK(out var _))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5001232u, this);
				return;
			}
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
			if (gEDOJPFMCMG != null && !Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JBGLABAJHFF.KGMBFFGHNDI(gEDOJPFMCMG.GPNEDNDNELJ))
			{
				PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6051L).EIMFKKINHMG));
				return;
			}
			if (!DOCFHMMHMLI.OHAAPMNAEPF)
			{
				PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6004L).EIMFKKINHMG));
				return;
			}
			int num = 0;
			float num2 = Mathf.Min(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB.Count, dKEHDMMGACE.KJPJCLPDAMB);
			for (int i = 1; (float)i <= num2; i++)
			{
				if (BPBKIPOKCBL(i))
				{
					num = i;
					break;
				}
			}
			int num3 = Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG;
			bool flag = num3 == 0 || !BPBKIPOKCBL(num3);
			if ((num > 0) & flag & OMHMBAGNLEM)
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.CBGIOMPMLIF(num - 1, FKAKPNKCKJO);
			}
			else
			{
				FKAKPNKCKJO();
			}
		}

		private void GDFIIIIBNKO(GameObject BPNAMLNEDMJ)
		{
			if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
			{
				POLMJFIAIHA(BPNAMLNEDMJ);
			}
		}

		private void CKMIKMJJFOG(DNJBEJGCEKM IHIJNGMLPPK)
		{
			AHPGPGAOMJL(OMHMBAGNLEM: false);
		}

		public ABNMGJNBIGB(HDNNIADDKFP KDMNOIHHLHH, Transform CJPMFDCMOME, IMACBEIAMOK DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
			EANLGNOHIBE = CJPMFDCMOME.gameObject;
			DOCFHMMHMLI = KDMNOIHHLHH;
			LuaBindingNew component = CJPMFDCMOME.GetComponent<LuaBindingNew>();
			ILPBKNNDELC = component.GMBACJEEACH<GFButton>("mBtnSkill");
			KDCDCHKBIPJ = ILPBKNNDELC.GetComponent<Animator>();
			BBIOOMDFPIA = ILPBKNNDELC.GetComponent<CanvasGroup>();
			KDCDCHKBIPJ.keepAnimatorControllerStateOnDisable = true;
			KDCDCHKBIPJ.SetBool(DCGJLPMKNIL, value: true);
			EventTriggerListener eventTriggerListener = EventTriggerListener.GMBACJEEACH(ILPBKNNDELC.gameObject);
			eventTriggerListener.onPress = POLMJFIAIHA;
			eventTriggerListener.onUp = OPEIPCNLBGO;
			eventTriggerListener.onClick = GNLCCGDLPFK;
			eventTriggerListener.onEnter = GDFIIIIBNKO;
			eventTriggerListener.onExit = FBDBFEKKMLF;
			BJBPDOCFOLL = component.GMBACJEEACH<Text>("mTextEnergy");
			OFGOJFCNNOD = component.GMBACJEEACH<Image>("mImgProgress");
			KJMKAEACFMP = component.GMBACJEEACH<Image>("mImgProgressAdd");
			AOAPEFBDPDK = component.GMBACJEEACH<Transform>("mFullEffect");
			BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImgIcon");
			JEDPLBJIKAI = component.GMBACJEEACH<ScrollListChild>("mGrpPassive");
			EDMDHJHMHJP = component.GMBACJEEACH<Transform>("mGrpNone");
			LOMFMCCBGIC = component.GMBACJEEACH<Text>("mTextCD");
			MNHICBJOOJF = component.GMBACJEEACH<Transform>("mGrpSkill");
			KPNMDIJIAGM = component.GMBACJEEACH<Transform>("mGrpText");
			KLDEEEAJAMB = component.GMBACJEEACH<Transform>("mGrpCD");
			PJIPFNMBINF = component.GMBACJEEACH<Transform>("mGrpPassiveRoot");
			NELEHMHGCNB = component.GMBACJEEACH<Transform>("mGrpIcon");
			CCAKPPJNDJJ = component.GMBACJEEACH<Transform>("mGrpDeco");
			Singleton<MessageSystemEx>.Instance.AddListener(97u, ACAJPLAHAOL);
			Singleton<MessageSystemEx>.Instance.AddListener(730u, AALALKGFFAI);
			Singleton<MessageSystemEx>.Instance.AddListener(731u, LDCDOPIAACE);
			DKEHDMMGACE = DOCFHMMHMLI.GALGIEIMJPO(1u);
			OHDGGEKDJIB = new List<BPMEINHDFFG>();
			for (uint num = MDDCJLMABMM; num <= CBABHFDJJAF; num++)
			{
				HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP = DOCFHMMHMLI.GALGIEIMJPO(num);
				if (bJNMEKJOMEP != null && bJNMEKJOMEP.LGKKLODMJAM != null)
				{
					Transform transform = JEDPLBJIKAI.GHHMGPGKEBD(JEDPLBJIKAI.transform);
					BPMEINHDFFG item = new BPMEINHDFFG(DOCFHMMHMLI, bJNMEKJOMEP, transform.gameObject);
					OHDGGEKDJIB.Add(item);
				}
			}
			PJIPFNMBINF.KJKHOEOBEPE(OHDGGEKDJIB.Count > 0);
			LANCJBAHIDA = new AMJCAEGOCEK(component, DKEHDMMGACE);
			LANCJBAHIDA.KNDIHMJAHLL(KDCDCHKBIPJ);
			if (DKEHDMMGACE != null)
			{
				ILPBKNNDELC.enabled = true;
				EDMDHJHMHJP.KJKHOEOBEPE(JLDANEKNAAH: false);
				MNHICBJOOJF.KJKHOEOBEPE(JLDANEKNAAH: true);
				KPNMDIJIAGM.KJKHOEOBEPE(JLDANEKNAAH: true);
				NELEHMHGCNB.KJKHOEOBEPE(JLDANEKNAAH: true);
				CCAKPPJNDJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				BKOIDJAIBMC.sprite = APCFNMEIDEM.IONNMOCOPEE(DKEHDMMGACE.NPPAMLKFKNA.IMMLAELBCLA);
				OOBMAFNFHCM();
			}
			else
			{
				ILPBKNNDELC.enabled = false;
				EDMDHJHMHJP.KJKHOEOBEPE(JLDANEKNAAH: true);
				MNHICBJOOJF.KJKHOEOBEPE(JLDANEKNAAH: false);
				KPNMDIJIAGM.KJKHOEOBEPE(JLDANEKNAAH: false);
				NELEHMHGCNB.KJKHOEOBEPE(JLDANEKNAAH: false);
				CCAKPPJNDJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			Singleton<MessageSystemEx>.Instance.AddListener(5001235u, CKMIKMJJFOG);
		}

		private void ACAJPLAHAOL(DNJBEJGCEKM IHIJNGMLPPK)
		{
			long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
			uint num2 = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
			if (DOCFHMMHMLI.GPNEDNDNELJ != num)
			{
				return;
			}
			HDNNIADDKFP.BJNMEKJOMEP dKEHDMMGACE = DKEHDMMGACE;
			if (dKEHDMMGACE != null && dKEHDMMGACE.NPPAMLKFKNA.IMMLAELBCLA == num2)
			{
				MCDEPAFMMDD();
				return;
			}
			foreach (BPMEINHDFFG item in OHDGGEKDJIB)
			{
				if (item != null && item.AMOOGBFOCCJ?.NPPAMLKFKNA.IMMLAELBCLA == num2)
				{
					item.OOBMAFNFHCM();
				}
			}
		}

		private bool NBIDGAFPHLD()
		{
			if (Singleton<OGNDAJIEOHA>.Instance.GFOKEEHLKJK)
			{
				return false;
			}
			if (DOCFHMMHMLI.GPNEDNDNELJ == Singleton<OGNDAJIEOHA>.Instance.IMHKCEKGNAG)
			{
				return true;
			}
			if (DOCFHMMHMLI.OHAAPMNAEPF && DOCFHMMHMLI.NKILMNBFAHK() && Singleton<OGNDAJIEOHA>.Instance.BIMCLOHHBJJ() == null)
			{
				return true;
			}
			return false;
		}

		private void EAMLDHIIKGA()
		{
			bool bLHOPCOFODM = NBIDGAFPHLD();
			DEJGIFDFBOM(bLHOPCOFODM);
		}

		private void DEJGIFDFBOM(bool BLHOPCOFODM)
		{
			KDCDCHKBIPJ.SetBool(BLCLJJLJJIK, BLHOPCOFODM);
		}

		private void POLMJFIAIHA(GameObject BPNAMLNEDMJ)
		{
			if (DKEHDMMGACE != null)
			{
				JMCIPLKBBGP.FHIOEMANHCC.DGBFMLNLDBK(DKEHDMMGACE.NPPAMLKFKNA, DOCFHMMHMLI);
				JMCIPLKBBGP.FHIOEMANHCC.FPNPPHIPMGF(ECACABAAFDJ: true);
			}
		}

		private void LDCDOPIAACE(DNJBEJGCEKM DKMPBDOFJNA)
		{
			EAMLDHIIKGA();
		}

		private void MCDEPAFMMDD()
		{
			if (DKEHDMMGACE != null)
			{
				AIFMGNPJFHN();
				HAEAEHMODKL();
				EAMLDHIIKGA();
			}
		}

		public void LBNHIABCMLI(bool LHAKAMMMCHM)
		{
			if (BBIOOMDFPIA != null)
			{
				BBIOOMDFPIA.blocksRaycasts = LHAKAMMMCHM;
			}
		}

		public void OOBMAFNFHCM()
		{
			MCDEPAFMMDD();
			foreach (BPMEINHDFFG item in OHDGGEKDJIB)
			{
				item?.OOBMAFNFHCM();
			}
		}

		private bool CNDKDPMJANK(out string MFBBDMFINLN)
		{
			MFBBDMFINLN = string.Empty;
			long num = Singleton<OGNDAJIEOHA>.Instance.IMHKCEKGNAG;
			if (num == DOCFHMMHMLI.GPNEDNDNELJ)
			{
				return false;
			}
			HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(num);
			if (hCMEGELGGDA == null || hCMEGELGGDA.LADOMFNPHAO)
			{
				return false;
			}
			MFBBDMFINLN = hCMEGELGGDA.BOJNNPENBGF.HEAKDELLBPK;
			return true;
		}

		private void FKAKPNKCKJO()
		{
			Singleton<OGNDAJIEOHA>.Instance.KGHLEPGFPFG = false;
			Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE = DOCFHMMHMLI;
			Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI = DOCFHMMHMLI;
			Singleton<MessageSystemEx>.Instance.SendMessage(5001204u, DKEHDMMGACE.NPPAMLKFKNA);
		}

		private void AALALKGFFAI(DNJBEJGCEKM DKMPBDOFJNA)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.GFOKEEHLKJK)
			{
				EAMLDHIIKGA();
			}
		}

		private void HAEAEHMODKL()
		{
			KLDEEEAJAMB.KJKHOEOBEPE(DKEHDMMGACE.EFIHLEPGFCE > 0);
			LOMFMCCBGIC.text = DKEHDMMGACE.EFIHLEPGFCE.ToString();
		}

		private bool BPBKIPOKCBL(int KKGHFGOJGPJ)
		{
			List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.MKHHAIJJNNG(DOCFHMMHMLI.HPMLIOLJFFH, list, BLPBOJNOLBM: true, KKGHFGOJGPJ);
			bool result = false;
			foreach (GEDOJPFMCMG item in list)
			{
				if (!item.LADOMFNPHAO)
				{
					result = true;
					break;
				}
			}
			global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
			return result;
		}
	}

	private class AMJCAEGOCEK
	{
		private static readonly string KANDPMHEEOL = "+{0}";

		private static readonly string PENDKGOPFEB = "ProgressGlow";

		private static readonly string MCOJPDCHJNA = "FadeIn";

		private Animator FCKIHGKNIEC;

		private Text JMCKHGEABLA;

		private int BAJHEGDABHI;

		private Animator NFKLPOKFPBM;

		private readonly HDNNIADDKFP.BJNMEKJOMEP MMFDKCDDHJC;

		public AMJCAEGOCEK(LuaBindingNew DFGIIKKMIEJ, HDNNIADDKFP.BJNMEKJOMEP PAICNDDONKG)
		{
			MMFDKCDDHJC = PAICNDDONKG;
			FCKIHGKNIEC = DFGIIKKMIEJ.GMBACJEEACH<Animator>("mAnimator_GrpAddNum");
			JMCKHGEABLA = DFGIIKKMIEJ.GMBACJEEACH<Text>("mText_AddNum");
			BAJHEGDABHI = -1;
		}

		public void KNDIHMJAHLL(Animator LGPMHEPHCCM)
		{
			NFKLPOKFPBM = LGPMHEPHCCM;
		}

		public void BLNADMDHGNK()
		{
			if (MMFDKCDDHJC == null || BAJHEGDABHI == MMFDKCDDHJC.MAHLCDNNBGM)
			{
				return;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.GNIMGCPOOOO)
			{
				BAJHEGDABHI = MMFDKCDDHJC.MAHLCDNNBGM;
				return;
			}
			int num = MMFDKCDDHJC.MAHLCDNNBGM - MMFDKCDDHJC.MDCAGFGFAGA;
			if (num > 0)
			{
				GLOHFLKCNCC(num);
				BAJHEGDABHI = MMFDKCDDHJC.MAHLCDNNBGM;
			}
		}

		private void GLOHFLKCNCC(int DMPPOHIHHBJ)
		{
			FCKIHGKNIEC.SetTrigger(MCOJPDCHJNA);
			JMCKHGEABLA.text = string.Format(KANDPMHEEOL, DMPPOHIHHBJ);
			if (NFKLPOKFPBM != null)
			{
				NFKLPOKFPBM.SetTrigger(PENDKGOPFEB);
			}
		}
	}

	private List<ABNMGJNBIGB> HNBEGABHEOJ = new List<ABNMGJNBIGB>();

	private GameObject EANLGNOHIBE;

	private IMACBEIAMOK JMCIPLKBBGP;

	public void FLDPAFOFIMH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (ABNMGJNBIGB item in HNBEGABHEOJ)
		{
			item.GCOIBHGFMOC();
		}
		HNBEGABHEOJ.Clear();
	}

	private void BKDJKDFBCPO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (HNBEGABHEOJ == null)
		{
			return;
		}
		foreach (ABNMGJNBIGB item in HNBEGABHEOJ)
		{
			item.OOBMAFNFHCM();
		}
	}

	public void PNEDOLCCKKF()
	{
		List<HDNNIADDKFP> list = global::CBJBMMNFNCJ<List<HDNNIADDKFP>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KAMNDFIFBOF(list);
		foreach (HDNNIADDKFP item in list)
		{
			ScrollListChild component = EANLGNOHIBE.GetComponent<ScrollListChild>();
			Transform cJPMFDCMOME = component.GHHMGPGKEBD(component.transform);
			HNBEGABHEOJ.Add(new ABNMGJNBIGB(item, cJPMFDCMOME, JMCIPLKBBGP));
		}
		global::CBJBMMNFNCJ<List<HDNNIADDKFP>>.ReleaseGlobal(list);
	}

	public void AKLGILMAPPG()
	{
		foreach (ABNMGJNBIGB item in HNBEGABHEOJ)
		{
			item.OOBMAFNFHCM();
		}
	}

	public DIKFBIGDBGC(IMACBEIAMOK DOOKDDOEPED, Transform KMJIHGABOMM)
	{
		JMCIPLKBBGP = DOOKDDOEPED;
		EANLGNOHIBE = KMJIHGABOMM.gameObject;
		Singleton<MessageSystemEx>.Instance.AddListener(96u, EKBGCECOBBD);
		Singleton<MessageSystemEx>.Instance.AddListener(101167u, FLDPAFOFIMH);
		Singleton<MessageSystemEx>.Instance.AddListener(4294967193u, BKDJKDFBCPO);
	}

	public void LBNHIABCMLI(bool LHAKAMMMCHM)
	{
		foreach (ABNMGJNBIGB item in HNBEGABHEOJ)
		{
			item.LBNHIABCMLI(LHAKAMMMCHM);
		}
	}

	private void EKBGCECOBBD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PNEDOLCCKKF();
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(96u, EKBGCECOBBD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101167u, FLDPAFOFIMH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4294967193u, BKDJKDFBCPO);
		foreach (ABNMGJNBIGB item in HNBEGABHEOJ)
		{
			item.GCOIBHGFMOC();
		}
		HNBEGABHEOJ.Clear();
		HNBEGABHEOJ = null;
	}
}
