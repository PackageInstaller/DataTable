using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using PlanarReflections3;
using UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

public class PEJOMCFBPFO : IMHOCDOPHBO
{
	public class BEJLNGNPAII
	{
		public static string JJHIEGJDPCP = "LobbyGachaGunShowParam";

		public uint IACBOPKHPAB;

		public BEJLNGNPAII()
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

	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	public Scene GAIJCGKOOKH;

	private List<GameObject> CPIOEAILMLD = new List<GameObject>();

	private GameObject GCMJDPMOHGA;

	private GameObject MHHHJGPHONL;

	private PlanarReflectionsCaster DEFAPOEDHLB;

	private SceneGaussianBlur JDCGLENBKDM;

	private GameObject IAMFIMKNFHI;

	private BEJLNGNPAII MPPNLMCBEIC;

	public uint IACBOPKHPAB;

	private LAGFIHBLOBI PJPDPNCDKHO;

	private uint CDKMMLCDOJI;

	private GameObject CMCPJBHCCDL;

	private GameObject HAKGCINIMNM;

	private GameObject IGGGAMCABOJ;

	private PlayableDirector HOAAHFLGBHF;

	private bool MOMLBEFAHKF;

	private bool PJBPJHPMANL;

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

	public void BLKMLNCJPID()
	{
		if (HOAAHFLGBHF == null)
		{
			return;
		}
		foreach (PlayableBinding output in HOAAHFLGBHF.playableAsset.outputs)
		{
			if (!(output.sourceObject == null) && !(output.sourceObject.GetType() != typeof(AnimationTrack)) && output.streamName == "Character")
			{
				HOAAHFLGBHF.SetGenericBinding(output.sourceObject, HAKGCINIMNM);
			}
		}
	}

	[CompilerGenerated]
	private void HDPBDJDNMOM(string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		IGGGAMCABOJ = BPNAMLNEDMJ as GameObject;
		if (!(IGGGAMCABOJ == null))
		{
			if (PJPDPNCDKHO.NFNNCOGKONI != 0)
			{
				BMMDFPOMILL.EAFKFOIONPD(IGGGAMCABOJ, PJPDPNCDKHO.NFNNCOGKONI, CDKMMLCDOJI);
			}
			IGGGAMCABOJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			HOAAHFLGBHF = IGGGAMCABOJ.GetComponent<PlayableDirector>();
			HOAAHFLGBHF.extrapolationMode = DirectorWrapMode.Loop;
			HOAAHFLGBHF.playOnAwake = false;
			HOAAHFLGBHF.time = 0.0;
			HOAAHFLGBHF.Evaluate();
			HOAAHFLGBHF.Stop();
			PJBPJHPMANL = true;
			GHJFMBBELKG();
		}
	}

