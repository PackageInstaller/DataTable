using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public abstract class JLMEKGFLIMM : JEDDCELOEPH.CLFPKNOMCEK
{
	public static string GEPGONNMGBP = "God";

	public static string KFKMNNNAMEL = "SubGod";

	private const float PCGKINGHEGO = 12f;

	public const float NGEBKIDLGHJ = 30f;

	[CompilerGenerated]
	private float JDDCFECGFCB__BackingField = 30f;

	[CompilerGenerated]
	private float LBMAMHOKAJB__BackingField = 45f;

	private float LNCKHOIOCCK = 40f;

	private float KKPPCLDIBCI;

	protected float AHLDLHELACH;

	private float GAMLBCPNDMK;

	private Vector3 MBJLKINEJBJ = Vector3.zero;

	private float EJIDLGFCKNF;

	private float FIAJGPHHCPA;

	private float EHNPPNAMFHD;

	private float ACGBMPKPCHK;

	private float FEOHIMJDHMJ;

	[CompilerGenerated]
	private float EEGCENFMLJP__BackingField;

	[CompilerGenerated]
	private float BGDOBJOKGLF__BackingField;

	private float DEEHBKAHKPL;

	private float FJPAHDHADJI;

	private float BDBADHNFEKG;

	private float HDGDFDIGCJH;

	private Vector3 MKEMAJFGGCH;

	private float JFIPBCJFMLA;

	private float KJIOLCBMGKA;

	private NCNLJOAEJGK CBNBPKPMOFK;

	private NCNLJOAEJGK FPKMCBKFENO;

	private float KPBPPHBDEAG = 8f;

	private HLCPJCPAECL PGAELFOALDH;

	private Camera NKAPEHMHMDB;

	private Vector4 CKJBBLMGHMB;

	private LCOGONPLOLL NNJJGEJMNKL;

	private HNOIJIAPLAD PLIAKPIMEOB;

	private GLPOLCCJPLN NABPJBOLMGG;

	private EIHDBNODNHE EEPMMJFBJCO;

	private int MDJKFANKAAC;

	private int KBIIDDELFMO = 10;

	private float BKDLNOAJBBG = 0.5f;

	private float FCCMGFIJHJJ = 0.5f;

	protected float LLKDEBKPOFJ;

	private bool NMAAOIFOEOG;

	private bool LPCHPMPHEEP;

	private bool PCOBEKEDGIB;

	private bool EGKBFDGPIGK;

	private readonly List<Vector3> BKLMBHJNFOJ = new List<Vector3>();

	private float COMMBPBKMDG = 0.5f;

	private float BHKNCKIAALK = 0.5f;

	private float HFPGPHJPJNK = 5f;

	private float PHIKECOFBJP = 85f;

	private float OLEHKFMONGD = 1f;

	private float OJLCGKNNBPI;

	private float MGMOMCOKFMG = 360f;

	private float IKBDMMFMDOC;

	private CustomizeCameraParam AGOJGGDPDIL;

	private JJNCNMDDJLC KDMNOAHOOPB;

	private EIHDBNODNHE HENNIEJPPAN;

	private static Vector2Int[] JCOAAIOFBNN = new Vector2Int[9]
	{
		new Vector2Int(-1, -1),
		new Vector2Int(0, -1),
		new Vector2Int(1, -1),
		new Vector2Int(-1, 0),
		new Vector2Int(0, 0),
		new Vector2Int(1, 0),
		new Vector2Int(-1, 1),
		new Vector2Int(0, 1),
		new Vector2Int(1, 1)
	};

	private bool BBHNOGNPKHA;

	private bool LCCLNCDFOHN;

	private uint HPPHEEKDCDF;

	private Vector3 OGGGCNHPBMN;

	protected virtual bool OAPJFNAGIIP
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public float BCJBNJOPFAF
	{
		[CompilerGenerated]
		get
		{
			return JDDCFECGFCB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			JDDCFECGFCB__BackingField = value;
		}
	}

	public float MBHJNKJFEFG
	{
		[CompilerGenerated]
		get
		{
			return LBMAMHOKAJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LBMAMHOKAJB__BackingField = value;
		}
	}

	public float MEEPBPJJGMN
	{
		get
		{
			return AGOJGGDPDIL?.Distance ?? AHLDLHELACH;
		}
		set
		{
			if (value != AHLDLHELACH)
			{
				MDJKFANKAAC = 1;
				AHLDLHELACH = value;
			}
		}
	}

	public Vector3 IEELGIJIDAL
	{
		get
		{
			return MBJLKINEJBJ;
		}
		protected set
		{
			MBJLKINEJBJ = value;
			MBJLKINEJBJ.y = 0f;
		}
	}

	public float NKDPMNMCAED
	{
		[CompilerGenerated]
		get
		{
			return EEGCENFMLJP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEGCENFMLJP__BackingField = value;
		}
	}

	public float FLFFOBIOCPG
	{
		[CompilerGenerated]
		get
		{
			return BGDOBJOKGLF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BGDOBJOKGLF__BackingField = value;
		}
	}

	public float HEDHMPEBDDO
	{
		get
		{
			if (!DOIAAKIFOEE.PJPPBEMAMON)
			{
				return FJPAHDHADJI;
			}
			return DEEHBKAHKPL;
		}
	}

	public Vector4 ABPAKHPOBLE => AGOJGGDPDIL?.StageRange ?? CKJBBLMGHMB;

	private bool OPGNKAOKBFJ
	{
		get
		{
			if (!(NKAPEHMHMDB == null) && OGAHJJLDFAI.DEKFDKHELHK && !OGAHJJLDFAI.EHLGANKEMHA && !NMAAOIFOEOG && !(LLKDEBKPOFJ > 0f) && Singleton<OGNDAJIEOHA>.Instance.LNPMLNGOOPK)
			{
				return Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD;
			}
			return true;
		}
	}

	private bool BJHJHHHFBGA => !Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.LENNFEDODFI(OBNOPBOOFPD.Camera);

	protected override bool CCGAOAFHPAG
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool PIHHPDFANFI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 oPADFCOKLIM = (Vector3)dNJBEJGCEKM.PGLIFEADPLM;
		LCCLNCDFOHN = true;
		EMMFIPMDCBD(oPADFCOKLIM);
		LLKDEBKPOFJ = (int)dNJBEJGCEKM.NGKDJOAJPGD;
		return true;
	}

	private bool AKHPEJCILNB(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		int num = (int)dNJBEJGCEKM.PGLIFEADPLM;
		LKPKEOCIFAI.HCHDPELNDEK.GetDataById(num);
		if ((bool)dNJBEJGCEKM.JOKJKBCBJAG("WatchEnemy"))
		{
			MKOIOAEECMH mKOIOAEECMH = ((dNJBEJGCEKM.JOKJKBCBJAG("BornPerformance") is FHIDFFIPLAC fHIDFFIPLAC) ? ((MKOIOAEECMH)fHIDFFIPLAC.PEHPKKFOKGN) : MKOIOAEECMH.kNone);
			Vector3 oPADFCOKLIM = (Vector3)dNJBEJGCEKM.NGKDJOAJPGD;
			switch (mKOIOAEECMH)
			{
			case MKOIOAEECMH.kNone:
				LLKDEBKPOFJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.FALOBFAFONA / 60f + 0.5f;
				LNPKIAHGJGF(0.2f, oPADFCOKLIM, -1f);
				break;
			case MKOIOAEECMH.kNoeffect:
				LLKDEBKPOFJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.FALOBFAFONA / 60f + 0.5f;
				LNPKIAHGJGF(0.2f, oPADFCOKLIM, -1f);
				break;
			case MKOIOAEECMH.kAirborne:
				LLKDEBKPOFJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.NFMNPJBDKIK / 60f + 0.5f;
				LNPKIAHGJGF(0.2f, oPADFCOKLIM, -1f);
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

	private bool MPKPLBOHPLJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (EGKBFDGPIGK)
		{
			float bDBADHNFEKG = BDBADHNFEKG;
			EGKBFDGPIGK = false;
			HENNIEJPPAN = new EIHDBNODNHE(bDBADHNFEKG, DOIAAKIFOEE.JJCKEGMLLEG, 0.25f, DLKCFCPAFPC.easeInSine);
		}
		return true;
	}

	private bool FKIJMAEBNHM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		Vector3 vector = IEELGIJIDAL + (Vector3)KLEKEKBHFIK;
		float num = NKKIJGDCLGA.FLNBBLJHJOG(IEELGIJIDAL, vector);
		LNPKIAHGJGF(num / (float)LKPKEOCIFAI.CAHFMCNKGKL.KLNAICEPBEM, vector, HEDHMPEBDDO, HGBACIAFAEC: true);
		return true;
	}

	private void DNGDGIOFLGI()
	{
		if (LCCLNCDFOHN && DOOKJHKEONF.ECACABAAFDJ && HPPHEEKDCDF != 0)
		{
			LCCLNCDFOHN = false;
			HPPHEEKDCDF = 0u;
			Singleton<MessageSystemEx>.Instance.SendMessage(221057u, false);
		}
		NABPJBOLMGG = null;
		EEPMMJFBJCO = null;
	}

	private Vector3 LFODFJLLHKH(Camera NBKOHMKKJII, float NLEPJEHDPIN, Vector3 HIBJHKBGELE)
	{
		if (Mathf.Approximately(NLEPJEHDPIN, 0.5f))
		{
			return Vector3.zero;
		}
		float y = HIBJHKBGELE.y;
		HIBJHKBGELE.y = 0f;
		float num2;
		if (NBKOHMKKJII.orthographic)
		{
			float num = NBKOHMKKJII.orthographicSize * 2f / Mathf.Sin(MBHJNKJFEFG * ((float)Math.PI / 180f));
			num2 = (NLEPJEHDPIN - 0.5f) * num;
		}
		else
		{
			float num3 = 90f - MBHJNKJFEFG + (NLEPJEHDPIN - 0.5f) * NBKOHMKKJII.fieldOfView;
			float num4 = y * Mathf.Tan(num3 * ((float)Math.PI / 180f));
			float magnitude = HIBJHKBGELE.magnitude;
			num2 = num4 - magnitude;
		}
		return HIBJHKBGELE.normalized * num2;
	}

	private void MKFMMBPKNJP(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (EGKBFDGPIGK)
		{
			if (OPGNKAOKBFJ || BJHJHHHFBGA || !OGAHJJLDFAI.OPBNFJNEACK)
			{
				BHPMNAHDGHC(IGMLPMEPABC);
				return;
			}
			float num = 1f;
			Vector2 vector = PGAELFOALDH.GMMOLLLLLEC(BDBADHNFEKG, BCJBNJOPFAF, CMHNBBFFCJL * num, HFPGPHJPJNK, PHIKECOFBJP, 0f, 360f);
			BDBADHNFEKG = vector.x;
			BCJBNJOPFAF = vector.y;
			HDGDFDIGCJH = BDBADHNFEKG;
		}
	}

	private bool AGMOLFKCGHG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 oPADFCOKLIM = (Vector3)dNJBEJGCEKM.PGLIFEADPLM;
		LLKDEBKPOFJ = (float)dNJBEJGCEKM.NGKDJOAJPGD + 0.5f;
		EMMFIPMDCBD(oPADFCOKLIM);
		return true;
	}

	private bool HNMJANPBDNJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (EGKBFDGPIGK || AGOJGGDPDIL != null)
		{
			return false;
		}
		DNJBEJGCEKM obj = LCHDHKPOFMB as DNJBEJGCEKM;
		bool flag = (bool)obj.PGLIFEADPLM;
		if ((bool)obj.NGKDJOAJPGD)
		{
			if (flag)
			{
				NNJJGEJMNKL = LCOGONPLOLL.kLeft;
			}
			else
			{
				NNJJGEJMNKL = LCOGONPLOLL.kRight;
			}
		}
		else
		{
			if (flag)
			{
				NNJJGEJMNKL = LCOGONPLOLL.kLeftAdjust;
				GAMLBCPNDMK = Mathf.Ceil(BCJBNJOPFAF / 30f) * 30f;
			}
			else
			{
				NNJJGEJMNKL = LCOGONPLOLL.kRightAdjust;
				GAMLBCPNDMK = Mathf.Floor(BCJBNJOPFAF / 30f) * 30f;
			}
			ACGBMPKPCHK = 0f;
			EHNPPNAMFHD = BCJBNJOPFAF;
		}
		return true;
	}

	private bool DLOIMMABNJI(ref float JOCLPKEJGPM, float BHPNAHLMIHE, float DOKPCFIJHEH)
	{
		if (!Mathf.Approximately(JOCLPKEJGPM, BHPNAHLMIHE))
		{
			if (Mathf.Abs(JOCLPKEJGPM - BHPNAHLMIHE) > 0.05f && DOKPCFIJHEH < 0.25f)
			{
				JOCLPKEJGPM += (BHPNAHLMIHE - JOCLPKEJGPM) * DOKPCFIJHEH * 4f;
			}
			else
			{
				JOCLPKEJGPM = BHPNAHLMIHE;
			}
			return true;
		}
		return false;
	}

	private Vector3 GJIBBCJHEPH(Vector3 EGEMEOOKDLE)
	{
		if (NKAPEHMHMDB != null)
		{
			MKEMAJFGGCH = HMHGCBPAIPA(FNMHDOBGBDN: false);
			if (EGKBFDGPIGK)
			{
				JFIPBCJFMLA = OLEHKFMONGD;
			}
			else
			{
				JFIPBCJFMLA = IPOLDAABAGB(IEELGIJIDAL + MKEMAJFGGCH);
			}
			return EGEMEOOKDLE - MKEMAJFGGCH - LFODFJLLHKH(NKAPEHMHMDB, BHKNCKIAALK, MKEMAJFGGCH) - new Vector3(0f, KJIOLCBMGKA, 0f);
		}
		return Vector3.zero;
	}

	protected abstract void ICBOKIJCIAD(List<HCMEGELGGDA> LAOCNDJGLHF);

	private bool FHHIBBLIPOK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (OPGNKAOKBFJ)
		{
			return false;
		}
		PGAELFOALDH.FPCFHDCJEIK(NKAPEHMHMDB, IEELGIJIDAL);
		PCOBEKEDGIB = true;
		DNGDGIOFLGI();
		KDMNOAHOOPB.KJEOFGFKKCL(IEELGIJIDAL);
		return true;
	}

	public void MPCNKJNKGOL(HNOIJIAPLAD DMLAAAJAFLL, Vector3 CONEILLICCH, float PHDMDGJAHKO = 30f)
	{
		CONEILLICCH.y = 0f;
		IEELGIJIDAL = CONEILLICCH;
		BCJBNJOPFAF = PHDMDGJAHKO;
		PLIAKPIMEOB = DMLAAAJAFLL;
		PGAELFOALDH = new HLCPJCPAECL();
		KDMNOAHOOPB = new JJNCNMDDJLC();
		EJIDLGFCKNF = (float)LKPKEOCIFAI.CAHFMCNKGKL.AOHLANMCPJI;
		BKDLNOAJBBG = (float)LKPKEOCIFAI.CAHFMCNKGKL.CBMKDNLJHHK;
		FCCMGFIJHJJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.EEMKKMACDNM;
		KPBPPHBDEAG = (float)LKPKEOCIFAI.CAHFMCNKGKL.JHMPNHLLNPG;
		OLEHKFMONGD = (float)LKPKEOCIFAI.CAHFMCNKGKL.ABJCMJINENN;
		IIEHAIHDCMG();
		BHKNCKIAALK = COMMBPBKMDG;
		FIAJGPHHCPA = (float)LKPKEOCIFAI.CAHFMCNKGKL.DBHCIGDLFBG;
		FEOHIMJDHMJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.NFFIMGJBOBB;
		KBIIDDELFMO = LKPKEOCIFAI.CAHFMCNKGKL.GKDLIDAEBIC;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
		CKJBBLMGHMB = pJMCJFAEDFP.LNAAEFDMLEO;
		NNJJGEJMNKL = LCOGONPLOLL.kNone;
		if (!string.IsNullOrEmpty(PLIAKPIMEOB.EGFFKCGHKKG) && !DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
		{
			string[] array = PLIAKPIMEOB.EGFFKCGHKKG.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			IEELGIJIDAL = new Vector3(DBAECJIGDEP(array[0]), DBAECJIGDEP(array[1]), DBAECJIGDEP(array[2]));
		}
		if (!string.IsNullOrEmpty(PLIAKPIMEOB.EGGHLGNKJEJ))
		{
			if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
			{
				BCJBNJOPFAF = DBAECJIGDEP(PLIAKPIMEOB.EGGHLGNKJEJ);
			}
			else
			{
				string[] array2 = PLIAKPIMEOB.EGGHLGNKJEJ.Split(FOLNGIKNDAM.BMJKGGMKMKC);
				Dictionary<int, float> dictionary = new Dictionary<int, float>();
				string[] array3 = array2;
				for (int i = 0; i < array3.Length; i++)
				{
					string[] array4 = array3[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
					if (array4.Length == 2 && int.TryParse(array4[0], out var result))
					{
						dictionary.Add(result, DBAECJIGDEP(array4[1]));
					}
					else
					{
						dictionary.Add(-1, 0f);
					}
				}
				uint mapIndex = pJMCJFAEDFP.AMEJABOPCEK.HLPFBCFMBNI.MapIndex;
				if (dictionary.TryGetValue((int)mapIndex, out var value))
				{
					BCJBNJOPFAF = value;
				}
				else if (dictionary.TryGetValue(-1, out value))
				{
					BCJBNJOPFAF = value;
				}
			}
		}
		OCEFOKICKBD();
	}

	public float HJFIMOOEEJL()
	{
		return OGAHJJLDFAI.OGODLFNDGNI;
	}

	private bool DMBDFGDINDM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		Vector3 oPADFCOKLIM = (Vector3)(LCHDHKPOFMB as DNJBEJGCEKM).PGLIFEADPLM;
		EMMFIPMDCBD(oPADFCOKLIM);
		LLKDEBKPOFJ = (float)LKPKEOCIFAI.NFHGNKKDPII.KBKMDOPFHFO / 60f + 0.5f;
		return true;
	}

	private void FDJFJGBEPEL()
	{
		NNJJGEJMNKL = LCOGONPLOLL.kNone;
		HENNIEJPPAN = null;
		if (EGKBFDGPIGK)
		{
			return;
		}
		EGKBFDGPIGK = true;
		if (DOOKJHKEONF.ECACABAAFDJ)
		{
			IMACBEIAMOK iMACBEIAMOK = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IMACBEIAMOK>(LODPNJFOIBN.UICombatMainPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (iMACBEIAMOK != null)
			{
				iMACBEIAMOK.JIMBEGHOAAG = false;
			}
			Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			Singleton<MessageSystemEx>.Instance.SendMessage(661u, 0);
		}
	}

	public Vector3 LBJAPELKOGO()
	{
		return NKKIJGDCLGA.HMHGCBPAIPA(DOIAAKIFOEE.APPKFCMCALF, BCJBNJOPFAF, FLFFOBIOCPG);
	}

	private float EALBIEAMEIN()
	{
		float num = float.MaxValue;
		float result = 0f;
		for (int i = 0; i < 3; i++)
		{
			float num2 = LKPKEOCIFAI.CAHFMCNKGKL.PEFLGKMEJBF[i];
			float num3 = Math.Abs(num2 - BDBADHNFEKG);
			if (num3 < num)
			{
				num = num3;
				result = num2;
			}
		}
		return result;
	}

	private void MLDNPDDHNDA(bool BKNNCIEEDCA = false)
	{
		MKEMAJFGGCH = HMHGCBPAIPA(FNMHDOBGBDN: false);
		if (EGKBFDGPIGK)
		{
			JFIPBCJFMLA = OLEHKFMONGD;
		}
		else
		{
			JFIPBCJFMLA = IPOLDAABAGB(IEELGIJIDAL + MKEMAJFGGCH);
			if (BKNNCIEEDCA)
			{
				KJIOLCBMGKA = JFIPBCJFMLA;
			}
		}
		if (AIMBMNHBDAE != null)
		{
			AIMBMNHBDAE.transform.rotation = Quaternion.LookRotation(-MKEMAJFGGCH);
			AIMBMNHBDAE.transform.position = IEELGIJIDAL + MKEMAJFGGCH + LFODFJLLHKH(NKAPEHMHMDB, BHKNCKIAALK, MKEMAJFGGCH) + new Vector3(0f, KJIOLCBMGKA, 0f);
		}
	}

	private void BJDONDKDIMH()
	{
		if (AGOJGGDPDIL == null && !OPGNKAOKBFJ && !BJHJHHHFBGA)
		{
			FDJFJGBEPEL();
			DNGDGIOFLGI();
		}
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, global::LKIEDBJHDOG<HGIFCJABNKJ> PPDCFMMNJGJ)
	{
		if (EGKBFDGPIGK && DOOKJHKEONF.ECACABAAFDJ)
		{
			DOIAAKIFOEE.JJCKEGMLLEG = EALBIEAMEIN();
			HDGDFDIGCJH = (BDBADHNFEKG = DOIAAKIFOEE.JJCKEGMLLEG);
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		HENNIEJPPAN = null;
		NABPJBOLMGG = null;
		EEPMMJFBJCO = null;
		EGKBFDGPIGK = false;
		LLKDEBKPOFJ = 0f;
		BHKNCKIAALK = COMMBPBKMDG;
		FFFGAJGEOLP.PKBKGFGNFBL("GodPerspectiveTarget", IEELGIJIDAL);
		Singleton<KCKFAOPPOGK>.Instance.IJCBFELFGGC -= BJBFLKCMOIG;
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= HFAKDIONNPM;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD -= IFCJOCBBOOK;
		Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN -= JBHPCMHNAGL;
		Singleton<KCKFAOPPOGK>.Instance.NEJDFHJHFGB -= GELHCKHFBNI;
		Singleton<KCKFAOPPOGK>.Instance.DBNCFEEOGDP -= IBOLOCJFCML;
		Singleton<KCKFAOPPOGK>.Instance.MGGPHFKEMJO -= MKFMMBPKNJP;
		Singleton<KCKFAOPPOGK>.Instance.LMHNAJHJAHH -= BHPMNAHDGHC;
		Singleton<KCKFAOPPOGK>.Instance.GKFKNEJDNNC -= IHEEMFMFCPH;
		Singleton<KCKFAOPPOGK>.Instance.KEODKKCHOLO -= BJDONDKDIMH;
		Singleton<KCKFAOPPOGK>.Instance.CKCABIBMEJP -= NEAHHJGHFOO;
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		MEEPBPJJGMN = Math.Max(MEEPBPJJGMN, HEDHMPEBDDO);
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		NNJJGEJMNKL = LCOGONPLOLL.kNone;
		if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0)
		{
			CFKGNJFCCFB(MKJAGHBNNEC(GEPGONNMGBP, 3));
		}
		else
		{
			CFKGNJFCCFB(MKJAGHBNNEC(KFKMNNNAMEL, 0));
		}
		DGDBCGHLNJM();
		Singleton<KCKFAOPPOGK>.Instance.IJCBFELFGGC += BJBFLKCMOIG;
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += HFAKDIONNPM;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD += IFCJOCBBOOK;
		Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN += JBHPCMHNAGL;
		Singleton<KCKFAOPPOGK>.Instance.NEJDFHJHFGB += GELHCKHFBNI;
		Singleton<KCKFAOPPOGK>.Instance.DBNCFEEOGDP += IBOLOCJFCML;
		Singleton<KCKFAOPPOGK>.Instance.MGGPHFKEMJO += MKFMMBPKNJP;
		Singleton<KCKFAOPPOGK>.Instance.LMHNAJHJAHH += BHPMNAHDGHC;
		Singleton<KCKFAOPPOGK>.Instance.KEODKKCHOLO += BJDONDKDIMH;
		Singleton<KCKFAOPPOGK>.Instance.GKFKNEJDNNC += IHEEMFMFCPH;
		Singleton<KCKFAOPPOGK>.Instance.CKCABIBMEJP += NEAHHJGHFOO;
		if (LCHDHKPOFMB != null)
		{
			if (LCHDHKPOFMB is MLOFHDJOLMI)
			{
				MLOFHDJOLMI mLOFHDJOLMI = LCHDHKPOFMB as MLOFHDJOLMI;
				if (mLOFHDJOLMI.DEENEOOKPFM)
				{
					LCCLNCDFOHN = true;
				}
				if (!mLOFHDJOLMI.MEHIMFLKDHH)
				{
					LLKDEBKPOFJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.NFMNPJBDKIK / 60f + 0.5f;
					IEELGIJIDAL = mLOFHDJOLMI.GOOONKDDAHE;
					LNPKIAHGJGF(0.2f, mLOFHDJOLMI.GJFPAEOHMMM, -1f);
				}
				else if (!mLOFHDJOLMI.BFIGAPLOAII)
				{
					IEELGIJIDAL = OHJKAJCFEMM(mLOFHDJOLMI.GOOONKDDAHE);
					MLCBIPNBJLE(IEELGIJIDAL);
				}
				else
				{
					MLCBIPNBJLE(mLOFHDJOLMI.GOOONKDDAHE);
				}
			}
			else if (LCHDHKPOFMB is OIMGJIKLIOP)
			{
				OIMGJIKLIOP oIMGJIKLIOP = LCHDHKPOFMB as OIMGJIKLIOP;
				LLKDEBKPOFJ = oIMGJIKLIOP.MKLGCENPBKL + 0.5f;
				IEELGIJIDAL = oIMGJIKLIOP.GDOFHAEIDGM;
				LCCLNCDFOHN = oIMGJIKLIOP.DEENEOOKPFM;
				if (oIMGJIKLIOP.AMBCBKDMMPA)
				{
					LNPKIAHGJGF(0f, oIMGJIKLIOP.OPADFCOKLIM, -1f);
				}
				else
				{
					LNPKIAHGJGF(0.2f, oIMGJIKLIOP.OPADFCOKLIM, -1f);
				}
			}
			else
			{
				IEELGIJIDAL = (Vector3)LCHDHKPOFMB;
				MLCBIPNBJLE(IEELGIJIDAL);
			}
		}
		else if (FFFGAJGEOLP.HMCAMIAPLCE("GodPerspectiveTarget"))
		{
			IEELGIJIDAL = FFFGAJGEOLP.GHMPEKMPECH<Vector3>("GodPerspectiveTarget");
			MLCBIPNBJLE(IEELGIJIDAL);
		}
		MLDNPDDHNDA();
		MDJKFANKAAC = 1;
		KDMNOAHOOPB.GGMBBFPLMHH();
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	private void OCEFOKICKBD()
	{
		FNHHJLNCDCI fNHHJLNCDCI = Singleton<OGNDAJIEOHA>.Instance.FNHHJLNCDCI;
		if (fNHHJLNCDCI != null && fNHHJLNCDCI.CEJHGHDMNPM && DOIAAKIFOEE.MEADEDBENEP)
		{
			FNHHJLNCDCI.IDFCAKOPLBE iDFCAKOPLBE = fNHHJLNCDCI.DIOIFHDNCBH;
			HFPGPHJPJNK = iDFCAKOPLBE.CKJKEOBCBPG;
			PHIKECOFBJP = iDFCAKOPLBE.INPPOOGDNOC;
			OJLCGKNNBPI = iDFCAKOPLBE.JDBGDGCFKLN;
			MGMOMCOKFMG = iDFCAKOPLBE.PKEAOKDFOCI;
			MBHJNKJFEFG = (IKBDMMFMDOC = iDFCAKOPLBE.NPODNNFPABF);
			BCJBNJOPFAF = iDFCAKOPLBE.KEDOICFMELD;
			MEEPBPJJGMN = (FJPAHDHADJI = iDFCAKOPLBE.GLAPAGBNEII);
			NKDPMNMCAED = iDFCAKOPLBE.EDAALDENGOI;
			FLFFOBIOCPG = iDFCAKOPLBE.PMGFJMJAMEN;
			BDBADHNFEKG = (HDGDFDIGCJH = iDFCAKOPLBE.NPODNNFPABF);
			HGIFCJABNKJ hGIFCJABNKJ = OGAHJJLDFAI.DGHAPLOIMPJ;
			bool dOPNDNCHIAB = hGIFCJABNKJ == null || hGIFCJABNKJ.GDOKHMHOCKH != JEDDCELOEPH.JEEDBIGHHOM.Auto || fNHHJLNCDCI.HJCPNBLECMN;
			OGAHJJLDFAI.HGMNHDGNFJH?.ABDJHMBFMBN(dOPNDNCHIAB);
			return;
		}
		FEEMOHFNPJG cAHFMCNKGKL = LKPKEOCIFAI.CAHFMCNKGKL;
		MBHJNKJFEFG = (float)cAHFMCNKGKL.ALIBCEPBKEA;
		HFPGPHJPJNK = (float)cAHFMCNKGKL.BIPEIAEGDID[0];
		PHIKECOFBJP = (float)cAHFMCNKGKL.BIPEIAEGDID[1];
		OJLCGKNNBPI = 0f;
		MGMOMCOKFMG = 360f;
		if (PLIAKPIMEOB.ALAKEKDGMOG != 0.0)
		{
			MEEPBPJJGMN = (float)PLIAKPIMEOB.ALAKEKDGMOG;
		}
		RepeatedField<int> repeatedField = (DOIAAKIFOEE.PJPPBEMAMON ? cAHFMCNKGKL.ANGCEFIPAFL : cAHFMCNKGKL.FKKDPKPFDIC);
		NKDPMNMCAED = repeatedField[0];
		FLFFOBIOCPG = repeatedField[2];
		if (OGAHJJLDFAI.PLIAKPIMEOB.JEJKDIPAFBO > 0.0)
		{
			FLFFOBIOCPG = (float)OGAHJJLDFAI.PLIAKPIMEOB.JEJKDIPAFBO;
		}
		BDBADHNFEKG = (HDGDFDIGCJH = (IKBDMMFMDOC = DOIAAKIFOEE.JJCKEGMLLEG));
		FJPAHDHADJI = (float)cAHFMCNKGKL.LHBCOJBJCFO;
		OGAHJJLDFAI.HGMNHDGNFJH?.ABDJHMBFMBN(DOPNDNCHIAB: false);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (!PCOBEKEDGIB)
		{
			KDMNOAHOOPB.OKLKJLAPMGP(LPEDLCHNPJK);
			if (KDMNOAHOOPB.BCOCNKECDPC)
			{
				MLCBIPNBJLE(this.IEELGIJIDAL + KDMNOAHOOPB.FOFAIEILAPE);
				Vector3 vector = KGNAEFBPPED();
				if (NGEJGKENPEA && Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0)
				{
					EOIOBLAMGKJ(AIMBMNHBDAE.transform);
					MLCBIPNBJLE(AIMBMNHBDAE.transform.position - vector);
				}
			}
		}
		if (OAPJFNAGIIP)
		{
			KGCOGMDECMJ(KOIOGLNOFPH: false, AIMBMNHBDAE.transform.position, 1f, KBEBLHEANKM.KEJONMBAMFM());
		}
		bool flag = false;
		if (HENNIEJPPAN != null)
		{
			HENNIEJPPAN.Update(LPEDLCHNPJK);
			HDGDFDIGCJH = (BDBADHNFEKG = HENNIEJPPAN.IMBDBDFDNLH);
			flag = true;
			if (HENNIEJPPAN.OGLKPEKPCIA)
			{
				HENNIEJPPAN = null;
				MJLBFPDIIJM();
			}
		}
		if (DLOIMMABNJI(ref KJIOLCBMGKA, JFIPBCJFMLA, AANEOANGHGB))
		{
			flag = true;
		}
		if (DLOIMMABNJI(ref BHKNCKIAALK, COMMBPBKMDG, AANEOANGHGB))
		{
			flag = true;
		}
		if (!OGAHJJLDFAI.EHLGANKEMHA)
		{
			if (NABPJBOLMGG != null)
			{
				NABPJBOLMGG.Update(LPEDLCHNPJK);
				MLCBIPNBJLE(NABPJBOLMGG.IMBDBDFDNLH);
				if (NABPJBOLMGG.OGLKPEKPCIA)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(221056u, null);
					if (LCCLNCDFOHN && DOOKJHKEONF.ECACABAAFDJ)
					{
						LCCLNCDFOHN = false;
						HPPHEEKDCDF = 0u;
						Singleton<MessageSystemEx>.Instance.SendMessage(221057u, true);
					}
					NABPJBOLMGG = null;
				}
				if (NNJJGEJMNKL == LCOGONPLOLL.kNone)
				{
					flag = true;
				}
			}
			if (EEPMMJFBJCO != null)
			{
				EEPMMJFBJCO.Update(LPEDLCHNPJK);
				MEEPBPJJGMN = EEPMMJFBJCO.IMBDBDFDNLH;
				if (EEPMMJFBJCO.OGLKPEKPCIA)
				{
					EEPMMJFBJCO = null;
				}
				if (NNJJGEJMNKL == LCOGONPLOLL.kNone)
				{
					flag = true;
				}
			}
		}
		if (LLKDEBKPOFJ > 0f)
		{
			LLKDEBKPOFJ -= LPEDLCHNPJK;
		}
		switch (NNJJGEJMNKL)
		{
		case LCOGONPLOLL.kLeftAdjust:
		case LCOGONPLOLL.kRightAdjust:
			ACGBMPKPCHK += AANEOANGHGB;
			if (ACGBMPKPCHK > FIAJGPHHCPA)
			{
				BCJBNJOPFAF = GAMLBCPNDMK;
				NNJJGEJMNKL = LCOGONPLOLL.kNone;
			}
			else
			{
				float num = NMOGGJMEPDP.NFHLCNPONHF(ACGBMPKPCHK / FIAJGPHHCPA);
				BCJBNJOPFAF = EHNPPNAMFHD + (GAMLBCPNDMK - EHNPPNAMFHD) * num;
			}
			flag = true;
			break;
		case LCOGONPLOLL.kRight:
			BCJBNJOPFAF -= AANEOANGHGB * FEOHIMJDHMJ;
			flag = true;
			break;
		case LCOGONPLOLL.kLeft:
			BCJBNJOPFAF += AANEOANGHGB * FEOHIMJDHMJ;
			flag = true;
			break;
		}
		bool flag2 = NNJJGEJMNKL == LCOGONPLOLL.kNone && !EGKBFDGPIGK && !PCOBEKEDGIB && !OPGNKAOKBFJ && NABPJBOLMGG == null && !Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN;
		if (flag2)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 0)
			{
				flag2 = false;
			}
		}
		Vector3 IEELGIJIDAL = this.IEELGIJIDAL;
		if (AIMBMNHBDAE != null && PGAELFOALDH.OOOJPFKLHJD(ref IEELGIJIDAL, flag2, AIMBMNHBDAE.transform, AANEOANGHGB))
		{
			MLCBIPNBJLE(IEELGIJIDAL);
			flag = true;
		}
		if (flag || EGKBFDGPIGK)
		{
			MLDNPDDHNDA();
		}
		if (Mathf.Abs(KKPPCLDIBCI - MEEPBPJJGMN) > 1f)
		{
			FIDIEHGJHFE(DOPNDNCHIAB: true);
			KKPPCLDIBCI = MEEPBPJJGMN;
		}
		else if (MDJKFANKAAC > 0)
		{
			MDJKFANKAAC++;
			if (MDJKFANKAAC > KBIIDDELFMO)
			{
				MDJKFANKAAC = 0;
				KKPPCLDIBCI = MEEPBPJJGMN;
				FIDIEHGJHFE(DOPNDNCHIAB: true);
			}
		}
	}

	public float DBAECJIGDEP(object BBPLAFGBEHB)
	{
		if (BBPLAFGBEHB != null)
		{
			if (float.TryParse(BBPLAFGBEHB.ToString(), out var result))
			{
				return result;
			}
			return 0f;
		}
		return 0f;
	}

	private void HFAKDIONNPM(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (!OPGNKAOKBFJ && PCOBEKEDGIB)
		{
			MLCBIPNBJLE(PGAELFOALDH.JHHKBEGIHCL(IGMLPMEPABC));
			KDMNOAHOOPB.JDENEKCOIBH(IEELGIJIDAL);
			KGNAEFBPPED();
		}
	}

	private bool LIEPNICAPCE(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 oPADFCOKLIM = (Vector3)dNJBEJGCEKM.PGLIFEADPLM;
		LLKDEBKPOFJ = (float)dNJBEJGCEKM.NGKDJOAJPGD + 0.5f;
		float mGBMEPEDDOB = (float)dNJBEJGCEKM.JOKJKBCBJAG("CameraZoomDistance");
		float num = (float)dNJBEJGCEKM.JOKJKBCBJAG("CameraRotateAngleY");
		LNPKIAHGJGF(0f, oPADFCOKLIM, mGBMEPEDDOB);
		BCJBNJOPFAF = 0f - num;
		MLDNPDDHNDA();
		return true;
	}

	protected void MOFGJGJNIME(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM.AEMIODFJKKJ != null)
		{
			Transform transform = (IOJPEFJHEJM.AEMIODFJKKJ as BOJFGPGNBNC).BIMLIPCAPBJ;
			if (transform != null)
			{
				Vector3 position = transform.position;
				EMMFIPMDCBD(position);
			}
			else
			{
				Debug.LogError($"roleID = {IOJPEFJHEJM.GPNEDNDNELJ} 找不到相机点");
			}
		}
	}

	private void GELHCKHFBNI(float EIKCADFNADP)
	{
		if (!OPGNKAOKBFJ && DOIAAKIFOEE.BLBDAEKDPGO && Mathf.Approximately(KJIOLCBMGKA, JFIPBCJFMLA) && (NCLIFGJMABN.HMPIAHGAOHN() || !(Singleton<KCKFAOPPOGK>.Instance.MHONLICDDJJ != null) || Singleton<KCKFAOPPOGK>.Instance.MHONLICDDJJ.IHLGGKCOBDF))
		{
			MEEPBPJJGMN = Mathf.Clamp(MEEPBPJJGMN - EIKCADFNADP * EJIDLGFCKNF, NKDPMNMCAED, FLFFOBIOCPG);
			MLDNPDDHNDA(BKNNCIEEDCA: true);
			DNGDGIOFLGI();
		}
	}

	private bool BPGMIFOMEFK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		HCMEGELGGDA iOJPEFJHEJM = (LCHDHKPOFMB as DNJBEJGCEKM).PGLIFEADPLM as HCMEGELGGDA;
		MOFGJGJNIME(iOJPEFJHEJM);
		return true;
	}

	private void JBHPCMHNAGL()
	{
		PCOBEKEDGIB = false;
	}

	private void BJBFLKCMOIG(Vector2 IGMLPMEPABC)
	{
		if (!OPGNKAOKBFJ)
		{
			PGAELFOALDH.BJBFLKCMOIG(NKAPEHMHMDB, IGMLPMEPABC, IEELGIJIDAL);
			PCOBEKEDGIB = true;
			DNGDGIOFLGI();
			KDMNOAHOOPB.KJEOFGFKKCL(IEELGIJIDAL);
		}
	}

	private bool ICGFKPCICOO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		return true;
	}

	private void MLCBIPNBJLE(Vector3 IMBDBDFDNLH)
	{
		Vector4 vector = ABPAKHPOBLE;
		float x = Mathf.Clamp(IMBDBDFDNLH.x, vector.x, vector.y);
		float z = Mathf.Clamp(IMBDBDFDNLH.z, vector.z, vector.w);
		IEELGIJIDAL = new Vector3(x, 0f, z);
	}

	protected float EMMFIPMDCBD(Vector3 OPADFCOKLIM)
	{
		return EMMFIPMDCBD(OPADFCOKLIM, HEDHMPEBDDO);
	}

	private bool CMBOMOJEACM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		BKLMBHJNFOJ.Clear();
		HABGINIGALC hABGINIGALC = (HABGINIGALC)(LCHDHKPOFMB as DNJBEJGCEKM).PGLIFEADPLM;
		if (hABGINIGALC.IOMLNFKKGBH != 0)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(hABGINIGALC.IOMLNFKKGBH);
			BKLMBHJNFOJ.Add(nCNLJOAEJGK.DNDDFBCEICN);
		}
		Vector3 oPADFCOKLIM = LAPHFPGPNCG.POACBALODHI(BKLMBHJNFOJ);
		EMMFIPMDCBD(oPADFCOKLIM);
		LLKDEBKPOFJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.FALOBFAFONA / 60f + 0.5f;
		return true;
	}

	private void BHPMNAHDGHC(Vector2 HIBJHKBGELE)
	{
		AILGMECNMBP();
	}

	private void MJLBFPDIIJM()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(221055u, null);
	}

	public float AEHDLAKKGNF()
	{
		return AHLDLHELACH;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		NKAPEHMHMDB = OGAHJJLDFAI.NKAPEHMHMDB;
		Vector3 cONEILLICCH;
		if (Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE != null)
		{
			cONEILLICCH = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.BHHDFGNPJGE.DNDDFBCEICN;
		}
		else if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null)
		{
			cONEILLICCH = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.BHHDFGNPJGE.DNDDFBCEICN;
		}
		else
		{
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(0);
			IReadOnlyList<LMCGCNEBIEH> readOnlyList = pJMCJFAEDFP.EHHKJHOGEEC;
			cONEILLICCH = pJMCJFAEDFP.EFNOKNLJFLE((uint)readOnlyList.get_Item(0).OGCDMPENHOI).DNDDFBCEICN;
		}
		MPCNKJNKGOL(OGAHJJLDFAI.PLIAKPIMEOB, cONEILLICCH, OGAHJJLDFAI.FFPDDGIEAMO);
		POKNMPLHGLK(221032u, AGMOLFKCGHG);
		POKNMPLHGLK(221047u, DGNELFPLLDM);
		POKNMPLHGLK(221049u, LIEPNICAPCE);
		POKNMPLHGLK(220001u, OFFMGMHOPBA);
		POKNMPLHGLK(221006u, HNMJANPBDNJ);
		POKNMPLHGLK(221003u, IJKNAJHBIDF);
		POKNMPLHGLK(602u, MHNOFDEOKKD);
		POKNMPLHGLK(647u, CMBOMOJEACM);
		POKNMPLHGLK(603u, AKHPEJCILNB);
		POKNMPLHGLK(641u, BPHBFFBFCCI);
		POKNMPLHGLK(544u, DMBDFGDINDM);
		POKNMPLHGLK(35u, BPGMIFOMEFK);
		POKNMPLHGLK(606u, GKBMDHBLEFC);
		POKNMPLHGLK(607u, PIHHPDFANFI);
		POKNMPLHGLK(597u, ICGFKPCICOO);
		POKNMPLHGLK(221037u, KCFGJHHMGGN);
		POKNMPLHGLK(221042u, NGICJCPAJMP);
		POKNMPLHGLK(221053u, DIHNLNMMPBK);
		POKNMPLHGLK(221031u, FNIOKFFFLFH);
		POKNMPLHGLK(110001u, FHHIBBLIPOK);
		POKNMPLHGLK(110002u, JALPDDAOIMC);
		POKNMPLHGLK(110003u, AOGLJAEEJFD);
		POKNMPLHGLK(110004u, BHJILNNKAKF);
		POKNMPLHGLK(110005u, FKIJMAEBNHM);
		POKNMPLHGLK(110006u, MPPEGKLMOMF);
		POKNMPLHGLK(110007u, ABFJLKNDPGN);
		POKNMPLHGLK(110008u, MPKPLBOHPLJ);
		POKNMPLHGLK(110018u, GGHLDMADIGI);
	}

	public void HJJBLEHPIIF(CustomizeCameraParam BLBAOLKJKLI)
	{
		if (AGOJGGDPDIL == null)
		{
			OGGGCNHPBMN = IEELGIJIDAL;
		}
		AGOJGGDPDIL = BLBAOLKJKLI;
		NABPJBOLMGG = null;
		EEPMMJFBJCO = null;
		HENNIEJPPAN = null;
		KDMNOAHOOPB.GGMBBFPLMHH();
		if (HPNEGFGKGCA != null)
		{
			MKPIHHGMKLH(HPNEGFGKGCA);
		}
		if (BLBAOLKJKLI == null)
		{
			CFKGNJFCCFB(MKJAGHBNNEC(GEPGONNMGBP, 3));
			MLCBIPNBJLE(OGGGCNHPBMN);
			MLDNPDDHNDA(BKNNCIEEDCA: true);
		}
		else
		{
			CFKGNJFCCFB(MKJAGHBNNEC(KFKMNNNAMEL, 0));
			Vector3 vector = NKKIJGDCLGA.HMHGCBPAIPA(BLBAOLKJKLI.AngleX, BLBAOLKJKLI.AngleY, BLBAOLKJKLI.Distance);
			MLCBIPNBJLE(BLBAOLKJKLI.Position - vector);
			MLDNPDDHNDA(BKNNCIEEDCA: true);
		}
		DGDBCGHLNJM();
		MLCBIPNBJLE(IEELGIJIDAL);
		MLDNPDDHNDA(BKNNCIEEDCA: true);
	}

	public void IIEHAIHDCMG(bool KDDEMBMFIMA = false)
	{
		OCEFOKICKBD();
		int index = 0;
		for (int i = 0; i < 3; i++)
		{
			if (Mathf.Approximately(LKPKEOCIFAI.CAHFMCNKGKL.PEFLGKMEJBF[i], BDBADHNFEKG))
			{
				index = i;
				break;
			}
		}
		COMMBPBKMDG = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHFLHJDCHCB[index];
		LNCKHOIOCCK = DOIAAKIFOEE.NKHPFEJAKMB;
		DGDBCGHLNJM();
		MEEPBPJJGMN = HEDHMPEBDDO;
		if (KDDEMBMFIMA)
		{
			MLDNPDDHNDA();
		}
	}

	public Vector3 CFPDNAKDNKH(bool FNMHDOBGBDN)
	{
		if (FNMHDOBGBDN && DOIAAKIFOEE.JJCKEGMLLEG > DOIAAKIFOEE.APPKFCMCALF)
		{
			MBHJNKJFEFG = DOIAAKIFOEE.APPKFCMCALF;
		}
		float jMLDIMPIMDI = Math.Max(MEEPBPJJGMN, HEDHMPEBDDO);
		return NKKIJGDCLGA.HMHGCBPAIPA(MBHJNKJFEFG, BCJBNJOPFAF, jMLDIMPIMDI);
	}

	private bool OFFMGMHOPBA(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 oPADFCOKLIM = IEELGIJIDAL;
		LLKDEBKPOFJ = (float)dNJBEJGCEKM.NGKDJOAJPGD + 0.5f;
		float mGBMEPEDDOB = (float)dNJBEJGCEKM.JOKJKBCBJAG("CameraZoomDistance");
		EMMFIPMDCBD(oPADFCOKLIM, mGBMEPEDDOB);
		return true;
	}

	private void NEAHHJGHFOO()
	{
		if (AGOJGGDPDIL == null)
		{
			AILGMECNMBP();
		}
	}

	private void IBOLOCJFCML(Vector2 IGMLPMEPABC)
	{
		if (AGOJGGDPDIL == null && !OPGNKAOKBFJ && !BJHJHHHFBGA && OGAHJJLDFAI.OPBNFJNEACK)
		{
			FDJFJGBEPEL();
			DNGDGIOFLGI();
		}
	}

	private bool DIHNLNMMPBK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		Vector3 oPADFCOKLIM = default;
		if (!string.IsNullOrEmpty(PLIAKPIMEOB.EGFFKCGHKKG))
		{
			string[] array = PLIAKPIMEOB.EGFFKCGHKKG.Split(FOLNGIKNDAM.BMJKGGMKMKC);
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (array3.Length == 2 && int.TryParse(array3[0], out var result))
				{
					dictionary.Add(result, array3[1]);
				}
				else
				{
					dictionary.Add(-1, "0,0,0");
				}
			}
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			MICJOAPKCJA mICJOAPKCJA = pJMCJFAEDFP.AMEJABOPCEK;
			uint iHCHOJFOAAJ = mICJOAPKCJA.MKOFJDNGCCE;
			uint mapIndex = mICJOAPKCJA.HLPFBCFMBNI.MapIndex;
			Vector3 vector = pJMCJFAEDFP.EFNOKNLJFLE(iHCHOJFOAAJ).DNDDFBCEICN;
			Vector3 vector2 = Vector3.zero;
			if (dictionary.TryGetValue((int)mapIndex, out var value))
			{
				string[] array4 = value.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				vector2 = new Vector3(DBAECJIGDEP(array4[0]), DBAECJIGDEP(array4[1]), DBAECJIGDEP(array4[2]));
			}
			else if (dictionary.TryGetValue(-1, out value))
			{
				string[] array5 = value.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				vector2 = new Vector3(DBAECJIGDEP(array5[0]), DBAECJIGDEP(array5[1]), DBAECJIGDEP(array5[2]));
			}
			oPADFCOKLIM = vector + vector2;
		}
		if (PLIAKPIMEOB.ALAKEKDGMOG != 0.0)
		{
			EMMFIPMDCBD(oPADFCOKLIM, (float)PLIAKPIMEOB.ALAKEKDGMOG);
		}
		else
		{
			EMMFIPMDCBD(oPADFCOKLIM);
		}
		LLKDEBKPOFJ = 1f;
		return true;
	}

	protected void LNPKIAHGJGF(float MKLGCENPBKL, Vector3 OPADFCOKLIM, float MGBMEPEDDOB, bool HGBACIAFAEC = false)
	{
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HENIFNGPLIL(OPADFCOKLIM);
		OPADFCOKLIM.y = nCNLJOAEJGK.KLCPEBDGJAM.AEGDKGKFIEC();
		if (nCNLJOAEJGK.BEKHOLNEJPB && !HGBACIAFAEC)
		{
			float num = (OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC() + 0.5f) / Mathf.Tan(MBHJNKJFEFG * ((float)Math.PI / 180f));
			float f = (0f - BCJBNJOPFAF) * ((float)Math.PI / 180f);
			OPADFCOKLIM.x += Mathf.Sin(f) * num;
			OPADFCOKLIM.z += Mathf.Cos(f) * num;
		}
		Vector4 vector = ABPAKHPOBLE;
		OPADFCOKLIM.x = Mathf.Clamp(OPADFCOKLIM.x, vector.x, vector.y);
		OPADFCOKLIM.z = Mathf.Clamp(OPADFCOKLIM.z, vector.z, vector.w);
		if (MKLGCENPBKL <= 0f)
		{
			if (LCCLNCDFOHN && DOOKJHKEONF.ECACABAAFDJ)
			{
				LCCLNCDFOHN = false;
				if (HPPHEEKDCDF != 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(221057u, false);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(221057u, true);
				}
				HPPHEEKDCDF = 0u;
			}
			NABPJBOLMGG = null;
			EEPMMJFBJCO = null;
			MLCBIPNBJLE(OPADFCOKLIM);
			if (MGBMEPEDDOB > 0f)
			{
				MGBMEPEDDOB = Mathf.Clamp(MGBMEPEDDOB, NKDPMNMCAED, FLFFOBIOCPG);
				if (MGBMEPEDDOB > MEEPBPJJGMN)
				{
					MEEPBPJJGMN = MGBMEPEDDOB;
				}
			}
			MLDNPDDHNDA();
			return;
		}
		if (Vector3.Distance(OPADFCOKLIM, IEELGIJIDAL) > 1f)
		{
			NABPJBOLMGG = new GLPOLCCJPLN(IEELGIJIDAL, OPADFCOKLIM, MKLGCENPBKL, JEDDCELOEPH.IBFCHBKGGMM);
			if (LCCLNCDFOHN && DOOKJHKEONF.ECACABAAFDJ)
			{
				if (HPPHEEKDCDF != 0)
				{
					LCCLNCDFOHN = false;
					Singleton<MessageSystemEx>.Instance.SendMessage(221057u, false);
					HPPHEEKDCDF = 0u;
				}
				else
				{
					HPPHEEKDCDF++;
				}
			}
		}
		else
		{
			NABPJBOLMGG = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(221056u, null);
			if (LCCLNCDFOHN && DOOKJHKEONF.ECACABAAFDJ)
			{
				LCCLNCDFOHN = false;
				HPPHEEKDCDF = 0u;
				if (HPPHEEKDCDF != 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(221057u, false);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(221057u, true);
				}
			}
		}
		EEPMMJFBJCO = null;
		if (MGBMEPEDDOB > 0f)
		{
			MGBMEPEDDOB = Mathf.Clamp(MGBMEPEDDOB, NKDPMNMCAED, FLFFOBIOCPG);
			if (MGBMEPEDDOB > MEEPBPJJGMN)
			{
				EEPMMJFBJCO = new EIHDBNODNHE(MEEPBPJJGMN, MGBMEPEDDOB, MKLGCENPBKL);
			}
		}
	}

	private float IPOLDAABAGB(Vector3 HIBJHKBGELE)
	{
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
		NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.HENIFNGPLIL(HIBJHKBGELE);
		NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.HENIFNGPLIL(IEELGIJIDAL);
		if (CBNBPKPMOFK != nCNLJOAEJGK || FPKMCBKFENO != nCNLJOAEJGK2)
		{
			BBHNOGNPKHA = false;
			CBNBPKPMOFK = nCNLJOAEJGK;
			FPKMCBKFENO = nCNLJOAEJGK2;
			if (nCNLJOAEJGK2.BEKHOLNEJPB)
			{
				BBHNOGNPKHA = true;
			}
			if (!BBHNOGNPKHA)
			{
				for (int i = 0; i < JCOAAIOFBNN.Length; i++)
				{
					ushort fABHKIENPEK = (ushort)(nCNLJOAEJGK.HMAFMFPMMAA + JCOAAIOFBNN[i].x);
					ushort lMBGELDDLDF = (ushort)(nCNLJOAEJGK.PDJKLHDPGMC + JCOAAIOFBNN[i].y);
					if (pJMCJFAEDFP.KOABAJHAPNJ(fABHKIENPEK, lMBGELDDLDF).BEKHOLNEJPB)
					{
						BBHNOGNPKHA = true;
						break;
					}
				}
			}
		}
		float num = 0f;
		if (BBHNOGNPKHA)
		{
			num = KPBPPHBDEAG - HIBJHKBGELE.y;
			if (num < 0f)
			{
				num = 0f;
			}
		}
		return num;
	}

	private bool MHNOFDEOKKD(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		BKLMBHJNFOJ.Clear();
		List<GEHLNJOEFPL> list = (List<GEHLNJOEFPL>)(LCHDHKPOFMB as DNJBEJGCEKM).PGLIFEADPLM;
		if (list == null)
		{
			return true;
		}
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
		foreach (GEHLNJOEFPL item in list)
		{
			if (item.ADGAEJOCILH != 0)
			{
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item.ADGAEJOCILH);
				BKLMBHJNFOJ.Add(nCNLJOAEJGK.DNDDFBCEICN);
			}
		}
		Vector3 oPADFCOKLIM = LAPHFPGPNCG.POACBALODHI(BKLMBHJNFOJ);
		LNPKIAHGJGF(0.2f, oPADFCOKLIM, -1f);
		LLKDEBKPOFJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.FALOBFAFONA / 60f + 0.5f;
		return true;
	}

	public override void GBFEFEANGBB(bool ECACABAAFDJ)
	{
		base.GBFEFEANGBB(ECACABAAFDJ);
		if (ECACABAAFDJ)
		{
			FIDIEHGJHFE(DOPNDNCHIAB: true);
		}
	}

	private bool ABFJLKNDPGN(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		MKFMMBPKNJP(Vector2.zero, (Vector2)KLEKEKBHFIK * 6f);
		return true;
	}

	private bool AOGLJAEEJFD(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		PCOBEKEDGIB = false;
		KDMNOAHOOPB.GFFHAFOLHHM(0.3f);
		return true;
	}

	private bool FNIOKFFFLFH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		Vector3 iMBDBDFDNLH = (Vector3)(KADMGCKFHND as DNJBEJGCEKM).PGLIFEADPLM;
		MLCBIPNBJLE(iMBDBDFDNLH);
		MLDNPDDHNDA(BKNNCIEEDCA: true);
		return false;
	}

	private bool GKBMDHBLEFC(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		GameObject gameObject = dNJBEJGCEKM.PGLIFEADPLM as GameObject;
		EMMFIPMDCBD(gameObject.transform.position);
		LLKDEBKPOFJ = (int)(uint)dNJBEJGCEKM.NGKDJOAJPGD;
		return true;
	}

	private void IFCJOCBBOOK(Vector2 HIBJHKBGELE)
	{
		PCOBEKEDGIB = false;
		KDMNOAHOOPB.GFFHAFOLHHM(0.3f);
	}

	private Vector3 OHJKAJCFEMM(Vector3 HJLIJANPKMD)
	{
		if (NKAPEHMHMDB != null)
		{
			Vector3 result = AJOOKCLJMAP.GHPGJAFGAKD(NKAPEHMHMDB, 0.5f * (float)Screen.width, 0.5f * (float)Screen.height, 0f);
			if (result.x > CKJBBLMGHMB.x && result.x < CKJBBLMGHMB.y && result.z > CKJBBLMGHMB.z && result.z < CKJBBLMGHMB.w)
			{
				return result;
			}
			result.x = Mathf.Clamp(result.x, CKJBBLMGHMB.x, CKJBBLMGHMB.y);
			result.z = Mathf.Clamp(result.z, CKJBBLMGHMB.z, CKJBBLMGHMB.w);
			return result;
		}
		return HJLIJANPKMD;
	}

	private bool IJKNAJHBIDF(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		GEDOJPFMCMG iOJPEFJHEJM = (LCHDHKPOFMB as DNJBEJGCEKM).NGKDJOAJPGD as GEDOJPFMCMG;
		MOFGJGJNIME(iOJPEFJHEJM);
		return true;
	}

	private bool GGHLDMADIGI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM obj = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 vector = (Vector3)obj.PGLIFEADPLM;
		LLKDEBKPOFJ = 0.5f;
		float num = (float)obj.NGKDJOAJPGD;
		float num2 = NKKIJGDCLGA.FLNBBLJHJOG(IEELGIJIDAL, vector);
		LNPKIAHGJGF(num2 / num, vector, HEDHMPEBDDO, HGBACIAFAEC: true);
		return true;
	}

	private void AILGMECNMBP()
	{
		if (EGKBFDGPIGK)
		{
			float bDBADHNFEKG = BDBADHNFEKG;
			if (DOOKJHKEONF.ECACABAAFDJ)
			{
				Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				Singleton<MessageSystemEx>.Instance.SendMessage(662u, 0);
			}
			EGKBFDGPIGK = false;
			HENNIEJPPAN = new EIHDBNODNHE(bDBADHNFEKG, IKBDMMFMDOC, 0.25f, DLKCFCPAFPC.easeInSine);
		}
	}

	private bool BHJILNNKAKF(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		GELHCKHFBNI((float)KLEKEKBHFIK);
		return true;
	}

	private bool MPPEGKLMOMF(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		NNJJGEJMNKL = LCOGONPLOLL.kNone;
		HENNIEJPPAN = null;
		if (!EGKBFDGPIGK)
		{
			EGKBFDGPIGK = true;
		}
		DNGDGIOFLGI();
		return true;
	}

	private bool KCFGJHHMGGN(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 oPADFCOKLIM = (Vector3)dNJBEJGCEKM.PGLIFEADPLM;
		LLKDEBKPOFJ = (float)dNJBEJGCEKM.NGKDJOAJPGD + 0.5f;
		LNPKIAHGJGF(0f, oPADFCOKLIM, -1f);
		return true;
	}

	private Vector3 KGNAEFBPPED()
	{
		JFIPBCJFMLA = IPOLDAABAGB(IEELGIJIDAL + MKEMAJFGGCH);
		if (AIMBMNHBDAE != null)
		{
			Vector3 vector = MKEMAJFGGCH + LFODFJLLHKH(NKAPEHMHMDB, BHKNCKIAALK, MKEMAJFGGCH) + new Vector3(0f, KJIOLCBMGKA, 0f);
			AIMBMNHBDAE.transform.position = IEELGIJIDAL + vector;
			return vector;
		}
		return Vector3.zero;
	}

	protected float EMMFIPMDCBD(Vector3 OPADFCOKLIM, float MGBMEPEDDOB)
	{
		float num = NKKIJGDCLGA.FLNBBLJHJOG(IEELGIJIDAL, OPADFCOKLIM);
		LNPKIAHGJGF(num, OPADFCOKLIM, MGBMEPEDDOB);
		return num;
	}

	private bool BPHBFFBFCCI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		DNJBEJGCEKM obj = KADMGCKFHND as DNJBEJGCEKM;
		LDKOFHMMLHF lDKOFHMMLHF = (LDKOFHMMLHF)obj.PGLIFEADPLM;
		List<HCMEGELGGDA> list = obj.NGKDJOAJPGD as List<HCMEGELGGDA>;
		if (lDKOFHMMLHF == LDKOFHMMLHF.kRun)
		{
			int num = 0;
			Vector3 vector = Vector3.zero;
			List<HCMEGELGGDA> list2 = new List<HCMEGELGGDA>();
			float num2 = (float)LKPKEOCIFAI.CAHFMCNKGKL.HNDPCIJJDFC * 1.8f;
			foreach (HCMEGELGGDA item in list)
			{
				if (num <= 0 || !((item.JEMOHMDKCNI.BMPKMJAHGJB - vector).magnitude > num2))
				{
					list2.Add(item);
					vector = item.JEMOHMDKCNI.BMPKMJAHGJB;
					num++;
				}
			}
			ICBOKIJCIAD(list2);
		}
		return true;
	}

	public void HEIJCDHLBFK(int CCFNJIAIHMB)
	{
		LLKDEBKPOFJ = CCFNJIAIHMB;
	}

	private bool DGNELFPLLDM(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		Vector3 oPADFCOKLIM = (Vector3)dNJBEJGCEKM.PGLIFEADPLM;
		LLKDEBKPOFJ = (float)dNJBEJGCEKM.NGKDJOAJPGD + 0.5f;
		float mGBMEPEDDOB = (float)dNJBEJGCEKM.JOKJKBCBJAG("CameraZoomDistance");
		EMMFIPMDCBD(oPADFCOKLIM, mGBMEPEDDOB);
		return true;
	}

	private void DGDBCGHLNJM()
	{
		if (AIMBMNHBDAE != null)
		{
			LensSettings lens = AIMBMNHBDAE.m_Lens;
			lens.FieldOfView = LNCKHOIOCCK;
			AIMBMNHBDAE.m_Lens = lens;
		}
	}

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		IAGHNCKEIFD.GEMNPCKGAIA(GEPGONNMGBP, JEDDCELOEPH.LLNNCAOGNGA * 2 + 1);
		DEEHBKAHKPL = (float)LKPKEOCIFAI.CAHFMCNKGKL.CEHDOJHDIDG;
		FJPAHDHADJI = (float)LKPKEOCIFAI.CAHFMCNKGKL.LHBCOJBJCFO;
	}

	public Vector3 HMHGCBPAIPA(bool FNMHDOBGBDN)
	{
		float eGGEFINGMOK;
		if (AGOJGGDPDIL != null)
		{
			MBHJNKJFEFG = AGOJGGDPDIL.AngleX;
			eGGEFINGMOK = AGOJGGDPDIL.AngleY;
		}
		else
		{
			if (FNMHDOBGBDN && DOIAAKIFOEE.JJCKEGMLLEG > DOIAAKIFOEE.APPKFCMCALF)
			{
				MBHJNKJFEFG = DOIAAKIFOEE.APPKFCMCALF;
			}
			else
			{
				MBHJNKJFEFG = BDBADHNFEKG + (HDGDFDIGCJH - BDBADHNFEKG) * (MEEPBPJJGMN - NKDPMNMCAED) / (FLFFOBIOCPG - NKDPMNMCAED);
			}
			eGGEFINGMOK = BCJBNJOPFAF;
		}
		return NKKIJGDCLGA.HMHGCBPAIPA(MBHJNKJFEFG, eGGEFINGMOK, MEEPBPJJGMN);
	}

	private bool JALPDDAOIMC(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (OPGNKAOKBFJ || !PCOBEKEDGIB)
		{
			return false;
		}
		Vector2 mAFGBGEHLBJ = (Vector2)KLEKEKBHFIK;
		MLCBIPNBJLE(PGAELFOALDH.CLCCMFOBNME(mAFGBGEHLBJ));
		KDMNOAHOOPB.JDENEKCOIBH(IEELGIJIDAL);
		KGNAEFBPPED();
		return true;
	}

	private void IHEEMFMFCPH(float DLGKCNPIMMD, float EIKCADFNADP)
	{
		if (AGOJGGDPDIL != null)
		{
			return;
		}
		if (!OPGNKAOKBFJ && !BJHJHHHFBGA && DOIAAKIFOEE.BLBDAEKDPGO && Mathf.Approximately(KJIOLCBMGKA, JFIPBCJFMLA))
		{
			MEEPBPJJGMN = Mathf.Clamp(MEEPBPJJGMN - EIKCADFNADP * EJIDLGFCKNF, NKDPMNMCAED, FLFFOBIOCPG);
		}
		if (EGKBFDGPIGK)
		{
			if (OPGNKAOKBFJ || BJHJHHHFBGA || PGAELFOALDH.OLNJLCGMCGL || !OGAHJJLDFAI.OPBNFJNEACK)
			{
				NEAHHJGHFOO();
			}
			else
			{
				BCJBNJOPFAF -= DLGKCNPIMMD;
			}
		}
	}

	private bool NGICJCPAJMP(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		Vector3 oPADFCOKLIM = (Vector3)(LCHDHKPOFMB as DNJBEJGCEKM).PGLIFEADPLM;
		LLKDEBKPOFJ = 0.5f;
		LNPKIAHGJGF(0.1f, oPADFCOKLIM, HEDHMPEBDDO);
		return true;
	}
}
