using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class UIMaskPanelController : APanelController
{
	private MonoUIMaskPanelController monoData;

	private float _showTime = 10f;

	private uint _timer;

	protected override void OnOpen()
	{
		if (_timer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
		_timer = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimer, _showTime);
	}

	protected override void OnClose()
	{
		if (_timer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timer);
			_timer = 0u;
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnTimer()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUIMaskPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
