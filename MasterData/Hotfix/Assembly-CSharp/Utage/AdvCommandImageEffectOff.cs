namespace Utage;

internal class AdvCommandImageEffectOff : AdvCommandImageEffectBase
{
	public AdvCommandImageEffectOff(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row, dataManager, inverse: true)
	{
	}
}
