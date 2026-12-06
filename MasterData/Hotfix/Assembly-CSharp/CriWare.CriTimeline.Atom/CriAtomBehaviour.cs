using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using GF2.Audio.Debugger;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;

namespace CriWare.CriTimeline.Atom;

[Serializable]
public class CriAtomBehaviour : PlayableBehaviour
{
	[Range(0f, 1f)]
	public float volume = 1f;

	[Range(-1200f, 1200f)]
	public float pitch;

	[Range(0f, 1f)]
	public float AISACValue;

	private static int cPreviewStopTimeMs = 500;

	private CriAtomExAcb m_acb;

	private string m_lastCueSheetPath;

	[NonSerialized]
	public bool HasVoiceOwner;

	[NonSerialized]
	public GameObject VoiceOwner;

	[NonSerialized]
	public PlayableDirector VoiceDirector;

	private const long ProfilerGraphContextValue = 0L;

	private bool _hasOwnedPlayback;

	private bool _usesOwnedVoice;

	private bool _IsClipPlaying;

	private double _CueLength;

	public BOKIHGAIAGG SkillTimelineIns { get; set; }

	public CriAtomSourceBase OwnedVoiceSource { get; private set; }

	public CriAtomExPlayback playback { get; private set; }

	public bool IsClipPlaying
	{
		get
		{
			return _IsClipPlaying;
		}
		private set
		{
			_IsClipPlaying = value;
		}
	}

	public double CueLength
	{
		get
		{
			return _CueLength;
		}
		private set
		{
			_CueLength = value;
		}
	}

	private void INDMLLBDPLC()
	{
		new Thread(() =>
		{
			Thread.Sleep(cPreviewStopTimeMs);
			OFCHJEBIIKP(PJBDHDIMEAH: true);
		}).Start();
	}

	[CompilerGenerated]
	private void LMLKLKPHMKO()
	{
		Thread.Sleep(cPreviewStopTimeMs);
		OFCHJEBIIKP(PJBDHDIMEAH: true);
	}

	public void PADJHECFOCO(CriAtomSourceBase FBFJCFJIMBJ, LPIMAGLFCGN OHOBGIGFMNL)
	{
		HKGGAKPKCEK.CBFJJOAGNMO(this, FBFJCFJIMBJ, OHOBGIGFMNL);
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		OGDHBJODOGM();
	}

	private void OGDHBJODOGM()
	{
		if (_hasOwnedPlayback)
		{
			playback.Stop();
		}
		_hasOwnedPlayback = false;
	}

	private double JALHEDDCCCL(CriAtomExAcb BFDGEMGOFLE, string KAILFNFONHF)
	{
		if (BFDGEMGOFLE != null && BFDGEMGOFLE.GetWaveFormInfo(KAILFNFONHF, out var info))
		{
			return (double)info.numSamples / (double)info.samplingRate;
		}
		return 0.0;
	}

	public void EICFKADBNBF(Guid NMDPPMBMFOP, bool COMBLPILDIG, LPIMAGLFCGN OHOBGIGFMNL)
	{
		IsClipPlaying = true;
		CriAtomExAcb criAtomExAcb = HCJILPCEJLF.IMEHFOJFKKB.HIIEAKMGAFJ(OHOBGIGFMNL.LPGLJLFKGKP.AcbPath, OHOBGIGFMNL.LPGLJLFKGKP.AwbPath);
		if (criAtomExAcb == null)
		{
			return;
		}
		HCJILPCEJLF.IMEHFOJFKKB.FJIEKAACCDI(NMDPPMBMFOP, criAtomExAcb, OHOBGIGFMNL.LPGLJLFKGKP.CueName);
		CueLength = JALHEDDCCCL(criAtomExAcb, OHOBGIGFMNL.LPGLJLFKGKP.CueName);
		if (playback.status != CriAtomExPlayback.Status.Removed)
		{
			playback.Stop();
		}
		if (CueLength > 0.0)
		{
			HCJILPCEJLF.IMEHFOJFKKB.FENEBMDFJIP(NMDPPMBMFOP, OHOBGIGFMNL.PGCHIDHDOHF);
			HCJILPCEJLF.IMEHFOJFKKB.FHPIIEHCGHG(NMDPPMBMFOP, OHOBGIGFMNL.EIJJJNEBLLN);
			playback = HCJILPCEJLF.IMEHFOJFKKB.PADJHECFOCO(NMDPPMBMFOP);
			if (COMBLPILDIG)
			{
				INDMLLBDPLC();
			}
		}
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (_hasOwnedPlayback)
		{
			playback.Resume(CriAtomEx.ResumeMode.PausedPlayback);
		}
	}

