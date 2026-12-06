using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Spine;
using UnityEngine;

namespace Activities.ActivityKittyCafe;

public class ActivityKittyCafeModel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PDLFLBMOIGI
	{
		public ActivityKittyCafeModel _003C_003E4__this;

		public GFSpine staffSpine;

		public string targetAni;

		public PDLFLBMOIGI()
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

		internal void OKNNPAIBAAM(TrackEntry trackEntry)
		{
			_003C_003E4__this.FBHEDLJLFOJ(staffSpine, targetAni);
		}
	}

	protected BDCLPAOIKGP OGAAIKAOKJM;

	private MFACDEPEBID.IKBIGNDINKH CHOHGEBLFMI;

	private uint CJJHEKHEBLB;

	protected string IELMFHBLJPM;

	protected global::KNKMJFCBJNF<ActivityKittyCafeModel> GOPAPKMFLNG;

	private MFACDEPEBID.BBFHLPAOOGK AKNJKOFMJOE;

	private MFACDEPEBID.BAKJDKGDFNI HHAJDPBDGOI = MFACDEPEBID.BAKJDKGDFNI.Right;

	private FNMBMMLEPIP OAEONLNJFIC;

	private List<DDEKBOGGHAA> GIFHDIFPJAO;

	private DDEKBOGGHAA MIPHLAMPFHH;

	private DDEKBOGGHAA LKIOEEKFBAM;

	private List<DDEKBOGGHAA> DJFMPIBOEBH;

	private int PPHPBLJOJPD;

	[CompilerGenerated]
	private uint FAFMHLEIOBH__BackingField;

	private uint INMLBCOAKNO;

	public BPDKAGECMHA _activitySimAvatarPathData;

	private PAFEDLGIIMO.FMBGICEMFMI ONFICGBHEKM = PAFEDLGIIMO.FMBGICEMFMI.Loop;

	private KeyValuePair<uint, double>[] GCACIOFLLGF;

	private int ECNKIDECDME;

	private int EBPDGFMDOEK;

	private float MENCDGBAGCL;

	public bool IsLoaded;

	private uint ILFCDBAEJNF = uint.MaxValue;

	private float FIHPJDHKFEM;

	private AJKNCHEJGEA MFFMKNGENDF;

	private float BLPBFPLODMG = 3f;

	private AJKNCHEJGEA CGKPEEFAKBI;

	private bool JDKGLMFJCLJ;

	private StcTableDataMap<BKGGAECECOD> MAFPAJKKCMN;

	private List<uint> LLIHIMDHCOL = new List<uint>();

	private int OKHJCBGOPHC;

	private AJKNCHEJGEA AGADDMOAIFI;

	public MFACDEPEBID.IKBIGNDINKH AFBJKPILLPH => CHOHGEBLFMI;

	public uint NMNNDHHFFIC => CJJHEKHEBLB;

	public string LOFOELMBDBM => IELMFHBLJPM;

	public FNMBMMLEPIP ENCOIHEBMDI => OAEONLNJFIC;

	public DDEKBOGGHAA AIACIGEOBAP => LKIOEEKFBAM;

	public float BNLKJLCIBEG
	{
		get
		{
			if (GCACIOFLLGF == null || ECNKIDECDME >= GCACIOFLLGF.Length)
			{
				return 0f;
			}
			return (float)GCACIOFLLGF[ECNKIDECDME].Value;
		}
	}

	public uint FFBPLOIDHDG
	{
		[CompilerGenerated]
		get
		{
			return FAFMHLEIOBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FAFMHLEIOBH__BackingField = value;
		}
	}

	internal BPDKAGECMHA NBGBMEBFKEK => _activitySimAvatarPathData;

	public PAFEDLGIIMO.FMBGICEMFMI HAIGEJJLNOH => ONFICGBHEKM;

	public KeyValuePair<uint, double>[] AADEPINFCCI => GCACIOFLLGF;

	public int KGPAPADAOEB => ECNKIDECDME;

	public int JCKHINODFKP
	{
		get
		{
			return EBPDGFMDOEK;
		}
		set
		{
			ECNKIDECDME = EBPDGFMDOEK;
			if (value >= GCACIOFLLGF.Length)
			{
				value = 0;
			}
			EBPDGFMDOEK = value;
		}
	}

	public uint PPGBHEFMECK
	{
		get
		{
			if (GCACIOFLLGF == null || ECNKIDECDME >= GCACIOFLLGF.Length)
			{
				return 0u;
			}
			return GCACIOFLLGF[ECNKIDECDME].Key;
		}
	}

	public uint MLAGAKAELEJ
	{
		get
		{
			if (GCACIOFLLGF == null || EBPDGFMDOEK >= GCACIOFLLGF.Length)
			{
				return 0u;
			}
			return GCACIOFLLGF[EBPDGFMDOEK].Key;
		}
	}

	public float DKGGMKJAHCK
	{
		get
		{
			return MENCDGBAGCL;
		}
		set
		{
			MENCDGBAGCL = value;
		}
	}

	public float OFGKLBDLLJF
	{
		get
		{
			return FIHPJDHKFEM;
		}
		set
		{
			FIHPJDHKFEM = value;
		}
	}

	public void OLEDOONNOAM()
	{
		if (CHOHGEBLFMI == MFACDEPEBID.IKBIGNDINKH.Npc)
		{
			GOPAPKMFLNG.OBOONDNMPED<DCGIIOEDLEB>();
		}
	}

	public void LFLKIPPACEA()
	{
		OGAAIKAOKJM?.LFLKIPPACEA();
	}

	public void NLGPDOJKAFN(GPHLJDBLFEG DMOMJAFFGGG)
	{
		if (CHOHGEBLFMI == MFACDEPEBID.IKBIGNDINKH.Npc)
		{
			GOPAPKMFLNG.OBOONDNMPED<JFONCPMIIDM>(DMOMJAFFGGG);
		}
		AKNJKOFMJOE = MFACDEPEBID.BBFHLPAOOGK.Interact;
	}

	public Vector3 JOAJJJMMHIC()
	{
		return OGAAIKAOKJM.JOAJJJMMHIC();
	}

	public void PHELMPIFJOB(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		OGAAIKAOKJM.PHELMPIFJOB(IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	private void PAOGLMHDGMM()
	{
		APBHBAGHJCD aPBHBAGHJCD = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.LOHIBMKGICM(FFBPLOIDHDG);
		if (aPBHBAGHJCD != null && (aPBHBAGHJCD.IHNJPCIMJAN != 4 || NMNNDHHFFIC != 2 || Singleton<LMAIIFAKIDH>.Instance.DCACEPOKFOJ(FFBPLOIDHDG)))
		{
			ABJNLJNMGAG(HAGLNLAFGNA: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.LoadModelUI, this, aPBHBAGHJCD);
		}
	}

	public virtual void LHAABGPAGPO()
	{
		if (GOPAPKMFLNG != null && GOPAPKMFLNG.PKDGPAJBEAC)
		{
			GOPAPKMFLNG.OBOONDNMPED<CLIAMEJGMOC>();
		}
	}

	public void CLDHMDLKHHP(Action JJKNCOLEFOO)
	{
		OGAAIKAOKJM.CLDHMDLKHHP(JJKNCOLEFOO);
	}

	public virtual void AHBAGKNPJFN(object LCHDHKPOFMB = null)
	{
		if (GOPAPKMFLNG.PKDGPAJBEAC)
		{
			return;
		}
		if (_activitySimAvatarPathData == null)
		{
			if (NMNNDHHFFIC != 2 || !Singleton<LMAIIFAKIDH>.Instance.JOFMDJDMOMI(FFBPLOIDHDG))
			{
				GOPAPKMFLNG.Start<OLIFFJEBDCC>(9999f);
			}
		}
		else
		{
			GOPAPKMFLNG.Start<CLIAMEJGMOC>(LCHDHKPOFMB);
		}
	}

	[CompilerGenerated]
	private bool GJBHODNDGLG(uint FLAGOKDGNPL, out ActivityKittyCafeModel IGMHLCIGBJA)
	{
		IGMHLCIGBJA = null;
		if (FLAGOKDGNPL == 0)
		{
			return true;
		}
		MCNEBNEPDEA dataById = LKPKEOCIFAI.BCOBOGGAKPN.GetDataById(FLAGOKDGNPL);
		if (dataById == null)
		{
			Debug.LogError($"mylog: 配置的条件id不存在:{FLAGOKDGNPL}");
			return false;
		}
		uint key = GCACIOFLLGF[ECNKIDECDME].Key;
		FFMJLJNIILJ fFMJLJNIILJ = GLIHPOHOHHD(key);
		float num = OGAAIKAOKJM.PHKINIMLLPN();
		if (dataById.ALHBKKJKIEO != 0 && fFMJLJNIILJ != null && (dataById.ALHBKKJKIEO != fFMJLJNIILJ.IHCHOJFOAAJ || fFMJLJNIILJ.LKGKGNMHHPP - (double)transform.position.x > (double)(num - 0.1f)))
		{
			return false;
		}
		if (dataById.KJDGFOJPJCL != 0)
		{
			if (dataById.KJDGFOJPJCL != fFMJLJNIILJ.MEADJEFAKLH)
			{
				return false;
			}
			ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FDNIBPPDOOK(fFMJLJNIILJ.MEADJEFAKLH);
			if (activityKittycafe2ArticleModel == null || activityKittycafe2ArticleModel.transform.position.x - transform.position.x > num - 0.1f)
			{
				return false;
			}
		}
		if (dataById.OMAPAFHFMIK != 0)
		{
			if (key == 0)
			{
				return false;
			}
			List<ActivityKittyCafeModel> list = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FFNDCAFJNGH(key);
			if (list == null || list.Count == 0)
			{
				return false;
			}
			if (list.Contains(this))
			{
				list.Remove(this);
			}
			foreach (ActivityKittyCafeModel item in list)
			{
				if (item.ENCOIHEBMDI.OBLCBPDOBOI == dataById.OMAPAFHFMIK && item.DDJOICBAOMO())
				{
					IGMHLCIGBJA = item;
					return true;
				}
			}
			return false;
		}
		if (dataById.OAECAMNLCID != 0)
		{
			IGMHLCIGBJA = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.MBEHCHAOHPK(key);
			ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel2 = IGMHLCIGBJA as ActivityKittycafe2ArticleModel;
			if (null != activityKittycafe2ArticleModel2)
			{
				if (activityKittycafe2ArticleModel2.PDICEIHONLG())
				{
					return activityKittycafe2ArticleModel2.CanMultiAvatar;
				}
				return true;
			}
		}
		return true;
	}

	public void PDFOKDFAHMD()
	{
		foreach (DDEKBOGGHAA item in GIFHDIFPJAO)
		{
			if (item.KGPAJGNMILN == 2)
			{
				CLHJCHMOMGK(item);
				break;
			}
		}
	}

	public void ENAOHNBNLNG(uint MAPBNAFHLBB, bool CAIHPBAGPOP = true, Action<bool> IIEIHNFDAEC = null)
	{
		uint key = AADEPINFCCI[KGPAPADAOEB].Key;
		FFMJLJNIILJ fFMJLJNIILJ = GLIHPOHOHHD(key);
		FFMJLJNIILJ fFMJLJNIILJ2 = GLIHPOHOHHD(MAPBNAFHLBB);
		if (fFMJLJNIILJ2 == null || fFMJLJNIILJ == null)
		{
			if (MAPBNAFHLBB != 0)
			{
				LoggerHelper.Error($"mylog:{MAPBNAFHLBB} 在ActivityKittyCafeSceneData表里找不到");
			}
			IIEIHNFDAEC?.Invoke(obj: false);
			return;
		}
		bool flag = fFMJLJNIILJ2.LKGKGNMHHPP >= fFMJLJNIILJ.LKGKGNMHHPP;
		double num = fFMJLJNIILJ2.LKGKGNMHHPP;
		double jCAIANEHFOD = fFMJLJNIILJ2.DLMKBBDEOPD;
		List<ActivityKittyCafeModel> list = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.FFNDCAFJNGH(MAPBNAFHLBB);
		if (list != null)
		{
			if (list.Contains(this))
			{
				list.Remove(this);
			}
			ActivityKittyCafeModel activityKittyCafeModel = null;
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				ActivityKittyCafeModel activityKittyCafeModel2 = list.get_Item(num2);
				if (activityKittyCafeModel2.AFBJKPILLPH == MFACDEPEBID.IKBIGNDINKH.Npc)
				{
					activityKittyCafeModel = activityKittyCafeModel2;
					break;
				}
			}
			if (null != activityKittyCafeModel)
			{
				float num3 = 0f;
				num3 = activityKittyCafeModel.AAMMBGGAHPB();
				num = ((!flag) ? (num + (double)num3) : (num - (double)num3));
			}
		}
		ENAOHNBNLNG(num, jCAIANEHFOD, fFMJLJNIILJ2.PLIKBAKOILJ, CAIHPBAGPOP, IIEIHNFDAEC);
	}

	public void ENAOHNBNLNG(double ONGOCIIFDHH, double JCAIANEHFOD, double BEDDOOOLFAG, bool CAIHPBAGPOP = true, Action<bool> IIEIHNFDAEC = null)
	{
		float oNGOCIIFDHH = (float)ONGOCIIFDHH;
		float jCAIANEHFOD = (float)JCAIANEHFOD;
		float bEDDOOOLFAG = (float)BEDDOOOLFAG;
		Vector3 oPADFCOKLIM = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.GCNGFIMPMDE(oNGOCIIFDHH, jCAIANEHFOD, bEDDOOOLFAG);
		if (CAIHPBAGPOP)
		{
			bool flag = ONGOCIIFDHH > (double)transform.position.x;
			GCOMOJDHOPL(flag ? MFACDEPEBID.BAKJDKGDFNI.Right : MFACDEPEBID.BAKJDKGDFNI.Left);
			OGAAIKAOKJM.ENAOHNBNLNG(oPADFCOKLIM, IIEIHNFDAEC);
		}
		else
		{
			OGAAIKAOKJM.IKFEKJOELCN(oPADFCOKLIM);
			IIEIHNFDAEC?.Invoke(obj: true);
		}
	}

	public int HMKPNMDKPFJ()
	{
		return MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelInteractManager.HMKPNMDKPFJ(this);
	}

	public void JOKEPOONJAH()
	{
		AKNJKOFMJOE = MFACDEPEBID.BBFHLPAOOGK.Idle;
	}

	public bool KCADMHNBEHF(uint MAPBNAFHLBB)
	{
		return PPGBHEFMECK == MAPBNAFHLBB;
	}

	public void NLCMKBKGNCI()
	{
		if (IsLoaded)
		{
			return;
		}
		IsLoaded = true;
		if (CHOHGEBLFMI == MFACDEPEBID.IKBIGNDINKH.Npc)
		{
			gameObject.SetActive(value: true);
			uint mAPBNAFHLBB = GCACIOFLLGF[0].Key;
			if (ILFCDBAEJNF != uint.MaxValue)
			{
				mAPBNAFHLBB = ILFCDBAEJNF;
			}
			else if (NBGBMEBFKEK != null && NBGBMEBFKEK.LAOJNHGPICO == 1 && GCACIOFLLGF.Length > 1)
			{
				int num = (JCKHINODFKP = KBEBLHEANKM.IHGJADMJEFC(0, GCACIOFLLGF.Length));
				ECNKIDECDME = JCKHINODFKP;
				mAPBNAFHLBB = GCACIOFLLGF[num].Key;
			}
			ENAOHNBNLNG(mAPBNAFHLBB, CAIHPBAGPOP: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.ModelLoadEnd, FFBPLOIDHDG, null);
			PAOGLMHDGMM();
			bool flag = Singleton<LMAIIFAKIDH>.Instance.DKDHDGNCONF(FFBPLOIDHDG);
			if ((NMNNDHHFFIC == 2) & flag)
			{
				DBONFOLFCIL(Singleton<LMAIIFAKIDH>.Instance.CKKHMDBOPEJ(FFBPLOIDHDG));
				OOMJIELIHMJ();
			}
		}
	}

	public virtual bool DDJOICBAOMO()
	{
		return GOPAPKMFLNG.LNIBOOHEIAD is OLIFFJEBDCC;
	}

	[CompilerGenerated]
	private void OBKNLDMFGIE(object BPHHALPPCME)
	{
		GOPAPKMFLNG.OBOONDNMPED<OLIFFJEBDCC>(DKGGMKJAHCK);
	}

	public void LHNPGDNLIDG()
	{
		LKIOEEKFBAM = null;
	}

	public bool HMFAGAIFKNI(MMFACILJIJO PLJFDLMABLI)
	{
		return (GOPAPKMFLNG.LNIBOOHEIAD as EEMKIBJFPHI).CCIFEBJNJCJ == PLJFDLMABLI;
	}

	public void BGEOHDGJPOC()
	{
		if (AGADDMOAIFI != null)
		{
			AGADDMOAIFI.OFCHJEBIIKP();
			AGADDMOAIFI = null;
		}
		ABJNLJNMGAG(HAGLNLAFGNA: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.DestroyModelUI, this, null);
		OGAAIKAOKJM?.GCOIBHGFMOC();
		if (OAEONLNJFIC != null && OAEONLNJFIC.GNIDCNLIIBE == 3 && HAIGEJJLNOH == PAFEDLGIIMO.FMBGICEMFMI.Once && MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB != null)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.MCDLIOMCBGP(NBGBMEBFKEK);
		}
	}

	public void IKFEKJOELCN(Vector3 IGPEAMDAAAF)
	{
		OGAAIKAOKJM.IKFEKJOELCN(IGPEAMDAAAF);
	}

	public void DBONFOLFCIL(int GELGOBKOBBK)
	{
		LLIHIMDHCOL.Clear();
		OKHJCBGOPHC = 0;
		if (GELGOBKOBBK == -1)
		{
			return;
		}
		if (MAFPAJKKCMN == null)
		{
			MAFPAJKKCMN = LKPKEOCIFAI.OMIMOLOOFOM;
		}
		foreach (BKGGAECECOD item in MAFPAJKKCMN.GetList())
		{
			if (item.NHPBMHOLNIJ == (uint)GELGOBKOBBK)
			{
				LLIHIMDHCOL.Add(item.BJHIGAPDGBP);
			}
		}
	}

	public FFMJLJNIILJ GLIHPOHOHHD(uint MAPBNAFHLBB)
	{
		return LKPKEOCIFAI.HHGKFDHCNHC.GetDataById(MAPBNAFHLBB, ignoreEmpty: true);
	}

	public virtual bool AJAFILEEGBP()
	{
		return JDKGLMFJCLJ;
	}

	public void OOMJIELIHMJ()
	{
		OKHJCBGOPHC = 0;
		ABLKJMMOLCJ();
	}

	public void BFIOPAOHAGE()
	{
		if (MIPHLAMPFHH != null)
		{
			CLHJCHMOMGK(MIPHLAMPFHH);
		}
	}

	public DDEKBOGGHAA BMNKJJKGPDJ()
	{
		if (GIFHDIFPJAO == null)
		{
			return null;
		}
		HJHKGPPBOLM();
		ActivityKittyCafeModel GCAAPPOGIME;
		return DLFOIDGMHOE(out GCAAPPOGIME);
	}

	public void PAHKIGOFAGM()
	{
		if (CHOHGEBLFMI == MFACDEPEBID.IKBIGNDINKH.Npc)
		{
			gameObject.SetActive(value: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.ModeFirstlLoadEnd, FFBPLOIDHDG, null);
	}

	public float MKJLIHJPIJI(string LFGOCJJOAIB)
	{
		return OGAAIKAOKJM.MKJLIHJPIJI(LFGOCJJOAIB);
	}

	public void JCAGGFOAOOJ(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		OGAAIKAOKJM.JCAGGFOAOOJ(IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	public Vector3 DIGBPALPCIE()
	{
		return OGAAIKAOKJM.DIGBPALPCIE();
	}

	private bool JPGGJIDOMLD(RepeatedField<uint> KJFJNCPMDEG, out ActivityKittyCafeModel JCPJOMFEAHD)
	{
		JCPJOMFEAHD = null;
		if (KJFJNCPMDEG == null || KJFJNCPMDEG.Count == 0)
		{
			return true;
		}
		bool result = false;
		foreach (uint item in KJFJNCPMDEG)
		{
			if (GJBHODNDGLG(item, out JCPJOMFEAHD))
			{
				return true;
			}
		}
		return result;
	}

	public void ABJNLJNMGAG(bool HAGLNLAFGNA)
	{
		JDKGLMFJCLJ = HAGLNLAFGNA;
	}

	private void ABLKJMMOLCJ()
	{
		if (AGADDMOAIFI != null)
		{
			AGADDMOAIFI.OFCHJEBIIKP();
			AGADDMOAIFI = null;
		}
		if (LLIHIMDHCOL.Count == 0 || OGAAIKAOKJM == null)
		{
			return;
		}
		GFSpine gFSpine = OGAAIKAOKJM.JPMNIPPIEKN();
		if (!(gFSpine == null))
		{
			string lFGOCJJOAIB = MAFPAJKKCMN.GetDataById(LLIHIMDHCOL.get_Item(OKHJCBGOPHC)).LEMDDNIPBDM;
			float duration = gFSpine.LDLIOMMPMLA(lFGOCJJOAIB).Duration;
			float num = MAFPAJKKCMN.GetDataById(LLIHIMDHCOL.get_Item(OKHJCBGOPHC)).GHBNDDGOCID;
			if (num <= duration)
			{
				num = duration;
			}
			FBHEDLJLFOJ(gFSpine, MAFPAJKKCMN.GetDataById(LLIHIMDHCOL.get_Item(OKHJCBGOPHC)).LEMDDNIPBDM);
			AGADDMOAIFI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object BPHHALPPCME) =>
			{
				OKHJCBGOPHC = (OKHJCBGOPHC + 1) % LLIHIMDHCOL.Count;
				ABLKJMMOLCJ();
			});
		}
	}

	public void DDKKDEEKJDC()
	{
		OGAAIKAOKJM.DDKKDEEKJDC();
	}

	public void LDCBIHFPLKK(int MAPPOCOBJGK = 0, string LFGOCJJOAIB = "sit")
	{
		OGAAIKAOKJM.LDCBIHFPLKK(MAPPOCOBJGK, LFGOCJJOAIB);
	}

	public void DPMPFJECIFM()
	{
		OGAAIKAOKJM.DPMPFJECIFM();
	}

	private void PIEEHCDMJKA(DDEKBOGGHAA AEHKPCEJHNN, bool KJGLHFNLAGN = true)
	{
		if (GOPAPKMFLNG.LNIBOOHEIAD is OLIFFJEBDCC oLIFFJEBDCC)
		{
			float a = MKJLIHJPIJI(AEHKPCEJHNN.ODJIGFLBPAH);
			float b = MKJLIHJPIJI(AEHKPCEJHNN.IDBCAKBKFMN);
			float num = Mathf.Max(a, b);
			oLIFFJEBDCC.NIJFFGMNDOI(num);
			MFFMKNGENDF?.OFCHJEBIIKP();
			MFFMKNGENDF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object BPHHALPPCME) =>
			{
				GOPAPKMFLNG.OBOONDNMPED<OLIFFJEBDCC>(DKGGMKJAHCK);
			});
		}
	}

	public void PMPJAAFGOCC()
	{
		float aANEOANGHGB = ((PPHPBLJOJPD == Time.frameCount) ? 0f : Time.unscaledDeltaTime);
		if (GOPAPKMFLNG != null)
		{
			GOPAPKMFLNG.Update(Time.deltaTime, aANEOANGHGB);
		}
		if (PPHPBLJOJPD != Time.frameCount)
		{
			PPHPBLJOJPD = Time.frameCount;
		}
	}

	public float MMNGABHAKBD()
	{
		return OGAAIKAOKJM.PJJNEDBFLAF();
	}

	public void HJHKGPPBOLM()
	{
		DJFMPIBOEBH = GIFHDIFPJAO.ToList();
	}

	public void CLHJCHMOMGK(bool ABIFNFEAIOP = true)
	{
		DDEKBOGGHAA aEHKPCEJHNN = BMNKJJKGPDJ();
		CLHJCHMOMGK(aEHKPCEJHNN, ABIFNFEAIOP);
	}

	public bool CNBDHNELMMC()
	{
		if (GOPAPKMFLNG.LNIBOOHEIAD is JFONCPMIIDM jFONCPMIIDM)
		{
			return jFONCPMIIDM.CNBDHNELMMC();
		}
		return true;
	}

	[CompilerGenerated]
	private void LIMMHCPOODD(object BPHHALPPCME)
	{
		OKHJCBGOPHC = (OKHJCBGOPHC + 1) % LLIHIMDHCOL.Count;
		ABLKJMMOLCJ();
	}

	public void JBPKCNEDHAC(FNMBMMLEPIP DOKKKLCAACH)
	{
		OAEONLNJFIC = DOKKKLCAACH;
		GIFHDIFPJAO = new List<DDEKBOGGHAA>();
		BGNBMNNEJAP dataById = LKPKEOCIFAI.PNHILOKLPCD.GetDataById(OAEONLNJFIC.GNIDCNLIIBE, ignoreEmpty: true);
		if (dataById != null)
		{
			uint[] array = dataById.BJHIGAPDGBP.ToArray();
			foreach (uint num in array)
			{
				DDEKBOGGHAA dataById2 = LKPKEOCIFAI.LMENBJFBJKL.GetDataById(num);
				GIFHDIFPJAO.Add(dataById2);
				if (dataById2.KGPAJGNMILN == 1)
				{
					MIPHLAMPFHH = dataById2;
				}
			}
		}
		GIFHDIFPJAO = GIFHDIFPJAO.OrderBy((DDEKBOGGHAA o) => o.GCGBHEGOKCF).ToList();
		HJHKGPPBOLM();
	}

	public virtual void FAGMBBLGAGD(object LCHDHKPOFMB = null)
	{
		if (GOPAPKMFLNG == null)
		{
			global::LKIEDBJHDOG<ActivityKittyCafeModel>[] bJFADKFHDDO = new global::LKIEDBJHDOG<ActivityKittyCafeModel>[6]
			{
				new CLIAMEJGMOC(),
				new PAFEDLGIIMO(),
				new HKNLLIDLJPN(),
				new OLIFFJEBDCC(),
				new JFONCPMIIDM(),
				new DCGIIOEDLEB()
			};
			GOPAPKMFLNG = global::KNKMJFCBJNF<ActivityKittyCafeModel>.CPHAJOBJLKL("ActivityModelState", this, new PKFGOHHFKKA(), bJFADKFHDDO);
		}
	}

	private void FBHEDLJLFOJ(GFSpine LOFGKHALBGG, string LNIBCLPDDKN)
	{
		PDLFLBMOIGI CS_0024_003C_003E8__locals8 = new PDLFLBMOIGI();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.staffSpine = LOFGKHALBGG;
		CS_0024_003C_003E8__locals8.targetAni = LNIBCLPDDKN;
		TrackEntry trackEntry = CS_0024_003C_003E8__locals8.staffSpine.PGDLEPENCMN.SetAnimation(0, CS_0024_003C_003E8__locals8.targetAni, loop: false);
		float animationEnd = trackEntry.AnimationEnd;
		float num = 6f;
		float num2 = animationEnd - num;
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		trackEntry.TrackTime = num2;
		trackEntry.Complete += (TrackEntry trackEntry2) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.FBHEDLJLFOJ(CS_0024_003C_003E8__locals8.staffSpine, CS_0024_003C_003E8__locals8.targetAni);
		};
	}

	public DDEKBOGGHAA DLFOIDGMHOE(out ActivityKittyCafeModel GCAAPPOGIME)
	{
		global::LKIEDBJHDOG<ActivityKittyCafeModel> lKIEDBJHDOG = GOPAPKMFLNG.LNIBOOHEIAD;
		DDEKBOGGHAA result = null;
		GCAAPPOGIME = null;
		if (DJFMPIBOEBH == null)
		{
			return null;
		}
		foreach (DDEKBOGGHAA item in DJFMPIBOEBH)
		{
			if (item.KGPAJGNMILN == 3)
			{
				continue;
			}
			if (lKIEDBJHDOG is OLIFFJEBDCC && item.KGPAJGNMILN == 1)
			{
				if (JPGGJIDOMLD(item.AJKJLCIDBCL, out GCAAPPOGIME))
				{
					result = item;
					break;
				}
			}
			else if (lKIEDBJHDOG is PAFEDLGIIMO && item.KGPAJGNMILN == 2)
			{
				if (JPGGJIDOMLD(item.AJKJLCIDBCL, out GCAAPPOGIME))
				{
					result = item;
					break;
				}
			}
			else if (!(lKIEDBJHDOG is PAFEDLGIIMO) && item.AJKJLCIDBCL.Count != 0 && JPGGJIDOMLD(item.AJKJLCIDBCL, out GCAAPPOGIME))
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public static void MLMGJKIELBH(string NLJIBGCODFP)
	{
		Debug.LogError(NLJIBGCODFP);
	}

	public virtual bool PDICEIHONLG()
	{
		if (!(GOPAPKMFLNG.LNIBOOHEIAD is JFONCPMIIDM))
		{
			return AKNJKOFMJOE == MFACDEPEBID.BBFHLPAOOGK.Interact;
		}
		return true;
	}

	public void PDMDGBFBFPF(BPDKAGECMHA BNOBEGGPOEG)
	{
		_activitySimAvatarPathData = BNOBEGGPOEG;
		if (_activitySimAvatarPathData == null)
		{
			GCACIOFLLGF = new KeyValuePair<uint, double>[1];
			if (ILFCDBAEJNF != uint.MaxValue)
			{
				GCACIOFLLGF[0] = new KeyValuePair<uint, double>(ILFCDBAEJNF, 9999.0);
			}
			return;
		}
		ONFICGBHEKM = (PAFEDLGIIMO.FMBGICEMFMI)_activitySimAvatarPathData.LAOJNHGPICO;
		List<KeyValuePair<uint, double>> list = new List<KeyValuePair<uint, double>>();
		for (int i = 1; i <= 10; i++)
		{
			MapField<uint, double> mapField = _activitySimAvatarPathData.JOKJKBCBJAG(i);
			if (mapField != null)
			{
				MapField<uint, double> mapField2 = mapField;
				if (mapField2.Count != 0)
				{
					list.Add(mapField2.FirstOrDefault());
				}
			}
		}
		GCACIOFLLGF = list.ToArray();
		ECNKIDECDME = 0;
		EBPDGFMDOEK = 0;
	}

	public GPHLJDBLFEG BGEKJGFPAPK()
	{
		if (CHOHGEBLFMI == MFACDEPEBID.IKBIGNDINKH.Article)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.InteractArticle, FFBPLOIDHDG, null);
			return null;
		}
		_ = GOPAPKMFLNG.LNIBOOHEIAD;
		DDEKBOGGHAA dDEKBOGGHAA = null;
		ActivityKittyCafeModel GCAAPPOGIME = null;
		dDEKBOGGHAA = DLFOIDGMHOE(out GCAAPPOGIME);
		if (dDEKBOGGHAA != null)
		{
			if (dDEKBOGGHAA.KGPAJGNMILN != 1 && dDEKBOGGHAA.KGPAJGNMILN != 2)
			{
				DJFMPIBOEBH.Remove(dDEKBOGGHAA);
			}
			return new GPHLJDBLFEG
			{
				AIACIGEOBAP = dDEKBOGGHAA,
				OLKHODEOIHJ = GCAAPPOGIME
			};
		}
		return null;
	}

	public void GCOMOJDHOPL(MFACDEPEBID.BAKJDKGDFNI PAPJDGEPNMB)
	{
		HHAJDPBDGOI = PAPJDGEPNMB;
		OGAAIKAOKJM.GCOMOJDHOPL(PAPJDGEPNMB);
	}

	public void CLHJCHMOMGK(DDEKBOGGHAA AEHKPCEJHNN, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		if (AEHKPCEJHNN == null)
		{
			return;
		}
		_ = FFBPLOIDHDG;
		_ = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.TestAvatarId;
		if (LKIOEEKFBAM != null && LKIOEEKFBAM.ODJIGFLBPAH == AEHKPCEJHNN.ODJIGFLBPAH)
		{
			return;
		}
		DDEKBOGGHAA dDEKBOGGHAA = (LKIOEEKFBAM = AEHKPCEJHNN);
		string text = dDEKBOGGHAA.ODJIGFLBPAH;
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			if (AEHKPCEJHNN.EIJJJNEBLLN)
			{
				LDCBIHFPLKK(0, text);
			}
			else
			{
				JCAGGFOAOOJ(text, ABIFNFEAIOP, HNLPNIFPNNG);
			}
		}
		DPMPFJECIFM();
		string text2 = dDEKBOGGHAA.IDBCAKBKFMN;
		if (!MFOJJCADFLK.FNGCCMMKDEK(text2))
		{
			if (AEHKPCEJHNN.EIJJJNEBLLN)
			{
				LDCBIHFPLKK(1, text);
			}
			else
			{
				PHELMPIFJOB(text2, ABIFNFEAIOP);
			}
		}
		if (!ABIFNFEAIOP)
		{
			PIEEHCDMJKA(AEHKPCEJHNN, KJGLHFNLAGN: false);
		}
	}

	public MFACDEPEBID.BAKJDKGDFNI FNMKJNDIOLN()
	{
		return HHAJDPBDGOI;
	}

	public virtual void NLACPMCGIJD(string LOFOELMBDBM, uint CPEBBANEDIO, MFACDEPEBID.IKBIGNDINKH HDDLHNJCCEO, Transform NMMILDIJDLE, uint GFHNAHCPKBN = 0u)
	{
		IELMFHBLJPM = LOFOELMBDBM;
		FFBPLOIDHDG = CPEBBANEDIO;
		INMLBCOAKNO = CPEBBANEDIO;
		CHOHGEBLFMI = HDDLHNJCCEO;
		CJJHEKHEBLB = GFHNAHCPKBN;
		LPGJJLFBFHO(NMMILDIJDLE);
	}

	protected virtual void LPGJJLFBFHO(Transform NMMILDIJDLE)
	{
		transform.position = new Vector3(10000f, 10000f, 0f);
		OGAAIKAOKJM = new OCCJAAEHIOF(this, IELMFHBLJPM, NMMILDIJDLE);
	}

	public void KAANJLCDEFP(bool NEFPOMFJJGN = false)
	{
		if (CHOHGEBLFMI == MFACDEPEBID.IKBIGNDINKH.Article)
		{
			AKNJKOFMJOE = MFACDEPEBID.BBFHLPAOOGK.Interact;
		}
		else if (NEFPOMFJJGN)
		{
			HJHKGPPBOLM();
		}
	}

	public float AAMMBGGAHPB()
	{
		return OGAAIKAOKJM.AAMMBGGAHPB();
	}
}
