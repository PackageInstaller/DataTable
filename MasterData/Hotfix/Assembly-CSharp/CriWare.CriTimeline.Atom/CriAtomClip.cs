using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace CriWare.CriTimeline.Atom;

public class CriAtomClip : CriAtomClipBase
{
	public string cueSheet;

	public string cueName;

	public PIHHLFFNOCK audioType;

	public uint audioWeaponTypeId;

	public uint[] audioWeaponPartTypeId;

	public GameObject sourceObject;

	public uint audioWeaponSkinId;

	public List<uint> audioWeaponPartSkinId;

	public CriAtomBehaviour templateBehaviour = new CriAtomBehaviour();

	public override string CueSheet => cueSheet;

	public override string CueName => cueName;

	public override PIHHLFFNOCK GF2AudioType => audioType;

	public override string AcbPath
	{
		get
		{
			CriAtomCueSheet criAtomCueSheet = DBAJGFOKABK();
			if (string.IsNullOrEmpty(criAtomCueSheet?.acbFile))
			{
				return null;
			}
			return criAtomCueSheet.acbFile;
		}
	}

	public override string AwbPath
	{
		get
		{
			CriAtomCueSheet criAtomCueSheet = DBAJGFOKABK();
			if (string.IsNullOrEmpty(criAtomCueSheet.awbFile))
			{
				return null;
			}
			return criAtomCueSheet.awbFile;
		}
	}

	public override uint AudioWeaponTypeId => audioWeaponTypeId;

	public override uint[] AudioWeaponPartTypeId => audioWeaponPartTypeId;

	public override uint AudioWeaponSkinId => audioWeaponSkinId;

	public override List<uint> AudioWeaponPartSkinId => audioWeaponPartSkinId;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		CriAtomVoiceOwner criAtomVoiceOwner = (Application.isPlaying ? AGFOOEIJDHF.GetComponent<CriAtomVoiceOwner>() : null);
		if (criAtomVoiceOwner != null && criAtomVoiceOwner.enabled)
		{
			ScriptPlayable<CriAtomBehaviour> scriptPlayable = ScriptPlayable<CriAtomBehaviour>.Create(AGPJGJBJACB, templateBehaviour);
			CriAtomBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.SkillTimelineIns = AGFOOEIJDHF.GetComponent<BOKIHGAIAGG>();
			behaviour.HasVoiceOwner = true;
			behaviour.VoiceOwner = criAtomVoiceOwner.Owner;
			behaviour.VoiceDirector = AGFOOEIJDHF.GetComponent<PlayableDirector>();
			return scriptPlayable;
		}
		templateBehaviour.SkillTimelineIns = AGFOOEIJDHF.GetComponent<BOKIHGAIAGG>();
		return ScriptPlayable<CriAtomBehaviour>.Create(AGPJGJBJACB, templateBehaviour);
	}

	public override void IDOHAEEFGNB(CriAtomSourceBase FBFJCFJIMBJ)
	{
		if (FBFJCFJIMBJ is CriAtomSource)
		{
			if (string.IsNullOrEmpty(cueSheet))
			{
				cueSheet = (FBFJCFJIMBJ as CriAtomSource).cueSheet;
			}
			if (string.IsNullOrEmpty(cueName))
			{
				cueName = (FBFJCFJIMBJ as CriAtomSource).cueName;
			}
		}
	}

	private CriAtomCueSheet DBAJGFOKABK()
	{
		string text = cueSheet;
		if (audioType == PIHHLFFNOCK.Voice)
		{
			text = text + "_" + CriWareAudioController.POCDNCEIBAI();
		}
		return CriAtom.GetCueSheet(text);
	}

	public override CriAtomExAcb HIIEAKMGAFJ()
	{
		string text = cueSheet;
		if (audioType == PIHHLFFNOCK.Voice)
		{
			text = text + "_" + CriWareAudioController.POCDNCEIBAI();
		}
		return CriAtom.GetAcb(text);
	}
}
