using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace CriTimeline.Atom;

public class CriAtomTriggerAsset : PlayableAsset, DCKGKJHHGPA
{
	public int audioId;

	public uint audioWeaponTypeId;

	public uint[] audioWeaponPartTypeId;

	public GameObject sourceObject;

	public uint audioWeaponSkinId;

	public List<uint> audioWeaponPartSkinId;

	public bool ignoreSourceObject;

	public bool isLoopTimeline;

	public bool stopAudioWhenTimelineStop;

	[HideInInspector]
	public BOKIHGAIAGG SkillTimelineIns;

	private BMBOHINFALC _behaviour = new BMBOHINFALC();

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		CriAtomVoiceOwner criAtomVoiceOwner = (Application.isPlaying ? AGFOOEIJDHF.GetComponent<CriAtomVoiceOwner>() : null);
		if (criAtomVoiceOwner != null && criAtomVoiceOwner.enabled)
		{
			return ScriptPlayable<BMBOHINFALC>.Create(AGPJGJBJACB, new BMBOHINFALC
			{
				LPGLJLFKGKP = this,
				MOKCMBDJAIA = true,
				MCBHLKJFKEK = criAtomVoiceOwner.Owner,
				BHJDOHAKMLE = AGFOOEIJDHF.GetComponent<BOKIHGAIAGG>(),
				AOCHLPLMAOP = AGFOOEIJDHF.GetComponent<PlayableDirector>()
			});
		}
		_behaviour.LPGLJLFKGKP = this;
		SkillTimelineIns = AGFOOEIJDHF.GetComponent<BOKIHGAIAGG>();
		return ScriptPlayable<BMBOHINFALC>.Create(AGPJGJBJACB, _behaviour);
	}

	public string NDOOMPLEEBK()
	{
		string text = "";
		uint[] array = audioWeaponPartTypeId;
		foreach (uint num in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += "|";
			}
			text += num;
		}
		string text2 = "";
		foreach (uint item in audioWeaponPartSkinId)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				text2 += "|";
			}
			text2 += item;
		}
		return $"{audioId},{audioWeaponTypeId},{text},{audioWeaponSkinId},{text2},{(stopAudioWhenTimelineStop ? 1 : 0)}";
	}
}
