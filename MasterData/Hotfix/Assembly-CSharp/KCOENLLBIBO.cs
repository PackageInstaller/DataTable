using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CriWare;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Audio.Debugger;
using LogEngine;
using UnityEngine;

public class KCOENLLBIBO
{
	private enum EJEFMNFKPCN
	{
		Stopped,
		Playing,
		Stopping
	}

	private sealed class CFIGFIGOAJE : IDisposable
	{
		private KCOENLLBIBO OGAHJJLDFAI;

		public CFIGFIGOAJE(KCOENLLBIBO AGFOOEIJDHF)
		{
			OGAHJJLDFAI = AGFOOEIJDHF;
		}

		public void Dispose()
		{
			KCOENLLBIBO oGAHJJLDFAI = OGAHJJLDFAI;
			if (oGAHJJLDFAI != null)
			{
				OGAHJJLDFAI = null;
				oGAHJJLDFAI.FJFDHHKKOOD--;
				if (oGAHJJLDFAI.ACIECADOCDA())
				{
					oGAHJJLDFAI.HGDKPACLMKN.Pause(oGAHJJLDFAI.FJFDHHKKOOD > 0 || oGAHJJLDFAI.BBHDOCFPOAP);
				}
			}
		}
	}

	private CriAtomExPlayback ODKKODJHNCN;

	private EJEFMNFKPCN BKCHDBMJAIL;

	private int PDAHOEJAMBA = -1;

	private string CPNMOMLBOFP = string.Empty;

	private string HLCHEOINHBH = string.Empty;

	protected CriAtomSource HGDKPACLMKN;

	private static CriAtomListener JDHAIABABKE;

	private CriAtomCueSheet MNLMBICNHBE;

	private string AGJIFNOMKDD = string.Empty;

	private Dictionary<string, List<CriAtomExPlayback>> ACFCLMAHAGB;

	private List<TweenerCore<float, float, FloatOptions>> OBODFAADEGD;

	private GameObject ADEEMNGBBNB;

	[CompilerGenerated]
	private string GJNNLCEPCKD__BackingField;

	[CompilerGenerated]
	private string GHJHKELLNDG__BackingField;

	[CompilerGenerated]
	private string DNCFJPPPGIE__BackingField;

	[CompilerGenerated]
	private bool PIBEDKCCLLM__BackingField;

	[CompilerGenerated]
	private GameObject DBAAKDNBMEI__BackingField;

	private int JBIFKPDJEFL = 32;

	private int ECPEEKMCMHN = 4;

	private int DINJEBDPHPA = 112000;

	private bool INKBJLOLIPL = true;

	private uint MNNBGKPBAKA = 102u;

	private int FJFDHHKKOOD;

	private bool BBHDOCFPOAP;

	public bool CMELENIJGGP => BKCHDBMJAIL == EJEFMNFKPCN.Playing;

	public CriAtomSource BIOFEJMNAIB => HGDKPACLMKN;

	public string HKPADPIGLBO
	{
		[CompilerGenerated]
		get
		{
			return GJNNLCEPCKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GJNNLCEPCKD__BackingField = value;
		}
	}

	public string OOEKNEHEPBC
	{
		[CompilerGenerated]
		get
		{
			return GHJHKELLNDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GHJHKELLNDG__BackingField = value;
		}
	}

	public string EJKPBOMFDHE
	{
		[CompilerGenerated]
		get
		{
			return DNCFJPPPGIE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNCFJPPPGIE__BackingField = value;
		}
	}

	public bool HBNIDHGPPGB
	{
		[CompilerGenerated]
		get
		{
			return PIBEDKCCLLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIBEDKCCLLM__BackingField = value;
		}
	}

	public string PNLCPAFLONK
	{
		get
		{
			if (!(HGDKPACLMKN != null))
			{
				return string.Empty;
			}
			return HGDKPACLMKN.cueSheet ?? string.Empty;
		}
	}

	public string FNICJBAIKNC
	{
		get
		{
			if (!string.IsNullOrEmpty(AGJIFNOMKDD))
			{
				return AGJIFNOMKDD;
			}
			if (!(HGDKPACLMKN != null))
			{
				return string.Empty;
			}
			return HGDKPACLMKN.cueName ?? string.Empty;
		}
	}

