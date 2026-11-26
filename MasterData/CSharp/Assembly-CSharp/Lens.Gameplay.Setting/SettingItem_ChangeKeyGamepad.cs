namespace Lens.Gameplay.Setting;

public class SettingItem_ChangeKeyGamepad : SettingItemOptionInt
{
	public override void LoadSaveData(string uid)
	{
	}

	public override void ApplyCommon()
	{
		base.ApplyCommon();
	}

	public void ExchangeValueWithType(SettingType otherType)
	{
		SettingItem_ChangeKeyGamepad settingData = GameSettingManager.GetSettingData<SettingItem_ChangeKeyGamepad>(otherType);
		int valueOrTemp = settingData.GetValueOrTemp();
		int valueOrTemp2 = GetValueOrTemp();
		SetValueByUI(valueOrTemp);
		settingData.SetValueByUI(valueOrTemp2);
		GameSettingManager.keyDirty = true;
		GameSettingManager.RefreshUI(otherType);
	}

	public void SetNewValue(int newIndex)
	{
		SetValueByUI(newIndex);
		GameSettingManager.keyDirty = true;
	}
}
