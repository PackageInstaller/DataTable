using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayAnimationOutBattle : DramaBase
{
	public string path;

	public string replaceName;

	public DramaAttachType attachType;

	private NormalSceneActor m_actor;

	private float m_duration;

	public override bool ParseData()
	{
		bool result = TryGet("path", ref path);
		TryGet("replaceName", ref replaceName);
		TryGet("attachType", ref attachType);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (m_actor == null)
		{
			mbCheckEnd = true;
			return;
		}
		Animator component = m_actor.GetComponent<Animator>();
		if (component == null)
		{
			mbCheckEnd = true;
		}
		else
		{
			if (string.IsNullOrEmpty(replaceName))
			{
				return;
			}
			component.Play(replaceName);
			AnimationClip[] animationClips = component.runtimeAnimatorController.animationClips;
			for (int num = animationClips.Length - 1; num >= 0; num--)
			{
				AnimationClip animationClip = animationClips[num];
				if (!(animationClip == null) && animationClip.name.Equals(replaceName))
				{
					m_duration = animationClip.length;
					break;
				}
			}
		}
	}

	protected override void OnTick(float _1)
	{
		m_duration -= _1;
		if (m_duration <= 0f)
		{
			mbCheckEnd = true;
		}
	}

	public void SetActor(NormalSceneActor _1)
	{
		m_actor = _1;
	}
}
