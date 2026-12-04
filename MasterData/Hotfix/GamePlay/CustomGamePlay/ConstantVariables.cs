using CSnap.Core;

namespace CustomGamePlay;

public static class ConstantVariables
{
	public static CVarFloat DecalPosiOffset = new CVarFloat("DecalPosiOffset", 0.02f);

	public static CVarInt DecalLifeSpan = new CVarInt("DecalLifeSpan", 30);
}
