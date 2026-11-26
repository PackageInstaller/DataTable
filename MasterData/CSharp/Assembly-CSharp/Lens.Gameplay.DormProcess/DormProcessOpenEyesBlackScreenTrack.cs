using System.ComponentModel;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackClipType(typeof(DormProcessOpenEyesBlackScreenClip))]
[TrackBindingType(typeof(GameObject))]
[TrackColor(0.5f, 0.8f, 0.35f)]
[DisplayName("通用剧情编辑器【宿舍】/睁眼闭眼黑幕轨道")]
public class DormProcessOpenEyesBlackScreenTrack : TrackAsset
{
	[SerializeField]
	private AnimationClip openEyesAnim;

	[SerializeField]
	private AnimationClip closeEyesAnim;

	public void SetOpenEyesAnim(AnimationClip anim)
	{
		openEyesAnim = anim;
	}

	public void SetCloseEyesAnim(AnimationClip anim)
	{
		closeEyesAnim = anim;
	}

	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
		if (openEyesAnim == null)
		{
			MJLog.LogError("DormProcessOpenEyesBlackScreenMixer openEyes动画丢失", ELogModule.Home);
		}
		else if (closeEyesAnim == null)
		{
			MJLog.LogError("DormProcessOpenEyesBlackScreenMixer closeEyes动画丢失", ELogModule.Home);
		}
		else if (clip.asset is DormProcessOpenEyesBlackScreenClip)
		{
			clip.duration = 2.0;
			clip.displayName = TDWordsTable.Get("dorm_process_open_eyes_black_screen");
		}
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<DormProcessOpenEyesBlackScreenMixer> scriptPlayable = ScriptPlayable<DormProcessOpenEyesBlackScreenMixer>.Create(graph, inputCount);
		scriptPlayable.GetBehaviour().openEyesAnim = openEyesAnim;
		scriptPlayable.GetBehaviour().closeEyesAnim = closeEyesAnim;
		return scriptPlayable;
	}
}
