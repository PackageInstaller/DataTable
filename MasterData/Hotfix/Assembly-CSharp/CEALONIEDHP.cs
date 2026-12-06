using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEALONIEDHP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI) : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
{
	public struct EEKJKILBNNE
	{
		public uint MHNLDBNECHC;

		public uint HBHJPAJAFIH;

		public Action JJKNCOLEFOO;
	}

	private Text PINECCNMJIB;

	private Text GMAJLEDKFDK;

	private Image INLPOOLHAJC;

	private Image FBNNJNBPPAN;

	private Text DEKPPNIKPJD;

	private Button LHOAKLHLOPK;

	private Canvas ABDMLPHPMIP;

	private Transform HHLJJFBGJPG;

	private Text AALFIOCBFFB;

	private Text LJOJGPGHLNP;

	private Text PFDBKPGILDB;

	private Sequence EEDAOOIMGBM;

	private CanvasGroup KPBFJPDCEGC;

	private Transform ALKGLJLDHIC;

	private EEKJKILBNNE PENPPFHAHML;

	private GameObject KNJBNNIFHEF;

	private List<JGFDCDEDCHC> MIMFOKPNICO = new List<JGFDCDEDCHC>();

	private void BPNKIHNBAED()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(14, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			PENPPFHAHML.JJKNCOLEFOO?.Invoke();
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.BIMCLOHHBJJ();
			if (gEDOJPFMCMG != null)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(221003u, Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE, gEDOJPFMCMG);
				Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE = gEDOJPFMCMG;
				Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI = gEDOJPFMCMG;
			}
		});
	}

	[CompilerGenerated]
	private void CEEMLFNMOJE(object BPHHALPPCME)
	{
		PENPPFHAHML.JJKNCOLEFOO?.Invoke();
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.BIMCLOHHBJJ();
		if (gEDOJPFMCMG != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(221003u, Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE, gEDOJPFMCMG);
			Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE = gEDOJPFMCMG;
			Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI = gEDOJPFMCMG;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		MHCKECCEIAH.BHFILGOOKKA(EMFFPAFKCJI, 9999);
		KPBFJPDCEGC = KMJIHGABOMM.GetComponent<CanvasGroup>();
		KMJIHGABOMM.gameObject.SetActive(value: false);
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		PINECCNMJIB = component.GMBACJEEACH<Text>("mEnemyNameText");
		GMAJLEDKFDK = component.GMBACJEEACH<Text>("mEnemyDescription");
		INLPOOLHAJC = component.GMBACJEEACH<Image>("mEnemyImage");
		LHOAKLHLOPK = component.GMBACJEEACH<Button>("mScreenBtn");
		HHLJJFBGJPG = component.GMBACJEEACH<Transform>("mDescriptionLayout");
		AALFIOCBFFB = component.GMBACJEEACH<Text>("mCampNameText");
		ALKGLJLDHIC = component.GMBACJEEACH<Transform>("mMask");
		LHOAKLHLOPK.onClick.AddListener(BPNKIHNBAED);
		LHOAKLHLOPK.interactable = false;
		EEDAOOIMGBM = DOTween.Sequence();
		EEDAOOIMGBM.AppendInterval(2.5f);
		EEDAOOIMGBM.AppendCallback(EOPMAFPMHPK);
		EEDAOOIMGBM.SetAutoKill(autoKillOnCompletion: false);
		EEDAOOIMGBM.Pause();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, LHOAKLHLOPK);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PENPPFHAHML = (EEKJKILBNNE)MDOEPDEILIN;
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(PENPPFHAHML.MHNLDBNECHC);
		PINECCNMJIB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		GMAJLEDKFDK.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.KABOGJKFJLC);
		Sprite sprite = APCFNMEIDEM.OLNAPJDDHDK(dataById.GECJANICDID, dataById.OMBMBNHHFID());
		INLPOOLHAJC.sprite = sprite;
		GBNIEFMANKP dataById2 = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(dataById.KCOMKDFAKMH);
		LIAOLMEBJGP(dataById);
		if (dataById2 != null)
		{
			AALFIOCBFFB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			AALFIOCBFFB.text = "";
		}
		EEDAOOIMGBM.Restart();
		KMJIHGABOMM.gameObject.SetActive(value: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (KPBFJPDCEGC != null)
			{
				KPBFJPDCEGC.alpha = 1f;
				ALKGLJLDHIC.gameObject.SetActive(value: false);
			}
		});
		EMEKEOKKMAO();
	}

	protected override void FALCDMCOLAO()
	{
		foreach (JGFDCDEDCHC item in MIMFOKPNICO)
		{
			item.GCOIBHGFMOC();
		}
		MIMFOKPNICO.Clear();
		base.MHEEICBDOEE();
		if (KNJBNNIFHEF != null)
		{
			KBEBLHEANKM.BGEOHDGJPOC(KNJBNNIFHEF);
			KNJBNNIFHEF = null;
		}
	}

	private void EMEKEOKKMAO()
	{
		long bJHIGAPDGBP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.PHOLBPNDNGM.HIHGMJKGBID(PENPPFHAHML.HBHJPAJAFIH);
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(bJHIGAPDGBP);
		if (hCMEGELGGDA == null)
		{
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(221003u, Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE, hCMEGELGGDA);
		PNKNHPBGGFG pNKNHPBGGFG = hCMEGELGGDA.JEMOHMDKCNI.MPJKALMKEDE(PIMILFHPNJI.RoleHeadTagNode);
		if (pNKNHPBGGFG != null)
		{
			Transform eEICGDNBCHC = pNKNHPBGGFG.EEICGDNBCHC;
			if (KNJBNNIFHEF != null)
			{
				KNJBNNIFHEF.transform.SetParent(eEICGDNBCHC);
				KNJBNNIFHEF.transform.localPosition = Vector3.zero;
			}
			else
			{
				KNJBNNIFHEF = UnityEngine.Object.Instantiate((GameObject)Singleton<JIHMNDGPNMF>.Instance.HLPDICOGDCG("Scene/UIEnemyShowArrows"));
				KNJBNNIFHEF.transform.SetParent(eEICGDNBCHC);
				KNJBNNIFHEF.transform.localPosition = Vector3.zero;
			}
		}
		else
		{
			Debug.LogError("      lgp_tag 节点为空        " + hCMEGELGGDA.BOJNNPENBGF.HEAKDELLBPK);
		}
	}

	private void LIAOLMEBJGP(KIGIFPPMDJM DMLAAAJAFLL)
	{
		MIMFOKPNICO.Clear();
		foreach (uint item in DMLAAAJAFLL.ACAHCHMDFHE)
		{
			if (item != 0)
			{
				LBJPEKAOIOD dataById = LKPKEOCIFAI.PNAOBMAGJLO.GetDataById(item);
				MIMFOKPNICO.Add(new JGFDCDEDCHC(HHLJJFBGJPG, dataById));
			}
		}
	}

	[CompilerGenerated]
	private void GLEAEOLBBPF(object BPHHALPPCME)
	{
		if (KPBFJPDCEGC != null)
		{
			KPBFJPDCEGC.alpha = 1f;
			ALKGLJLDHIC.gameObject.SetActive(value: false);
		}
	}

	public void EOPMAFPMHPK()
	{
		LHOAKLHLOPK.interactable = true;
	}
}
