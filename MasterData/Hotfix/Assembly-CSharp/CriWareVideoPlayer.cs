using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using CriWare;
using CriWare.CriMana;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class CriWareVideoPlayer : MonoBehaviour
{
	public delegate void PCFEBAIIHAE();

	[CompilerGenerated]
	private sealed class FNOCPNNEDOL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CriWareVideoPlayer _003C_003E4__this;

		public string path;

		private CriFsBindRequest _003Crequest_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*OpCode not supported: Nop*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*OpCode not supported: Nop*/;
			}
		}

		[DebuggerHidden]
		public FNOCPNNEDOL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			CriWareVideoPlayer criWareVideoPlayer = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				criWareVideoPlayer.HPBMKAMLGNF();
				_003Crequest_003E5__2 = CriFsUtility.BindCpk(criWareVideoPlayer.GGHPDKPHNIJ, path);
				criWareVideoPlayer.NEPODLMFKCP = _003Crequest_003E5__2.bindId;
				_003C_003E2__current = _003Crequest_003E5__2.WaitForDone(criWareVideoPlayer);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (_003Crequest_003E5__2.error != null)
				{
					criWareVideoPlayer.HPBMKAMLGNF();
				}
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private CriManaMovieControllerForUI AIBHJGACMFL;

	private string APLACELBNKM;

	private CriFsBinder GGHPDKPHNIJ;

	private uint NEPODLMFKCP;

	private PCFEBAIIHAE IFMCNHNFIFA;

	private int JKPCFHNLHOO;

	private bool OBPLMEPFPCN;

	private uint[] LJEOPJBBCPO;

	private bool ACOCBLACEKF;

	private float FFMHBPLEHJO;

	private float HHPBKBJPNJH;

	private string FFLDEMOBLEL;

	[CompilerGenerated]
	private Text JKELPCOONEC__BackingField;

	[CompilerGenerated]
	private Transform CFGOLHEAMBG__BackingField;

	[CompilerGenerated]
	private Image MOOPAOKKKHB__BackingField;

	[CompilerGenerated]
	private Image OGHHFJICCBF__BackingField;

	[CompilerGenerated]
	private Image LGHFKMBGCMG__BackingField;

	[CompilerGenerated]
	private Image PKFIFJMILAG__BackingField;

	[CompilerGenerated]
	private Image OHPMONBPFCM__BackingField;

	[CompilerGenerated]
	private Image HPMGOJEOAEN__BackingField;

	private float LDOECPKGPFO;

	public Text NGBCGJBPMBD
	{
		[CompilerGenerated]
		private get
		{
			return JKELPCOONEC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JKELPCOONEC__BackingField = value;
		}
	}

	public Transform FJJGJFPOBAL
	{
		[CompilerGenerated]
		private get
		{
			return CFGOLHEAMBG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CFGOLHEAMBG__BackingField = value;
		}
	}

	public Image IDNBPODFBDN
	{
		[CompilerGenerated]
		private get
		{
			return MOOPAOKKKHB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MOOPAOKKKHB__BackingField = value;
		}
	}

	public Image GCLDFMJHMOP
	{
		[CompilerGenerated]
		private get
		{
			return OGHHFJICCBF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OGHHFJICCBF__BackingField = value;
		}
	}

	public Image ENJPCDDKOLI
	{
		[CompilerGenerated]
		private get
		{
			return LGHFKMBGCMG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LGHFKMBGCMG__BackingField = value;
		}
	}

	public Image OKKCGJEJFJK
	{
		[CompilerGenerated]
		private get
		{
			return PKFIFJMILAG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PKFIFJMILAG__BackingField = value;
		}
	}

	public Image FCPBJHBFBOC
	{
		[CompilerGenerated]
		private get
		{
			return OHPMONBPFCM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OHPMONBPFCM__BackingField = value;
		}
	}

	public Image CJEEGDLMOMK
	{
		[CompilerGenerated]
		private get
		{
			return HPMGOJEOAEN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HPMGOJEOAEN__BackingField = value;
		}
	}

	public void EFOFNHDAKPN(int ELNHEKLHDIE = -1)
	{
		EBCJIPKAPGO.NAFICIOGPPL(ECACABAAFDJ: true);
		PDFLFLFOGHE(ELNHEKLHDIE);
		AIBHJGACMFL.player.SetFile(null, APLACELBNKM);
		AIBHJGACMFL.player.Prepare();
	}

	public void FANBMNGPLKC()
	{
		AIBHJGACMFL.player.Pause(sw: true);
	}

	private void HPBMKAMLGNF()
	{
		if (NEPODLMFKCP != 0)
		{
			CriFsBinder.Unbind(NEPODLMFKCP);
			NEPODLMFKCP = 0u;
		}
	}

	private void OnDisable()
	{
		EECHJBEKAJE();
		HPBMKAMLGNF();
		if (GGHPDKPHNIJ != null)
		{
			GGHPDKPHNIJ.Dispose();
		}
		GGHPDKPHNIJ = null;
		AIBHJGACMFL.player.OnSubtitleChanged -= NONHLBJKALM;
	}

	[CompilerGenerated]
	private void OECJAELNKJG(object BPHHALPPCME)
	{
		AIBHJGACMFL.Play();
	}

	public void EKELMLFAEFL()
	{
		AIBHJGACMFL.player.Pause(sw: false);
	}

	public void FBNIEJHCNNE(string LJOKKHADJFE)
	{
		APLACELBNKM = Application.dataPath.Substring(0, Application.dataPath.Length - 6) + LJOKKHADJFE;
	}

	private void Awake()
	{
		AIBHJGACMFL = gameObject.GetComponent<CriManaMovieControllerForUI>();
		if (AIBHJGACMFL == null)
		{
			AIBHJGACMFL = gameObject.AddComponent<CriManaMovieControllerForUI>();
		}
	}

	private void BMMPMHGKLEF()
	{
		if (JKPCFHNLHOO == 0)
		{
			return;
		}
		if (JKPCFHNLHOO < 0)
		{
			if (AIBHJGACMFL.player.GetDisplayedFrameNo() + 5 >= AIBHJGACMFL.player.movieInfo.totalFrames)
			{
				OFCHJEBIIKP(HMCMLOPFEEN: false);
			}
		}
		else if (JKPCFHNLHOO < AIBHJGACMFL.player.GetDisplayedFrameNo())
		{
			OFCHJEBIIKP(HMCMLOPFEEN: false);
		}
	}

	private void OnEnable()
	{
	}

	public void OFCHJEBIIKP(bool HMCMLOPFEEN = true)
	{
		LoggerHelper.Info($"[CriWare Video] VideoPlayer 主动停止视频, Status:{AIBHJGACMFL.player.status}");
		EBCJIPKAPGO.NAFICIOGPPL(ECACABAAFDJ: false);
		if (HMCMLOPFEEN)
		{
			MADCBNCFEGO();
		}
		CriWareAudioController.MJDOJEGJIJG(AIHNDAKLADB: false, ACOCBLACEKF);
		AIBHJGACMFL.player.Stop();
		PBFFJGGCJIH.EJNKPKMMPMK(AIBHJGACMFL.player);
	}

	public CriWareVideoPlayer()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void MADCBNCFEGO()
	{
		if (LJEOPJBBCPO != null)
		{
			uint[] lJEOPJBBCPO = LJEOPJBBCPO;
			for (int i = 0; i < lJEOPJBBCPO.Length; i++)
			{
				CGBMGEDJEOK.BGDBJAEOCMN((int)lJEOPJBBCPO[i]);
			}
			LJEOPJBBCPO = null;
		}
	}

	public bool GCKEKIHDCJN()
	{
		if (AIBHJGACMFL == null || AIBHJGACMFL.player == null)
		{
			return false;
		}
		return AIBHJGACMFL.player.status == Player.Status.Playing;
	}

	[IteratorStateMachine(typeof(FNOCPNNEDOL))]
	private IEnumerator JBBMINNMCBP(string LJOKKHADJFE, int BIJJCGOFGCD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FNOCPNNEDOL(0)
		{
			_003C_003E4__this = this,
			path = LJOKKHADJFE
		};
	}

	public void GCOIBHGFMOC()
	{
		if (AIBHJGACMFL != null)
		{
			OnDisable();
		}
	}

	private void Update()
	{
		if ((object)AIBHJGACMFL == null || AIBHJGACMFL.player == null)
		{
			return;
		}
		switch (AIBHJGACMFL.player.status)
		{
		case Player.Status.Playing:
			BMMPMHGKLEF();
			break;
		case Player.Status.PlayEnd:
			LoggerHelper.Info("[CriWare Video] CriWareVideoPlayer play end. ClipPath:" + APLACELBNKM);
			EBCJIPKAPGO.NAFICIOGPPL(ECACABAAFDJ: false);
			CriWareAudioController.MJDOJEGJIJG(AIHNDAKLADB: false, ACOCBLACEKF);
			PBFFJGGCJIH.EJNKPKMMPMK(AIBHJGACMFL.player);
			AIBHJGACMFL.player.Stop();
			break;
		case Player.Status.Stop:
			LoggerHelper.Info("[CriWare Video] CriWareVideoPlayer stop. ClipPath:" + APLACELBNKM);
			EBCJIPKAPGO.NAFICIOGPPL(ECACABAAFDJ: false);
			CriWareAudioController.MJDOJEGJIJG(AIHNDAKLADB: false, ACOCBLACEKF);
			PBFFJGGCJIH.EJNKPKMMPMK(AIBHJGACMFL.player);
			AIBHJGACMFL.player.Dispose();
			if (NGBCGJBPMBD != null)
			{
				NGBCGJBPMBD.text = string.Empty;
			}
			if (IFMCNHNFIFA != null)
			{
				IFMCNHNFIFA();
				IFMCNHNFIFA = null;
			}
			UnityEngine.Object.Destroy(AIBHJGACMFL);
			break;
		case Player.Status.Error:
			LoggerHelper.Error("[CriWare Video] CriWareVideoPlayer error! ClipPath:" + APLACELBNKM);
			EBCJIPKAPGO.NAFICIOGPPL(ECACABAAFDJ: false);
			CriWareAudioController.MJDOJEGJIJG(AIHNDAKLADB: false, ACOCBLACEKF);
			PBFFJGGCJIH.EJNKPKMMPMK(AIBHJGACMFL.player);
			MADCBNCFEGO();
			AIBHJGACMFL.player.Dispose();
			NGBCGJBPMBD.text = string.Empty;
			if (IFMCNHNFIFA != null)
			{
				IFMCNHNFIFA();
				IFMCNHNFIFA = null;
			}
			UnityEngine.Object.Destroy(AIBHJGACMFL);
			break;
		case Player.Status.Prep:
			if (HHPBKBJPNJH > 1f)
			{
				HHPBKBJPNJH = 0f;
				LoggerHelper.Info("[CriWare Video] CriWareVideoPlayer prepare. ClipPath:" + APLACELBNKM);
				CriWareAudioController.MJDOJEGJIJG(AIHNDAKLADB: true, ACOCBLACEKF);
			}
			if (FFMHBPLEHJO > 5f)
			{
				LoggerHelper.Error("[CriWare Video] CriWareVideoPlayer prepare timeout!");
				OFCHJEBIIKP();
				break;
			}
			FFMHBPLEHJO += Time.deltaTime;
			HHPBKBJPNJH += Time.deltaTime;
			if (AIBHJGACMFL.player.movieInfo != null && !OBPLMEPFPCN)
			{
				int num = Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL;
				_ = GameRoot.Instance.LanguageType + 1;
				_ = AIBHJGACMFL.player.movieInfo.numSubtitleChannels;
				if (num + 1 <= AIBHJGACMFL.player.movieInfo.numAudioStreams)
				{
					AIBHJGACMFL.player.SetAudioTrack(num);
				}
				OBPLMEPFPCN = true;
			}
			break;
		case Player.Status.Dechead:
		case Player.Status.WaitPrep:
		case Player.Status.Ready:
			break;
		}
	}

	private void NONHLBJKALM()
	{
		NONHLBJKALM(AIBHJGACMFL.player.subtitleBuffer);
	}

	public void KCEDBBAGGEJ(string LJOKKHADJFE)
	{
		APLACELBNKM = FFHMEDHDOCG.HJOCGHEADNO("Battle/" + LJOKKHADJFE);
	}

	private void GHBCIDHNBFE()
	{
		FJJGJFPOBAL.gameObject.SetActive(value: true);
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			CJEEGDLMOMK.gameObject.SetActive(value: true);
		}
		else if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.CN)
		{
			IDNBPODFBDN.gameObject.SetActive(value: true);
		}
		else if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.ZH_TC)
		{
			GCLDFMJHMOP.gameObject.SetActive(value: true);
		}
		else if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.JA_JP)
		{
			ENJPCDDKOLI.gameObject.SetActive(value: true);
		}
		else if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.KO_KR)
		{
			OKKCGJEJFJK.gameObject.SetActive(value: true);
		}
		else
		{
			FCPBJHBFBOC.gameObject.SetActive(value: true);
		}
	}

	public void HIJLAPFFHMA(float NGIIIJKBPKB)
	{
		AIBHJGACMFL.player.SetVolume(NGIIIJKBPKB);
	}

	private void PDFLFLFOGHE(int ELNHEKLHDIE = -1)
	{
		int audioTrack = ((ELNHEKLHDIE < 0) ? Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL : ELNHEKLHDIE);
		AIBHJGACMFL.player.SetAudioTrack(audioTrack);
	}

	public void PADJHECFOCO(PCFEBAIIHAE JJKNCOLEFOO = null, float GMLNMKJCLGK = 1f, int OBJOKKGJBEE = 0, uint[] BCFDNPMHKHE = null)
	{
		OBPLMEPFPCN = false;
		if (AIBHJGACMFL == null || AIBHJGACMFL.player == null)
		{
			LoggerHelper.Error("Criware视频Player为空！");
			return;
		}
		JKPCFHNLHOO = OBJOKKGJBEE;
		AIBHJGACMFL.player.SetSpeed(GMLNMKJCLGK);
		AIBHJGACMFL.player.SetVolume(DOIAAKIFOEE.OHMCGEGGBBE);
		int num = (int)GameRoot.Instance.LanguageType;
		if (num > 2)
		{
			num = 0;
		}
		AIBHJGACMFL.player.SetSubtitleChannel(num);
		AIBHJGACMFL.player.OnSubtitleChanged += NONHLBJKALM;
		AIBHJGACMFL.maxFrameDrop = CriManaMovieMaterialBase.MaxFrameDrop.Two;
		PBFFJGGCJIH.LKCBHKKIPLI(AIBHJGACMFL.player);
		LJEOPJBBCPO = BCFDNPMHKHE;
		ACOCBLACEKF = LJEOPJBBCPO != null && LJEOPJBBCPO.Length != 0;
		if (ACOCBLACEKF)
		{
			for (int i = 0; i < BCFDNPMHKHE.Length; i++)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)BCFDNPMHKHE[i]);
			}
		}
		FFMHBPLEHJO = 0f;
		HHPBKBJPNJH = 2f;
		if (NGBCGJBPMBD != null)
		{
			NGBCGJBPMBD.text = string.Empty;
		}
		if (GameSettingConfig.CheckHasAttribute("CriWareVideoPlayerDelayTime"))
		{
			float pBJNMIALFIJ = GameSettingConfig.GetFloat("CriWareVideoPlayerDelayTime");
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object BPHHALPPCME) =>
			{
				AIBHJGACMFL.Play();
			});
		}
		else
		{
			AIBHJGACMFL.Play();
		}
		IFMCNHNFIFA = JJKNCOLEFOO;
	}

	public bool AOAFMDIDJMD()
	{
		if (AIBHJGACMFL == null || AIBHJGACMFL.player == null)
		{
			return true;
		}
		return AIBHJGACMFL.player.status == Player.Status.PlayEnd;
	}

	public void PKBKGFGNFBL(string LJOKKHADJFE)
	{
		APLACELBNKM = FFHMEDHDOCG.HJOCGHEADNO(LJOKKHADJFE);
	}

	private void NONHLBJKALM(IntPtr OCCJCKJDFNO)
	{
		string text = Marshal.PtrToStringAnsi(OCCJCKJDFNO);
		if (!string.IsNullOrEmpty(text))
		{
			int result;
			if (text == "0000000000")
			{
				GHBCIDHNBFE();
			}
			else if (int.TryParse(text, out result))
			{
				if (result > 100000000 && result < 999999999)
				{
					PGGIJAMEEIN dataById = LKPKEOCIFAI.EICKIENLMMB.GetDataById(result);
					if (dataById != null)
					{
						text = dataById.NFHOMDFBILM.EFBNCCHMFCE.Replace('|', '\n');
						NGBCGJBPMBD.text = text;
						FFLDEMOBLEL = text;
					}
					else
					{
						UnityEngine.Debug.LogError($"data == null for keyInt:{result} in CriWareVideoPlayer.UpdateSubTitle()");
					}
				}
				else
				{
					UnityEngine.Debug.LogError($"Invalid keyInt:{result} in CriWareVideoPlayer.UpdateSubTitle()");
				}
			}
			else
			{
				NGBCGJBPMBD.text = text.Replace('|', '\n');
				FFLDEMOBLEL = text;
			}
		}
		else
		{
			NGBCGJBPMBD.text = string.Empty;
		}
	}

	private void EECHJBEKAJE()
	{
		if (AIBHJGACMFL != null)
		{
			if (AIBHJGACMFL.player.status != Player.Status.Stop)
			{
				AIBHJGACMFL.Stop();
			}
			UnityEngine.Object.Destroy(AIBHJGACMFL);
		}
		HPBMKAMLGNF();
	}

	private void PNOBOBCHOIP()
	{
		LDOECPKGPFO += Time.deltaTime;
		if (LDOECPKGPFO > 1f)
		{
			LDOECPKGPFO = 0f;
			LoggerHelper.Info($"[CriWare Video] DisplayedFrameNo:{AIBHJGACMFL.player.GetDisplayedFrameNo()} FrameNo:{AIBHJGACMFL.player.frameInfo.frameNo} FrameTime:{AIBHJGACMFL.player.frameInfo.time}");
		}
	}
}
