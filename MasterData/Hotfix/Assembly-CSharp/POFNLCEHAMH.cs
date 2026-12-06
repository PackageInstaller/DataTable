using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POFNLCEHAMH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GDPBDBFBLAM
	{
		public const int JEKEBFMPGAD = 2004005;

		public const int EEINMPDKBOH = 2004012;

		public const int LDJDNBGEPLE = 2004006;

		public const int EPNGIHKDJCP = 2004013;

		public const int LAMOLCIKKFN = 2023013;

		public const int GDHDCHEAEGP = 2023015;

		public const int HJDIEJEOKEM = 2023014;

		public const int BBCMLOBINEJ = 2023016;

		public string KAJFPHKNEKM;

		public string IGEAGJGDHEN;

		public bool KPJMJDBIFAE;

		private int LDMIDNKDJKJ;

		public int LDGIGHCJCIM;

		public int IADMKIPHCDO;

		public Dictionary<uint, (uint oldLevel, uint newLevel)> HCPJEBLNBIP = new Dictionary<uint, (uint, uint)>();

		public Sprite FJFJHNBDGDA;

		public string MOLMKCBPIAH = string.Empty;

		public string OMIBMHHMEMM = string.Empty;

		public List<(int id, int num)> GCLMOCACKOK = new List<(int, int)>();

		public (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) GPGEOHDFEAP;

		public (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) CAMAOABLGAD;

		private static uint OGELOHDENEC(uint GOLBJICPKEE)
		{
			_ = 4;
			/*Error near IL_0001: Invalid field token*/;
		}

		private static void CMNJJIJGHHK(ref GDPBDBFBLAM GCEMMBPAAFA, uint GLMHFKJLMDP, bool OENNHHMNBJE)
		{
			if (GLMHFKJLMDP != 0)
			{
				LKMMKJBBGOL dataById = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP);
				if (OENNHHMNBJE)
				{
					GCEMMBPAAFA.OMIBMHHMEMM = PNONOLDKAMN(dataById.BDENABJEKFF);
					GCEMMBPAAFA.FJFJHNBDGDA = APCFNMEIDEM.NPPBJCMDLCL(dataById.JHFMGJPKHJA);
				}
				else
				{
					GCEMMBPAAFA.OMIBMHHMEMM = PNONOLDKAMN(dataById.EIMPBHBOCKM);
					GCEMMBPAAFA.FJFJHNBDGDA = APCFNMEIDEM.NPPBJCMDLCL(dataById.CJBAGADCOEO);
				}
				PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
				GCEMMBPAAFA.MOLMKCBPIAH = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			}
		}

		private static void EHHDIGMOFAA(ref GDPBDBFBLAM GCEMMBPAAFA, int MOCNOCHBIGD, uint LMNCHJODKOK)
		{
			switch ((AFDMLDHGEEB)MOCNOCHBIGD)
			{
			case AFDMLDHGEEB.EsEnemyKill:
			{
				FHCOGMKFCOD dataById3 = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(LMNCHJODKOK);
				if (dataById3 != null)
				{
					GCEMMBPAAFA.MOLMKCBPIAH = dataById3.MOLMKCBPIAH.EFBNCCHMFCE;
					GCEMMBPAAFA.OMIBMHHMEMM = PNONOLDKAMN(dataById3.EIMPBHBOCKM);
					GCEMMBPAAFA.FJFJHNBDGDA = APCFNMEIDEM.MGDHICNJGFG("Monster", dataById3.GECJANICDID);
				}
				break;
			}
			case AFDMLDHGEEB.EsSuicide:
				CMNJJIJGHHK(ref GCEMMBPAAFA, LMNCHJODKOK, OENNHHMNBJE: false);
				break;
			case AFDMLDHGEEB.EsInteractiveObjectKill:
			{
				BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
				if (bKMDJICAOOE != null && bKMDJICAOOE.KEDIMNPNALH(LMNCHJODKOK, out var DMLAAAJAFLL))
				{
					CMPEJBMILLI dataById2 = LKPKEOCIFAI.JGHEOKGBLBC.GetDataById(DMLAAAJAFLL.GLIHMAIJMIF);
					if (dataById2 != null)
					{
						GCEMMBPAAFA.MOLMKCBPIAH = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
						GCEMMBPAAFA.OMIBMHHMEMM = PNONOLDKAMN(dataById2.EIMPBHBOCKM);
						GCEMMBPAAFA.FJFJHNBDGDA = APCFNMEIDEM.AFDBCCAENOM("Object_" + dataById2.GECJANICDID);
					}
				}
				break;
			}
			case AFDMLDHGEEB.EsEventKill:
			{
				NJIPOCPCCOH dataById = LKPKEOCIFAI.CCEMCEBHDGM.GetDataById(LMNCHJODKOK);
				if (dataById != null)
				{
					GCEMMBPAAFA.MOLMKCBPIAH = dataById.OBDIMOACNBE.EFBNCCHMFCE;
					GCEMMBPAAFA.OMIBMHHMEMM = PNONOLDKAMN(dataById.EIMPBHBOCKM);
					GCEMMBPAAFA.FJFJHNBDGDA = APCFNMEIDEM.AFDBCCAENOM("Object_" + dataById.GECJANICDID);
				}
				break;
			}
			case AFDMLDHGEEB.EsCharacterKill:
				CMNJJIJGHHK(ref GCEMMBPAAFA, LMNCHJODKOK, OENNHHMNBJE: false);
				break;
			default:
				ICGIBJMKKJL.HCACLDKOOCC($"未处理的case, reason:{MOCNOCHBIGD}");
				break;
			}
		}

		public static GDPBDBFBLAM GHMPEKMPECH(DBIADKJGBHE BHEKFOOEJFF, bool ECDMLOGIEGB)
		{
			GDPBDBFBLAM GCEMMBPAAFA = new GDPBDBFBLAM();
			_ = BHEKFOOEJFF.GICFPAGICGE;
			GCEMMBPAAFA.LDMIDNKDJKJ = BHEKFOOEJFF.LDGIGHCJCIM;
			GCEMMBPAAFA.LDGIGHCJCIM = BHEKFOOEJFF.JAJFNHGFEDC;
			RepeatedField<HKFJCDFKNEE> repeatedField = BHEKFOOEJFF.PIIDNCONMFJ;
			uint iADMKIPHCDO = 0u;
			if (repeatedField != null)
			{
				foreach (HKFJCDFKNEE item5 in repeatedField)
				{
					uint key = item5.OMPKIALFHKL;
					uint num = item5.HHBDKMMJLOC;
					uint num2 = item5.MIJAPCNLCFN;
					iADMKIPHCDO = num2 - num;
					uint item = OGELOHDENEC(num);
					uint item2 = OGELOHDENEC(num2);
					GCEMMBPAAFA.HCPJEBLNBIP.Add(key, (item, item2));
				}
			}
			GCEMMBPAAFA.IADMKIPHCDO = (int)iADMKIPHCDO;
			bool flag = BHEKFOOEJFF.OFCHBADIANN == NGGGPEKFGBN.DarkovFinishWin;
			if (flag)
			{
				if (ECDMLOGIEGB)
				{
					GCEMMBPAAFA.KAJFPHKNEKM = HOMJKCMHFCE.OEFJKLGKDEC(2023015);
					GCEMMBPAAFA.IGEAGJGDHEN = HOMJKCMHFCE.OEFJKLGKDEC(2023016);
				}
				else
				{
					GCEMMBPAAFA.KAJFPHKNEKM = HOMJKCMHFCE.OEFJKLGKDEC(2004012);
					GCEMMBPAAFA.IGEAGJGDHEN = HOMJKCMHFCE.OEFJKLGKDEC(2004013);
				}
			}
			else if (ECDMLOGIEGB)
			{
				GCEMMBPAAFA.KAJFPHKNEKM = HOMJKCMHFCE.OEFJKLGKDEC(2023013);
				GCEMMBPAAFA.IGEAGJGDHEN = HOMJKCMHFCE.OEFJKLGKDEC(2023014);
			}
			else
			{
				GCEMMBPAAFA.KAJFPHKNEKM = HOMJKCMHFCE.OEFJKLGKDEC(2004005);
				GCEMMBPAAFA.IGEAGJGDHEN = HOMJKCMHFCE.OEFJKLGKDEC(2004006);
			}
			if (flag)
			{
				CMNJJIJGHHK(ref GCEMMBPAAFA, BHEKFOOEJFF.LAJLGLBEMCL, OENNHHMNBJE: true);
			}
			else
			{
				EHHDIGMOFAA(ref GCEMMBPAAFA, BHEKFOOEJFF.FFMHGFAJGPP, BHEKFOOEJFF.LAJLGLBEMCL);
			}
			GCEMMBPAAFA.KPJMJDBIFAE = flag;
			RepeatedField<GFMHELGNDJN> repeatedField2 = BHEKFOOEJFF.FJAMJGDPNMH;
			if (repeatedField2 != null)
			{
				foreach (GFMHELGNDJN item6 in repeatedField2)
				{
					foreach (FCCBPBKGKCN item7 in item6.OLDCFFCHHMK)
					{
						int item3 = item7.BJHIGAPDGBP;
						int item4 = item7.DNKINNAGKKE;
						GCEMMBPAAFA.GCLMOCACKOK.Add((item3, item4));
					}
				}
			}
			GCEMMBPAAFA.HHOEDCHECDG();
			return GCEMMBPAAFA;
		}

		private void HHOEDCHECDG()
		{
			GPGEOHDFEAP = DNGPEKOHODC.BPFMKFIILKJ(LDMIDNKDJKJ);
			CAMAOABLGAD = DNGPEKOHODC.BPFMKFIILKJ(LDMIDNKDJKJ + LDGIGHCJCIM);
		}

		private static string PNONOLDKAMN(uint DONIJOKCEHD)
		{
			JHKHFBMLBBE dataById = LKPKEOCIFAI.IEDACNEIFML.GetDataById(DONIJOKCEHD);
			if (dataById == null)
			{
				return string.Empty;
			}
			int count = dataById.BJHIGAPDGBP.Count;
			if (count == 0)
			{
				return string.Empty;
			}
			Span<FODILBGEPKC> lFKBGHAIOAA = stackalloc FODILBGEPKC[count];
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				uint num = dataById.BJHIGAPDGBP[i];
				OEIGKNPNDCN dataById2 = LKPKEOCIFAI.FFKDLGDLKCI.GetDataById(num);
				lFKBGHAIOAA.get_Item(i) = new FODILBGEPKC(num, dataById2?.HKBKMKOIBMD ?? 0);
			}
			FODILBGEPKC.HPDKHEDKEFP(lFKBGHAIOAA, out var JGBDIPMBBDA);
			uint bJHIGAPDGBP = JGBDIPMBBDA.BJHIGAPDGBP;
			OEIGKNPNDCN dataById3 = LKPKEOCIFAI.FFKDLGDLKCI.GetDataById(bJHIGAPDGBP);
			if (dataById3 == null)
			{
				return string.Empty;
			}
			return dataById3.EFAOABPGIJN.EFBNCCHMFCE;
		}
	}

	public class OKCEPHLHJMD : global::LKIEDBJHDOG<POFNLCEHAMH>
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<POFNLCEHAMH> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			GDPBDBFBLAM gDPBDBFBLAM = (GDPBDBFBLAM)LCHDHKPOFMB;
			FFFGAJGEOLP.GIHKAGKCKEL.OEBJEIPIFFL();
			if (gDPBDBFBLAM.KPJMJDBIFAE)
			{
				FFFGAJGEOLP.GIHKAGKCKEL.AIBFODODGMH();
			}
			else
			{
				FFFGAJGEOLP.GIHKAGKCKEL.PHDDKFEAIMH();
			}
		}
	}

	public class NKPBNPDLMON : global::LKIEDBJHDOG<POFNLCEHAMH>
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<POFNLCEHAMH> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			FFFGAJGEOLP.GIHKAGKCKEL.PBFMBGPHDML();
			FFFGAJGEOLP.GIHKAGKCKEL.IFFCEFLLGJD(ECACABAAFDJ: true);
			FFFGAJGEOLP.GIHKAGKCKEL.INIFOPAFFLN(ECACABAAFDJ: false);
		}
	}

	public class NGOJEGOMMBP : global::LKIEDBJHDOG<POFNLCEHAMH>
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<POFNLCEHAMH> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			FFFGAJGEOLP.GIHKAGKCKEL.IFFCEFLLGJD(ECACABAAFDJ: false);
			FFFGAJGEOLP.GIHKAGKCKEL.INIFOPAFFLN(ECACABAAFDJ: true);
		}
	}

	[CompilerGenerated]
	private sealed class HMHCPODPNJK
	{
		public POFNLCEHAMH _003C_003E4__this;

		public int targetValue;

		public (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) curLevelInfo;

		public bool levelUp;

		public DOGetter<float> _003C_003E9__1;

		public DOSetter<float> _003C_003E9__2;

		public DOGetter<float> _003C_003E9__4;

		public DOSetter<float> _003C_003E9__5;

		public TweenCallback _003C_003E9__3;

		internal void ONHGCNACDIA(object obj)
		{
			_003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC7*/;
			}, (float x) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCC*/;
			}, targetValue, 1f).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				_003C_003E4__this.CDBHKKHCOCF.KJKHOEOBEPE(curLevelInfo.limitMaxLv);
				if (levelUp)
				{
					_003C_003E4__this.DCKLJCIBCOO.KJKHOEOBEPE(JLDANEKNAAH: true);
					_003C_003E4__this.IMLHLFFHMHF.SetTrigger("Lvup");
					_003C_003E4__this.POOHDDMMMLJ.KJKHOEOBEPE(curLevelInfo.maxLv);
					if (curLevelInfo.maxLv)
					{
						_003C_003E4__this.ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					else
					{
						_003C_003E4__this.DOAOAFKDAEK.minValue = 0f;
						_003C_003E4__this.DOAOAFKDAEK.maxValue = curLevelInfo.lvUpExp;
						_003C_003E4__this.DOAOAFKDAEK.value = 0f;
						_003C_003E4__this.BGBCLNLGLCN.minValue = 0f;
						_003C_003E4__this.BGBCLNLGLCN.maxValue = curLevelInfo.lvUpExp;
						_003C_003E4__this.BGBCLNLGLCN.value = curLevelInfo.lvExp;
						_003C_003E4__this.FEFCMDCNIAL(curLevelInfo.lvExp, curLevelInfo.lvUpExp, _003C_003E4__this.IOMDIIOAGPK.LDGIGHCJCIM);
						_003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
						{
							if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Unknown opcode: 0xC7*/;
						}, (float x) =>
						{
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Unknown opcode: 0xCC*/;
						}, curLevelInfo.lvExp, 1f).SetEase(Ease.OutQuad);
					}
				}
			});
		}

		public HMHCPODPNJK()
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

		internal float JNNPGBALHBI()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC7*/;
		}

		internal void DAIGCHPPCHA()
		{
			_003C_003E4__this.CDBHKKHCOCF.KJKHOEOBEPE(curLevelInfo.limitMaxLv);
			if (!levelUp)
			{
				return;
			}
			_003C_003E4__this.DCKLJCIBCOO.KJKHOEOBEPE(JLDANEKNAAH: true);
			_003C_003E4__this.IMLHLFFHMHF.SetTrigger("Lvup");
			_003C_003E4__this.POOHDDMMMLJ.KJKHOEOBEPE(curLevelInfo.maxLv);
			if (curLevelInfo.maxLv)
			{
				_003C_003E4__this.ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			_003C_003E4__this.DOAOAFKDAEK.minValue = 0f;
			_003C_003E4__this.DOAOAFKDAEK.maxValue = curLevelInfo.lvUpExp;
			_003C_003E4__this.DOAOAFKDAEK.value = 0f;
			_003C_003E4__this.BGBCLNLGLCN.minValue = 0f;
			_003C_003E4__this.BGBCLNLGLCN.maxValue = curLevelInfo.lvUpExp;
			_003C_003E4__this.BGBCLNLGLCN.value = curLevelInfo.lvExp;
			_003C_003E4__this.FEFCMDCNIAL(curLevelInfo.lvExp, curLevelInfo.lvUpExp, _003C_003E4__this.IOMDIIOAGPK.LDGIGHCJCIM);
			_003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC7*/;
			}, (float x) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCC*/;
			}, curLevelInfo.lvExp, 1f).SetEase(Ease.OutQuad);
		}

		internal void KHNMKOACEFP(float x)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCC*/;
		}

		internal float MMLIKNGMLLO()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC7*/;
		}

		internal void GICFBKOGFKO(float x)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCC*/;
		}
	}

	private string NMIHJJKBLIB = "FadeIn_Success";

	private string OCACCAEHKPK = "FadeIn_Fail";

	private string MELALGMGEJO = "Next";

	private GDPBDBFBLAM IOMDIIOAGPK;

	private global::KNKMJFCBJNF<POFNLCEHAMH> FFFGAJGEOLP;

	private Tweener BNCJEEBOBFK;

	private AJKNCHEJGEA JKEFHBIJIAN;

	private float FLHAKGGMMGI;

	private float NEBCDGGKCNO = 1f;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text GAPBBEOBNKF;

	private Text DCKLJCIBCOO;

	private Text ACGLEOGCEBB;

	private RectTransform POOHDDMMMLJ;

	private Slider BGBCLNLGLCN;

	private Slider DOAOAFKDAEK;

	private Image NKBEGFMKBJA;

	private Text HAKBFDEHJGI;

	private Text MEAMGDDMBKF;

	private Image NCFNBHFFNJM;

	private Text ONEOPOKGJDE;

	private Text DHAMDJLMBPD;

	private SuperGridScrollerController NJFPIEDOHLM;

	private Text BALMAJBKJNN;

	private Button ENIHGNMFCMH;

	private Animator IBOEPAJHMMN;

	private RectTransform FADLIAOMDFA;

	private Animator IMLHLFFHMHF;

	private RectTransform HDBGMBJLMOJ;

	private Text KFNAKDDOMDB;

	private ScrollListChild GDPDLOIPDOK;

	private Text CBGMCECDCKA;

	private Text IBMGCIKBJJD;

	private Text LEKKGJOMMNF;

	private Text AGBJKJNOMIL;

	private Text ELJBHDLMNIE;

	private Text GFLJIOGCCAL;

	private Text KFIDOIKNBFJ;

	private Text CAMCFIFFINL;

	private RectTransform CDBHKKHCOCF;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void PHDDKFEAIMH()
	{
		KNLOEPNJDIK.SetTrigger(OCACCAEHKPK);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCKLJCIBCOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextLv");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		POOHDDMMMLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvMax");
		BGBCLNLGLCN = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Increase");
		DOAOAFKDAEK = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Normal");
		NKBEGFMKBJA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FailAvatar");
		HAKBFDEHJGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FailName");
		MEAMGDDMBKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Fail");
		NCFNBHFFNJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SucAvatar");
		ONEOPOKGJDE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SucName");
		DHAMDJLMBPD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Suc");
		NJFPIEDOHLM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGrid_Items");
		BALMAJBKJNN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Task");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		IBOEPAJHMMN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Info");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		IMLHLFFHMHF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Lv");
		HDBGMBJLMOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_StepOne");
		KFNAKDDOMDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TeamExp");
		GDPDLOIPDOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_GunExp");
		CBGMCECDCKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FailTitle");
		IBMGCIKBJJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SucTitle");
		LEKKGJOMMNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FailDes");
		AGBJKJNOMIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SucDes");
		ELJBHDLMNIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FailTitleOne");
		GFLJIOGCCAL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SucTitleOne");
		KFIDOIKNBFJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FailDesOne");
		CAMCFIFFINL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SucDesOne");
		CDBHKKHCOCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvLimit");
	}

	public void PBFMBGPHDML()
	{
		KNLOEPNJDIK.SetTrigger(MELALGMGEJO);
		AMBDFHAIBCE();
	}

	public void AIBFODODGMH()
	{
		KNLOEPNJDIK.SetTrigger(NMIHJJKBLIB);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void AMBDFHAIBCE()
	{
		HMHCPODPNJK CS_0024_003C_003E8__locals37 = new HMHCPODPNJK();
		CS_0024_003C_003E8__locals37._003C_003E4__this = this;
		(int, bool, bool, int, int) gPGEOHDFEAP = IOMDIIOAGPK.GPGEOHDFEAP;
		if (gPGEOHDFEAP.Item3)
		{
			DOAOAFKDAEK.minValue = 0f;
			DOAOAFKDAEK.maxValue = gPGEOHDFEAP.Item5;
			DOAOAFKDAEK.value = gPGEOHDFEAP.Item4;
			BGBCLNLGLCN.minValue = 0f;
			BGBCLNLGLCN.maxValue = gPGEOHDFEAP.Item5;
			BGBCLNLGLCN.value = gPGEOHDFEAP.Item4;
			ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		CS_0024_003C_003E8__locals37.curLevelInfo = IOMDIIOAGPK.CAMAOABLGAD;
		DOAOAFKDAEK.minValue = 0f;
		DOAOAFKDAEK.maxValue = gPGEOHDFEAP.Item5;
		DOAOAFKDAEK.value = gPGEOHDFEAP.Item4;
		BGBCLNLGLCN.minValue = 0f;
		BGBCLNLGLCN.maxValue = gPGEOHDFEAP.Item5;
		CS_0024_003C_003E8__locals37.levelUp = CS_0024_003C_003E8__locals37.curLevelInfo.level > gPGEOHDFEAP.Item1;
		CS_0024_003C_003E8__locals37.targetValue = 0;
		if (CS_0024_003C_003E8__locals37.levelUp)
		{
			CS_0024_003C_003E8__locals37.targetValue = gPGEOHDFEAP.Item5;
		}
		else
		{
			CS_0024_003C_003E8__locals37.targetValue = CS_0024_003C_003E8__locals37.curLevelInfo.lvExp;
		}
		BGBCLNLGLCN.value = CS_0024_003C_003E8__locals37.targetValue;
		FEFCMDCNIAL(CS_0024_003C_003E8__locals37.targetValue, gPGEOHDFEAP.Item5, IOMDIIOAGPK.LDGIGHCJCIM);
		if (IOMDIIOAGPK.LDGIGHCJCIM == 0)
		{
			return;
		}
		JKEFHBIJIAN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.36f, (object obj) =>
		{
			CS_0024_003C_003E8__locals37._003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC7*/;
			}, (float x) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCC*/;
			}, CS_0024_003C_003E8__locals37.targetValue, 1f).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				CS_0024_003C_003E8__locals37._003C_003E4__this.CDBHKKHCOCF.KJKHOEOBEPE(CS_0024_003C_003E8__locals37.curLevelInfo.limitMaxLv);
				if (CS_0024_003C_003E8__locals37.levelUp)
				{
					CS_0024_003C_003E8__locals37._003C_003E4__this.DCKLJCIBCOO.KJKHOEOBEPE(JLDANEKNAAH: true);
					CS_0024_003C_003E8__locals37._003C_003E4__this.IMLHLFFHMHF.SetTrigger("Lvup");
					CS_0024_003C_003E8__locals37._003C_003E4__this.POOHDDMMMLJ.KJKHOEOBEPE(CS_0024_003C_003E8__locals37.curLevelInfo.maxLv);
					if (CS_0024_003C_003E8__locals37.curLevelInfo.maxLv)
					{
						CS_0024_003C_003E8__locals37._003C_003E4__this.ACGLEOGCEBB.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
					else
					{
						CS_0024_003C_003E8__locals37._003C_003E4__this.DOAOAFKDAEK.minValue = 0f;
						CS_0024_003C_003E8__locals37._003C_003E4__this.DOAOAFKDAEK.maxValue = CS_0024_003C_003E8__locals37.curLevelInfo.lvUpExp;
						CS_0024_003C_003E8__locals37._003C_003E4__this.DOAOAFKDAEK.value = 0f;
						CS_0024_003C_003E8__locals37._003C_003E4__this.BGBCLNLGLCN.minValue = 0f;
						CS_0024_003C_003E8__locals37._003C_003E4__this.BGBCLNLGLCN.maxValue = CS_0024_003C_003E8__locals37.curLevelInfo.lvUpExp;
						CS_0024_003C_003E8__locals37._003C_003E4__this.BGBCLNLGLCN.value = CS_0024_003C_003E8__locals37.curLevelInfo.lvExp;
						CS_0024_003C_003E8__locals37._003C_003E4__this.FEFCMDCNIAL(CS_0024_003C_003E8__locals37.curLevelInfo.lvExp, CS_0024_003C_003E8__locals37.curLevelInfo.lvUpExp, CS_0024_003C_003E8__locals37._003C_003E4__this.IOMDIIOAGPK.LDGIGHCJCIM);
						CS_0024_003C_003E8__locals37._003C_003E4__this.BNCJEEBOBFK = DOTween.To(() =>
						{
							if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Unknown opcode: 0xC7*/;
						}, (float x) =>
						{
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Unknown opcode: 0xCC*/;
						}, CS_0024_003C_003E8__locals37.curLevelInfo.lvExp, 1f).SetEase(Ease.OutQuad);
					}
				}
			});
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGBMGEDJEOK.FHDBJEBELGP(IOMDIIOAGPK.KPJMJDBIFAE ? 230 : 231);
		CGBMGEDJEOK.HOJGFFBKCPA(9000001);
		ANONFFFAHIH.KNENHEMPCIB(CBDAOOCJGCJ.Settlement);
		FFFGAJGEOLP.Start<OKCEPHLHJMD>(IOMDIIOAGPK);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JKEFHBIJIAN?.CMDIPCEEPHO();
		BNCJEEBOBFK?.Kill();
		AGAKLCLLJEN.IHDPIKDLLLP(ENIHGNMFCMH, MNHEJLIKPGH);
		ANONFFFAHIH.GCOIBHGFMOC(CBDAOOCJGCJ.Settlement);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IOMDIIOAGPK = MMCIMBBDCPD.CEGOMBCLFEM as GDPBDBFBLAM;
		FFFGAJGEOLP = global::KNKMJFCBJNF<POFNLCEHAMH>.CPHAJOBJLKL("UIESSettlementPanelFSM", this, null, new OKCEPHLHJMD(), new NKPBNPDLMON(), new NGOJEGOMMBP());
		AGAKLCLLJEN.IBMAIAPBOFM(ENIHGNMFCMH, MNHEJLIKPGH);
		FHMJGAGJHKO();
	}

	public void FHMJGAGJHKO()
	{
		BALMAJBKJNN.KJKHOEOBEPE(JLDANEKNAAH: false);
		GDPBDBFBLAM iOMDIIOAGPK = IOMDIIOAGPK;
		if (iOMDIIOAGPK.KPJMJDBIFAE)
		{
			IBMGCIKBJJD.text = iOMDIIOAGPK.KAJFPHKNEKM;
			AGBJKJNOMIL.text = iOMDIIOAGPK.IGEAGJGDHEN;
			GFLJIOGCCAL.text = iOMDIIOAGPK.KAJFPHKNEKM;
			CAMCFIFFINL.text = iOMDIIOAGPK.IGEAGJGDHEN;
		}
		else
		{
			CBGMCECDCKA.text = iOMDIIOAGPK.KAJFPHKNEKM;
			LEKKGJOMMNF.text = iOMDIIOAGPK.IGEAGJGDHEN;
			ELJBHDLMNIE.text = iOMDIIOAGPK.KAJFPHKNEKM;
			KFIDOIKNBFJ.text = iOMDIIOAGPK.IGEAGJGDHEN;
		}
		NKBEGFMKBJA.sprite = iOMDIIOAGPK.FJFJHNBDGDA;
		HAKBFDEHJGI.text = iOMDIIOAGPK.MOLMKCBPIAH;
		MEAMGDDMBKF.text = iOMDIIOAGPK.OMIBMHHMEMM;
		NCFNBHFFNJM.sprite = iOMDIIOAGPK.FJFJHNBDGDA;
		ONEOPOKGJDE.text = iOMDIIOAGPK.MOLMKCBPIAH;
		DHAMDJLMBPD.text = iOMDIIOAGPK.OMIBMHHMEMM;
		(int, bool, bool, int, int) gPGEOHDFEAP = IOMDIIOAGPK.GPGEOHDFEAP;
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2004015), gPGEOHDFEAP.Item1);
		POOHDDMMMLJ.KJKHOEOBEPE(gPGEOHDFEAP.Item3);
		CDBHKKHCOCF.KJKHOEOBEPE(gPGEOHDFEAP.Item2);
		(int, bool, bool, int, int) cAMAOABLGAD = IOMDIIOAGPK.CAMAOABLGAD;
		DCKLJCIBCOO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2004015), cAMAOABLGAD.Item1);
		DCKLJCIBCOO.KJKHOEOBEPE(JLDANEKNAAH: false);
		int iADMKIPHCDO = IOMDIIOAGPK.IADMKIPHCDO;
		KFNAKDDOMDB.IADCEMBKBHK($"+{iADMKIPHCDO}");
		foreach (KeyValuePair<uint, (uint, uint)> item3 in IOMDIIOAGPK.HCPJEBLNBIP)
		{
			uint key = item3.Key;
			uint item = item3.Value.Item1;
			uint item2 = item3.Value.Item2;
			if (item != item2)
			{
				LuaBindingNew component = GDPDLOIPDOK.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
				if (component.DEEGNNPPAOH<Text>("mText_Name", out var LFMBGFBHEBI))
				{
					PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(key);
					LFMBGFBHEBI.text = dataById?.LOFOELMBDBM.EFBNCCHMFCE ?? string.Empty;
				}
				if (component.DEEGNNPPAOH<Text>("mText_OldLevel", out var LFMBGFBHEBI2))
				{
					LFMBGFBHEBI2.text = $"{item}";
				}
				if (component.DEEGNNPPAOH<Text>("mText_NewLevel", out var LFMBGFBHEBI3))
				{
					LFMBGFBHEBI3.text = $"{item2}";
				}
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public POFNLCEHAMH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void CBNHIAGIGNK()
	{
		/*Error: stloc 114 (out-of-bounds)*/;
		_ = (uint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBB*/;
	}

	public void IFFCEFLLGJD(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			FLHAKGGMMGI = Time.realtimeSinceStartup;
		}
		IBOEPAJHMMN.KJKHOEOBEPE(ECACABAAFDJ);
	}

	private void FEFCMDCNIAL(int ODLGJBEFNKN, int HIDMHKCBMGC, int AONJIOIEOGI)
	{
		ACGLEOGCEBB.text = $"{ODLGJBEFNKN}/{HIDMHKCBMGC} <color=\"#ff5d37\">+{AONJIOIEOGI}</color>";
	}

	public void INIFOPAFFLN(bool ECACABAAFDJ)
	{
		FADLIAOMDFA.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void MNHEJLIKPGH()
	{
		if (FFFGAJGEOLP.LNIBOOHEIAD == null)
		{
			if (Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false) == null)
			{
				OBBAHOMKLNP();
			}
		}
		else if (FFFGAJGEOLP.LNIBOOHEIAD is OKCEPHLHJMD)
		{
			FFFGAJGEOLP.OBOONDNMPED<NKPBNPDLMON>();
		}
		else if (FFFGAJGEOLP.LNIBOOHEIAD is NKPBNPDLMON)
		{
			if (!(FLHAKGGMMGI + NEBCDGGKCNO > Time.realtimeSinceStartup))
			{
				if (IOMDIIOAGPK.GCLMOCACKOK.Count > 0)
				{
					FFFGAJGEOLP.OBOONDNMPED<NGOJEGOMMBP>();
				}
				else if (Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false) == null && !Singleton<FFCPJMPJBKK>.Instance.LCAPOJKKDMC())
				{
					OBBAHOMKLNP();
				}
			}
		}
		else if (FFFGAJGEOLP.LNIBOOHEIAD is NGOJEGOMMBP && Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false) == null)
		{
			OBBAHOMKLNP();
		}
	}

	private void CGDACLBDJLC(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		if (HPPBJHDCLJE.DMLAAAJAFLL is LKBDNFLEOMD lKBDNFLEOMD)
		{
			var (kOKKEMABOMA, iNBEPFFJIJG) = IOMDIIOAGPK.GCLMOCACKOK.get_Item(JFDBEBMJNEE);
			lKBDNFLEOMD.AGBIEHDPONB(new HIHIFAFGBPG((uint)kOKKEMABOMA, iNBEPFFJIJG, 0L, -1, 0, 0, 0, 0, 0, 0, MDGMOALONOI: false, 0u, 0uL), null);
		}
	}

	private void HONDOEGBPHO(LoopGridViewItem HPPBJHDCLJE)
	{
		LKBDNFLEOMD iMBDBDFDNLH = new LKBDNFLEOMD(HPPBJHDCLJE.transform);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void OEBJEIPIFFL()
	{
		HDBGMBJLMOJ.KJKHOEOBEPE(JLDANEKNAAH: true);
	}
}