	private void EAPADJHLPCE()
	{
		string cLPIBAHMDDP = PJPDPNCDKHO.DOBECFGDNCH;
		Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(cLPIBAHMDDP, (string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
		{
			if (!(BPNAMLNEDMJ == null))
			{
				HAKGCINIMNM = BPNAMLNEDMJ as GameObject;
				if (!(HAKGCINIMNM == null))
				{
					if (HAKGCINIMNM.GetComponent<ReplaceableModel>() != null)
					{
						uint bOJJGFHKMGJ = PJPDPNCDKHO.NFNNCOGKONI;
						OCPKOJOMJJE.AABFLHBICFC(HAKGCINIMNM, 0, DPAAPGDMIKK.HOHCDIKOPPK(bOJJGFHKMGJ, CDKMMLCDOJI, PKADNNLDGKN: true, CENOPLPKKLG: true));
					}
					LODCustomGroup component = HAKGCINIMNM.GetComponent<LODCustomGroup>();
					if (null != component)
					{
						component.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
						{
							MOMLBEFAHKF = true;
							GHJFMBBELKG();
						});
						component.FOILKELLMPC(0);
					}
					OCPKOJOMJJE.IBHLNCGFODE(HAKGCINIMNM, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				}
			}
		}, null, CMCPJBHCCDL.transform);
	}

	public static void CNKJIAKFACG(uint IACBOPKHPAB)
	{
		if (IACBOPKHPAB != 0)
		{
			LAGFIHBLOBI dataById = LKPKEOCIFAI.JJDJLJHJEFP.GetDataById(IACBOPKHPAB);
			if (dataById != null)
			{
				string eHPLDGOLFJJ = string.Format("Assets/ArtsResource/Scene/Aimo/02Aimo_Command_BG/{0}/{0}.unity", dataById.NKLOIHCAJOG);
				Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<PEJOMCFBPFO>(OPAIOHOAACK.LobbyGachaGunShow, eHPLDGOLFJJ, OHFDBPPNDNM: true);
			}
		}
	}

	private uint OHIFMLMCOOA()
	{
		if (PJPDPNCDKHO == null)
		{
			return 0u;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(PJPDPNCDKHO.NFNNCOGKONI);
		if (dataById == null || !Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById))
		{
			return 0u;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>(dataById.CLNBDIDKEEM(0u));
		foreach (uint item in PJPDPNCDKHO.FEFAFNNJBJD)
		{
			HPFJCIFGOAF dataById2 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item);
			if (dataById2 != null && dataById2.MBOCMGIHOJL != 0 && dictionary.ContainsKey(dataById2.MBOCMGIHOJL))
			{
				dictionary.set_Item(dataById2.MBOCMGIHOJL, item);
			}
		}
		return dictionary.HFIOGCOCBPK(dataById.IHCHOJFOAAJ);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		NFPCBJLKFBL = KGLHBNLBMMA;
		KFLIDJDIOIC(KGLHBNLBMMA);
		if (KGLHBNLBMMA && GAIJCGKOOKH.IsValid())
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		if (MOMLBEFAHKF && PJBPJHPMANL && HOAAHFLGBHF != null)
		{
			HOAAHFLGBHF.Play();
		}
	}

	public override void OGOCLLGKOKB()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KFLIDJDIOIC(bool JLDANEKNAAH)
	{
		foreach (GameObject item in CPIOEAILMLD)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH);
		}
		CMCPJBHCCDL.KJKHOEOBEPE(JLDANEKNAAH);
	}

	[CompilerGenerated]
	private void LBLIKLGCCHO()
	{
		MOMLBEFAHKF = true;
		GHJFMBBELKG();
	}