	public void OFCHJEBIIKP(bool PJBDHDIMEAH = false)
	{
		if (!_usesOwnedVoice || _hasOwnedPlayback)
		{
			playback.Stop(PJBDHDIMEAH);
		}
		_hasOwnedPlayback = false;
		IsClipPlaying = false;
	}

	internal void LPNGEIACIAN(CriAtomSourceBase FBFJCFJIMBJ, LPIMAGLFCGN OHOBGIGFMNL)
	{
		IsClipPlaying = true;
		_usesOwnedVoice = HasVoiceOwner && OHOBGIGFMNL.LPGLJLFKGKP.GF2AudioType == PIHHLFFNOCK.Voice;
		if (_usesOwnedVoice)
		{
			OwnedVoiceSource = null;
			if (VoiceOwner == null)
			{
				LoggerHelper.Error("[CriWare Audio] Timeline Voice owner is no longer valid.");
				return;
			}
			if (!CriWareAudioController.JLFPOIIBFIG || !VoiceOwner.activeInHierarchy)
			{
				return;
			}
			OwnedVoiceSource = CriWareAudioController.PFIENHEPBCG(VoiceOwner)?.BIOFEJMNAIB;
			FBFJCFJIMBJ = OwnedVoiceSource;
		}
		if (FBFJCFJIMBJ == null || FBFJCFJIMBJ.player == null)
		{
			return;
		}
		CriWareAudioController.AAGJEDNLBCL(OHOBGIGFMNL.LPGLJLFKGKP.GF2AudioType, OHOBGIGFMNL.LPGLJLFKGKP.CueSheet);
		if (OHOBGIGFMNL.LPGLJLFKGKP.AcbPath != m_lastCueSheetPath)
		{
			m_acb = OHOBGIGFMNL.LPGLJLFKGKP.HIIEAKMGAFJ();
		}
		if (m_acb != null)
		{
			FBFJCFJIMBJ.player.SetCue(m_acb, OHOBGIGFMNL.LPGLJLFKGKP.CueName);
			CueLength = JALHEDDCCCL(m_acb, OHOBGIGFMNL.LPGLJLFKGKP.CueName);
			m_lastCueSheetPath = OHOBGIGFMNL.LPGLJLFKGKP.AcbPath;
			if ((!_usesOwnedVoice || _hasOwnedPlayback) && playback.status != CriAtomExPlayback.Status.Removed)
			{
				playback.Stop();
			}
			if (CueLength > 0.0)
			{
				if (CriWareAudioController.GNPKLJBNNLE(out var GBENOPHJLNM, out var LHFGIDJFEIG))
				{
					FBFJCFJIMBJ.player.SetSelectorLabel(GBENOPHJLNM, LHFGIDJFEIG);
				}
				GDEKFHEBPLB gDEKFHEBPLB = null;
				HGMCBKNLAEM hGMCBKNLAEM = null;
				if (SkillTimelineIns != null && SkillTimelineIns.HMCIPCHCCCH != null)
				{
					gDEKFHEBPLB = SkillTimelineIns.HMCIPCHCCCH;
					hGMCBKNLAEM = gDEKFHEBPLB.MAGNLEIPGKK;
				}
				if ((UnityEngine.Object)null == (UnityEngine.Object)null)
				{
					GameObject gameObject = null;
					if (NKKIJGDCLGA.NKAPEHMHMDB != null)
					{
						gameObject = NKKIJGDCLGA.NKAPEHMHMDB.gameObject;
					}
					if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB != null)
					{
						OPAIOHOAACK oPAIOHOAACK = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.OCBKAFDGGAJ();
						if (oPAIOHOAACK != OPAIOHOAACK.Battle && oPAIOHOAACK != OPAIOHOAACK.DarkSpace)
						{
							Camera main = Camera.main;
							if (main != null)
							{
								_ = main.gameObject;
							}
						}
					}
				}
				uint aOFNGAPGDJK = OHOBGIGFMNL.LPGLJLFKGKP.AudioWeaponTypeId;
				uint lCNCFIPHIMH = OHOBGIGFMNL.LPGLJLFKGKP.AudioWeaponSkinId;
				if (hGMCBKNLAEM != null)
				{
					aOFNGAPGDJK = hGMCBKNLAEM.KKMHHJBOLMF();
					lCNCFIPHIMH = hGMCBKNLAEM.BJBBGOFLBJE;
				}
				HMPMFFELAPA.KPCECKEDIJD(aOFNGAPGDJK, lCNCFIPHIMH, out var NEIECDLMAOC, out var LIGKODKEHFE);
				FBFJCFJIMBJ.player.SetSelectorLabel(NEIECDLMAOC, LIGKODKEHFE);
				uint[] array = OHOBGIGFMNL.LPGLJLFKGKP.AudioWeaponPartTypeId;
				List<uint> list = OHOBGIGFMNL.LPGLJLFKGKP.AudioWeaponPartSkinId;
				if (hGMCBKNLAEM != null)
				{
					array = hGMCBKNLAEM.DECHNIFBANJ();
					list = hGMCBKNLAEM.FHEPNMNJANI();
				}
				int num = 1;
				MINFKMCIPBJ dataById = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(num, ignoreEmpty: true);
				string text = ((dataById == null) ? string.Empty : dataById.JKHGACPNEMP);
				string text2 = ((dataById == null) ? string.Empty : dataById.ELNHEKLHDIE);
				if (array != null && array.Length != 0)
				{
					int num2 = array.Length;
					for (int i = 0; i < num2; i++)
					{
						uint oBPCDBEKMAJ = array[i];
						uint nBILAPPPOIN = ((list != null && list.Count > i) ? list.get_Item(i) : 0u);
						HMPMFFELAPA.BKNDLJMLFAO(oBPCDBEKMAJ, nBILAPPPOIN, out var MAIOGAJDLBD, out var GKEEAHPHADA);
						string selector = (string.IsNullOrEmpty(MAIOGAJDLBD) ? text : MAIOGAJDLBD);
						string label = (string.IsNullOrEmpty(GKEEAHPHADA) ? text2 : GKEEAHPHADA);
						FBFJCFJIMBJ.player.SetSelectorLabel(selector, label);
					}
				}
				else
				{
					FBFJCFJIMBJ.player.SetSelectorLabel(text, text2);
				}
				if ((bool)DebugCenter.Instance && DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable))
				{
					if (SkillTimelineIns == null)
					{
						_ = string.Empty;
					}
					else
					{
						SkillTimelineIns.ToString();
					}
				}
				uint parameterUint = FBFJCFJIMBJ.player.GetParameterUint32(CriAtomEx.Parameter.StartTime);
				FBFJCFJIMBJ.player.SetStartTime(OHOBGIGFMNL.PGCHIDHDOHF);
				FBFJCFJIMBJ.player.Loop(OHOBGIGFMNL.EIJJJNEBLLN);
				playback = HKGGAKPKCEK.LCLHENPEHCE(FBFJCFJIMBJ);
				_hasOwnedPlayback = OwnedVoiceSource != null && playback.id != uint.MaxValue;
				FBFJCFJIMBJ.player.SetStartTime(parameterUint);
				if (AudioVisualizationDebugger.IMEHFOJFKKB != null)
				{
					AudioVisualizationDebugger.DDNBCPJIDHG(OHOBGIGFMNL.LPGLJLFKGKP.CueSheet, OHOBGIGFMNL.LPGLJLFKGKP.CueName, FBFJCFJIMBJ.gameObject, OHOBGIGFMNL.LPGLJLFKGKP.GF2AudioType, playback);
				}
				CriWareAudioController.OFHFACACAKI("Play audio acb: " + OHOBGIGFMNL.LPGLJLFKGKP.CueSheet + " cue: " + OHOBGIGFMNL.LPGLJLFKGKP.CueName);
			}
		}
		if (_usesOwnedVoice && !_hasOwnedPlayback)
		{
			OwnedVoiceSource = null;
		}
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		base.OnGraphStop(GJIMKFDJNAL);
		OGDHBJODOGM();
		IsClipPlaying = false;
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (_hasOwnedPlayback && VoiceDirector != null && VoiceDirector.state == PlayState.Paused)
		{
			playback.Pause();
		}
	}
}
