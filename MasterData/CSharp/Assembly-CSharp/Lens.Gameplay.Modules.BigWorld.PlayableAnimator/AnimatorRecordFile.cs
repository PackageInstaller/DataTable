using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class AnimatorRecordFile
{
	public int version = 1;

	public List<NewAnimatorRecordData> records = new List<NewAnimatorRecordData>();
}
