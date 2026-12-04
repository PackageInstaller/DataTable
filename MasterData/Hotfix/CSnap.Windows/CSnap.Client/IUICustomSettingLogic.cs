namespace CSnap.Client;

public interface IUICustomSettingLogic
{
	string ActScreenID { get; set; }

	bool BUIHide { get; set; }

	void InitOperationSetting(string screenIds, OperationData data);

	void EnterOperationCustom();

	void ExistOperationCustom(bool save = false);

	string GetTargetScreenID();

	void OnSettingChange();

	void SetUpInputServiceArea(bool setEnable);
}
