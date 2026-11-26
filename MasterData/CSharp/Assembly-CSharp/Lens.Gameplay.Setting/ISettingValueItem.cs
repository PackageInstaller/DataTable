namespace Lens.Gameplay.Setting;

internal interface ISettingValueItem
{
	SettingValueType settingValueType { get; }

	bool HasTemp { get; }

	string GetStringValue();

	void ApplyTemp();

	void LoadSaveData(string uid);

	void SaveToLocal();

	void RevertToDefault(bool isUI);

	void ApplyOutSideWithString(string strValue);

	void SetValueByPageWithString(string strValue);

	void SetValueWithString(string strValue);
}
