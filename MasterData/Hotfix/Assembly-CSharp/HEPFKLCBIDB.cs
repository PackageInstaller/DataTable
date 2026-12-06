using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

public class HEPFKLCBIDB : IMHOCDOPHBO
{
	private struct NEMOCNHOONP(PlayableDirector DGHDEHALJAN, float PJPHIKMGLDE, float DHGAGKPNNEI)
	{
		public PlayableDirector DGHDEHALJAN = DGHDEHALJAN;

		public float PJPHIKMGLDE = PJPHIKMGLDE;

		public float DHGAGKPNNEI = DHGAGKPNNEI;
	}

	public enum IMLEBFEAGAJ
	{
		GM = 1,
		Manual,
		Replay,
		UpgradeDirectly
	}

	[CompilerGenerated]
	private sealed class LBPCBJEKBJD
	{
		public HEPFKLCBIDB _003C_003E4__this;

		public PlayableDirector preDirector;

		public LBPCBJEKBJD()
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

		internal void EHLBPDMCPGH(object o)
		{
			_003C_003E4__this.FHMHNCKJEFH(preDirector);
		}
	}

	[CompilerGenerated]
	private sealed class HPNLGMFCNJB
	{
		public bool isSkip;

		public HEPFKLCBIDB _003C_003E4__this;

		public Action<object> _003C_003E9__1;

		public Action<object> _003C_003E9__2;

