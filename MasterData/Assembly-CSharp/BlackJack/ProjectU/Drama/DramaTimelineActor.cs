using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaTimelineActor : DramaTimeline
{
	public SceneActorBase sceneActor;

	public new static DramaTimelineActor Create()
	{
		return new DramaTimelineActor(MonoSingleton<DramaManager>.Instance.GetValidID());
	}

	protected DramaTimelineActor(ulong _1)
		: base(_1)
	{
	}

	protected override void OnTick(float _1)
	{
		float num = 1f;
		if (sceneActor != null)
		{
			num = ((sceneActor.AnimSpeed <= float.Epsilon) ? 1f : sceneActor.AnimSpeed);
		}
		base.OnTick(_1 * num);
	}
}
