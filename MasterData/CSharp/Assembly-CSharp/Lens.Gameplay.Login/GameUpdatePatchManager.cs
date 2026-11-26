using System;
using System.Reflection;
using Azur;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.VersionCheck;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Login;

public class GameUpdatePatchManager
{
	private GameUpdatePatchHelper m_helper;

	public bool NeedFobidInput;

	private static GameUpdatePatchManager m_Instance;

	private InstantiateHandle m_packageDownloadHdl;

	private const string m_packageDownloadPagePath = "UI/StaticPages/PackageDownload/pagePackageDownload_mobile.prefab";

	public GameUpdatePatchHelper Helper => m_helper;

	public static GameUpdatePatchManager Instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = new GameUpdatePatchManager();
			}
			return m_Instance;
		}
	}

	public static GameUpdatePatchManager GetInstance()
	{
		return Instance;
	}

	public void InitGM()
	{
		m_helper = new GameUpdatePatchHelper();
		m_helper.RegisterGMDebugInputs();
	}

	public void StartDownloadFSM()
	{
		CloseAllPage();
		StartFSM(EInGameUpdateType.InGameForceUpdate);
	}

	public void StartForceHotDownloadFSM()
	{
		UIManager.Close("pagePlatformLogin", null, () =>
		{
			InputManager.SetCameraFollowMouse(isFollow: false, MouseControlSource.Gameplay, this);
			InfoManager.SetIsNeedPlayMovie(isNeedPlayMovie: true);
			StartFSM(EInGameUpdateType.InGameForceUpdate);
		});
	}

	public void StartPrologueDownloadFSM()
	{
		OnResetPackageDownload();
		if (NeedFobidInput)
		{
			InputManager.ForbidInput(fobid: true);
		}
		StartFSM(EInGameUpdateType.InGamePrologueUpdate);
	}

	public void StartManualPrologueDownloadFSM()
	{
		CloseAllPage();
		StartFSM(EInGameUpdateType.InGameManualPrologueUpdate);
	}

	private void CloseAllPage()
	{
		UIManager.ShowOrHide("pagePlatformLogin", showOrHide: false);
		InputManager.SetCameraFollowMouse(isFollow: false, MouseControlSource.Gameplay, this);
		InfoManager.SetIsNeedPlayMovie(isNeedPlayMovie: false);
	}

	private void ShowAllPage()
	{
		UIManager.ShowOrHide("pagePlatformLogin", showOrHide: true);
		InputManager.SetCameraFollowMouse(isFollow: true, MouseControlSource.Gameplay, this);
		InfoManager.SetIsNeedPlayMovie(isNeedPlayMovie: true);
	}

	private void StartFSM(EInGameUpdateType value)
	{
		try
		{
			InfoManager.SetInGameUpdateType(value);
			Assembly assembly = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly2 in assemblies)
			{
				if (assembly2.GetName().Name == AssemblyHotfixUtil.Assembly.AzurLoader)
				{
					assembly = assembly2;
					break;
				}
			}
			assembly.GetType("Azur.GameRepatchUpdate.GameRepatchUpdateManager").GetMethod("DownloadStartFSM").Invoke(null, null);
		}
		catch (Exception ex)
		{
			MJLog.LogError("Error calling StartFSM using reflection: {0}", ex.Message, ELogModule.Login);
			MJLog.LogError("StackTrace: {0}", ex.StackTrace, ELogModule.Login);
		}
	}

	public void StartIntegrityDownloadFSM()
	{
		OnResetPackageDownload();
		StartManualPrologueDownloadFSM();
		CallBackHelper.RegisterOnce(CallBackHelper.Stage.DownLoadPackageComplete, ShowAllPage);
	}

	public void OnOpenPackageDownload(bool hideBtnClose = false, bool restartPrologue = false, bool needPlayMovie = false)
	{
		InputManager.AcquireMouseControl(MouseControlSource.Gameplay, this);
		bool flag = false;
		try
		{
			ResetPackageDownloadView();
			flag = TryOpenPackageDownload(hideBtnClose, restartPrologue, needPlayMovie);
		}
		finally
		{
			if (!flag)
			{
				OnResetPackageDownload();
			}
		}
	}

	private bool TryOpenPackageDownload(bool hideBtnClose, bool restartPrologue, bool needPlayMovie)
	{
		InfoManager.SetIsNeedPlayMovie(needPlayMovie);
		GameObject gameObject = GameObject.Find("[UI Root]");
		m_packageDownloadHdl = AzurAssets.InstantiateSync("UI/StaticPages/PackageDownload/pagePackageDownload_mobile.prefab", gameObject.transform);
		if (m_packageDownloadHdl.Status != EOperationStatus.Succeed)
		{
			MJLog.LogError("[GameUpdatePatchManager] PackageDownload界面加载失败", ELogModule.Task);
			MJLog.LogError("PackageDownload界面加载失败");
			return false;
		}
		GameObject result = m_packageDownloadHdl.Result;
		Assembly assembly = null;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly2 in assemblies)
		{
			if (assembly2.GetName().Name == AssemblyHotfixUtil.Assembly.AzurLoader)
			{
				assembly = assembly2;
				break;
			}
		}
		if (assembly == null)
		{
			MJLog.LogError("[GameUpdatePatchManager] gameAssembly is null", ELogModule.Task);
			return false;
		}
		Type type = assembly.GetType("Lens.Gameplay.Managers.PackageDownloadUI");
		if (type == null)
		{
			MJLog.LogError("[GameUpdatePatchManager] can not get type: Lens.Gameplay.Managers.PackageDownloadUI", ELogModule.Task);
			return false;
		}
		Component component = result.GetComponent(type);
		if (component == null)
		{
			MJLog.LogError("[GameUpdatePatchManager] can not get component :{0} on :{1}", type?.Name, result?.name, ELogModule.Task);
			return false;
		}
		MethodInfo method = type.GetMethod("InitPage");
		if (method == null)
		{
			MJLog.LogError("[GameUpdatePatchManager] can not get method InitPage", ELogModule.Task);
			return false;
		}
		method?.Invoke(component, null);
		MethodInfo method2 = type.GetMethod("OpenPage");
		if (method2 == null)
		{
			MJLog.LogError("[GameUpdatePatchManager] can not get method OpenPage", ELogModule.Task);
			return false;
		}
		method2?.Invoke(component, null);
		if (hideBtnClose)
		{
			Singleton<ResCheckManager>.Instance.SetOpenUiName("pageMainCity");
			MethodInfo method3 = type.GetMethod("HideBtnClose");
			method3?.Invoke(component, null);
			if (method3 == null)
			{
				MJLog.LogError("[GameUpdatePatchManager] can not get method HideBtnClose", ELogModule.Task);
			}
			MethodInfo method4 = type.GetMethod("SetRestartPrologue");
			if (restartPrologue)
			{
				MJLog.LogError("[GameUpdatePatchManager] restartPrologue", ELogModule.Task);
				if (method4 == null)
				{
					MJLog.LogError("[GameUpdatePatchManager] can not get method SetRestartPrologue", ELogModule.Task);
				}
				method4?.Invoke(component, null);
			}
		}
		else
		{
			UIManager.ShowOrHide("pagePlatformLogin", showOrHide: false);
		}
		return true;
	}

	public void OnResetPackageDownload()
	{
		try
		{
			ResetPackageDownloadView();
		}
		finally
		{
			InputManager.ReleaseMouseControl(MouseControlSource.Gameplay, this);
		}
	}

	private void ResetPackageDownloadView()
	{
		if (UIManager.IsPageHidden("pagePlatformLogin"))
		{
			UIManager.ShowOrHide("pagePlatformLogin", showOrHide: true);
		}
		if (m_packageDownloadHdl != null)
		{
			m_packageDownloadHdl.Release();
			m_packageDownloadHdl = null;
		}
	}
}