		internal void IGMLCIBBLIJ(object o)
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lounge);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.5f, () =>
			{
				Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = false;
				GEPAPMGJOHF gEPAPMGJOHF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GEPAPMGJOHF>(LODPNJFOIBN.UIDormGiftPanel);
				if (gEPAPMGJOHF != null)
				{
					gEPAPMGJOHF.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				gEPAPMGJOHF?.FCHGPGONDMM(KGLHBNLBMMA: true);
				gEPAPMGJOHF?.AMGACCNMNKK();
			});
			Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(_003C_003E4__this.IMHJBDDPHGM);
		}

		internal void NDDFOPBIKGL(object o)
		{
			AHBNJLPOPOA aHBNJLPOPOA = Singleton<CBKFICBBIIB>.Instance.INLGGIDPBDK((uint)_003C_003E4__this.BHADJBBLBDL.BJHIGAPDGBP, LKPKEOCIFAI.EKOLJCJLCJM.DJIFCOKGHPN);
			if (aHBNJLPOPOA == null)
			{
				_003C_003E4__this.BJIKMLMKGFF(null, GODGGLGHBJI: false);
			}
			else
			{
				KECMOMBLHJL.CJCFMJDCPML(aHBNJLPOPOA.BJHIGAPDGBP, _003C_003E4__this.BJIKMLMKGFF, CELMLDNPNDJ: true, FJHIADICLKM: true, MIJOBIEIBDJ: true, DGMBOBINGML: false, _003C_003E4__this.LIFLABKHNNH);
			}
			Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(_003C_003E4__this.IMHJBDDPHGM);
		}

		internal void EAKEIKGMOBB()
		{
			if (isSkip)
			{
				if (_003C_003E4__this.CJIKIHPLHFM)
				{
					return;
				}
				_003C_003E4__this.CJIKIHPLHFM = true;
				foreach (AJKNCHEJGEA item in _003C_003E4__this.OIBJLFHEGCJ)
				{
					item?.OFCHJEBIIKP();
				}
				_003C_003E4__this.OIBJLFHEGCJ.Clear();
				if (_003C_003E4__this.PGKBFEDIIGO != null)
				{
					_003C_003E4__this.PGKBFEDIIGO.OFCHJEBIIKP();
				}
				_003C_003E4__this.PGKBFEDIIGO = null;
				_003C_003E4__this.OGKIGKPOCPM?.Stop();
				_003C_003E4__this.FJBCECEEKAL?.Stop();
			}
			if (_003C_003E4__this.JIGDHGHKBBO == IMLEBFEAGAJ.UpgradeDirectly)
			{
				_003C_003E4__this.OIBJLFHEGCJ.Add(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object o) =>
				{
					Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lounge);
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.5f, () =>
					{
						Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = false;
						GEPAPMGJOHF gEPAPMGJOHF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GEPAPMGJOHF>(LODPNJFOIBN.UIDormGiftPanel);
						if (gEPAPMGJOHF != null)
						{
							gEPAPMGJOHF.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
						}
						gEPAPMGJOHF?.FCHGPGONDMM(KGLHBNLBMMA: true);
						gEPAPMGJOHF?.AMGACCNMNKK();
					});
					Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(_003C_003E4__this.IMHJBDDPHGM);
				}));
				return;
			}
			_003C_003E4__this.OIBJLFHEGCJ.Add(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				AHBNJLPOPOA aHBNJLPOPOA = Singleton<CBKFICBBIIB>.Instance.INLGGIDPBDK((uint)_003C_003E4__this.BHADJBBLBDL.BJHIGAPDGBP, LKPKEOCIFAI.EKOLJCJLCJM.DJIFCOKGHPN);
				if (aHBNJLPOPOA == null)
				{
					_003C_003E4__this.BJIKMLMKGFF(null, GODGGLGHBJI: false);
				}
				else
				{
					KECMOMBLHJL.CJCFMJDCPML(aHBNJLPOPOA.BJHIGAPDGBP, _003C_003E4__this.BJIKMLMKGFF, CELMLDNPNDJ: true, FJHIADICLKM: true, MIJOBIEIBDJ: true, DGMBOBINGML: false, _003C_003E4__this.LIFLABKHNNH);
				}
				Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(_003C_003E4__this.IMHJBDDPHGM);
			}));
		}

		public HPNLGMFCNJB()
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
	}

	private float JIMHANCGIKI;

	private GameObject IGOEJAINEIP;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private bool KJDBOGNHEKE;

	private bool DKBOOGPPDCO;

	private bool GOHCKDHHBKC;

	private bool CJIKIHPLHFM;

	private string FPFCOOPCMAB;

	private EOICOPLMKAL BHADJBBLBDL;

	private PCODPEIDJAH LFKMKHDANDG;

	private HBNAENDIDKG ELJKFODJLCM;

	private Scene JCGLEBCKMLN;

	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	private GameObject CBIJLPLOAFN;

	private Transform GNCELBFLEIB;

	private Transform HNKGNLJKMKH;

	private Transform NBLAKPJPJKF;

	private Transform LIFAJBILHBA;

	private Transform NEFELDINHID;

	private GameObject MKNEBOECPAG;

	private GameObject LKIBLGCHIHI;

	private PlayableDirector FDEBHIMHHEI;

	private PlayableDirector NLFEMBLAJBA;

	private PlayableDirector GJEBOMHNILP;

	private PlayableDirector BPIAHEHKKIJ;

	private PlayableDirector IFGBEMEDEHL;

	private PlayableDirector OGKIGKPOCPM;

	private PlayableDirector FJBCECEEKAL;

	private PlayableDirector CBFBKAKNKML;

	private uint IPJHHFLNPOC;

	private const uint CMDKHPHHAGJ = 7u;

	private bool PJCPPBEKILA = true;

	private bool AGLPNJFDGHB;

	[CompilerGenerated]
	private SerializedLightProbes JCBBLDAGNGL__BackingField;

	private bool FGHMKLGGIEC;

	private List<AJKNCHEJGEA> OIBJLFHEGCJ = new List<AJKNCHEJGEA>();

	private List<string> JKHPDNDHEME = new List<string> { "TololoSSR01" };

	private List<string> NAANBGIJHEH = new List<string> { "Camera", "Animation Track", "Animation Track (1)", "Animation Track (2)" };

	private List<string> LPNLDFOCPCP = new List<string> { "Character" };

	private List<string> OJEEKNBNAAF = new List<string> { "Camera", "MechanicalArm/c_Injector", "MechanicalArm/c_MechanicalArm_a", "MechanicalArm/c_MechanicalArm_b", "MechanicalArm/c_MechanicalArm_c", "MechanicalArm/c_Metalring", "MechanicalArm (1)", "MechanicalArm (2)", "main_light" };

	private List<string> OMPFICMHMAG = new List<string> { "MechanicalArm/Prop" };

	private readonly List<string> OJNGBANAGLG = new List<string> { "VFX_Blue_Pledge", "VFX_Gold_Pledge" };

	private readonly Dictionary<string, GameObject> ECGIFNEACDO = new Dictionary<string, GameObject>();

	private IMLEBFEAGAJ JIGDHGHKBBO = IMLEBFEAGAJ.Manual;

	private AJKNCHEJGEA PGKBFEDIIGO;

	private float LPBCFPLBDOB;

	private const float OAKOJAGHJJI = 2f;

	private TimelineClip NLJPGCKIAJK;

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	public SerializedLightProbes MEELODAOFLK
	{
		[CompilerGenerated]
		get
		{
			return JCBBLDAGNGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCBBLDAGNGL__BackingField = value;
		}
	}

	private void KBCJLFKOMOA(PlayableDirector DGHDEHALJAN, bool IGFDKGHPMNP = false)
	{
		HPNLGMFCNJB CS_0024_003C_003E8__locals21 = new HPNLGMFCNJB();
		CS_0024_003C_003E8__locals21.isSkip = IGFDKGHPMNP;
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILoveVowSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
		{
			if (CS_0024_003C_003E8__locals21.isSkip)
			{
				if (CS_0024_003C_003E8__locals21._003C_003E4__this.CJIKIHPLHFM)
				{
					return;
				}
				CS_0024_003C_003E8__locals21._003C_003E4__this.CJIKIHPLHFM = true;
				foreach (AJKNCHEJGEA item in CS_0024_003C_003E8__locals21._003C_003E4__this.OIBJLFHEGCJ)
				{
					item?.OFCHJEBIIKP();
				}
				CS_0024_003C_003E8__locals21._003C_003E4__this.OIBJLFHEGCJ.Clear();
				if (CS_0024_003C_003E8__locals21._003C_003E4__this.PGKBFEDIIGO != null)
				{
					CS_0024_003C_003E8__locals21._003C_003E4__this.PGKBFEDIIGO.OFCHJEBIIKP();
				}
				CS_0024_003C_003E8__locals21._003C_003E4__this.PGKBFEDIIGO = null;
				CS_0024_003C_003E8__locals21._003C_003E4__this.OGKIGKPOCPM?.Stop();
				CS_0024_003C_003E8__locals21._003C_003E4__this.FJBCECEEKAL?.Stop();
			}
			if (CS_0024_003C_003E8__locals21._003C_003E4__this.JIGDHGHKBBO == IMLEBFEAGAJ.UpgradeDirectly)
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.OIBJLFHEGCJ.Add(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object o) =>
				{
					Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lounge);
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.5f, () =>
					{
						Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = false;
						GEPAPMGJOHF gEPAPMGJOHF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GEPAPMGJOHF>(LODPNJFOIBN.UIDormGiftPanel);
						if (gEPAPMGJOHF != null)
						{
							gEPAPMGJOHF.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
						}
						gEPAPMGJOHF?.FCHGPGONDMM(KGLHBNLBMMA: true);
						gEPAPMGJOHF?.AMGACCNMNKK();
					});
					Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(CS_0024_003C_003E8__locals21._003C_003E4__this.IMHJBDDPHGM);
				}));
			}
			else
			{
				CS_0024_003C_003E8__locals21._003C_003E4__this.OIBJLFHEGCJ.Add(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
				{
					AHBNJLPOPOA aHBNJLPOPOA = Singleton<CBKFICBBIIB>.Instance.INLGGIDPBDK((uint)CS_0024_003C_003E8__locals21._003C_003E4__this.BHADJBBLBDL.BJHIGAPDGBP, LKPKEOCIFAI.EKOLJCJLCJM.DJIFCOKGHPN);
					if (aHBNJLPOPOA == null)
					{
						CS_0024_003C_003E8__locals21._003C_003E4__this.BJIKMLMKGFF(null, GODGGLGHBJI: false);
					}
					else
					{
						KECMOMBLHJL.CJCFMJDCPML(aHBNJLPOPOA.BJHIGAPDGBP, CS_0024_003C_003E8__locals21._003C_003E4__this.BJIKMLMKGFF, CELMLDNPNDJ: true, FJHIADICLKM: true, MIJOBIEIBDJ: true, DGMBOBINGML: false, CS_0024_003C_003E8__locals21._003C_003E4__this.LIFLABKHNNH);
					}
					Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(CS_0024_003C_003E8__locals21._003C_003E4__this.IMHJBDDPHGM);
				}));
			}
		});
	}

	private void MACKKAEMHBN(PlayableDirector DGHDEHALJAN)
	{
		KBCJLFKOMOA(DGHDEHALJAN);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!CJIKIHPLHFM && !CBIJLPLOAFN.activeSelf)
		{
			CBIJLPLOAFN.SetActive(value: true);
		}
	}

	private void DIKJPLBJHJB()
	{
		AJGCKIBEJOE();
		if (JIGDHGHKBBO == IMLEBFEAGAJ.UpgradeDirectly)
		{
			IFGBEMEDEHL.Stop();
			OGKIGKPOCPM = IFGBEMEDEHL;
			PKHBAHJEMAF(NEFELDINHID);
			OGKIGKPOCPM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			OGKIGKPOCPM.time = 3.450000047683716;
			OGKIGKPOCPM.Play();
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.5f);
			return;
		}
		FDEBHIMHHEI.Stop();
		OGKIGKPOCPM = FDEBHIMHHEI;
		PKHBAHJEMAF(GNCELBFLEIB);
		OGKIGKPOCPM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		OGKIGKPOCPM.Play();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.5f, () =>
		{
			if (JIGDHGHKBBO == IMLEBFEAGAJ.Replay)
			{
				HHMKGBAGJDD();
			}
		});
	}

	private void BJIKMLMKGFF(Action EKKHGACDHMG, bool GODGGLGHBJI)
	{
		OAOBCBPAKGH oAOBCBPAKGH = new OAOBCBPAKGH((uint)BHADJBBLBDL.BJHIGAPDGBP, FGHMKLGGIEC ? 1u : 0u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoveVowLog, null, oAOBCBPAKGH);
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Lounge);
		if (JIGDHGHKBBO != IMLEBFEAGAJ.Replay)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormVowFinishDialog, new IBKHLINPKHA.MJOMGGFCJKO(JIGDHGHKBBO, HJONFIMEIGH: true));
			return;
		}
		IBKHLINPKHA iBKHLINPKHA = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IBKHLINPKHA>(LODPNJFOIBN.UIDormVowFinishDialog);
		if (iBKHLINPKHA != null)
		{
			iBKHLINPKHA.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormVowFinishDialog, new IBKHLINPKHA.MJOMGGFCJKO(JIGDHGHKBBO, HJONFIMEIGH: true));
		}
	}

	private void FBGAGDPPDPA(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		AnimationClip animationClip = BPNAMLNEDMJ as AnimationClip;
		NEMOCNHOONP nEMOCNHOONP = (NEMOCNHOONP)LCHDHKPOFMB;
		PlayableDirector dGHDEHALJAN = nEMOCNHOONP.DGHDEHALJAN;
		float pJPHIKMGLDE = nEMOCNHOONP.PJPHIKMGLDE;
		float dHGAGKPNNEI = nEMOCNHOONP.DHGAGKPNNEI;
		if (animationClip == null)
		{
			Debug.LogError("找不到对应的动画片段资源！！ path = " + LJOKKHADJFE);
			return;
		}
		foreach (PlayableBinding output in dGHDEHALJAN.playableAsset.outputs)
		{
			if (!(output.sourceObject is AnimationTrack animationTrack) || !output.streamName.Equals("Character"))
			{
				continue;
			}
			dGHDEHALJAN.SetGenericBinding(output.sourceObject, IGOEJAINEIP.GetComponent<Animator>());
			TimelineClip[] array = animationTrack.GetClips().ToArray();
			for (int i = 0; i < array.Count(); i++)
			{
				TimelineClip timelineClip = array[i];
				if (!(timelineClip.asset is AnimationPlayableAsset animationPlayableAsset))
				{
					continue;
				}
				if (dHGAGKPNNEI == 4f)
				{
					if (pJPHIKMGLDE == 2f && timelineClip.displayName.EndsWith("2"))
					{
						animationPlayableAsset.clip = animationClip;
						NLJPGCKIAJK = timelineClip;
						IPJHHFLNPOC++;
					}
					else if (pJPHIKMGLDE == 4f && timelineClip.displayName.EndsWith("4"))
					{
						animationPlayableAsset.clip = animationClip;
						IPJHHFLNPOC++;
					}
				}
				else
				{
					animationPlayableAsset.clip = animationClip;
					IPJHHFLNPOC++;
				}
			}
		}
		if (IPJHHFLNPOC == 7)
		{
			KJDBOGNHEKE = true;
			DKBOOGPPDCO = false;
			OIBJLFHEGCJ.Add(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object BPHHALPPCME) =>
			{
				DIKJPLBJHJB();
			}));
		}
	}

	private void HHMKGBAGJDD()
	{
		BKDNGODFNPK.HMBOBHNDANA lCHDHKPOFMB = new BKDNGODFNPK.HMBOBHNDANA(this);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILoveVowSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	[CompilerGenerated]
	private void MPCMPMANJBF(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			GameObject gameObject = (IGOEJAINEIP = BPNAMLNEDMJ as GameObject);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.SetParent(CBIJLPLOAFN.transform);
			MorphController component = gameObject.transform.GetComponent<MorphController>();
			if (component != null)
			{
				component.enabled = false;
			}
			LODCustomGroup component2 = gameObject.transform.GetComponent<LODCustomGroup>();
			if (component2 != null)
			{
				component2.MLMEEEDKBPA(DEGIKJNDPNE: true);
				component2.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
				component2.FOILKELLMPC(0, EEHMCOEDBDI: true);
			}
			gameObject.SetActive(value: true);
			OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
			DLBKABHGNCA(new NEMOCNHOONP(FDEBHIMHHEI, 2f, 1f));
			DLBKABHGNCA(new NEMOCNHOONP(NLFEMBLAJBA, 2f, 2f));
			DLBKABHGNCA(new NEMOCNHOONP(GJEBOMHNILP, 2f, 2.5f));
			DLBKABHGNCA(new NEMOCNHOONP(IFGBEMEDEHL, 2f, 4f));
			DLBKABHGNCA(new NEMOCNHOONP(IFGBEMEDEHL, 4f, 4f));
		}
	}

	private void HKNJJCNIAIJ(PlayableDirector NIBDODPCLLB)
	{
		LBPCBJEKBJD CS_0024_003C_003E8__locals4 = new LBPCBJEKBJD();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.preDirector = NIBDODPCLLB;
		if (JIGDHGHKBBO != IMLEBFEAGAJ.UpgradeDirectly)
		{
			OIBJLFHEGCJ.Add(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.FHMHNCKJEFH(CS_0024_003C_003E8__locals4.preDirector);
			}));
			if (JIGDHGHKBBO == IMLEBFEAGAJ.Replay)
			{
				EJIBCFBMPJH();
			}
			else
			{
				MNGOOGGGFNE();
			}
		}
	}

	private void PHEOAINJFCK()
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/BarrackModel/Character/" + FPFCOOPCMAB + "/" + FPFCOOPCMAB + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
		{
			if (BPNAMLNEDMJ != null)
			{
				GameObject gameObject = (IGOEJAINEIP = BPNAMLNEDMJ as GameObject);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.SetParent(CBIJLPLOAFN.transform);
				MorphController component = gameObject.transform.GetComponent<MorphController>();
				if (component != null)
				{
					component.enabled = false;
				}
				LODCustomGroup component2 = gameObject.transform.GetComponent<LODCustomGroup>();
				if (component2 != null)
				{
					component2.MLMEEEDKBPA(DEGIKJNDPNE: true);
					component2.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
					component2.FOILKELLMPC(0, EEHMCOEDBDI: true);
				}
				gameObject.SetActive(value: true);
				OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				DLBKABHGNCA(new NEMOCNHOONP(FDEBHIMHHEI, 2f, 1f));
				DLBKABHGNCA(new NEMOCNHOONP(NLFEMBLAJBA, 2f, 2f));
				DLBKABHGNCA(new NEMOCNHOONP(GJEBOMHNILP, 2f, 2.5f));
				DLBKABHGNCA(new NEMOCNHOONP(IFGBEMEDEHL, 2f, 4f));
				DLBKABHGNCA(new NEMOCNHOONP(IFGBEMEDEHL, 4f, 4f));
			}
		});
	}

	private void AJGCKIBEJOE()
	{
		TimelineAsset timelineAsset = IFGBEMEDEHL.playableAsset as TimelineAsset;
		int num = ((JIGDHGHKBBO != IMLEBFEAGAJ.UpgradeDirectly) ? 1 : 0);
		if (ECGIFNEACDO.TryGetValue(OJNGBANAGLG.get_Item(num), out var value))
		{
			value.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (ECGIFNEACDO.TryGetValue(OJNGBANAGLG.get_Item(1 - num), out var value2))
		{
			value2.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (!(timelineAsset != null))
		{
			return;
		}
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			for (int i = 0; i < OJNGBANAGLG.Count; i++)
			{
				if (rootTrack.name == OJNGBANAGLG.get_Item(i))
				{
					rootTrack.muted = num == i;
				}
			}
		}
	}

	public void NGMJEEHJKGB(IMLEBFEAGAJ FIKPPBBGCNG)
	{
		JIGDHGHKBBO = FIKPPBBGCNG;
	}

	[CompilerGenerated]
	private void GAIGMFIONCH(object BPHHALPPCME)
	{
		DIKJPLBJHJB();
	}

	private void DLBKABHGNCA(NEMOCNHOONP EIJHDIJJNPJ)
	{
		Singleton<JIHMNDGPNMF>.Instance.ICPJCIANIHH(FPFCOOPCMAB, EIJHDIJJNPJ.PJPHIKMGLDE, FBGAGDPPDPA, EIJHDIJJNPJ);
	}

	private void PKHBAHJEMAF(Transform OIKHMIGNJPC)
	{
		foreach (Transform item in OIKHMIGNJPC)
		{
			if (JKHPDNDHEME.Contains(item.name))
			{
				item.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	private void LIFLABKHNNH(IONHDDLBOPP.KIDMALPAHNE PAOMBMKHCFF)
	{
		FGHMKLGGIEC = PAOMBMKHCFF.OFMAMAOICIF;
	}

	private void MNGOOGGGFNE()
	{
		HKLNNFFHBEK.NHPNJIKAFEC lCHDHKPOFMB = new HKLNNFFHBEK.NHPNJIKAFEC(this, GJEBOMHNILP);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormVowLoadingDialog, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		if (!NFPCBJLKFBL.Equals(KGLHBNLBMMA))
		{
			NFPCBJLKFBL = KGLHBNLBMMA;
			KFLIDJDIOIC(KGLHBNLBMMA);
		}
	}

	private void FHMHNCKJEFH(PlayableDirector NIBDODPCLLB)
	{
		OGKIGKPOCPM = NLFEMBLAJBA;
		PKHBAHJEMAF(HNKGNLJKMKH);
		OGKIGKPOCPM.gameObject.SetActive(value: true);
		OGKIGKPOCPM.Play();
		NIBDODPCLLB.gameObject.SetActive(value: false);
	}

	private void EJIBCFBMPJH()
	{
		PGKBFEDIIGO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f / 30f, DNDGOFJLFIF, null, -1);
	}

	protected override void MHEEICBDOEE()
	{
		GOHCKDHHBKC = true;
		if (IGOEJAINEIP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IGOEJAINEIP);
			IGOEJAINEIP = null;
		}
		foreach (AJKNCHEJGEA item in OIBJLFHEGCJ)
		{
			item?.OFCHJEBIIKP();
		}
		OIBJLFHEGCJ.Clear();
		if (PGKBFEDIIGO != null)
		{
			PGKBFEDIIGO.OFCHJEBIIKP();
		}
		PGKBFEDIIGO = null;
		FDEBHIMHHEI.Stop();
		NLFEMBLAJBA.Stop();
		GJEBOMHNILP.Stop();
		IFGBEMEDEHL.Stop();
		CJIKIHPLHFM = true;
		DKBOOGPPDCO = false;
		KJDBOGNHEKE = false;
		AGLPNJFDGHB = false;
		FGHMKLGGIEC = false;
		NLJPGCKIAJK = null;
		base.MHEEICBDOEE();
	}

	public void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		MKNEBOECPAG?.SetActive(JLDANEKNAAH);
		LKIBLGCHIHI?.SetActive(JLDANEKNAAH);
		CBIJLPLOAFN?.SetActive(JLDANEKNAAH);
	}

	private void DAONMAFKFDB(Transform OIKHMIGNJPC, PlayableDirector DAGPHLPKLAC)
	{
		foreach (Transform item in OIKHMIGNJPC)
		{
			if (JKHPDNDHEME.Contains(item.name))
			{
				item.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		foreach (PlayableBinding output in DAGPHLPKLAC.playableAsset.outputs)
		{
			if (output.sourceObject is AnimationTrack animationTrack)
			{
				animationTrack.muted = false;
			}
		}
	}

	private void DNDGOFJLFIF(object BPNAMLNEDMJ)
	{
		if (OGKIGKPOCPM == NLFEMBLAJBA && NLFEMBLAJBA.state == PlayState.Playing)
		{
			float num = 1f / 60f;
			LPBCFPLBDOB += num;
			EHHMHAEIKBK(LPBCFPLBDOB);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		DKBOOGPPDCO = true;
		KJDBOGNHEKE = false;
		CJIKIHPLHFM = false;
		GOHCKDHHBKC = false;
		AGLPNJFDGHB = false;
	}

	public void EHHMHAEIKBK(float IMBDBDFDNLH)
	{
		if (PJCPPBEKILA)
		{
			if (NLFEMBLAJBA?.playableAsset != null)
			{
				foreach (PlayableBinding output in NLFEMBLAJBA.playableAsset.outputs)
				{
					if (output.sourceObject is AnimationTrack animationTrack && NAANBGIJHEH.Contains(output.streamName))
					{
						animationTrack.muted = true;
					}
				}
			}
			foreach (string item in OJEEKNBNAAF)
			{
				Transform transform = HNKGNLJKMKH.transform.Find(item);
				if ((object)transform != null)
				{
					transform.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
			if (GJEBOMHNILP?.playableAsset != null)
			{
				foreach (PlayableBinding output2 in GJEBOMHNILP.playableAsset.outputs)
				{
					if (output2.sourceObject is AnimationTrack animationTrack2 && LPNLDFOCPCP.Contains(output2.streamName))
					{
						animationTrack2.muted = true;
					}
				}
			}
			PKHBAHJEMAF(NBLAKPJPJKF);
			FJBCECEEKAL.gameObject.SetActive(value: true);
			FJBCECEEKAL.Play();
		}
		PJCPPBEKILA = false;
		FJBCECEEKAL.extrapolationMode = DirectorWrapMode.Hold;
		FJBCECEEKAL.playableGraph.GetRootPlayable(0).SetSpeed(0.0);
		if (IMBDBDFDNLH >= 1f)
		{
			FJBCECEEKAL.time = FJBCECEEKAL.duration;
		}
		else
		{
			FJBCECEEKAL.time = (double)IMBDBDFDNLH * FJBCECEEKAL.duration;
		}
		foreach (string item2 in OMPFICMHMAG)
		{
			Transform transform2 = HNKGNLJKMKH.transform.Find(item2);
			if ((object)transform2 != null)
			{
				transform2.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		if (IMBDBDFDNLH <= 0.1f)
		{
			foreach (string item3 in OMPFICMHMAG)
			{
				Transform transform3 = HNKGNLJKMKH.transform.Find(item3);
				if ((object)transform3 != null)
				{
					transform3.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		}
		if (IMBDBDFDNLH >= 1f && !AGLPNJFDGHB)
		{
			AGLPNJFDGHB = true;
			if (PGKBFEDIIGO != null)
			{
				PGKBFEDIIGO.OFCHJEBIIKP();
			}
			PGKBFEDIIGO = null;
			Singleton<MessageSystemEx>.Instance.SendMessage(1972u, null);
			NLJPGCKIAJK.clipIn = NLFEMBLAJBA.time;
			IFGBEMEDEHL.gameObject.SetActive(value: true);
			PKHBAHJEMAF(NEFELDINHID);
			IFGBEMEDEHL.Play();
			NLFEMBLAJBA.Stop();
			NLFEMBLAJBA.gameObject.SetActive(value: false);
			FJBCECEEKAL.gameObject.SetActive(value: false);
			OGKIGKPOCPM = IFGBEMEDEHL;
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		FGHMKLGGIEC = false;
		IPJHHFLNPOC = 0u;
		BHADJBBLBDL = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		uint num = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(BHADJBBLBDL.OMPKIALFHKL).get_Item(0);
		LFKMKHDANDG = HOMJKCMHFCE.JCJLGIDCOMG(num);
		ELJKFODJLCM = HOMJKCMHFCE.NMLFEMACNPN(num);
		FPFCOOPCMAB = ELJKFODJLCM.AEMIODFJKKJ;
		IGOEJAINEIP = null;
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		JCGLEBCKMLN = SceneManager.GetSceneByName(name);
		JCGLEBCKMLN.GetRootGameObjects(CPIOEAILMLD);
		SceneManager.SetActiveScene(JCGLEBCKMLN);
		foreach (GameObject item in CPIOEAILMLD)
		{
			switch (item.name)
			{
			case "_LightSetting":
				LKIBLGCHIHI = item;
				break;
			case "_ArtNode":
				MKNEBOECPAG = item;
				MEELODAOFLK = MKNEBOECPAG.GetComponent<SerializedLightProbes>();
				if (null != MEELODAOFLK)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
				}
				break;
			case "Vow":
				CBIJLPLOAFN = item;
				GNCELBFLEIB = item.transform.Find("Love_Vow_1");
				FDEBHIMHHEI = GNCELBFLEIB.GetComponent<PlayableDirector>();
				if (FDEBHIMHHEI != null)
				{
					DAONMAFKFDB(GNCELBFLEIB, FDEBHIMHHEI);
					FDEBHIMHHEI.Stop();
					FDEBHIMHHEI.stopped += HKNJJCNIAIJ;
					FDEBHIMHHEI.gameObject.SetActive(value: false);
				}
				HNKGNLJKMKH = item.transform.Find("Love_Vow_2");
				NLFEMBLAJBA = HNKGNLJKMKH.GetComponent<PlayableDirector>();
				if (NLFEMBLAJBA != null)
				{
					DAONMAFKFDB(HNKGNLJKMKH, NLFEMBLAJBA);
					CBFBKAKNKML = NLFEMBLAJBA;
					NLFEMBLAJBA.Stop();
					NLFEMBLAJBA.gameObject.SetActive(value: false);
				}
				NBLAKPJPJKF = item.transform.Find("Love_Vow_2.5");
				GJEBOMHNILP = NBLAKPJPJKF.GetComponent<PlayableDirector>();
				if (GJEBOMHNILP != null)
				{
					DAONMAFKFDB(NBLAKPJPJKF, GJEBOMHNILP);
					FJBCECEEKAL = GJEBOMHNILP;
					GJEBOMHNILP.Stop();
					GJEBOMHNILP.gameObject.SetActive(value: false);
				}
				NEFELDINHID = item.transform.Find("Love_Vow_4");
				IFGBEMEDEHL = NEFELDINHID.GetComponent<PlayableDirector>();
				if (!(IFGBEMEDEHL != null))
				{
					break;
				}
				DAONMAFKFDB(NEFELDINHID, IFGBEMEDEHL);
				IFGBEMEDEHL.Stop();
				IFGBEMEDEHL.stopped += MACKKAEMHBN;
				IFGBEMEDEHL.gameObject.SetActive(value: false);
				foreach (string item2 in OJNGBANAGLG)
				{
					GameObject gameObject = NEFELDINHID.transform.Find(item2)?.gameObject;
					if (gameObject != null)
					{
						ECGIFNEACDO.set_Item(item2, gameObject);
					}
				}
				break;
			}
		}
		PHEOAINJFCK();
		DHEEPDDFIEI(KGLHBNLBMMA: true);
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
		Singleton<MessageSystemEx>.Instance.SendMessage(1970u, null);
	}

	[CompilerGenerated]
	private void CDFJPPGPFMN()
	{
		if (JIGDHGHKBBO == IMLEBFEAGAJ.Replay)
		{
			HHMKGBAGJDD();
		}
	}

	public void KKECELKHGIL()
	{
		KBCJLFKOMOA(null, IGFDKGHPMNP: true);
	}
}
