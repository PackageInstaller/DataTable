using UnityEngine;

namespace GameLogic.WorldModule;

public class ReceiverFuncGameObjectDisable : ReceiverFunc
{
	private bool _state;

	private GameObject _observed;

	public override void Begin()
	{
		_observed = _eventParam.GetGameObject(0);
		_state = _observed.activeSelf;
	}

	public override void Response(object param)
	{
		DoResponse();
	}

	public override void Dispose()
	{
		_observed = null;
	}

	public override void Update()
	{
		if (_state && !_observed.activeSelf)
		{
			Response(null);
			_state = _observed.activeSelf;
		}
	}
}
