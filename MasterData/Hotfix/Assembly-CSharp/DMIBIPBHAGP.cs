using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class DMIBIPBHAGP : LDLCHBMNCCJ
{
	[CompilerGenerated]
	private sealed class PJKIDHCEGID
	{
		public Action onStop;

		public DMIBIPBHAGP _003C_003E4__this;

		public PlayableDirector playableDirector;

		public PJKIDHCEGID()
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

		internal void HGIBPLGPEBF()
		{
			onStop?.Invoke();
		}

		internal void ODDAAHJBIFO(object o)
		{
			_003C_003E4__this.LKDBJCJMCFL(playableDirector);
		}
	}

	public const string PBNPKEOOCGD = "AirdropStepOneCamera";

	public const JFMFIBLOPCJ IILCGMFAJLO = JFMFIBLOPCJ.Airdrop1Step;

	public const string OOPFGGJHKNL = "AirdropStepTwoCamera";

	public const JFMFIBLOPCJ LPLKELBCAAE = JFMFIBLOPCJ.Airdrop2Step;

	private bool FLAMEJAMMIM;

	private bool BLLPDFMJBPJ;

	private bool FCCCIOIABLK = true;

	private const string CLIJJJNNOID = "Assets/ArtsResource/DarkSpace/Timeline/Airdrop01/Animations/dz_event_air_drop_01.prefab";

	private GameObject MBNAFONINBD;

	private PlayableDirector JHMPHNCECIA;

	private const string FJMPJCJLKON = "Assets/ArtsResource/DarkSpace/Timeline/Airdrop01/Animations/dz_event_air_drop_02.prefab";

	private GameObject PAGEODLGFMG;

	private PlayableDirector CBNJJLBHAPL;

	private const string MGLLNPFANBH = "Combat/SkipCanvas.prefab";

	private GameObject OLIMLGDGKGN;

	private SkipShowCtrl AHAFAOONJKO;

	private bool NACGCADPMFE = true;

	private bool HBOFHJHCFDE;

	private bool IBDECCHKJKM;

	private Action GGIKGIOHNJH;

	private Action LEIGMIBJIPM;

	private AJKNCHEJGEA FEMCBCDBLMH;

	private bool FAOEDBGPLBF;

	[CompilerGenerated]
	private void IDHAPPPNNEI(object BPHHALPPCME)
	{
		LoggerHelper.Info("[B_LOG] 暗区 空投展示结束");
		DMAIBPDOCDD.LHPMBLEIAIJ.EMOMMGJJGHF(AMKFHCNBOGD.AirdropExitTwoStep);
		Singleton<MessageSystemEx>.Instance.SendMessage(74u, true);
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
		Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, true, PJEPAAIAIOC.IEJKCDBPJPD.AirDrop);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.AirDrop);
		LEIGMIBJIPM?.Invoke();
		LEIGMIBJIPM = null;
		CBNJJLBHAPL.stopped -= LKDBJCJMCFL;
	}

	private bool NIJNLMJMIEH(string LJOKKHADJFE, ref GameObject ACPPLJJCKEM, ref PlayableDirector LLLJMLGGJKM)
	{
		ACPPLJJCKEM = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LJOKKHADJFE);
		if (ACPPLJJCKEM == null)
		{
			Debug.LogError("加载不到空投Timeline，path: " + LJOKKHADJFE);
			return false;
		}
		ACPPLJJCKEM.transform.SetParent(DarkGameRoot.Ins.OtherRoot.transform);
		ACPPLJJCKEM.SetActive(value: false);
		LLLJMLGGJKM = ACPPLJJCKEM.GetComponentInChildren<PlayableDirector>();
		if (LLLJMLGGJKM == null)
		{
			Debug.LogError("空投Timeline查找不到PlayableDirector，path: " + LJOKKHADJFE);
			return false;
		}
		if (LLLJMLGGJKM.playableAsset == null)
		{
			Debug.LogError("空投Timeline PlayableDirector 查找不到playableAsset，path: " + LJOKKHADJFE + " ");
			return false;
		}
		LoggerHelper.Info("[B_LOG] 暗区 空投资源加载成功: " + LJOKKHADJFE + " ");
		return true;
	}

	private void OGJNBPDJMBH(GameObject ACPPLJJCKEM, string LOFOELMBDBM)
	{
		if (!(ACPPLJJCKEM == null))
		{
			CinemachineVirtualCamera componentInChildren = ACPPLJJCKEM.GetComponentInChildren<CinemachineVirtualCamera>();
			if (!(componentInChildren == null))
			{
				componentInChildren.gameObject.name = LOFOELMBDBM;
			}
		}
	}

	private void IHGGNGLMKME()
	{
		DMAIBPDOCDD.LHPMBLEIAIJ.FCEGFNAPGHC(AMKFHCNBOGD.AirdropOneStep2TwoStep);
		LoggerHelper.Info("[B_LOG] 暗区 空投展示 OnTwoStepStart");
		AHAFAOONJKO.UseSkip = HBOFHJHCFDE;
		PAGEODLGFMG.SetActive(value: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			GGIKGIOHNJH?.Invoke();
			GGIKGIOHNJH = null;
		});
	}

	private void NMJNDMCJPCA()
	{
		DMAIBPDOCDD.LHPMBLEIAIJ.EMOMMGJJGHF(AMKFHCNBOGD.AirdropOneStep2TwoStep);
		DMAIBPDOCDD.LHPMBLEIAIJ.FCEGFNAPGHC(AMKFHCNBOGD.AirdropExitTwoStep);
		LoggerHelper.Info("[B_LOG] 暗区 空投展示 OnTwoStepEnd");
		AHAFAOONJKO.onSkip = null;
		PAGEODLGFMG.SetActive(value: false);
		AHAFAOONJKO.gameObject.SetActive(value: false);
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: false, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenCamera);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			LoggerHelper.Info("[B_LOG] 暗区 空投展示结束");
			DMAIBPDOCDD.LHPMBLEIAIJ.EMOMMGJJGHF(AMKFHCNBOGD.AirdropExitTwoStep);
			Singleton<MessageSystemEx>.Instance.SendMessage(74u, true);
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
			Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, true, PJEPAAIAIOC.IEJKCDBPJPD.AirDrop);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.AirDrop);
			LEIGMIBJIPM?.Invoke();
			LEIGMIBJIPM = null;
			CBNJJLBHAPL.stopped -= LKDBJCJMCFL;
		});
	}

	[CompilerGenerated]
	private void JPNABAMKJOK(object BPHHALPPCME)
	{
		GGIKGIOHNJH?.Invoke();
		GGIKGIOHNJH = null;
	}

	public override void AJADEGGCNOK()
	{
	}

	private void GKNBKBMDHEC(PlayableDirector GJLMNAGABCP, Action GIINMGPHJHD = null, Action KCBLHDCPMJG = null, bool OIDKCNNNIPI = false)
	{
		PJKIDHCEGID CS_0024_003C_003E8__locals9 = new PJKIDHCEGID();
		CS_0024_003C_003E8__locals9.onStop = KCBLHDCPMJG;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.playableDirector = GJLMNAGABCP;
		if (FAOEDBGPLBF)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[B_LOG] 暗区 airDrop已经播放 未结束再次播放");
			return;
		}
		FAOEDBGPLBF = true;
		GIINMGPHJHD?.Invoke();
		CS_0024_003C_003E8__locals9.playableDirector.Play();
		if (OIDKCNNNIPI)
		{
			AHAFAOONJKO.onSkip = () =>
			{
				CS_0024_003C_003E8__locals9.onStop?.Invoke();
			};
		}
		CS_0024_003C_003E8__locals9.playableDirector.stopped += LKDBJCJMCFL;
		float num = 2f;
		FEMCBCDBLMH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL((float)CS_0024_003C_003E8__locals9.playableDirector.duration + num, (object o) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.LKDBJCJMCFL(CS_0024_003C_003E8__locals9.playableDirector);
		});
	}

	public override void PEFEECLIDJG()
	{
	}

	private void LKDBJCJMCFL(PlayableDirector GJLMNAGABCP)
	{
		if (!FAOEDBGPLBF)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[B_LOG] 暗区 Boss未播放 直接结束");
			return;
		}
		FAOEDBGPLBF = false;
		if (GJLMNAGABCP == JHMPHNCECIA)
		{
			LoggerHelper.Info("[B_LOG] 暗区 空投展示 OnStopTimeline 1");
			HNBLCMBMCDD();
		}
		else if (GJLMNAGABCP == CBNJJLBHAPL)
		{
			LoggerHelper.Info("[B_LOG] 暗区 空投展示 OnStopTimeline 2");
			NMJNDMCJPCA();
		}
		FEMCBCDBLMH.OFCHJEBIIKP();
	}

	public void PADJHECFOCO(Vector3 HIBJHKBGELE, Action GGIKGIOHNJH, Action LEIGMIBJIPM)
	{
		if (!FLAMEJAMMIM)
		{
			JNEIBKGFGOC();
		}
		if (!IBDECCHKJKM || (!BLLPDFMJBPJ && !FCCCIOIABLK))
		{
			GGIKGIOHNJH?.Invoke();
			LEIGMIBJIPM?.Invoke();
			return;
		}
		this.GGIKGIOHNJH = GGIKGIOHNJH;
		this.LEIGMIBJIPM = LEIGMIBJIPM;
		LoggerHelper.Info("[B_LOG] 暗区 空投展示 OnOneStepStart");
		Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, false, CPNPJMDIHLD.AirDrop);
		Singleton<MessageSystemEx>.Instance.SendMessage(74u, false);
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
		Singleton<MessageSystemEx>.Instance.SendMessage(1110023u, false, PJEPAAIAIOC.IEJKCDBPJPD.AirDrop);
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: true, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenCamera);
		if (BLLPDFMJBPJ)
		{
			MBNAFONINBD.transform.position = HIBJHKBGELE;
			PAGEODLGFMG.transform.position = HIBJHKBGELE;
			GKNBKBMDHEC(JHMPHNCECIA, APCBNFALFBG, HNBLCMBMCDD, NACGCADPMFE);
		}
		else if (FCCCIOIABLK)
		{
			PAGEODLGFMG.transform.position = HIBJHKBGELE;
			GKNBKBMDHEC(CBNJJLBHAPL, IHGGNGLMKME, NMJNDMCJPCA, HBOFHJHCFDE);
		}
	}

	public override void BGEOHDGJPOC()
	{
		if (MBNAFONINBD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MBNAFONINBD);
			MBNAFONINBD = null;
		}
		if (PAGEODLGFMG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PAGEODLGFMG);
			PAGEODLGFMG = null;
		}
		if (OLIMLGDGKGN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OLIMLGDGKGN);
			OLIMLGDGKGN = null;
		}
	}

	private void APCBNFALFBG()
	{
		DMAIBPDOCDD.LHPMBLEIAIJ.FCEGFNAPGHC(AMKFHCNBOGD.AirdropEnterOneStep);
		AHAFAOONJKO.UseSkip = NACGCADPMFE;
		MBNAFONINBD.SetActive(value: true);
		AHAFAOONJKO.gameObject.SetActive(value: true);
	}

	private void HNBLCMBMCDD()
	{
		DMAIBPDOCDD.LHPMBLEIAIJ.EMOMMGJJGHF(AMKFHCNBOGD.AirdropEnterOneStep);
		LoggerHelper.Info("[B_LOG] 暗区 空投展示 OnOneStepEnd");
		AHAFAOONJKO.onSkip = null;
		MBNAFONINBD.SetActive(value: false);
		JHMPHNCECIA.stopped -= LKDBJCJMCFL;
		GKNBKBMDHEC(CBNJJLBHAPL, IHGGNGLMKME, NMJNDMCJPCA, HBOFHJHCFDE);
	}

	private void JNEIBKGFGOC()
	{
		FLAMEJAMMIM = true;
		bool flag = true;
		if (BLLPDFMJBPJ)
		{
			flag = NIJNLMJMIEH("Assets/ArtsResource/DarkSpace/Timeline/Airdrop01/Animations/dz_event_air_drop_01.prefab", ref MBNAFONINBD, ref JHMPHNCECIA);
			OGJNBPDJMBH(MBNAFONINBD, "AirdropStepOneCamera");
		}
		bool flag2 = true;
		if (FCCCIOIABLK)
		{
			flag2 = NIJNLMJMIEH("Assets/ArtsResource/DarkSpace/Timeline/Airdrop01/Animations/dz_event_air_drop_02.prefab", ref PAGEODLGFMG, ref CBNJJLBHAPL);
			OGJNBPDJMBH(PAGEODLGFMG, "AirdropStepTwoCamera");
		}
		OLIMLGDGKGN = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/SkipCanvas.prefab");
		OLIMLGDGKGN.transform.SetParent(DarkGameRoot.Ins.OtherRoot.transform);
		AHAFAOONJKO = OLIMLGDGKGN.GetComponent<SkipShowCtrl>();
		Text component = AHAFAOONJKO.mTips.GetComponent<Text>();
		if (component != null)
		{
			component.text = "";
		}
		AHAFAOONJKO.gameObject.SetActive(value: false);
		IBDECCHKJKM = flag & flag2;
	}
}
