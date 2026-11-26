using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TUnit
{
	public int id { get; private set; }

	public List<string> model { get; private set; }

	public List<string> animatorConfig { get; private set; }

	public List<string> avatarTexture { get; private set; }

	public List<string> fsmconfig { get; private set; }

	public float moveSpeedAcceleration { get; private set; }

	public int rotationAngularVelocity { get; private set; }

	public int moveDirAngularVelocity { get; private set; }

	public float modelSpeed { get; private set; }

	public float speedRunSpeed { get; private set; }

	public float walkSpeed { get; private set; }

	public int spStopStartFrame { get; private set; }

	public int effectScale { get; private set; }

	public int worldEffectScale { get; private set; }

	public float floatingTextRange { get; private set; }

	public int colliderId { get; private set; }

	public int yLock { get; private set; }

	public float fallowCamShift { get; private set; }

	public float focusCamShift { get; private set; }

	public List<int> photoPose { get; private set; }

	public List<int> photoExpr { get; private set; }

	public List<float> modelScale { get; private set; }

	public List<float> petModelScale { get; private set; }

	public string bloodBarNode { get; private set; }

	public List<float> bloodBarPos { get; private set; }

	public int bloodBarType { get; private set; }

	public float resonanceRotate { get; private set; }

	public string petIcon { get; private set; }

	public List<string> deadEffect { get; private set; }

	public float corpseTime { get; private set; }

	public string looaAtCamera { get; private set; }

	public int looaAtTime { get; private set; }

	public List<string> swimEffect { get; private set; }

	public float intowaterEffectSpeed { get; private set; }

	public int intowaterEffectTime { get; private set; }

	public int intowaterBubbleEffectTime { get; private set; }

	public List<string> personalEffect { get; private set; }

	public string animatorTimelinePreload { get; private set; }

	public List<string> beHitPoint { get; private set; }

	public int knockDataIndex { get; private set; }

	public List<string> specialParm { get; private set; }

	public string GetModelPath(int specialParamIndex = 0)
	{
		string text = model.get_Item(0);
		if (specialParm != null && specialParamIndex > 0 && specialParamIndex <= specialParm.Count)
		{
			return text.Replace(".prefab", StringTool.Format("_{0}.prefab", specialParm.get_Item(specialParamIndex - 1)));
		}
		return text;
	}
}
