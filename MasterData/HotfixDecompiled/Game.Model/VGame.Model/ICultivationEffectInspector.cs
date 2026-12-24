namespace VGame.Model
{
	public interface ICultivationEffectInspector
	{
		IEnumerable<CultivationEffectSource> IsChanged(ECultivationEffectInspectType inspectTypes);

		void Validate(CultivationEffectSourceType effectSource, cfg.ip_character.IPCharacterEnum characterIP, IEnumerable<CultivationEffectData> effects);
	}
}
