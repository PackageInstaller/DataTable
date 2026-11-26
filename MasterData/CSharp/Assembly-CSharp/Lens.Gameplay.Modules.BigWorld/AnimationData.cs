using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class AnimationData
{
	public MyDictionary<int, AnimationClipData> animationDatas = new MyDictionary<int, AnimationClipData>();
}
