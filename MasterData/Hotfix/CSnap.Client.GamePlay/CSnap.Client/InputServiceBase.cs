using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Client;

public class InputServiceBase : IInputService, IService, IExecuteableService, IUpdateableService
{
	private bool _inHotAreaPauseing;

	public EServiceType ServiceType { get; }

	public EInGameInputMode InGameInputMode { get; set; }

	public bool InHotAreaPauseing
	{
		get
		{
			return _inHotAreaPauseing;
		}
		set
		{
			if (_inHotAreaPauseing != value)
			{
				_inHotAreaPauseing = value;
			}
		}
	}

	public virtual void Initialize()
	{
	}

	public void PostInitialize()
	{
	}

	public virtual void PreShutdown()
	{
	}

	public virtual void Shutdown()
	{
	}

	public virtual void Reset()
	{
	}

	public void SetIgnoreInputTime(float time)
	{
	}

	public virtual float2 GetMoveInputParam(EInputParam param)
	{
		return float2.zero;
	}

	public virtual bool GetInput(EInputParam moveParam)
	{
		return false;
	}

	public virtual bool GetFiringWithoutAimManagerLogic()
	{
		return false;
	}

	public virtual void RefreshInputSetting()
	{
	}

	public void ChangeInputServiceState(bool state)
	{
	}

	public virtual bool GetKeyDown(EKeyCode keyCode)
	{
		return false;
	}

	public virtual bool GetKeyUp(EKeyCode keyCode)
	{
		return false;
	}

	public virtual bool GetKey(EKeyCode keyCode)
	{
		return false;
	}

	public void SetSubBtnFire(bool value)
	{
	}

	public void SetSubBtnFireMode(int value)
	{
	}

	public void SetInputSensitivity(float2 newValue, EInputSensitivityType inputSensitivityType)
	{
	}

	public void SetInputRotationMode(ERotationInputAccType inputAccType)
	{
	}

	public void SetInGameInputMode(EInGameInputMode inGameInputMode)
	{
	}

	public void PreGetInput()
	{
	}

	public void PauseHotAreaInput()
	{
		InHotAreaPauseing = true;
	}

	public void RecoverHotAreaInput()
	{
		InHotAreaPauseing = false;
	}

	public virtual void Update(float deltaTime)
	{
	}

	public virtual void Execute(float deltaTime)
	{
	}

	public void SetMixAimFireEnable(bool value)
	{
	}

	public bool GetMixAimFireFinish()
	{
		return false;
	}

	public void SetMixAimFireFinish(bool value)
	{
	}

	public bool GetMixAimFireRaising()
	{
		return false;
	}

	public bool GetMixAimFireFinishDirect()
	{
		return false;
	}

	public bool GetMixAimFireBreaked()
	{
		return false;
	}

	public int TouchCount()
	{
		return 0;
	}
}
