using System;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable.BellFlower;

public class BellFlowerInitData
{
	public string qiboTag;

	public float frameUpdatePriorityDistance;

	public int interactId;

	public string interactButtonText;

	public bool isInteractPlayAnim;

	public float moveTime;

	public string qiboDesTag;

	public float qiboDestroyDelayTime;

	public string flowerTag;

	public string flowerTriggerChildName;

	public bool flowerIsTrigger;

	public Action<EntityHandle> onFlowerCreatedComplete;

	public Action onInteractStartTask;

	public Action<int, PlayableObjectBase> onStayFlowerBegin;

	public Action<PlayableObjectBase> onQiboEnterFlower;

	public Action<PlayableObjectBase> onQiboExitFlower;

	public Action<int, PlayableObjectBase> onHeroEnterCorrectFlower;

	public Action onPerformanceBegin;
}
