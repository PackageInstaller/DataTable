using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SignInModule : Singleton<SignInModule>
{
	private SignInModuleData _signInModuleData => GameDataCenter.PlayerData?.signIn;

	public int signInTotalCount => GameDataCenter.PlayerData.signIn.GetTotalSignInDays();

	public bool isAutoOpen { get; set; }

	private SignInModule()
	{
	}

	public void InitModule(int signInfo, int signInTotalCount)
	{
		isAutoOpen = false;
		GameDataCenter.PlayerData.signIn = SignInModuleData.Create(signInfo, signInTotalCount);
		AddEventListener();
	}

	private void AddEventListener()
	{
		MsgDispatcher.AddListener<DailyResetPOD>(MsgEventType.DailyReset, OnDailyReset);
	}

	private void RemoveEventListener()
	{
		MsgDispatcher.RemoveListener<DailyResetPOD>(MsgEventType.DailyReset, OnDailyReset);
	}

	public DateTime GetCurSignInTime()
	{
		return _signInModuleData.curServerSignInTime;
	}

	public void RefreshSignInDataByServerTime()
	{
		_signInModuleData.RefreshSignInDataByServerTime();
	}

	public EnumSignInState GetTodaySignInStatus()
	{
		RefreshSignInDataByServerTime();
		if (_signInModuleData.TryGetSignInData(_signInModuleData.curServerSignInTime, out var signInDayData))
		{
			return signInDayData.GetSignInState();
		}
		return EnumSignInState.Default;
	}

	public int GetTotalDaysInMonth()
	{
		return _signInModuleData.totalDaysInMonth;
	}

	public void UpdateSignInResult(int signInfo, int signInTotalCount)
	{
		_signInModuleData.UpdateSignInfo(signInfo, isRefreshSignInData: false);
		_signInModuleData.UpdateSignInTotalCount(signInTotalCount);
	}

	public void NotifySignInfo(int signInfo)
	{
		_signInModuleData.UpdateSignInfo(signInfo, isRefreshSignInData: true);
		MsgDispatcher.Broadcast(MsgEventType.UpdateSignInfoEvent);
	}

	private void OnDailyReset(DailyResetPOD dailyReset)
	{
		RefreshSignInDataByServerTime();
		MsgDispatcher.Broadcast(MsgEventType.UpdateSignInfoEvent);
	}

	public async UniTask TryAutoOpenSignIn()
	{
		EnumSignInState todaySignInStatus = GetTodaySignInStatus();
		if (isAutoOpen || todaySignInStatus != EnumSignInState.CanSignIn || !Singleton<FunctionModule>.Instance.CheckIsOpen(10030))
		{
			return;
		}
		isAutoOpen = true;
		if (!(await ManagerCenter.UI.ShowWindowAsync<UIActivitySign>()))
		{
			isAutoOpen = false;
			return;
		}
		UIActivitySign interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UIActivitySign>();
		if (interactTaskUI == null)
		{
			isAutoOpen = false;
		}
		else
		{
			await interactTaskUI.AwaitOperation();
		}
	}

	public void ClearModule()
	{
		isAutoOpen = false;
		RemoveEventListener();
		_signInModuleData.Clear();
	}
}
