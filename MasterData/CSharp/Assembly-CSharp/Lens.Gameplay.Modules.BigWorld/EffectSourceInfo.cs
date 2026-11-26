namespace Lens.Gameplay.Modules.BigWorld;

public struct EffectSourceInfo
{
	public EffectSourceType effectSourceType;

	public int skillId;

	public int elementId;

	private EffectSourceInfo(EffectSourceType _effectSourceType, int _skillId = 0, int _elementId = 0)
	{
		effectSourceType = _effectSourceType;
		skillId = _skillId;
		elementId = _elementId;
	}

	public static EffectSourceInfo Create(EffectSourceType _effectSourceType, int _skillId = 0, int _elementId = 0)
	{
		return new EffectSourceInfo(_effectSourceType, _skillId, _elementId);
	}
}
