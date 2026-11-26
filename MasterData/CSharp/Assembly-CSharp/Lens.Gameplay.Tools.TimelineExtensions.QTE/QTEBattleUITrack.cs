using System.ComponentModel;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.QTE;

[TrackClipType(typeof(QTEBattleUIClip))]
[TrackClipType(typeof(QTEShowUIClip))]
[DisplayName("QTE/显示战斗UI")]
public class QTEBattleUITrack : TrackAsset
{
	private PlayableDirector _director;

	public override void OnCreateTrack(PlayableDirector playableDirector)
	{
		base.OnCreateTrack(playableDirector);
		_director = playableDirector;
	}

	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
		if ((bool)_director && clip.asset is QTEBattleUIClip qTEBattleUIClip)
		{
			qTEBattleUIClip.UpdateTrackEndTime(_director.duration);
		}
	}

	private void OnValidate()
	{
		if (!_director)
		{
			return;
		}
		foreach (TimelineClip clip in GetClips())
		{
			if (clip.asset is QTEBattleUIClip qTEBattleUIClip)
			{
				qTEBattleUIClip.UpdateTrackEndTime(_director.duration);
			}
		}
	}
}
