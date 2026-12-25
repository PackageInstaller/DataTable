using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleSceneActorOverrideConfig : MonoBehaviour
{
	public string sceneObjName = string.Empty;

	public int layerIndex;

	public bool useLayerMask = true;

	public string dummyAnimName = ConstDefine.m_dummyClipName;

	public string dummyExtraClipName = ConstDefine.m_dummyExtraClipName;

	public string normalIdleAnimName = "NormalIdle";

	public string combatIdleAnimName = "Combat_Idle";

	public string blendIdleTriggerName = "BlendIdleTrigger";

	public string cutIdleTriggerName = "CutIdleTrigger";

	public string cutIdleImmTriggerName = "CutIdleImmTrigger";
}
