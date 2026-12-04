using CSnap.Core;
using Model;

namespace CSnap.Client;

public class StoreVIPCardView : StoreViewBase
{
	private MonoStoreVIPCardView _monoData;

	private StoreVIPCardProductBase _vipCard1;

	private StoreVIPCardProductBase _vipCard2;

	private uint _timerId;

	private const string VIPBgPath = "Assets/GameRes/UI/Lobby/Image/Image2048/Store/Img_VIPCard_Bg1.png";

	protected override void OnViewInit()
	{
		base.OnViewInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoStoreVIPCardView>();
		}
		if (_vipCard1 == null)
		{
			_vipCard1 = _monoData.transWeek.GetComponent<StoreVIPCardProductBase>();
			_vipCard2 = _monoData.transMoon.GetComponent<StoreVIPCardProductBase>();
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnTimerUpdate, 0f, -1, 1f);
	}

	protected override void OnViewDispose()
	{
		base.OnViewInit();
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	protected override void SetWindowBg()
	{
		Signals.Get<ChangeStoreWindowBgSignal>().Dispatch(StoreWindowBgState.CustomBg, "Assets/GameRes/UI/Lobby/Image/Image2048/Store/Img_VIPCard_Bg1.png");
	}

	private void OnTimerUpdate()
	{
	}

	protected override void OnRefreshUI()
	{
		AudioManager.Instance.PostVFXEvent("play_ui_outside_privilege_open");
		RefreshShop();
	}

	private void RefreshShop()
	{
		_vipCard1.SetData(VIPCardIds.Weekly);
		_vipCard2.SetData(VIPCardIds.Monthly);
	}
}
