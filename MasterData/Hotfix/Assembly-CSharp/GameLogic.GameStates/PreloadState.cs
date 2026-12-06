using System.Collections;
using Framework.Helper;
using Framework.Resource;
using Framework.State;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.GameStates;

public class PreloadState : IState
{
	public string Name()
	{
		return GetType().Name;
	}

	public void OnEnter()
	{
		GameMain.RunTask(Init());
	}

	public void Update()
	{
		GameTimer.Update(Time.unscaledDeltaTime);
		SmoothUpdator.Update();
	}

	public void OnExit()
	{
	}

	public void OnOverlap()
	{
	}

	public void OnResume()
	{
	}

	private IEnumerator Init()
	{
		yield return GameMain.RunTask(_checkNetworkOnLaunch());
		yield return GameMain.RunTask(Singleton<AssetsManager>.Get().Init());
		MonoSingleton<VGMain>.Get().Init();
		if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_FirstHandle });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FlashScreen });
		}
	}

	private IEnumerator _checkNetworkOnLaunch()
	{
		yield return null;
	}
}