	public GameObject EEHHMBHFPHL
	{
		[CompilerGenerated]
		get
		{
			return DBAAKDNBMEI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBAAKDNBMEI__BackingField = value;
		}
	}

	public GameObject MLLNNPOCEDM => ADEEMNGBBNB;

	public float JKGKBGCPPDN => ACIECADOCDA() ? (HGDKPACLMKN.time - HGDKPACLMKN.startTime) : 0;

	public float NGIIIJKBPKB
	{
		get
		{
			if (!(HGDKPACLMKN != null))
			{
				return 0f;
			}
			return HGDKPACLMKN.volume;
		}
		set
		{
			if (!(HGDKPACLMKN != null))
			{
				return;
			}
			HGDKPACLMKN.volume = value;
			foreach (KeyValuePair<string, List<CriAtomExPlayback>> item in ACFCLMAHAGB)
			{
				List<CriAtomExPlayback> value2 = item.Value;
				for (int i = 0; i < value2.Count; i++)
				{
					if (value2.get_Item(i).status != CriAtomExPlayback.Status.Removed)
					{
						HGDKPACLMKN.player.Update(value2.get_Item(i));
					}
				}
			}
		}
	}

	public string KAILFNFONHF
	{
		get
		{
			return AGJIFNOMKDD;
		}
		set
		{
			AGJIFNOMKDD = value;
		}
	}

