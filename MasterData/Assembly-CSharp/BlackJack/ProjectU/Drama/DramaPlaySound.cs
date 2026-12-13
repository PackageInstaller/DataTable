using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Drama;

public class DramaPlaySound : DramaBase
{
	private string msPath;

	public int actorId;

	public override bool ParseData()
	{
		bool result = TryGet("path", ref msPath);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		mbCheckEnd = true;
		if (actorId > 0)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actorId);
			if (sceneActor != null)
			{
				AudioPlayUtility.Play3DSound(msPath, sceneActor.soundRoot);
			}
		}
		else
		{
			AudioPlayUtility.PlaySoundIndependently(msPath);
		}
		base.OnStart();
	}
}
