using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public interface IInputService : IService, IExecuteableService, IUpdateableService
{
	new EServiceType ServiceType => EServiceType.Input;

	EInGameInputMode InGameInputMode { get; set; }

	bool InHotAreaPauseing { get; set; }

	float2 GetMoveInputParam(EInputParam param);

	bool GetInput(EInputParam moveParam);

	void PauseHotAreaInput();

	void RecoverHotAreaInput();

	void ChangeInputServiceState(bool state);

	void SetIgnoreInputTime(float time);

	bool GetKeyDown(EKeyCode keyCode);

	bool GetKeyUp(EKeyCode keyCode);

	bool GetKey(EKeyCode keyCode);

	int TouchCount();

	void SetMixAimFireEnable(bool value);

	bool GetMixAimFireFinish();

	bool GetMixAimFireFinishDirect();

	void SetMixAimFireFinish(bool value);

	bool GetMixAimFireRaising();

	bool GetMixAimFireBreaked();

	void SetSubBtnFire(bool value);

	void SetSubBtnFireMode(int value);

	void SetInputSensitivity(float2 newValue, EInputSensitivityType inputSensitivityType);

	void SetInputRotationMode(ERotationInputAccType inputAccType);

	void SetInGameInputMode(EInGameInputMode inGameInputMode);

	void PreGetInput();

	bool GetFiringWithoutAimManagerLogic();

	void RefreshInputSetting();
}
