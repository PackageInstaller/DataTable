using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Atom;

public abstract class CriAtomClipBase : PlayableAsset, ITimelineClipAsset
{
	public bool stopWithoutRelease;

	public bool muted;

	public bool ignoreBlend;

	public bool loopWithinClip;

	public bool stopAtClipEnd = true;

	[HideInInspector]
	[SerializeField]
	private double clipDuration;

	public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

	public override double duration
	{
		get
		{
			if (!(clipDuration > 0.0))
			{
				return 2.0;
			}
			return clipDuration;
		}
	}

	public abstract string CueSheet { get; }

	public abstract string CueName { get; }

	public abstract PIHHLFFNOCK GF2AudioType { get; }

	public abstract string AcbPath { get; }

	public abstract string AwbPath { get; }

	public abstract uint AudioWeaponTypeId { get; }

	public abstract uint[] AudioWeaponPartTypeId { get; }

	public abstract uint AudioWeaponSkinId { get; }

	public abstract List<uint> AudioWeaponPartSkinId { get; }

	public void OMIPOCDPLBC(double KGNFDBJFALH)
	{
		clipDuration = KGNFDBJFALH;
	}

	public abstract void IDOHAEEFGNB(CriAtomSourceBase FBFJCFJIMBJ);

	public abstract CriAtomExAcb HIIEAKMGAFJ();
}
