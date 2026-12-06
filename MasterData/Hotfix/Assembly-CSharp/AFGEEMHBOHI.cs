using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using Lobby.World;
using Lobby.World.Interact;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AFGEEMHBOHI
{
	private Action NLLCAOINJIC;

	private JLAOALIBKFD CJALJGNKLDE;

	[CompilerGenerated]
	private JJMMCMGCCEC LOEHKMJIOOE__BackingField;

	[CompilerGenerated]
	private DNHECEOMGGL EPCCAKHMLLK__BackingField;

	private string JBJPBFDDCON;

	private string LLOCEILGPIE;

	[CompilerGenerated]
	private RectTransform KDJCIMONPGD__BackingField;

	[CompilerGenerated]
	private Canvas LFMHILLBLEO__BackingField;

	private bool LFMJHCBMIHE;

	private LNMAFCEEAKK JGLDNCBICLO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton IDOACKAACNL;

	private Image GCLAMIDCKEG;

	private PCKeyComponent ANMELCDJGFE;

	private Animator IIELBLPBLKC;

	private RectTransform FADLIAOMDFA;

	private LayoutElement IABPPLMFJLO;

	private RectTransform JCECEBIMFML;

	private RectTransform JIAIGCJAHPF;

	public GameObject LLJMDMEOLKJ => IIOABMACGMK.gameObject;

	public JJMMCMGCCEC PMGHOCCIKBP
	{
		[CompilerGenerated]
		get
		{
			return LOEHKMJIOOE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOEHKMJIOOE__BackingField = value;
		}
	}

	public DNHECEOMGGL NOICALNOFOD
	{
		[CompilerGenerated]
		get
		{
			return EPCCAKHMLLK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EPCCAKHMLLK__BackingField = value;
		}
	}

	public RectTransform KNOKHKJDIBA
	{
		[CompilerGenerated]
		get
		{
			return KDJCIMONPGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDJCIMONPGD__BackingField = value;
		}
	}

	public Canvas JAOOCHFJHGJ
	{
		[CompilerGenerated]
		get
		{
			return LFMHILLBLEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LFMHILLBLEO__BackingField = value;
		}
	}

	private void OLDAADHEJEM()
	{
		FADLIAOMDFA.KJKHOEOBEPE(LFMJHCBMIHE);
		if (LFMJHCBMIHE)
		{
			LIEKPAHHIBL(LNMAFCEEAKK.None);
		}
		else
		{
			LIEKPAHHIBL(JGLDNCBICLO);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		LLOCEILGPIE = (IDJOLHPECMD ? "FadeIn" : "FadeOut");
		if (LLJMDMEOLKJ.activeInHierarchy)
		{
			if (!string.IsNullOrEmpty(JBJPBFDDCON))
			{
				IIELBLPBLKC.ResetTrigger(JBJPBFDDCON);
			}
			IIELBLPBLKC.Rebind();
			IIELBLPBLKC.Update(0f);
		}
		IIELBLPBLKC.SetTrigger(LLOCEILGPIE);
		JBJPBFDDCON = LLOCEILGPIE;
		if (IDJOLHPECMD)
		{
			IBLJMNJEKBL();
			IIELBLPBLKC.keepAnimatorControllerStateOnDisable = true;
		}
		else
		{
			IIELBLPBLKC.keepAnimatorControllerStateOnDisable = false;
		}
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void FFOEJLKDJPD(bool JMIBAFKJDJF)
	{
		FADLIAOMDFA.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void EJAECFLOJOO(bool IDJOLHPECMD)
	{
		bool flag = IDJOLHPECMD && GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		if (LLJMDMEOLKJ.activeInHierarchy)
		{
			if (flag)
			{
				IIELBLPBLKC.Play("Highlighted", 1, 0f);
			}
			else
			{
				IIELBLPBLKC.Play("Normal", 1, 0f);
			}
		}
	}

	public void PKBKGFGNFBL(JJMMCMGCCEC EPJAHAECLPO, DNHECEOMGGL HJELMPHBDJA)
	{
		PMGHOCCIKBP = EPJAHAECLPO;
		NOICALNOFOD = HJELMPHBDJA;
		NLLCAOINJIC = EPJAHAECLPO.LFOBCGNGCPB;
		DCLHIBHKHKB.text = EPJAHAECLPO.JCKKEMPFJOB;
		GCLAMIDCKEG.KJKHOEOBEPE(EPJAHAECLPO.CMDEJGAGEPA != null);
		GCLAMIDCKEG.sprite = EPJAHAECLPO.CMDEJGAGEPA;
		JGLDNCBICLO = EPJAHAECLPO.BCMCPCKOOIF;
		EJAECFLOJOO(GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC);
		IBLJMNJEKBL();
		OLDAADHEJEM();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IDOACKAACNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Interactive");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ANMELCDJGFE = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKey");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		IABPPLMFJLO = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayout_Root");
		JCECEBIMFML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointNew");
		JIAIGCJAHPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeeklyStoreOpen");
	}

	private async void PEHHDOGFFPB(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			IIELBLPBLKC.Play("Highlighted", 1, 0f);
		}
		bool flag = false;
		if (PMGHOCCIKBP.LMCIGHJDKFN != null)
		{
			uint num = PMGHOCCIKBP.LMCIGHJDKFN.IJGFCLHOGPL();
			if (num != 0)
			{
				AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(PMGHOCCIKBP.LPKHEECLCMA);
				if (dataById != null && dataById.CANHKNLCNNC)
				{
					flag = true;
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnClickLobbyInteraction, null, new DIIPMHFOPOD
			{
				HGDCIDANMCL = PMGHOCCIKBP.LMCIGHJDKFN.ECPJNEDJIEA(),
				LPKHEECLCMA = PMGHOCCIKBP.LPKHEECLCMA
			});
			uint lAIEICGEBEP = 0u;
			uint iEFEGJGGKMH = 0u;
			uint num2 = PMGHOCCIKBP.LPKHEECLCMA;
			if (num != 0)
			{
				lAIEICGEBEP = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(num)?.PMCABJDFNDH ?? 0;
				iEFEGJGGKMH = num;
			}
			if (PMGHOCCIKBP.LMCIGHJDKFN is PNHHNAFLGMA)
			{
				iEFEGJGGKMH = (PMGHOCCIKBP.LMCIGHJDKFN as PNHHNAFLGMA).LDIAODDCMCN();
				if (num2 == 0)
				{
					num2 = 201u;
				}
			}
			else if (PMGHOCCIKBP.LMCIGHJDKFN is LimitedInteractBinding limitedInteractBinding && limitedInteractBinding != null)
			{
				num2 = limitedInteractBinding._interactType;
			}
			AONLBGDKEDP content = new AONLBGDKEDP
			{
				DKNDMDDOHPM = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL,
				EMPDGEHGJHE = num2,
				LAIEICGEBEP = lAIEICGEBEP,
				IEFEGJGGKMH = iEFEGJGGKMH,
				BAOEPAKCDLP = Singleton<AccountNetCmdHandler>.Instance.GetLevel()
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyInteractLog, null, content);
		}
		if (flag)
		{
			if (PMGHOCCIKBP.LMCIGHJDKFN is KJGJGHBOIJM)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: true);
			}
			if (PMGHOCCIKBP.LMCIGHJDKFN is BHLAJGBDHAA)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: true);
			}
			NOICALNOFOD.MKOOGANJHHG(null);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC().JCAGGFOAOOJ(HKAOFIKCLIO.Interaction);
			AJKNCHEJGEA _time = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(5f, (object o) =>
			{
				if (!ModelAnimEvent.ClipEvent)
				{
					ModelAnimEvent.ClipEvent = true;
				}
			});
			await UniTask.WaitUntil(() => ModelAnimEvent.ClipEvent);
			_time.OFCHJEBIIKP();
			ModelAnimEvent.ClipEvent = false;
			NOICALNOFOD.NOHOLNGGCOI(null);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.NAPGBCPLJIK(DOPNDNCHIAB: true);
			NLLCAOINJIC?.Invoke();
			CPCHHGOFGPK.HLOBHDPCLOL();
		}
		else
		{
			NLLCAOINJIC?.Invoke();
			CPCHHGOFGPK.HLOBHDPCLOL();
		}
	}

	public AFGEEMHBOHI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IDOACKAACNL).onClick = PEHHDOGFFPB;
		IDOACKAACNL.forbidRedundantClick = true;
		CJALJGNKLDE = new JLAOALIBKFD(ANMELCDJGFE.GPJCOMGOKNB().transform);
		GJGDAIOCALL("F");
		KNOKHKJDIBA = IIOABMACGMK.GetComponent<RectTransform>();
	}

	public void LIEKPAHHIBL(LNMAFCEEAKK JGLDNCBICLO)
	{
		switch (JGLDNCBICLO)
		{
		case LNMAFCEEAKK.None:
			JCECEBIMFML.KJKHOEOBEPE(JLDANEKNAAH: false);
			JIAIGCJAHPF.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case LNMAFCEEAKK.NewRedPoint:
			JCECEBIMFML.KJKHOEOBEPE(JLDANEKNAAH: true);
			JIAIGCJAHPF.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case LNMAFCEEAKK.NormalRedPoint:
			JCECEBIMFML.KJKHOEOBEPE(JLDANEKNAAH: false);
			JIAIGCJAHPF.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case LNMAFCEEAKK.WeeklyStoreOpen:
			JIAIGCJAHPF.KJKHOEOBEPE(JLDANEKNAAH: true);
			JCECEBIMFML.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	public void KMMMBKCFGJH()
	{
		PEHHDOGFFPB(null);
	}

	public void IBLJMNJEKBL()
	{
		LFMJHCBMIHE = false;
		if (PMGHOCCIKBP.LMCIGHJDKFN != null && PMGHOCCIKBP.LMCIGHJDKFN is KODADNOCELN && Singleton<BNBBMLJDNKF>.Instance.CCODOBPMPIB(PMGHOCCIKBP.LPKHEECLCMA) && Singleton<BNBBMLJDNKF>.Instance.MPHKEOJLJEJ())
		{
			LFMJHCBMIHE = true;
		}
		OLDAADHEJEM();
	}

	private void MFLPFJFFFOA()
	{
		AnimatorControllerParameter[] parameters = IIELBLPBLKC.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger)
			{
				IIELBLPBLKC.ResetTrigger(animatorControllerParameter.name);
			}
		}
	}

	private void GJGDAIOCALL(string HNCGEPLPLLA)
	{
		CJALJGNKLDE?.MHCBHMHCEJC(HNCGEPLPLLA);
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		EJAECFLOJOO(JGOFOKFGDKI);
	}
}