	public KCOENLLBIBO(GameObject IIHMKDNGOAA, string GHOCLKEHJFJ = null)
	{
		ADEEMNGBBNB = IIHMKDNGOAA;
		HKPADPIGLBO = (string.IsNullOrEmpty(GHOCLKEHJFJ) ? ("Wrapper:" + ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.name : "null")) : GHOCLKEHJFJ);
		HGDKPACLMKN = IIHMKDNGOAA.AddComponent<CriAtomSource>();
		HGDKPACLMKN.pitch = 1f;
		ACFCLMAHAGB = new Dictionary<string, List<CriAtomExPlayback>>();
		OBODFAADEGD = new List<TweenerCore<float, float, FloatOptions>>();
		if (CriWareAudioController.IMEHFOJFKKB != null && CriWareAudioController.IMEHFOJFKKB.OOPPNBJJIKG != null)
		{
			CriWareAudioController.IMEHFOJFKKB.OOPPNBJJIKG.Add(this);
		}
		else
		{
			LoggerHelper.Error("[CriAtom Audio] CriWareAudioController 未初始化，GFCriSourceWrapper 管理出现遗漏！");
		}
	}

	public void JHENHLGGMBK()
	{
		if (BKCHDBMJAIL != EJEFMNFKPCN.Stopped)
		{
			if (ODKKODJHNCN.status != CriAtomExPlayback.Status.Removed)
			{
				ODKKODJHNCN.Stop();
			}
			HLKIDLANILH();
		}
	}

	public void OHKDNFGBAFH(float LMPKNNDBFFF)
	{
		OPEEGCMBBFD(LMPKNNDBFFF, HGDKPACLMKN.volume, 0f, CJBILJDKPJK);
	}

	public bool ACIECADOCDA()
	{
		if (HGDKPACLMKN != null)
		{
			return MNLMBICNHBE != null;
		}
		return false;
	}

	public void NOGGAKBFGOH(string BDIEBJOKKBI, string LOFOELMBDBM)
	{
		string key = BDIEBJOKKBI + "#" + LOFOELMBDBM;
		if (!ACFCLMAHAGB.ContainsKey(key))
		{
			return;
		}
		List<CriAtomExPlayback> list = ACFCLMAHAGB.get_Item(key);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).status != CriAtomExPlayback.Status.Removed)
			{
				list.get_Item(i).Stop();
			}
		}
		list.Clear();
	}

	public void LMLALMPMKGB()
	{
		OOEKNEHEPBC = PNLCPAFLONK;
		EJKPBOMFDHE = FNICJBAIKNC;
		HBNIDHGPPGB = CMELENIJGGP;
		if (OBODFAADEGD != null)
		{
			for (int i = 0; i < OBODFAADEGD.Count; i++)
			{
				if (OBODFAADEGD.get_Item(i) != null)
				{
					OBODFAADEGD.get_Item(i).Kill();
				}
			}
			OBODFAADEGD.Clear();
		}
		if (HGDKPACLMKN != null && HGDKPACLMKN.player != null)
		{
			HGDKPACLMKN.player.Stop(ignoresReleaseTime: true);
		}
		HLKIDLANILH();
		AGJIFNOMKDD = string.Empty;
		if (HGDKPACLMKN != null)
		{
			HGDKPACLMKN.cueName = string.Empty;
		}
		if (ACFCLMAHAGB != null)
		{
			ACFCLMAHAGB.Clear();
		}
	}

	private void HLKIDLANILH()
	{
		BKCHDBMJAIL = EJEFMNFKPCN.Stopped;
		PDAHOEJAMBA = -1;
		CPNMOMLBOFP = string.Empty;
		HLCHEOINHBH = string.Empty;
	}

	public void DJKLHPADOED(string JKHGACPNEMP, string NKBLLIDEIHL)
	{
		DJKLHPADOED(JKHGACPNEMP, NKBLLIDEIHL, FFBAJAHKMAG: false);
	}

	public void IJBDKCAEGLB(string BDIEBJOKKBI, string LOFOELMBDBM)
	{
		string key = BDIEBJOKKBI + "#" + LOFOELMBDBM;
		if (!ACFCLMAHAGB.ContainsKey(key))
		{
			return;
		}
		List<CriAtomExPlayback> list = ACFCLMAHAGB.get_Item(key);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).status != CriAtomExPlayback.Status.Removed)
			{
				list.get_Item(i).Pause();
			}
		}
	}

	public void JDLJIDIBGKK(float LMPKNNDBFFF, float NGIIIJKBPKB)
	{
		OPEEGCMBBFD(LMPKNNDBFFF, HGDKPACLMKN.volume, NGIIIJKBPKB);
	}

	public void JJJMAPNEALD(float LMPKNNDBFFF, float NGIIIJKBPKB)
	{
		OPEEGCMBBFD(LMPKNNDBFFF, 0f, NGIIIJKBPKB);
	}

	private CriAtomExPlayback PADJHECFOCO(string KAILFNFONHF, float GMLNMKJCLGK = 1f, bool NDEAOPLJDLI = false, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.NoneCategory)
	{
		if (ACIECADOCDA() && CriWareAudioController.JLFPOIIBFIG)
		{
			if (MNLMBICNHBE.acb != null && MNLMBICNHBE.acb.Exists(KAILFNFONHF))
			{
				AGJIFNOMKDD = KAILFNFONHF;
				CriAtomExPlayback criAtomExPlayback = HGDKPACLMKN.Play(KAILFNFONHF);
				if (FJFDHHKKOOD > 0)
				{
					HGDKPACLMKN.Pause(sw: true);
				}
				if (AudioVisualizationDebugger.IMEHFOJFKKB != null)
				{
					AudioVisualizationDebugger.DDNBCPJIDHG(HGDKPACLMKN.cueSheet, KAILFNFONHF, HGDKPACLMKN.gameObject, PAPJDGEPNMB, criAtomExPlayback);
				}
				CriWareAudioController.OFHFACACAKI("Play audio acb: " + HGDKPACLMKN.cueSheet + " cue: " + KAILFNFONHF);
				if (HGDKPACLMKN.player == null)
				{
					return criAtomExPlayback;
				}
				OLPFOKKDEPO(HGDKPACLMKN.player, GMLNMKJCLGK, NDEAOPLJDLI);
				HGDKPACLMKN.player.Update(criAtomExPlayback);
				string key = MNLMBICNHBE.name + "#" + KAILFNFONHF;
				if (ACFCLMAHAGB.ContainsKey(key))
				{
					List<CriAtomExPlayback> list = ACFCLMAHAGB.get_Item(key);
					if (list.Count > 20)
					{
						for (int num = list.Count - 1; num >= 0; num--)
						{
							if (list.get_Item(num).status == CriAtomExPlayback.Status.Removed)
							{
								list.Remove(list.get_Item(num));
							}
						}
					}
					ACFCLMAHAGB.get_Item(key).Add(criAtomExPlayback);
				}
				else
				{
					List<CriAtomExPlayback> list2 = new List<CriAtomExPlayback>();
					list2.Add(criAtomExPlayback);
					ACFCLMAHAGB.set_Item(key, list2);
				}
				return criAtomExPlayback;
			}
			Debug.LogError(MNLMBICNHBE.name + "中找不到" + KAILFNFONHF);
		}
		return new CriAtomExPlayback(uint.MaxValue);
	}

	protected virtual void DHIMNALIMOA(string LOFOELMBDBM, byte[] GNOBKCPGPKN, string HKENJMAADJK, CriFsBinder GGHPDKPHNIJ = null)
	{
		if (GNOBKCPGPKN == null)
		{
			MGJJGHMJKJA(null);
			return;
		}
		CriAtomCueSheet cueSheet = CriAtom.GetCueSheet(LOFOELMBDBM);
		MGJJGHMJKJA((cueSheet != null) ? cueSheet : CriAtom.AddCueSheet(LOFOELMBDBM, GNOBKCPGPKN, HKENJMAADJK));
	}

	public void HOJDHDDENCK()
	{
		foreach (TweenerCore<float, float, FloatOptions> item in OBODFAADEGD)
		{
			item.Pause();
		}
	}

	internal void DJKLHPADOED(string JKHGACPNEMP, string NKBLLIDEIHL, bool FFBAJAHKMAG)
	{
		if (!string.IsNullOrEmpty(JKHGACPNEMP) && !string.IsNullOrEmpty(NKBLLIDEIHL) && !(HGDKPACLMKN == null) && HGDKPACLMKN.player != null)
		{
			HGDKPACLMKN.player.SetSelectorLabel(JKHGACPNEMP, NKBLLIDEIHL);
		}
	}

	public void KJHIMHFJBPI(ushort IHCHOJFOAAJ, float IMBDBDFDNLH)
	{
		if (HGDKPACLMKN != null)
		{
			HGDKPACLMKN.SetAisacControl(IHCHOJFOAAJ, IMBDBDFDNLH);
		}
	}

	public void BJHMPLCMDPP(Action<CriAtomSourceBase.Status> JJKNCOLEFOO)
	{
	}

	public void ICNMFDFDONO()
	{
		if (!(HGDKPACLMKN == null) && HGDKPACLMKN.player != null)
		{
			HGDKPACLMKN.player.ClearSelectorLabels();
		}
	}

	protected virtual void DHIMNALIMOA(string LOFOELMBDBM)
	{
		CriAtomCueSheet cueSheet = CriAtom.GetCueSheet(LOFOELMBDBM);
		if (cueSheet != null)
		{
			MGJJGHMJKJA(cueSheet);
		}
	}

	private void CJBILJDKPJK()
	{
		BGEOHDGJPOC();
		if (HGDKPACLMKN.gameObject != null && !HGDKPACLMKN.gameObject.name.Contains("AudioSystem"))
		{
			UnityEngine.Object.Destroy(HGDKPACLMKN.gameObject);
		}
	}

	public IDisposable MFOFPDFGOMD()
	{
		if (FJFDHHKKOOD == 0)
		{
			BBHDOCFPOAP = ACIECADOCDA() && GABIINNFGKN();
		}
		FJFDHHKKOOD++;
		if (ACIECADOCDA())
		{
			HGDKPACLMKN.Pause(sw: true);
		}
		return new CFIGFIGOAJE(this);
	}

	public void BGEOHDGJPOC()
	{
		HGDKPACLMKN.Stop();
		JDHAIABABKE = null;
		if (CriWareAudioController.IMEHFOJFKKB != null && CriWareAudioController.IMEHFOJFKKB.OOPPNBJJIKG != null)
		{
			CriWareAudioController.IMEHFOJFKKB.OOPPNBJJIKG.Remove(this);
		}
	}

	public void HLJGLPENMFM(float OFMJKELJMAL)
	{
		if (BKCHDBMJAIL != EJEFMNFKPCN.Stopped && !(HGDKPACLMKN == null) && HGDKPACLMKN.player != null)
		{
			OFMJKELJMAL = Mathf.Max(0.01f, OFMJKELJMAL);
			HGDKPACLMKN.player.SetPlaybackRatio(OFMJKELJMAL);
			if (ODKKODJHNCN.status != CriAtomExPlayback.Status.Removed)
			{
				HGDKPACLMKN.player.Update(ODKKODJHNCN);
			}
		}
	}

	public void NAAPLBGIPGN()
	{
		foreach (TweenerCore<float, float, FloatOptions> item in OBODFAADEGD)
		{
			item.Complete(withCallbacks: true);
		}
		OBODFAADEGD.Clear();
	}

	private void OPEEGCMBBFD(float LMPKNNDBFFF, float FEJNILNCPEL, float BHPNAHLMIHE, TweenCallback JJKNCOLEFOO = null)
	{
		HGDKPACLMKN.volume = FEJNILNCPEL;
		TweenerCore<float, float, FloatOptions> item = FLDPHCBCHLC.BKEFJIPAPEF(EDLPBBOLADA, NNNPEGHMBMN, BHPNAHLMIHE, LMPKNNDBFFF, JJKNCOLEFOO);
		OBODFAADEGD.Add(item);
	}

	public void DDEHBOGJFCP()
	{
		NAAPLBGIPGN();
		BGEOHDGJPOC();
		if (ADEEMNGBBNB != null && !ADEEMNGBBNB.name.Contains("AudioSystem"))
		{
			UnityEngine.Object.Destroy(ADEEMNGBBNB);
		}
	}

	private static uint NKPLEKDGODJ()
	{
		return CriWareAudioController.s_StandardVoicePool.identifier;
	}

	private float EDLPBBOLADA()
	{
		return HGDKPACLMKN.volume;
	}

	protected virtual void MGJJGHMJKJA(CriAtomCueSheet EMMOGKMBEIP)
	{
		if (MNLMBICNHBE != EMMOGKMBEIP && EMMOGKMBEIP.acb != null)
		{
			MNLMBICNHBE = EMMOGKMBEIP;
		}
	}

	public void NIMEGOOGNJF(string BDIEBJOKKBI, string LOFOELMBDBM)
	{
		string key = BDIEBJOKKBI + "#" + LOFOELMBDBM;
		if (!ACFCLMAHAGB.ContainsKey(key))
		{
			return;
		}
		List<CriAtomExPlayback> list = ACFCLMAHAGB.get_Item(key);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).status != CriAtomExPlayback.Status.Removed)
			{
				list.get_Item(i).Resume(CriAtomEx.ResumeMode.PausedPlayback);
			}
		}
	}

	public void OFCHJEBIIKP()
	{
		JHENHLGGMBK();
		if (ACIECADOCDA())
		{
			HGDKPACLMKN.Stop();
		}
		AGJIFNOMKDD = string.Empty;
		ACFCLMAHAGB.Clear();
	}

	public void KJHIMHFJBPI(string BEFHOJLAKLN, float IMBDBDFDNLH)
	{
		if (HGDKPACLMKN != null)
		{
			HGDKPACLMKN.SetAisacControl(BEFHOJLAKLN, IMBDBDFDNLH);
		}
	}

	private void OLPFOKKDEPO(CriAtomExPlayer FOKCCMBPPMC, float GMLNMKJCLGK = 1f, bool NDEAOPLJDLI = false)
	{
		if (NDEAOPLJDLI)
		{
			return;
		}
		if (CriWareAudioController.s_StandardVoicePool == null)
		{
			CriWareAudioController.s_StandardVoicePool = new CriAtomExStandardVoicePool(JBIFKPDJEFL, ECPEEKMCMHN, DINJEBDPHPA, INKBJLOLIPL, MNNBGKPBAKA);
			if (!IFONOONFFFM.DHJHGPKPPKI())
			{
				CriWareAudioController.s_StandardVoicePool.AttachDspTimeStretch();
			}
		}
		uint voicePoolIdentifier = NKPLEKDGODJ();
		FOKCCMBPPMC.SetVoicePoolIdentifier(voicePoolIdentifier);
		FOKCCMBPPMC.SetDspTimeStretchRatio(1f / GMLNMKJCLGK);
		FOKCCMBPPMC.UpdateAll();
	}

	public void PADJHECFOCO(string EMMOGKMBEIP, string KAILFNFONHF, float GMLNMKJCLGK = 1f, bool NDEAOPLJDLI = false, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.NoneCategory)
	{
		AABFIFIOGNH(EMMOGKMBEIP, KAILFNFONHF, GMLNMKJCLGK, NDEAOPLJDLI, PAPJDGEPNMB);
	}

	public bool GCKEKIHDCJN()
	{
		if (HGDKPACLMKN.status != CriAtomSourceBase.Status.Playing)
		{
			return HGDKPACLMKN.status == CriAtomSourceBase.Status.Prep;
		}
		return true;
	}

	public void AJPGBLPCBJB(string EMMOGKMBEIP, string KAILFNFONHF, int EHHGIPJCGNJ, int LBHNIGPAMBA, float OFMJKELJMAL, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.NoneCategory)
	{
		if (!CriWareAudioController.JLFPOIIBFIG || HGDKPACLMKN == null)
		{
			return;
		}
		CriAtomCueSheet cueSheet = CriAtom.GetCueSheet(EMMOGKMBEIP);
		if (cueSheet == null || cueSheet.acb == null)
		{
			return;
		}
		MGJJGHMJKJA(cueSheet);
		if (MNLMBICNHBE == null || MNLMBICNHBE.acb == null || !MNLMBICNHBE.acb.Exists(KAILFNFONHF))
		{
			LoggerHelper.Error(EMMOGKMBEIP + "中找不到" + KAILFNFONHF);
		}
		else
		{
			if (HGDKPACLMKN.player == null)
			{
				return;
			}
			if (BKCHDBMJAIL == EJEFMNFKPCN.Playing)
			{
				if (CPNMOMLBOFP == EMMOGKMBEIP && HLCHEOINHBH == KAILFNFONHF)
				{
					HLJGLPENMFM(OFMJKELJMAL);
					return;
				}
				JHENHLGGMBK();
			}
			else if (BKCHDBMJAIL == EJEFMNFKPCN.Stopping)
			{
				JHENHLGGMBK();
			}
			HGDKPACLMKN.cueSheet = EMMOGKMBEIP;
			HGDKPACLMKN.cueName = KAILFNFONHF;
			AGJIFNOMKDD = KAILFNFONHF;
			CPNMOMLBOFP = EMMOGKMBEIP;
			HLCHEOINHBH = KAILFNFONHF;
			PDAHOEJAMBA = LBHNIGPAMBA;
			BKCHDBMJAIL = EJEFMNFKPCN.Playing;
			OFMJKELJMAL = Mathf.Max(0.01f, OFMJKELJMAL);
			HGDKPACLMKN.player.SetFirstBlockIndex(EHHGIPJCGNJ);
			HGDKPACLMKN.player.SetPlaybackRatio(OFMJKELJMAL);
			ODKKODJHNCN = HGDKPACLMKN.Play(KAILFNFONHF);
			if (AudioVisualizationDebugger.IMEHFOJFKKB != null)
			{
				AudioVisualizationDebugger.DDNBCPJIDHG(HGDKPACLMKN.cueSheet, KAILFNFONHF, HGDKPACLMKN.gameObject, PAPJDGEPNMB, ODKKODJHNCN);
			}
			CriWareAudioController.OFHFACACAKI("Play block loop audio acb: " + HGDKPACLMKN.cueSheet + " cue: " + KAILFNFONHF);
			HGDKPACLMKN.player.Update(ODKKODJHNCN);
		}
	}

	public void PGFMLACEBOF(string JKHGACPNEMP, string NKBLLIDEIHL)
	{
		if (!string.IsNullOrEmpty(JKHGACPNEMP) && !string.IsNullOrEmpty(NKBLLIDEIHL) && (!JKHGACPNEMP.Equals(CriWareAudioController.CurBGMSelector) || !NKBLLIDEIHL.Equals(CriWareAudioController.CurBGMLabel)))
		{
			HGDKPACLMKN.player.SetSelectorLabel(JKHGACPNEMP, NKBLLIDEIHL);
			CriWareAudioController.CurBGMSelector = JKHGACPNEMP;
			CriWareAudioController.CurBGMLabel = NKBLLIDEIHL;
		}
	}

	public void FANBMNGPLKC(bool PLMIMIKOJCG)
	{
		BBHDOCFPOAP = PLMIMIKOJCG;
		if (ACIECADOCDA())
		{
			HGDKPACLMKN.Pause(PLMIMIKOJCG || FJFDHHKKOOD > 0);
		}
	}

	public bool BHKKAKIGOPD(string BDIEBJOKKBI, string GAOLLCBEAPP)
	{
		string key = BDIEBJOKKBI + "#" + GAOLLCBEAPP;
		if (ACFCLMAHAGB.ContainsKey(key))
		{
			foreach (CriAtomExPlayback item in ACFCLMAHAGB.get_Item(key))
			{
				if (item.status != CriAtomExPlayback.Status.Removed)
				{
					return true;
				}
			}
		}
		return false;
	}

	public CriAtomExPlayback AABFIFIOGNH(string EMMOGKMBEIP, string KAILFNFONHF, float GMLNMKJCLGK = 1f, bool NDEAOPLJDLI = false, PIHHLFFNOCK PAPJDGEPNMB = PIHHLFFNOCK.NoneCategory)
	{
		if (!ACIECADOCDA())
		{
			if (Application.loadedLevelName == "HotUpdate")
			{
				return new CriAtomExPlayback(uint.MaxValue);
			}
			MGJJGHMJKJA(CriAtom.GetCueSheet(EMMOGKMBEIP));
		}
		if (ACIECADOCDA())
		{
			CriAtomCueSheet cueSheet = CriAtom.GetCueSheet(EMMOGKMBEIP);
			if (cueSheet != null)
			{
				MGJJGHMJKJA(cueSheet);
				HGDKPACLMKN.cueSheet = EMMOGKMBEIP;
				HGDKPACLMKN.cueName = KAILFNFONHF;
				CriAtomExPlayback result = PADJHECFOCO(KAILFNFONHF, GMLNMKJCLGK, NDEAOPLJDLI, PAPJDGEPNMB);
				if ((bool)DebugCenter.Instance && DebugCenter.Instance.AudioDebugger)
				{
					CGBMGEDJEOK.DOJNJLNOHIF(EMMOGKMBEIP, KAILFNFONHF, EEHHMBHFPHL);
				}
				return result;
			}
		}
		return new CriAtomExPlayback(uint.MaxValue);
	}

	public void KHIOLIAGKHI(GameObject OLHEHALKJGM, Transform HLELLNIOIBA, bool DOPNDNCHIAB = true)
	{
		HGDKPACLMKN.use3dPositioning = true;
		EEHHMBHFPHL = OLHEHALKJGM;
		if (HLELLNIOIBA != null)
		{
			JDHAIABABKE = HLELLNIOIBA.GetComponent<CriAtomListener>();
			if (JDHAIABABKE == null)
			{
				JDHAIABABKE = HLELLNIOIBA.gameObject.AddComponent<CriAtomListener>();
			}
			JDHAIABABKE.enabled = DOPNDNCHIAB;
		}
	}

	private void NNNPEGHMBMN(float IMBDBDFDNLH)
	{
		HGDKPACLMKN.volume = IMBDBDFDNLH;
		HGDKPACLMKN.player.UpdateAll();
	}

	public void MMCPPIGNDEC()
	{
		if (BKCHDBMJAIL == EJEFMNFKPCN.Playing)
		{
			if (ODKKODJHNCN.status == CriAtomExPlayback.Status.Removed)
			{
				HLKIDLANILH();
			}
			else if (PDAHOEJAMBA >= 0)
			{
				ODKKODJHNCN.SetNextBlockIndex(PDAHOEJAMBA);
				BKCHDBMJAIL = EJEFMNFKPCN.Stopping;
			}
			else
			{
				JHENHLGGMBK();
			}
		}
	}

	internal bool IMIHGEPEBJD(string BDIEBJOKKBI, string IPOOHDCBDBG, out bool AJFOPBEKJPA)
	{
		AJFOPBEKJPA = false;
		if (!ACFCLMAHAGB.TryGetValue(BDIEBJOKKBI + "#" + IPOOHDCBDBG, out var value))
		{
			return false;
		}
		bool result = false;
		foreach (CriAtomExPlayback item in value)
		{
			if (item.id != uint.MaxValue)
			{
				CriAtomExPlayback.Status status = item.status;
				if (status == CriAtomExPlayback.Status.Playing && !item.IsPaused())
				{
					AJFOPBEKJPA = true;
					return true;
				}
				if (status == CriAtomExPlayback.Status.Prep || status == CriAtomExPlayback.Status.Playing)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public void ELMNDGKCNLP()
	{
		foreach (TweenerCore<float, float, FloatOptions> item in OBODFAADEGD)
		{
			item.Play();
		}
	}

	public bool GABIINNFGKN()
	{
		if (ACIECADOCDA())
		{
			return HGDKPACLMKN.IsPaused();
		}
		return true;
	}

	public bool OOGHAKHGJBF(string LOFOELMBDBM)
	{
		return CriAtom.GetCueSheet(LOFOELMBDBM) != null;
	}
}
