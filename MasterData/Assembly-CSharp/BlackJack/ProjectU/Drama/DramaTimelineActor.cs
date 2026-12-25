using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaTimelineActor : DramaTimeline
{
	public SceneActorBase sceneActor;

	public new static DramaTimelineActor Create()
	{
		return new DramaTimelineActor(MonoSingleton<DramaManager>.Instance.GetValidID());
	}

	protected DramaTimelineActor(ulong p1)
		: base(p1)
	{
	}

	protected override void OnTick(float p1)
	{
		float num = 1f;
		if (sceneActor != null)
		{
			num = ((sceneActor.AnimSpeed <= float.Epsilon) ? 1f : sceneActor.AnimSpeed);
		}
		base.OnTick(p1 * num);
	}
}
