using System;
using GameLogic.Helper;

namespace GameLogic.WorldModule;

public abstract class ReceiverFunc : IDisposable
{
	protected WorldTrigger.Param _eventParam;

	protected float _delay;

	protected ResponseFunc _func;

	protected WorldTrigger.Param _responseParam;

	public void Init(WorldTrigger.Param ep, float delay, string responseName, WorldTrigger.Param rp)
	{
		_eventParam = ep;
		_delay = delay;
		_func = ObjectCache<ResponseFunc>.Get(responseName);
		_responseParam = rp;
		Begin();
	}

	public abstract void Begin();

	public abstract void Response(object param);

	public abstract void Dispose();

	public abstract void Update();

	protected void DoResponse()
	{
		if (_delay <= 0f)
		{
			_func?.Exec(_responseParam);
			return;
		}
		GameTimer.Create(_delay, null, () =>
		{
			_func?.Exec(_responseParam);
		});
	}
}
