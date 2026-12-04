using System;

namespace CustomGamePlay;

[Serializable]
public struct FBTCheckBDEventData
{
	public EStatusEffectType Effect;

	public EStatusEffectChangeType ChangeType;
}