	private void FPDGKFAJDAB()
	{
		string text = PJPDPNCDKHO.DOHENJNBHGB[0];
		if (PJPDPNCDKHO.DOHENJNBHGB.Count == 0)
		{
			return;
		}
		string text2 = PJPDPNCDKHO.DOBECFGDNCH;
		string lJOKKHADJFE = "Assets/Cutscene/3D/Common/Timeline/CommandCenterBack/" + text2 + "/" + text + ".prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, (string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
		{
			if (!(BPNAMLNEDMJ == null))
			{
				IGGGAMCABOJ = BPNAMLNEDMJ as GameObject;
				if (!(IGGGAMCABOJ == null))
				{
					if (PJPDPNCDKHO.NFNNCOGKONI != 0)
					{
						BMMDFPOMILL.EAFKFOIONPD(IGGGAMCABOJ, PJPDPNCDKHO.NFNNCOGKONI, CDKMMLCDOJI);
					}
					IGGGAMCABOJ.KJKHOEOBEPE(JLDANEKNAAH: true);
					HOAAHFLGBHF = IGGGAMCABOJ.GetComponent<PlayableDirector>();
					HOAAHFLGBHF.extrapolationMode = DirectorWrapMode.Loop;
					HOAAHFLGBHF.playOnAwake = false;
					HOAAHFLGBHF.time = 0.0;
					HOAAHFLGBHF.Evaluate();
					HOAAHFLGBHF.Stop();
					PJBPJHPMANL = true;
					GHJFMBBELKG();
				}
			}
		}, null, CMCPJBHCCDL.transform);
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		GAIJCGKOOKH = DMLAAAJAFLL.DFEGCAIJOBG;
		GAIJCGKOOKH.GetRootGameObjects(CPIOEAILMLD);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		MPPNLMCBEIC = DMLAAAJAFLL.CBPPBBIJIFP<BEJLNGNPAII>(BEJLNGNPAII.JJHIEGJDPCP);
		IACBOPKHPAB = MPPNLMCBEIC.IACBOPKHPAB;
		foreach (GameObject item in CPIOEAILMLD)
		{
			string name = item.name;
			if (!(name == "_LightSetting"))
			{
				if (name == "Camera")
				{
					Camera component = item.GetComponent<Camera>();
					if (component != null)
					{
						component.usePhysicalProperties = false;
					}
					CinemachineBrain component2 = item.GetComponent<CinemachineBrain>();
					if (component2 != null)
					{
						component2.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.Cut;
					}
				}
				continue;
			}
			MHHHJGPHONL = item;
			Transform transform = MHHHJGPHONL.transform.Find("_PostEffect");
			if (transform != null)
			{
				IAMFIMKNFHI = transform.gameObject;
				Volume component3 = IAMFIMKNFHI.GetComponent<Volume>();
				if (component3 != null)
				{
					foreach (VolumeComponent component4 in component3.profile.components)
					{
						if (component4 is SceneGaussianBlur jDCGLENBKDM)
						{
							JDCGLENBKDM = jDCGLENBKDM;
						}
					}
				}
			}
			PlanarReflectionsCaster[] componentsInChildren = MHHHJGPHONL.GetComponentsInChildren<PlanarReflectionsCaster>();
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				DEFAPOEDHLB = componentsInChildren[0];
			}
		}
		CMCPJBHCCDL = new GameObject("[CreateResRoot]");
		PJPDPNCDKHO = LKPKEOCIFAI.JJDJLJHJEFP.GetDataById(IACBOPKHPAB);
		CDKMMLCDOJI = OHIFMLMCOOA();
		EAPADJHLPCE();
		FPDGKFAJDAB();
	}

	[CompilerGenerated]
	private void EGEGLKFAALA(string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		HAKGCINIMNM = BPNAMLNEDMJ as GameObject;
		if (HAKGCINIMNM == null)
		{
			return;
		}
		if (HAKGCINIMNM.GetComponent<ReplaceableModel>() != null)
		{
			uint bOJJGFHKMGJ = PJPDPNCDKHO.NFNNCOGKONI;
			OCPKOJOMJJE.AABFLHBICFC(HAKGCINIMNM, 0, DPAAPGDMIKK.HOHCDIKOPPK(bOJJGFHKMGJ, CDKMMLCDOJI, PKADNNLDGKN: true, CENOPLPKKLG: true));
		}
		LODCustomGroup component = HAKGCINIMNM.GetComponent<LODCustomGroup>();
		if (null != component)
		{
			component.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
			{
				MOMLBEFAHKF = true;
				GHJFMBBELKG();
			});
			component.FOILKELLMPC(0);
		}
		OCPKOJOMJJE.IBHLNCGFODE(HAKGCINIMNM, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
	}

	private void GHJFMBBELKG()
	{
		if (MOMLBEFAHKF && PJBPJHPMANL)
		{
			BLKMLNCJPID();
			if (HOAAHFLGBHF != null)
			{
				FacilityLoungeModelShoe component = HOAAHFLGBHF.GetComponent<FacilityLoungeModelShoe>();
				BNBIEELLEML.PEGMCKKFPEO(HAKGCINIMNM, DKBJPIPBDLG.Fight, component);
				BNBIEELLEML.JHCNOAHBGPO(HAKGCINIMNM, LABOCOANOLJ: true, component);
				HOAAHFLGBHF.time = 0.0;
				HOAAHFLGBHF.Play();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyGachaGunShowSceneLoaded, this, false);
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}
}
