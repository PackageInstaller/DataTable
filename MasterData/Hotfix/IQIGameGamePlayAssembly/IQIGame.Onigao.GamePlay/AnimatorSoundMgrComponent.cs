using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class AnimatorSoundMgrComponent : StateMachineBehaviour
{
	private EntityAnimEventRecevier _entityAnimDriver;

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (_entityAnimDriver == null)
		{
			_entityAnimDriver = animator.GetComponent<EntityAnimEventRecevier>();
			if (_entityAnimDriver == null)
			{
				return;
			}
		}
		EntityDriver entityDriver = _entityAnimDriver.entityDriver;
		if (entityDriver?.audioBindMap != null && entityDriver.audioBindMap.TryGetValue(stateInfo.shortNameHash, out var value))
		{
			entityDriver.StopAudioIfIn(value);
		}
	}
}
