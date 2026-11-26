using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

public class VfxResUnit : StoryResUnit
{
	protected override string LogTag => "【特效加载】";

	public VfxResUnit(VfxResEntry e)
		: base(e)
	{
	}

	protected override void OnMounted(Transform container)
	{
		EffectActor component = container.GetComponent<EffectActor>();
		if (component != null && component.m_entityGo == null)
		{
			component.m_entityGo = m_Instance;
		}
	}
}
