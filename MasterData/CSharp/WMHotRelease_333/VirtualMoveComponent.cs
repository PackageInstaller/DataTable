public class VirtualMoveComponent : ITrigger
{
	private BaseUnitCtrl _unit;

	private WMCallBackVoid _onVirtualMoveCallBack;

	private WMCallBackVoid _onVirtualMoveStateEndCallBack;

	private bool _isDisable;

	public void Init(BaseUnitCtrl unit, int skillId, WMCallBackVoid OnVirtualMoveCallBack, WMCallBackVoid OnVirtualMoveStateEndCallBack)
	{
		_unit = unit;
		_onVirtualMoveCallBack = OnVirtualMoveCallBack;
		_onVirtualMoveStateEndCallBack = OnVirtualMoveStateEndCallBack;
		_unit.model.SetPosChangeCallBack(OnPosChange);
	}

	private void OnPosChange()
	{
		if (_unit.model.pos != _unit.model.OriginPos)
		{
			SetDisabled();
		}
		else
		{
			SetEnable();
		}
	}

	private void SetDisabled()
	{
		if (!_isDisable)
		{
			_isDisable = true;
			if (_onVirtualMoveCallBack != null)
			{
				_onVirtualMoveCallBack();
			}
		}
	}

	private void SetEnable()
	{
		_isDisable = false;
		if (_onVirtualMoveStateEndCallBack != null)
		{
			_onVirtualMoveStateEndCallBack();
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		SetEnable();
	}

	public void End()
	{
		_unit.model.RemovePosChangeCallBack(OnPosChange);
	}
}
