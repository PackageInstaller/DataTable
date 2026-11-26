using System.ComponentModel;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[TrackBindingType(typeof(Animator))]
[TrackColor(0.96f, 0.22f, 0.1f)]
[DisplayName("通用剧情编辑器【宿舍】/Override角色动画轨道")]
public class DormProcessCharacterAnimationOverrideTrack : AnimationTrack
{
	public void UpdateBinding(PlayableDirector director)
	{
		if (parent == null || director == null)
		{
			return;
		}
		Object genericBinding = director.GetGenericBinding(parent);
		if (!(genericBinding != null) || !(genericBinding is DormProcessCharacterAnimationControl dormProcessCharacterAnimationControl) || !(dormProcessCharacterAnimationControl != null))
		{
			return;
		}
		BiologyAvatar componentInChildren = dormProcessCharacterAnimationControl.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren != null)
		{
			Animator component = componentInChildren.GetComponent<Animator>();
			if (component != null)
			{
				director.SetGenericBinding(this, component);
			}
		}
	}
}
