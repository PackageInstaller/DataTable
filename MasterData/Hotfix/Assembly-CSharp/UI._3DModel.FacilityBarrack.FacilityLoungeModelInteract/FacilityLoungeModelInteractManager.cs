using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Barrack.TimelineTool;
using Barrack.TimelineTool.BarrackTimelineCamera;
using Cinemachine;
using CommonFrameWork;
using Framework.Model;
using GF2.Message;
using LogEngine;
using UniRx;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;

[DisallowMultipleComponent]
[AddComponentMenu("FBM/InteractManager")]
public class FacilityLoungeModelInteractManager : BarrackManagerBase
{
	[CompilerGenerated]
	private sealed class BHMMFGOMACF
	{
		public Action ChangeCloth;

		public FacilityLoungeModelInteractManager _003C_003E4__this;

		internal void BMLNMDBEGAB(long l)
		{
			if (_003C_003E4__this.GMDAFOAOPOD != null)
			{
				_003C_003E4__this.GMDAFOAOPOD(0L);
			}
			_003C_003E4__this.GMDAFOAOPOD = null;
			if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() == 2)
			{
				_003C_003E4__this.FEAPKGJGFMK = null;
			}
			if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() == 3)
			{
				_003C_003E4__this.KIIHPAJGAJD = null;
			}
		}

		internal void FKHBFAFPKNJ(long l)
		{
			if (ChangeCloth != null)
			{
				ChangeCloth();
			}
			ChangeCloth = null;
		}

		public BHMMFGOMACF()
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
	private sealed class CBNPLACEJIP
	{
		public bool isIdle;

		public FacilityLoungeModelInteractManager _003C_003E4__this;

		public LNBJJEKLKHM dormFormationData;

		public string timeLineName;

		public GameObject modelGameObject;

		internal void COMLDFJFFAA(long l)
		{
			_003C_003E4__this.AMLELLJIPFP(modelGameObject);
			_003C_003E4__this.PFNDMOADGEA = null;
			_003C_003E4__this.OLHJAGLONMC = 0u;
			Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH = false;
			LoggerHelper.Info($"[Lounge Gift] 播放Timeline，清理数据！ IsLoveVowBattleBack = {Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH}");
			_003C_003E4__this.CKACAJBOEHD();
			if (_003C_003E4__this.playableDirector != null && !_003C_003E4__this.playableDirector.playableAsset.name.Contains("Idle"))
			{
				_003C_003E4__this.JNBJFAAAFJB();
			}
		}

		public CBNPLACEJIP()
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

		internal void JEPPPIMJPGE(long l)
		{
			if (isIdle)
			{
				_003C_003E4__this.MMMLBFPJMDL = dormFormationData.IHCHOJFOAAJ;
			}
			Singleton<IMKEPHDNLPG>.Instance.GOOHHNLMBDP((int)dormFormationData.PAPJDGEPNMB);
			LoungeHelper.OKCIGDAPKMO.CameraObj.MFOBBBPJCLH();
			_003C_003E4__this.playableDirector.gameObject.SetActive(value: true);
			_003C_003E4__this.KINGMMNFNEF(_003C_003E4__this.playableDirector);
			LoungeHelper.JNODPEICECO.KBJKNDFOAPD();
			_003C_003E4__this.playableDirector.Play();
			if (!isIdle && _003C_003E4__this.PFNDMOADGEA != null)
			{
				LoungeHelper.KJACOMLENAM.PPCBHCDODMI(_003C_003E4__this.PFNDMOADGEA, _003C_003E4__this.playableDirector, _003C_003E4__this.clipOffset);
			}
			_003C_003E4__this.KIIFJBIDENC(timeLineName);
		}
	}

	public PlayableDirector playableDirector;

	public ABCANGECAIN CurInteractData;

	public Dictionary<string, GameObject> playTimeLineObjDic = new Dictionary<string, GameObject>();

	public Dictionary<string, GameObject> clothTimeLineDic = new Dictionary<string, GameObject>();

	private Dictionary<string, GameObject> EFMLGFHCNNA = new Dictionary<string, GameObject>();

	private Dictionary<string, int> PGAFODJJJIK = new Dictionary<string, int>();

	private Dictionary<string, List<UnityEngine.Object>> FGFCMBNBBBP = new Dictionary<string, List<UnityEngine.Object>>();

	private IDisposable HMLHJMLPMAJ;

	private EOICOPLMKAL HFFBNOLPGEK;

	private ModelBonesGroup JOMOBEMCGHL;

	private ModelLgpBehaviour IEACMKBNCLB;

	public float clipOffset = 0.5f;

	private float KHCODIECFPC = 0.1f;

	private IDisposable IFBNKIHCEAC;

	private IDisposable JLKBPLCDDFF;

	private IDisposable EGJJLBECLKA;

	private Action<long> MEAGPHBAJJK;

	private Action<long> GMDAFOAOPOD;

	private string KEPFOCNKMLC = "";

	private string MBJLKMHBPBA = "c_{0}_Cloth_{1}";

	private uint OLHJAGLONMC;

	private uint MMMLBFPJMDL;

	public FacilityLoungeModelHide loungeModelHide;

	public FacilityLoungeModelInteractHide loungeModelInteractHide;

	private AnimationClip OKKDHOECMLJ;

	private float HOFNMNGIHFL;

	private string CDPBOBJIDME = "";

	private Dictionary<string, AnimationClip> HFKFEHLIOOG = new Dictionary<string, AnimationClip>();

	private PlayableDirector PFNDMOADGEA;

	private PlayableDirector KIIHPAJGAJD;

	private PlayableDirector FEAPKGJGFMK;

	private bool BMOGLHMHHMK;

	public uint PPKCFDFGECJ
	{
		set
		{
			MMMLBFPJMDL = value;
		}
	}

	private ABCANGECAIN JDEHAJLNBMJ()
	{
		HFFBNOLPGEK = LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL;
		uint num = HFFBNOLPGEK.OMPKIALFHKL;
		LNBJJEKLKHM lNBJJEKLKHM = null;
		lNBJJEKLKHM = ((!Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC() || !Singleton<CBKFICBBIIB>.Instance.IJNOENNNCEH()) ? Singleton<CBKFICBBIIB>.Instance.OEODMDCMPED() : LKPKEOCIFAI.NFCAJAPGDIF.GetDataById(Singleton<CBKFICBBIIB>.Instance.KDBIAGCGPFM(), ignoreEmpty: true));
		CJIFMFPGDAO dataById = LKPKEOCIFAI.DGCGMGFHDFH.GetDataById(num);
		ABCANGECAIN result = null;
		if (dataById != null && dataById.CIGCKFPGGLN.Count > 0)
		{
			if (lNBJJEKLKHM == null)
			{
				return null;
			}
			for (int i = 0; i < dataById.CIGCKFPGGLN.Count; i++)
			{
				ABCANGECAIN dataById2 = LKPKEOCIFAI.GHDKCLFJLPN.GetDataById(dataById.CIGCKFPGGLN[i]);
				if (dataById2.HPPOAIFKDBH == lNBJJEKLKHM.IHCHOJFOAAJ)
				{
					result = dataById2;
					break;
				}
			}
		}
		return result;
	}

	public void BAPOBBIFMKD(uint PADLGBMIKHK)
	{
		uint num = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
		LNBJJEKLKHM lNBJJEKLKHM = Singleton<CBKFICBBIIB>.Instance.OEODMDCMPED();
		if (lNBJJEKLKHM == null)
		{
			return;
		}
		CJIFMFPGDAO dataById = LKPKEOCIFAI.DGCGMGFHDFH.GetDataById(num);
		if (dataById == null || dataById.CIGCKFPGGLN.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < dataById.CIGCKFPGGLN.Count; i++)
		{
			ABCANGECAIN dataById2 = LKPKEOCIFAI.GHDKCLFJLPN.GetDataById(dataById.CIGCKFPGGLN[i]);
			if (dataById2.HPPOAIFKDBH == lNBJJEKLKHM.IHCHOJFOAAJ)
			{
				BPCEFNCMEFE(dataById2);
				break;
			}
		}
	}

	private void PCFNECBHMMF()
	{
		if (LoungeHelper.JNODPEICECO == null || LoungeHelper.JNODPEICECO.JGEMOIFMFNM == null)
		{
			return;
		}
		string key = playableDirector.gameObject.name;
		if (!PGAFODJJJIK.ContainsKey(key))
		{
			PGAFODJJJIK.Add(key, 1);
		}
		string eEOJANDGDGI = "";
		if (LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.BHPPBAAOGMK != 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.BHPPBAAOGMK, ignoreEmpty: true);
			if (dataById != null)
			{
				eEOJANDGDGI = dataById.NCLOICABMBP;
			}
		}
		else
		{
			eEOJANDGDGI = LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.FFHKAFDGNAD.KDOFGHLOOCC + "Dorm";
		}
		GameObject lLJMDMEOLKJ = LoungeHelper.JNODPEICECO.JGEMOIFMFNM.LLJMDMEOLKJ;
		FEBFGMODJPK.MJICDGNNLIP(playableDirector, lLJMDMEOLKJ, eEOJANDGDGI, MOOEAIDOGJM: false, HFFBNOLPGEK.AEHJFOBNOHA(), HFFBNOLPGEK.GKPPPLJANMI());
	}

	public void JBBJADLOCNL(bool PNPGCIHOOEP = false)
	{
		IFBNKIHCEAC?.Dispose();
		JLKBPLCDDFF?.Dispose();
		EGJJLBECLKA?.Dispose();
		HNENPLKLOCN(PNPGCIHOOEP);
		NLMILKLHCBO();
		if (loungeModelHide != null)
		{
			loungeModelHide.GNIMJIMAIPG();
			loungeModelHide = null;
		}
		LoungeHelper.OKCIGDAPKMO.CameraPreObj.HCIOCHAFILJ();
		PGAFODJJJIK = new Dictionary<string, int>();
		PLMBDAHHJCG();
		KMLFLLABOLM();
	}

	private void KINGMMNFNEF(PlayableDirector GJLMNAGABCP)
	{
		if (null == GJLMNAGABCP || null == GJLMNAGABCP.playableAsset)
		{
			return;
		}
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			if (null != output.sourceObject && output.sourceObject.GetType() == typeof(BarrackTimelineDestroyObjTrack))
			{
				UnityEngine.Object genericBinding = GJLMNAGABCP.GetGenericBinding(output.sourceObject);
				CIBHGEBJFMI(GJLMNAGABCP.gameObject.name, genericBinding);
			}
		}
	}

	public void PENMOJDEMMI()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(31010u, EFNGBHDIAMK);
	}

	public void PKECJAGGODP()
	{
		CurInteractData = JDEHAJLNBMJ();
		BPCEFNCMEFE(CurInteractData);
	}

	public void HNENPLKLOCN(bool PNPGCIHOOEP = false)
	{
		if (PNPGCIHOOEP)
		{
			MEAGPHBAJJK?.Invoke(0L);
			MEAGPHBAJJK = null;
		}
		if (null != playableDirector && playableDirector.state == PlayState.Playing)
		{
			PFNDMOADGEA = playableDirector;
		}
		if (loungeModelHide != null)
		{
			loungeModelHide.GNIMJIMAIPG();
			loungeModelHide = null;
		}
	}

	private void OnEnable()
	{
		if (!BMOGLHMHHMK)
		{
			BMOGLHMHHMK = true;
			PENMOJDEMMI();
		}
	}

	public void KIIFJBIDENC(string LOFOELMBDBM)
	{
		if (playTimeLineObjDic.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, GameObject> item in playTimeLineObjDic)
		{
			if (item.Key != LOFOELMBDBM)
			{
				item.Value.SetActive(value: false);
			}
		}
	}

	private void CPIPFEHPDJE(string LOFOELMBDBM)
	{
		foreach (KeyValuePair<string, GameObject> item in clothTimeLineDic)
		{
			if (item.Key != LOFOELMBDBM)
			{
				item.Value.SetActive(value: false);
			}
		}
	}

	public void NEOPPPDFNFA()
	{
		if (EFMLGFHCNNA.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, GameObject> item in EFMLGFHCNNA)
		{
			if (item.Value == null)
			{
				hashSet.Add(item.Key);
			}
		}
		foreach (string item2 in hashSet)
		{
			EFMLGFHCNNA.Remove(item2);
			PGAFODJJJIK.Remove(item2);
		}
		hashSet.Clear();
	}

	public void FACGADFBGNK()
	{
		if (loungeModelHide != null)
		{
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.HDOJAHIEOAE(loungeModelHide.BJGMANCPMDE(), loungeModelHide.CDHOBBLIFHF());
		}
	}

	private void CIBHGEBJFMI(string APEDFLNAADO, UnityEngine.Object BPHHALPPCME)
	{
		if (FGFCMBNBBBP == null)
		{
			FGFCMBNBBBP = new Dictionary<string, List<UnityEngine.Object>>();
		}
		if (!FGFCMBNBBBP.ContainsKey(APEDFLNAADO))
		{
			FGFCMBNBBBP.Add(APEDFLNAADO, new List<UnityEngine.Object>());
		}
		if (!FGFCMBNBBBP.get_Item(APEDFLNAADO).Contains(BPHHALPPCME))
		{
			FGFCMBNBBBP.get_Item(APEDFLNAADO).Add(BPHHALPPCME);
		}
	}

	public void HAKIGOJEICK()
	{
		bool flag = Singleton<CBKFICBBIIB>.Instance.MNNMOAFBDGA();
		bool flag2 = Singleton<CBKFICBBIIB>.Instance.PIGKHMPKHDA();
		Vector3 vector = Vector3.zero;
		if (loungeModelHide != null)
		{
			vector = loungeModelHide.BJGMANCPMDE();
		}
		if (LoungeHelper.OKCIGDAPKMO == null || LoungeHelper.OKCIGDAPKMO.CameraPreObj == null)
		{
			return;
		}
		Vector3 localPosition = LoungeHelper.OKCIGDAPKMO.CameraPreObj.transform.localPosition;
		LNBJJEKLKHM lNBJJEKLKHM = Singleton<CBKFICBBIIB>.Instance.OEODMDCMPED();
		if (lNBJJEKLKHM != null && lNBJJEKLKHM.NFNNCOGKONI != 0)
		{
			foreach (GameObject value in playTimeLineObjDic.Values)
			{
				if (value == null)
				{
					continue;
				}
				Transform transform = value.transform.Find("Camera/Camera1");
				if (!(transform != null))
				{
					continue;
				}
				CinemachineVirtualCamera component = transform.GetComponent<CinemachineVirtualCamera>();
				if ((vector - localPosition).magnitude < KHCODIECFPC)
				{
					if (component != null)
					{
						component.enabled = !flag;
					}
					loungeModelInteractHide?.LFNDONACAFC(!flag);
					loungeModelInteractHide?.MLNOHONHEHP(!flag);
				}
				else
				{
					if (component != null)
					{
						component.enabled = !flag && !flag2 && !Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC();
					}
					loungeModelInteractHide?.LFNDONACAFC(!flag && !flag2 && !Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC());
					loungeModelInteractHide?.MLNOHONHEHP(!flag && !flag2 && !Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC());
				}
			}
		}
		LoungeHelper.OKCIGDAPKMO.CameraObj.Camera.usePhysicalProperties = false;
		LoungeHelper.OKCIGDAPKMO.CameraObj.MFOBBBPJCLH();
		LNBJJEKLKHM lNBJJEKLKHM2 = Singleton<CBKFICBBIIB>.Instance.OEODMDCMPED();
		if (lNBJJEKLKHM2 != null && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null && lNBJJEKLKHM2.LCGJGHODNLB == Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.BHPPBAAOGMK && !flag && !flag2 && !Singleton<CBKFICBBIIB>.Instance.INPHGNPMMBC())
		{
			FACGADFBGNK();
		}
	}

	public void BPCEFNCMEFE(ABCANGECAIN EBFPIMBCJIN = null, bool NLJNAIIPKDK = true)
	{
		CurInteractData = EBFPIMBCJIN;
		JNBJFAAAFJB(NLJNAIIPKDK);
	}

	public void KLEKJGFGOGD(string NBOIJMJPGCH, Action FEDGAFECJLC = null)
	{
		BHMMFGOMACF CS_0024_003C_003E8__locals12 = new BHMMFGOMACF();
		CS_0024_003C_003E8__locals12.ChangeCloth = FEDGAFECJLC;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		MMMLBFPJMDL = 0u;
		if (LoungeHelper.JNODPEICECO == null || LoungeHelper.JNODPEICECO.JGEMOIFMFNM == null)
		{
			CS_0024_003C_003E8__locals12.ChangeCloth?.Invoke();
			return;
		}
		LoungeHelper.OKCIGDAPKMO.CameraObj.Camera.usePhysicalProperties = false;
		Singleton<IMKEPHDNLPG>.Instance.PJACLKDOGIN(NBOIJMJPGCH);
		if (KEPFOCNKMLC == "")
		{
			KEPFOCNKMLC = LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.FFHKAFDGNAD.KDOFGHLOOCC + "Dorm";
		}
		string text = string.Format(MBJLKMHBPBA, KEPFOCNKMLC, NBOIJMJPGCH);
		string lJOKKHADJFE = KEPFOCNKMLC + "/" + text;
		NLMILKLHCBO();
		if (loungeModelHide != null)
		{
			loungeModelHide.GNIMJIMAIPG();
			loungeModelHide = null;
		}
		LoungeHelper.MPLBKIPOCNF();
		GameObject gameObject = null;
		if (clothTimeLineDic.ContainsKey(text))
		{
			gameObject = clothTimeLineDic.get_Item(text);
		}
		else
		{
			gameObject = Singleton<JIHMNDGPNMF>.Instance.HCNPLIFFIEA(lJOKKHADJFE, transform);
			if (null == gameObject)
			{
				return;
			}
			clothTimeLineDic.set_Item(text, gameObject);
		}
		gameObject.transform.localPosition = Vector3.zero;
		playableDirector = gameObject.GetComponent<PlayableDirector>();
		string text2 = "";
		if (LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.BHPPBAAOGMK != 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.BHPPBAAOGMK, ignoreEmpty: true);
			if (dataById != null)
			{
				text2 = dataById.NCLOICABMBP;
			}
		}
		else
		{
			text2 = LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.FFHKAFDGNAD.KDOFGHLOOCC + "Dorm";
		}
		string text3 = string.Format(MBJLKMHBPBA, text2, NBOIJMJPGCH);
		if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() == 2 && KIIHPAJGAJD == null)
		{
			KIIHPAJGAJD = playableDirector;
		}
		if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() == 3)
		{
			FEAPKGJGFMK = playableDirector;
		}
		AnimationClip animationClip;
		if (HFKFEHLIOOG.ContainsKey(text3))
		{
			animationClip = HFKFEHLIOOG.get_Item(text3);
		}
		else
		{
			animationClip = Singleton<JIHMNDGPNMF>.Instance.EDBJGLPKIDD(text2, text3);
			if (animationClip != null)
			{
				HFKFEHLIOOG.set_Item(text3, animationClip);
			}
		}
		if (animationClip != null)
		{
			foreach (PlayableBinding output in (playableDirector.playableAsset as TimelineAsset).outputs)
			{
				AnimationTrack animationTrack = (AnimationTrack)output.sourceObject;
				if (animationTrack == null)
				{
					continue;
				}
				foreach (TimelineClip clip in animationTrack.GetClips())
				{
					if (clip.asset is AnimationPlayableAsset animationPlayableAsset)
					{
						animationPlayableAsset.clip = animationClip;
					}
				}
			}
			playableDirector.RebuildGraph();
		}
		gameObject.SetActive(value: true);
		FacilityLoungeModelShoe component = gameObject.GetComponent<FacilityLoungeModelShoe>();
		BNBIEELLEML.PEGMCKKFPEO(Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.LLJMDMEOLKJ, DKBJPIPBDLG.Dorm, component);
		BNBIEELLEML.JHCNOAHBGPO(Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.LLJMDMEOLKJ, LABOCOANOLJ: true, component);
		LoungeHelper.JNODPEICECO.KBJKNDFOAPD();
		GameObject lLJMDMEOLKJ = LoungeHelper.JNODPEICECO.JGEMOIFMFNM.LLJMDMEOLKJ;
		if (lLJMDMEOLKJ == null)
		{
			CS_0024_003C_003E8__locals12.ChangeCloth?.Invoke();
			return;
		}
		JOMOBEMCGHL = lLJMDMEOLKJ.GetComponent<ModelBonesGroup>();
		IEACMKBNCLB = lLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
		foreach (PlayableBinding output2 in playableDirector.playableAsset.outputs)
		{
			if (output2.streamName == "Character")
			{
				playableDirector.SetGenericBinding(output2.sourceObject, lLJMDMEOLKJ);
			}
			else if (output2.streamName.Contains("Weapon"))
			{
				playableDirector.SetGenericBinding(output2.sourceObject, JOMOBEMCGHL.Weapon);
			}
			else if (output2.streamName.Contains("Load Effect Track") || output2.streamName.Contains("PlayerCostumeEffect"))
			{
				playableDirector.SetGenericBinding(output2.sourceObject, IEACMKBNCLB);
			}
		}
		LoungeHelper.OKCIGDAPKMO.CameraObj.MFOBBBPJCLH();
		PCFNECBHMMF();
		playableDirector.Stop();
		EGJJLBECLKA?.Dispose();
		playableDirector.Play();
		if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() == 2 && FEAPKGJGFMK != null)
		{
			LoungeHelper.KJACOMLENAM.PPCBHCDODMI(FEAPKGJGFMK, playableDirector, clipOffset);
		}
		if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() == 1 && KIIHPAJGAJD != null)
		{
			LoungeHelper.KJACOMLENAM.PPCBHCDODMI(KIIHPAJGAJD, playableDirector, clipOffset);
		}
		CPIPFEHPDJE(text);
		double num = 0.0;
		if (CurInteractData != null)
		{
			num = CurInteractData.BLNAOJMECEA;
		}
		GMDAFOAOPOD = (long l) =>
		{
			if (CS_0024_003C_003E8__locals12.ChangeCloth != null)
			{
				CS_0024_003C_003E8__locals12.ChangeCloth();
			}
			CS_0024_003C_003E8__locals12.ChangeCloth = null;
		};
		EGJJLBECLKA = Observable.Timer(TimeSpan.FromSeconds(playableDirector.duration + num)).Subscribe((long l) =>
		{
			if (CS_0024_003C_003E8__locals12._003C_003E4__this.GMDAFOAOPOD != null)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.GMDAFOAOPOD(0L);
			}
			CS_0024_003C_003E8__locals12._003C_003E4__this.GMDAFOAOPOD = null;
			if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() == 2)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.FEAPKGJGFMK = null;
			}
			if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() == 3)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.KIIHPAJGAJD = null;
			}
		});
	}

	public void BFBPCEMMIAM(GameObject FPGEFLMBLHH, string HIPAOHCBMEM)
	{
		if (!(FPGEFLMBLHH == null))
		{
			FacilityLoungeInteractConditionNode[] componentsInChildren = FPGEFLMBLHH.GetComponentsInChildren<FacilityLoungeInteractConditionNode>();
			FacilityLoungeInteractConditionNode[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].CIHOBLAFLGL();
			}
			array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].DGFCIHCNDKP(HIPAOHCBMEM);
			}
		}
	}

	private void OnDestroy()
	{
		KNDMDPBMJFI();
	}

	public void AMLELLJIPFP(GameObject FPGEFLMBLHH)
	{
		if (!(FPGEFLMBLHH == null))
		{
			FacilityLoungeInteractConditionNode[] componentsInChildren = FPGEFLMBLHH.GetComponentsInChildren<FacilityLoungeInteractConditionNode>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].CIHOBLAFLGL();
			}
		}
	}

	public void CGOKGKKEMHB()
	{
		if (playTimeLineObjDic.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, GameObject> item in playTimeLineObjDic)
		{
			if (item.Value == null)
			{
				hashSet.Add(item.Key);
			}
		}
		foreach (string item2 in hashSet)
		{
			playTimeLineObjDic.Remove(item2);
		}
		hashSet.Clear();
	}

	public void NLMILKLHCBO()
	{
		if (EFMLGFHCNNA.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, GameObject> item in EFMLGFHCNNA)
		{
			hashSet.Add(item.Key);
			if (!(item.Value != null))
			{
				continue;
			}
			PlayableDirector component = item.Value.GetComponent<PlayableDirector>();
			if (null != component)
			{
				FEBFGMODJPK.CBBIOKLAKDP(component);
				if (PGAFODJJJIK.ContainsKey(item.Key))
				{
					PGAFODJJJIK.Remove(item.Key);
				}
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
		}
		foreach (string item2 in hashSet)
		{
			EFMLGFHCNNA.Remove(item2);
		}
		hashSet.Clear();
		EFMLGFHCNNA.Clear();
		LoungeHelper.JPDJAOLLJPE.PPKCFDFGECJ = 0u;
		LoggerHelper.Info("[Lounge] CleanTempTimeLine");
	}

	private void DDBJKNFBCCM(double LMPKNNDBFFF)
	{
		if (null == playableDirector)
		{
			return;
		}
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		MarkerTrack markerTrack = timelineAsset.markerTrack;
		if (markerTrack == null)
		{
			return;
		}
		foreach (IMarker marker in markerTrack.GetMarkers())
		{
			if (marker is BarrackTimelineResetIdleMaker barrackTimelineResetIdleMaker)
			{
				barrackTimelineResetIdleMaker.time = LMPKNNDBFFF;
			}
		}
	}

	private void KNDMDPBMJFI()
	{
		BMOGLHMHHMK = false;
		Singleton<MessageSystemEx>.Instance.RemoveListener(31010u, EFNGBHDIAMK);
	}

	private void EFNGBHDIAMK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() > 0 && !Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA)
		{
			return;
		}
		ABCANGECAIN aBCANGECAIN = JDEHAJLNBMJ();
		if (aBCANGECAIN != null)
		{
			CurInteractData = aBCANGECAIN;
			if (OLHJAGLONMC != CurInteractData.CIGCKFPGGLN)
			{
				MMMLBFPJMDL = 0u;
				BPCEFNCMEFE(CurInteractData, NLJNAIIPKDK: false);
			}
		}
	}

	private void PLMBDAHHJCG()
	{
		if (clothTimeLineDic.Count > 0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (KeyValuePair<string, GameObject> item in clothTimeLineDic)
			{
				hashSet.Add(item.Key);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
			}
			foreach (string item2 in hashSet)
			{
				clothTimeLineDic.Remove(item2);
			}
			clothTimeLineDic.Clear();
		}
		if (HFKFEHLIOOG.Count <= 0)
		{
			return;
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (KeyValuePair<string, AnimationClip> item3 in HFKFEHLIOOG)
		{
			hashSet2.Add(item3.Key);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item3.Value);
		}
		foreach (string item4 in hashSet2)
		{
			HFKFEHLIOOG.Remove(item4);
		}
		HFKFEHLIOOG.Clear();
	}

	public void MELLBHMPEDF()
	{
		PFNDMOADGEA = null;
		OLHJAGLONMC = 0u;
		JLKBPLCDDFF?.Dispose();
		Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH = false;
	}

	private void KMLFLLABOLM()
	{
		if (FGFCMBNBBBP != null && FGFCMBNBBBP.Count > 0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (KeyValuePair<string, List<UnityEngine.Object>> item in FGFCMBNBBBP)
			{
				foreach (UnityEngine.Object item2 in item.Value)
				{
					UnityEngine.Object.Destroy(item2);
					hashSet.Add(item.Key);
				}
			}
			foreach (string item3 in hashSet)
			{
				FGFCMBNBBBP.Remove(item3);
			}
			FGFCMBNBBBP.Clear();
		}
		FGFCMBNBBBP = new Dictionary<string, List<UnityEngine.Object>>();
	}

	public void CKACAJBOEHD(bool BOGLNCMNGGG = false)
	{
		if (playTimeLineObjDic.Count == 0 || (playTimeLineObjDic.Count < 5 && !BOGLNCMNGGG))
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, GameObject> item in playTimeLineObjDic)
		{
			if (BOGLNCMNGGG)
			{
				hashSet.Add(item.Key);
				if (item.Value != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
				}
			}
			else if (item.Key != CDPBOBJIDME)
			{
				hashSet.Add(item.Key);
				if (item.Value != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
				}
			}
		}
		foreach (string item2 in hashSet)
		{
			playTimeLineObjDic.Remove(item2);
		}
		hashSet.Clear();
		if (BOGLNCMNGGG)
		{
			playTimeLineObjDic.Clear();
		}
	}

	private void JNBJFAAAFJB(bool NLJNAIIPKDK = true)
	{
		CBNPLACEJIP CS_0024_003C_003E8__locals52 = new CBNPLACEJIP();
		CS_0024_003C_003E8__locals52.isIdle = NLJNAIIPKDK;
		CS_0024_003C_003E8__locals52._003C_003E4__this = this;
		if (Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() > 0 && !Singleton<CBKFICBBIIB>.Instance.BCCCNDPPDIA)
		{
			return;
		}
		CS_0024_003C_003E8__locals52.dormFormationData = Singleton<CBKFICBBIIB>.Instance.OEODMDCMPED();
		if (CS_0024_003C_003E8__locals52.dormFormationData == null || (CS_0024_003C_003E8__locals52.dormFormationData.LCGJGHODNLB != 0 && CS_0024_003C_003E8__locals52.dormFormationData.LCGJGHODNLB != Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.BHPPBAAOGMK))
		{
			return;
		}
		if (MMMLBFPJMDL == CS_0024_003C_003E8__locals52.dormFormationData.IHCHOJFOAAJ)
		{
			if (loungeModelHide != null)
			{
				loungeModelHide.GNIMJIMAIPG(JMIBAFKJDJF: false);
				if (!Singleton<CBKFICBBIIB>.Instance.MNNMOAFBDGA() && !Singleton<CBKFICBBIIB>.Instance.PIGKHMPKHDA())
				{
					LoungeHelper.OKCIGDAPKMO.CameraPreObj.HDOJAHIEOAE(loungeModelHide.BJGMANCPMDE(), loungeModelHide.CDHOBBLIFHF());
				}
			}
			return;
		}
		PLMBDAHHJCG();
		HNENPLKLOCN(PNPGCIHOOEP: true);
		CGOKGKKEMHB();
		NEOPPPDFNFA();
		if (LoungeHelper.JNODPEICECO.JGEMOIFMFNM == null)
		{
			return;
		}
		Singleton<CBKFICBBIIB>.Instance.KFOLHNNMLDJ(LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL, CS_0024_003C_003E8__locals52.dormFormationData.IHCHOJFOAAJ);
		KEPFOCNKMLC = LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.FFHKAFDGNAD.KDOFGHLOOCC + "Dorm";
		CS_0024_003C_003E8__locals52.timeLineName = "";
		string text = "";
		if (CS_0024_003C_003E8__locals52.dormFormationData.LCGJGHODNLB != 0)
		{
			text = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(CS_0024_003C_003E8__locals52.dormFormationData.LCGJGHODNLB, ignoreEmpty: true)?.NCLOICABMBP;
		}
		if (CS_0024_003C_003E8__locals52.isIdle)
		{
			if (text != "")
			{
				CS_0024_003C_003E8__locals52.timeLineName = string.Format(CS_0024_003C_003E8__locals52.dormFormationData.LPGLJLFKGKP, text);
			}
			else
			{
				CS_0024_003C_003E8__locals52.timeLineName = string.Format(CS_0024_003C_003E8__locals52.dormFormationData.LPGLJLFKGKP, KEPFOCNKMLC);
			}
		}
		else if (CurInteractData != null)
		{
			if (text != "")
			{
				CS_0024_003C_003E8__locals52.timeLineName = string.Format(CurInteractData.GCMLKHLELJG, text);
			}
			else
			{
				CS_0024_003C_003E8__locals52.timeLineName = string.Format(CurInteractData.GCMLKHLELJG, KEPFOCNKMLC);
			}
			OLHJAGLONMC = CurInteractData.CIGCKFPGGLN;
		}
		CDPBOBJIDME = CS_0024_003C_003E8__locals52.timeLineName;
		LoggerHelper.Info("[Lounge] 播放人形 " + KEPFOCNKMLC + " 的Timeline: " + CDPBOBJIDME + "，" + $"当前穿戴皮肤Id: {Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.BHPPBAAOGMK}");
		GameObject gameObject;
		if (playTimeLineObjDic.ContainsKey(CS_0024_003C_003E8__locals52.timeLineName) && playTimeLineObjDic.get_Item(CS_0024_003C_003E8__locals52.timeLineName) != null)
		{
			gameObject = playTimeLineObjDic.get_Item(CS_0024_003C_003E8__locals52.timeLineName);
		}
		else
		{
			string lJOKKHADJFE = KEPFOCNKMLC + "/" + CS_0024_003C_003E8__locals52.timeLineName;
			gameObject = Singleton<JIHMNDGPNMF>.Instance.HCNPLIFFIEA(lJOKKHADJFE, base.transform);
			if (null == gameObject)
			{
				return;
			}
			playTimeLineObjDic.set_Item(CS_0024_003C_003E8__locals52.timeLineName, gameObject);
			if (null != LoungeHelper.IEKDAMDCGIC)
			{
				LoungeHelper.IEKDAMDCGIC.DAIKNLPJHPG();
			}
		}
		DKNDONLGHBH dKNDONLGHBH = Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM;
		if (dKNDONLGHBH == null)
		{
			return;
		}
		uint num = dKNDONLGHBH.EOICOPLMKAL.BHPPBAAOGMK;
		uint nDJBNOBLPJJ = dKNDONLGHBH.MAIHPJHPLOI;
		uint jACONMNICNN = ((num == 0) ? dKNDONLGHBH.EOICOPLMKAL.BOHJCMEPBHO : num);
		BMMDFPOMILL.EAFKFOIONPD(gameObject, jACONMNICNN, nDJBNOBLPJJ);
		Transform transform = gameObject.transform.Find("Camera/Camera1");
		if (transform != null)
		{
			Camera component = transform.GetComponent<Camera>();
			if (component != null)
			{
				component.usePhysicalProperties = false;
				component.fieldOfView = LoungeHelper.OKCIGDAPKMO.CameraPreObj.KNMFKLCENMA();
			}
		}
		LoungeHelper.OKCIGDAPKMO.CameraPreObj.PDLJLNELPNK();
		gameObject.SetActive(value: true);
		if (!EFMLGFHCNNA.ContainsKey(gameObject.name))
		{
			EFMLGFHCNNA.set_Item(gameObject.name, gameObject);
		}
		gameObject.transform.localPosition = Vector3.zero;
		playableDirector = gameObject.GetComponent<PlayableDirector>();
		loungeModelHide = gameObject.GetComponent<FacilityLoungeModelHide>();
		loungeModelInteractHide = gameObject.GetComponent<FacilityLoungeModelInteractHide>();
		if (loungeModelHide != null)
		{
			loungeModelHide.KOBFMKENBEE(LoungeHelper.GMOEDEAPDJM.KOEFOKLCFDL());
		}
		FacilityLoungeModelShoe component2 = gameObject.GetComponent<FacilityLoungeModelShoe>();
		BNBIEELLEML.PEGMCKKFPEO(Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.LLJMDMEOLKJ, DKBJPIPBDLG.Dorm, component2);
		BNBIEELLEML.JHCNOAHBGPO(Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.LLJMDMEOLKJ, LABOCOANOLJ: true, component2);
		if (LoungeHelper.JNODPEICECO.JGEMOIFMFNM.LLJMDMEOLKJ == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals52.modelGameObject = LoungeHelper.JNODPEICECO.JGEMOIFMFNM.LLJMDMEOLKJ;
		JOMOBEMCGHL = CS_0024_003C_003E8__locals52.modelGameObject.GetComponent<ModelBonesGroup>();
		IEACMKBNCLB = CS_0024_003C_003E8__locals52.modelGameObject.GetComponent<ModelLgpBehaviour>();
		foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
		{
			if (output.sourceObject == null)
			{
				LoggerHelper.Info("timeline 节点为空， 人形Id = " + LoungeHelper.JNODPEICECO.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL);
			}
			else if (output.streamName == "Character")
			{
				playableDirector.SetGenericBinding(output.sourceObject, CS_0024_003C_003E8__locals52.modelGameObject);
			}
			else if (output.streamName.Contains("Weapon"))
			{
				playableDirector.SetGenericBinding(output.sourceObject, JOMOBEMCGHL.Weapon);
			}
			else if (output.streamName.Contains("Load Effect Track") || output.streamName.Contains("PlayerCostumeEffect"))
			{
				playableDirector.SetGenericBinding(output.sourceObject, IEACMKBNCLB);
			}
		}
		if (loungeModelHide != null)
		{
			loungeModelHide.GNIMJIMAIPG(JMIBAFKJDJF: false);
			if (!Singleton<CBKFICBBIIB>.Instance.MNNMOAFBDGA() && !Singleton<CBKFICBBIIB>.Instance.PIGKHMPKHDA())
			{
				LoungeHelper.OKCIGDAPKMO.CameraPreObj.HDOJAHIEOAE(loungeModelHide.BJGMANCPMDE(), loungeModelHide.CDHOBBLIFHF());
			}
		}
		HAKIGOJEICK();
		PCFNECBHMMF();
		BFBPCEMMIAM(CS_0024_003C_003E8__locals52.modelGameObject, CDPBOBJIDME);
		playableDirector.gameObject.SetActive(value: false);
		playableDirector.Stop();
		double num2 = 0.0;
		if (CurInteractData != null)
		{
			num2 = CurInteractData.BLNAOJMECEA;
		}
		IFBNKIHCEAC?.Dispose();
		IFBNKIHCEAC = Observable.Timer(TimeSpan.FromSeconds(num2)).Subscribe((long l) =>
		{
			if (CS_0024_003C_003E8__locals52.isIdle)
			{
				CS_0024_003C_003E8__locals52._003C_003E4__this.MMMLBFPJMDL = CS_0024_003C_003E8__locals52.dormFormationData.IHCHOJFOAAJ;
			}
			Singleton<IMKEPHDNLPG>.Instance.GOOHHNLMBDP((int)CS_0024_003C_003E8__locals52.dormFormationData.PAPJDGEPNMB);
			LoungeHelper.OKCIGDAPKMO.CameraObj.MFOBBBPJCLH();
			CS_0024_003C_003E8__locals52._003C_003E4__this.playableDirector.gameObject.SetActive(value: true);
			CS_0024_003C_003E8__locals52._003C_003E4__this.KINGMMNFNEF(CS_0024_003C_003E8__locals52._003C_003E4__this.playableDirector);
			LoungeHelper.JNODPEICECO.KBJKNDFOAPD();
			CS_0024_003C_003E8__locals52._003C_003E4__this.playableDirector.Play();
			if (!CS_0024_003C_003E8__locals52.isIdle && CS_0024_003C_003E8__locals52._003C_003E4__this.PFNDMOADGEA != null)
			{
				LoungeHelper.KJACOMLENAM.PPCBHCDODMI(CS_0024_003C_003E8__locals52._003C_003E4__this.PFNDMOADGEA, CS_0024_003C_003E8__locals52._003C_003E4__this.playableDirector, CS_0024_003C_003E8__locals52._003C_003E4__this.clipOffset);
			}
			CS_0024_003C_003E8__locals52._003C_003E4__this.KIIFJBIDENC(CS_0024_003C_003E8__locals52.timeLineName);
		});
		JLKBPLCDDFF?.Dispose();
		JLKBPLCDDFF = Observable.Timer(TimeSpan.FromSeconds(playableDirector.duration + num2)).Subscribe((long l) =>
		{
			CS_0024_003C_003E8__locals52._003C_003E4__this.AMLELLJIPFP(CS_0024_003C_003E8__locals52.modelGameObject);
			CS_0024_003C_003E8__locals52._003C_003E4__this.PFNDMOADGEA = null;
			CS_0024_003C_003E8__locals52._003C_003E4__this.OLHJAGLONMC = 0u;
			Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH = false;
			LoggerHelper.Info($"[Lounge Gift] 播放Timeline，清理数据！ IsLoveVowBattleBack = {Singleton<CBKFICBBIIB>.Instance.LAECOJEMGMH}");
			CS_0024_003C_003E8__locals52._003C_003E4__this.CKACAJBOEHD();
			if (CS_0024_003C_003E8__locals52._003C_003E4__this.playableDirector != null && !CS_0024_003C_003E8__locals52._003C_003E4__this.playableDirector.playableAsset.name.Contains("Idle"))
			{
				CS_0024_003C_003E8__locals52._003C_003E4__this.JNBJFAAAFJB();
			}
		});
	}
}
