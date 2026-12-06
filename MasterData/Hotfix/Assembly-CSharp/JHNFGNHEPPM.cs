using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JHNFGNHEPPM
{
	[CompilerGenerated]
	private sealed class ALFLKJIMGBK
	{
		public RectTransform ps5GotoHintContainerRedPoint;

		public JHNFGNHEPPM _003C_003E4__this;

		public ALFLKJIMGBK()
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

		internal void IONALCKIEOG(HIDInputBindPage o)
		{
			ps5GotoHintContainerRedPoint?.EJIOKCJNFOL(_003C_003E4__this.HCCCMKBBEIF.gameObject.activeInHierarchy);
		}
	}

	[CompilerGenerated]
	private sealed class HEDPLJJOCFB
	{
		public JHNFGNHEPPM _003C_003E4__this;

		public bool canEnter;

		public HEDPLJJOCFB()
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

		internal void HCNLDEPFCEN(string s, UnityEngine.Object o, object arg)
		{
			if (o != null)
			{
				_003C_003E4__this.FDICMEEPPGO.sprite = (Sprite)o;
			}
			else
			{
				_003C_003E4__this.FDICMEEPPGO.sprite = APCFNMEIDEM.DJPIJMGCPPB("RecentActivitie/" + _003C_003E4__this.OFLEODEPHHB?.IPKGNOECFHL);
			}
		}

		internal void PNEJKPGFCEC(object o)
		{
			_003C_003E4__this.EOBHELMIIEL.SetBool(NJKJGLFLHCO, canEnter);
		}
	}

	private static readonly int NJKJGLFLHCO = Animator.StringToHash("Unlock");

	private KCGABDGICPG OFLEODEPHHB;

	private DALANANJKPD NCCHFJFALNM;

	private MFNFLIEADHP LJJEHJGFKMC;

	private FIIHKPPPKLA JGBFHAOIFEP;

	private FIIHKPPPKLA CANBOOGKKIK;

	private Action<int> MLAAFEGNPAE;

	private Action<int> LJPIBOOOIMN;

	private int GBFDGLCHEBG;

	private bool EDAEKBMDGFP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private GFButton GIODAFPNNOH;

	private RectTransform HCCCMKBBEIF;

	private RectTransform DLKGNKNFGEA;

	private Image FDICMEEPPGO;

	private RectTransform OHGMNCJLAPI;

	private Animator EOBHELMIIEL;

	private UICountdown KLMKHNANLMA;

	private Text AEAEMNGPIFA;

	private RectTransform PFFBJCGBJHG;

	private RectTransform OKLDBLBAHGG;

	private RectTransform AKBKPCAODFF;

	private Text CPHDPBBEAHO;

	private RectTransform PCCKGMKFIFD;

	private RectTransform LJGHGFEBGHO;

	private UICountdown FCKEAPIKFPO;

	public void OOBMAFNFHCM()
	{
		HEDPLJJOCFB CS_0024_003C_003E8__locals8 = new HEDPLJJOCFB();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (OFLEODEPHHB == null)
		{
			EOBHELMIIEL.SetBool(NJKJGLFLHCO, value: false);
			return;
		}
		MDPHBEDHNFI.text = OFLEODEPHHB.LOFOELMBDBM.EFBNCCHMFCE;
		AKBKPCAODFF.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (KeyValuePair<uint, uint> item in LJJEHJGFKMC.IHKPHLFBMKJ)
		{
			if (item.Key == 2003)
			{
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item.Value, ignoreEmpty: true);
				if (dataById != null)
				{
					AKBKPCAODFF.KJKHOEOBEPE(dataById.IPHJBJOICJD == 1);
				}
			}
		}
		uint num = NCCHFJFALNM.IHCHOJFOAAJ;
		if (LJJEHJGFKMC != null)
		{
			if (LJJEHJGFKMC.BHOIKAIOJIH == 1)
			{
				if (Singleton<MGAKAMGODCN>.Instance.CJDNMIEOKCN(num, KGPJPBIOJOH.Daiyan))
				{
					HCCCMKBBEIF.KJKHOEOBEPE(Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(num, 1u));
				}
				else if (Singleton<MGAKAMGODCN>.Instance.LBCGMCHNNDE(num))
				{
					HCCCMKBBEIF.KJKHOEOBEPE(Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(num, 1u));
				}
				else
				{
					HCCCMKBBEIF.KJKHOEOBEPE(Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(num, 1u));
				}
			}
			else
			{
				uint pAPNJOHELJJ = LJJEHJGFKMC?.BHOIKAIOJIH ?? 2;
				HCCCMKBBEIF.KJKHOEOBEPE(Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(num, pAPNJOHELJJ));
			}
		}
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool flag = num2 >= JGBFHAOIFEP.PJGLDKEOBNI && num2 < JGBFHAOIFEP.DPNEGCDHJHI;
		CS_0024_003C_003E8__locals8.canEnter = flag && EDAEKBMDGFP;
		EOBHELMIIEL.SetBool(NJKJGLFLHCO, CS_0024_003C_003E8__locals8.canEnter);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.EOBHELMIIEL.SetBool(NJKJGLFLHCO, CS_0024_003C_003E8__locals8.canEnter);
		});
		APCFNMEIDEM.NAPOIKEJFPP("RecentActivitie/" + OFLEODEPHHB?.IPKGNOECFHL, (string s, UnityEngine.Object o, object arg) =>
		{
			if (o != null)
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.FDICMEEPPGO.sprite = (Sprite)o;
			}
			else
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.FDICMEEPPGO.sprite = APCFNMEIDEM.DJPIJMGCPPB("RecentActivitie/" + CS_0024_003C_003E8__locals8._003C_003E4__this.OFLEODEPHHB?.IPKGNOECFHL);
			}
		});
		GAKMKHJALPG();
	}

	private void GAKMKHJALPG()
	{
		if (JGBFHAOIFEP != null)
		{
			if (LJJEHJGFKMC.BHOIKAIOJIH == 3)
			{
				CPHDPBBEAHO.text = HOMJKCMHFCE.OEFJKLGKDEC(210008);
				KLMKHNANLMA.KJKHOEOBEPE(JLDANEKNAAH: true);
				OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
				PFFBJCGBJHG.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				bool flag = CANBOOGKKIK != null && CANBOOGKKIK.DPNEGCDHJHI < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				LJGHGFEBGHO.KJKHOEOBEPE(flag);
				PCCKGMKFIFD.KJKHOEOBEPE(!flag);
				PFFBJCGBJHG.KJKHOEOBEPE(flag);
				OKLDBLBAHGG.KJKHOEOBEPE(!flag);
				KLMKHNANLMA.GMBABDPHHIL((CANBOOGKKIK?.DPNEGCDHJHI ?? JGBFHAOIFEP.DPNEGCDHJHI) + 1);
				FCKEAPIKFPO.GMBABDPHHIL(JGBFHAOIFEP.DPNEGCDHJHI + 1);
			}
		}
	}

	private void KDHIPIHEBID(bool KKAFFLHCJFD)
	{
		if (KKAFFLHCJFD)
		{
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
			LJPIBOOOIMN?.Invoke(GBFDGLCHEBG);
		}
	}

	private void FKEBLFPNGDJ()
	{
		if (!EDAEKBMDGFP)
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(NCCHFJFALNM.IDFIBFNELBG);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
			}
		}
		else if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < JGBFHAOIFEP.PJGLDKEOBNI)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
		}
		else if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= JGBFHAOIFEP.DPNEGCDHJHI)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
		}
		else if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			MLAAFEGNPAE?.Invoke(GBFDGLCHEBG);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GIODAFPNNOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RecentActivitieItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		FDICMEEPPGO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Bg");
		OHGMNCJLAPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Timer");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		KLMKHNANLMA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mCountdown");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		PFFBJCGBJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_End");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		AKBKPCAODFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mental");
		CPHDPBBEAHO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeEnd");
		PCCKGMKFIFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpOpen");
		LJGHGFEBGHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEnd");
		FCKEAPIKFPO = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mCountdownEnd");
	}

	private bool JNKCNECHLIA()
	{
		return Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(NCCHFJFALNM.IDFIBFNELBG);
	}

	public JHNFGNHEPPM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(GIODAFPNNOH).onClick = (GameObject BPHHALPPCME) =>
		{
			FKEBLFPNGDJ();
		};
		FCKEAPIKFPO.LANABCFKEAD(KDHIPIHEBID);
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	public DALANANJKPD ODKDDHEANAM()
	{
		return NCCHFJFALNM;
	}

	public void ANGPHOMKLEL(Action<int> JJKNCOLEFOO)
	{
		LJPIBOOOIMN = JJKNCOLEFOO;
	}

	public void PKBKGFGNFBL(KCGABDGICPG MHGMCHFCNEC, int JFDBEBMJNEE, Action<int> LBMGENDDBAI, RectTransform JMCHGHMMDAE)
	{
		ALFLKJIMGBK CS_0024_003C_003E8__locals4 = new ALFLKJIMGBK();
		CS_0024_003C_003E8__locals4.ps5GotoHintContainerRedPoint = JMCHGHMMDAE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (MHGMCHFCNEC == null)
		{
			LoggerHelper.Error("传入的活动数据为空，请检查配表数据");
			return;
		}
		OFLEODEPHHB = MHGMCHFCNEC;
		JGBFHAOIFEP = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OFLEODEPHHB.JCBIJCJMMHJ);
		if (OFLEODEPHHB.ADDDNOBGJDJ != 0)
		{
			CANBOOGKKIK = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OFLEODEPHHB.ADDDNOBGJDJ);
		}
		GBFDGLCHEBG = JFDBEBMJNEE;
		MLAAFEGNPAE = LBMGENDDBAI;
		NCCHFJFALNM = Singleton<MGAKAMGODCN>.Instance.GGIPCNNLFNO(OFLEODEPHHB.IHCHOJFOAAJ);
		LJJEHJGFKMC = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(OFLEODEPHHB.FNFIJGALEAC);
		EDAEKBMDGFP = JNKCNECHLIA();
		GAKMKHJALPG();
		HIDInputBindPage component = IIOABMACGMK.transform.GetComponent<HIDInputBindPage>();
		if (component != null)
		{
			component.OnSelectAction = (HIDInputBindPage o) =>
			{
				CS_0024_003C_003E8__locals4.ps5GotoHintContainerRedPoint?.EJIOKCJNFOL(CS_0024_003C_003E8__locals4._003C_003E4__this.HCCCMKBBEIF.gameObject.activeInHierarchy);
			};
		}
	}

	public MFNFLIEADHP FAMEJGDGGNP()
	{
		return LJJEHJGFKMC;
	}

	public KCGABDGICPG IJJPLJFIKJF()
	{
		return OFLEODEPHHB;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	[CompilerGenerated]
	private void CHEHOIPIOAB(GameObject BPHHALPPCME)
	{
		FKEBLFPNGDJ();
	}
}
