namespace Lens.Gameplay.Setting;

public class SettingItem_ChangeKey : SettingItemString
{
	public new void SetValueByPage(string strValue)
	{
		base.SetValueByPage(strValue);
		GameSettingManager.keyDirty = true;
	}

	public override void LoadSaveData(string uid)
	{
	}

	public override string GetDefaultValue()
	{
		return string.Empty;
	}

	public override void ApplyCommon()
	{
		base.ApplyCommon();
	}
}
