using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.UI.Util;

public static class LoginResCheckSession
{
	private const string VersionPageLocation = "UI/StaticPages/pageVersionUpdate.prefab";

	private const string PlatformLoginPageName = "pagePlatformLogin";

	private const string CommonTipPageName = "pageCommonTip";

	private static bool s_flowActive;

	private static bool s_verifyStarted;

	private static bool s_skipRestoreOnEnd;

	private static bool s_restoreLoginInProgress;

	private static InstantiateHandle s_tempVersionPageHandle;

	private static Action s_onEndComplete;

	private static long s_sessionCoroutineId = -1L;

	public static bool IsFlowActive => s_flowActive;

	public static bool ShouldSuppressStackAutoShowHiddenTop(string stackTopPageName, EUIStatus stackTopStatus)
	{
		if (!s_flowActive || stackTopPageName != "pagePlatformLogin")
		{
			return false;
		}
		return stackTopStatus != EUIStatus.Showed;
	}

	public static void SetSkipRestoreOnEnd(bool skip)
	{
		s_skipRestoreOnEnd = skip;
	}

	public static void EnterPrecheck()
	{
		if (!s_flowActive)
		{
			s_flowActive = true;
			s_verifyStarted = false;
			s_skipRestoreOnEnd = false;
			s_restoreLoginInProgress = false;
			UIManager.ShowOrHide("pagePlatformLogin", showOrHide: false, isTransition: false);
			StartSessionCoroutine(WaitForLoginPageHidden());
		}
	}

	public static void CancelPrecheck(Action onComplete = null)
	{
		if (!s_flowActive)
		{
			onComplete?.Invoke();
		}
		else if (!s_verifyStarted)
		{
			StartSessionCoroutine(CancelPrecheckRoutine(onComplete));
		}
	}

	public static void BeginVerify(Action<float> onProgress, Action<int> onVerifyComplete)
	{
		if (!s_verifyStarted)
		{
			if (!s_flowActive)
			{
				EnterPrecheck();
			}
			s_verifyStarted = true;
			ClosePrecheckTipIfOpen();
			StartSessionCoroutine(RunVerifyFlowRoutine(onProgress, onVerifyComplete));
		}
	}

	private static void ClosePrecheckTipIfOpen()
	{
		if (UIManager.IsPageShowed("pageCommonTip"))
		{
			UIManager.Close("pageCommonTip", null, null, igNoreAnim: true);
		}
	}

	public static void EndAfterResultDialog(Action onComplete = null)
	{
		if (!s_flowActive || s_skipRestoreOnEnd)
		{
			onComplete?.Invoke();
			return;
		}
		s_onEndComplete = onComplete;
		StartSessionCoroutine(EndAfterResultDialogRoutine());
	}

	private static void StartSessionCoroutine(IEnumerator routine)
	{
		StopSessionCoroutine();
		s_sessionCoroutineId = CoroutineManager.Start(routine);
	}

	private static void StopSessionCoroutine()
	{
		if (s_sessionCoroutineId >= 0 && CoroutineManager.IsRunning(s_sessionCoroutineId))
		{
			CoroutineManager.Stop(s_sessionCoroutineId);
		}
		s_sessionCoroutineId = -1L;
	}

	private static IEnumerator CancelPrecheckRoutine(Action onComplete)
	{
		s_restoreLoginInProgress = true;
		try
		{
			yield return WaitFrames(3);
			UIManager.ShowOrHide("pagePlatformLogin", showOrHide: true, isTransition: false);
			yield return WaitForLoginPageShown();
		}
		finally
		{
			s_restoreLoginInProgress = false;
			s_flowActive = false;
			s_verifyStarted = false;
			s_skipRestoreOnEnd = false;
			s_sessionCoroutineId = -1L;
			onComplete?.Invoke();
		}
	}

	private static IEnumerator RunVerifyFlowRoutine(Action<float> onProgress, Action<int> onVerifyComplete)
	{
		bool createdTempUi = false;
		yield return TryMountVersionUpdateUiRoutine((bool _, bool created) =>
		{
			createdTempUi = created;
		});
		LoginResCheckVersionUpdateUiReflection.BeginResourceVerifyProgressUI(LoginResCheckVersionUpdateUiReflection.GetCurrentInstance(), null);
		int verifyResult = 2;
		yield return RunVerifyLoopRoutine(onProgress, (int code) =>
		{
			verifyResult = code;
		});
		int obj = verifyResult;
		LoginResCheckVersionUpdateUiReflection.EndResourceVerifyProgressUI(LoginResCheckVersionUpdateUiReflection.GetCurrentInstance());
		if (createdTempUi)
		{
			ReleaseTempVersionPageIfAny();
		}
		s_sessionCoroutineId = -1L;
		onVerifyComplete?.Invoke(obj);
	}

	private static IEnumerator EndAfterResultDialogRoutine()
	{
		s_restoreLoginInProgress = true;
		yield return WaitFrames(3);
		UIManager.ShowOrHide("pagePlatformLogin", showOrHide: true, isTransition: false);
		yield return WaitForLoginPageShown();
		s_restoreLoginInProgress = false;
		s_flowActive = false;
		s_verifyStarted = false;
		s_skipRestoreOnEnd = false;
		s_sessionCoroutineId = -1L;
		Action action = s_onEndComplete;
		s_onEndComplete = null;
		action?.Invoke();
	}

	private static IEnumerator RunVerifyLoopRoutine(Action<float> onProgress, Action<int> onComplete)
	{
		Dictionary<string, ResourceVerifyOperation> verifyOperations = new Dictionary<string, ResourceVerifyOperation>();
		int totalCount = 0;
		for (int i = 0; i < AzurAssets.AllPackageNames.Count; i++)
		{
			string text = AzurAssets.AllPackageNames.get_Item(i);
			ResourceVerifyOperation resourceVerifyOperation = AzurAssets.VerifyCacheFilesAsync(text);
			if (resourceVerifyOperation != null)
			{
				totalCount += resourceVerifyOperation.TotalVerifyCount;
				verifyOperations.Add(text, resourceVerifyOperation);
			}
		}
		if (totalCount <= 0)
		{
			ReportProgress(onProgress, 1f);
			onComplete?.Invoke(0);
			yield break;
		}
		foreach (KeyValuePair<string, ResourceVerifyOperation> item in verifyOperations)
		{
			ResourceVerifyOperation operation = item.Value;
			operation.BeginVerify();
			while (!operation.IsDone)
			{
				int num = 0;
				foreach (KeyValuePair<string, ResourceVerifyOperation> item2 in verifyOperations)
				{
					num += item2.Value.FinishVerifyCount;
				}
				if (totalCount > 0)
				{
					ReportProgress(onProgress, (float)num / (float)totalCount);
				}
				yield return null;
			}
		}
		bool flag = true;
		bool flag2 = false;
		foreach (KeyValuePair<string, ResourceVerifyOperation> item3 in verifyOperations)
		{
			flag2 |= item3.Value.HasVerifyFailedFiles();
			if (item3.Value.Status != EOperationStatus.Succeed)
			{
				flag = false;
				break;
			}
		}
		ReportProgress(onProgress, 1f);
		if (flag && !flag2)
		{
			onComplete?.Invoke(0);
		}
		else if (flag)
		{
			onComplete?.Invoke(1);
		}
		else
		{
			onComplete?.Invoke(2);
		}
	}

	private static IEnumerator TryMountVersionUpdateUiRoutine(Action<bool, bool> onComplete)
	{
		if (LoginResCheckVersionUpdateUiReflection.GetCurrentInstance() != null)
		{
			onComplete?.Invoke(arg1: true, arg2: false);
			yield break;
		}
		GameObject gameObject = GameObject.Find("[UI Root]");
		if (gameObject == null)
		{
			onComplete?.Invoke(arg1: false, arg2: false);
			yield break;
		}
		if (s_tempVersionPageHandle != null)
		{
			s_tempVersionPageHandle.Release();
			s_tempVersionPageHandle = null;
		}
		InstantiateHandle handle = AzurAssets.InstantiateAsync("UI/StaticPages/pageVersionUpdate.prefab", gameObject.transform);
		while (!handle.IsDone)
		{
			yield return null;
		}
		if (handle.Status != EOperationStatus.Succeed || handle.Result == null)
		{
			handle.Release();
			onComplete?.Invoke(arg1: false, arg2: false);
			yield break;
		}
		Component componentInChildren = LoginResCheckVersionUpdateUiReflection.GetComponentInChildren(handle.Result);
		if (componentInChildren == null)
		{
			handle.Release();
			onComplete?.Invoke(arg1: false, arg2: false);
		}
		else
		{
			LoginResCheckVersionUpdateUiReflection.SetAppAndAssetVersion(componentInChildren, AppConfigManager.Channel + "." + AppConfigManager.AppVersion, AppConfigManager.Channel + "." + AppConfigManager.AssetVersion);
			s_tempVersionPageHandle = handle;
			onComplete?.Invoke(arg1: true, arg2: true);
		}
	}

	private static void ReleaseTempVersionPageIfAny()
	{
		if (s_tempVersionPageHandle != null)
		{
			s_tempVersionPageHandle.Release();
			s_tempVersionPageHandle = null;
		}
	}

	private static IEnumerator WaitFrames(int frameCount)
	{
		for (int i = 0; i < frameCount; i++)
		{
			yield return null;
		}
	}

	private static IEnumerator WaitForLoginPageShown()
	{
		Page page = UIManager.GetPage("pagePlatformLogin");
		if (page != null)
		{
			while (page.gameObject != null && !page.isShowed)
			{
				yield return null;
			}
		}
	}

	private static IEnumerator WaitForLoginPageHidden()
	{
		Page page = UIManager.GetPage("pagePlatformLogin");
		if (page != null)
		{
			while (page.gameObject != null && !page.isHidden)
			{
				yield return null;
			}
		}
	}

	private static void ReportProgress(Action<float> onProgress, float progress01)
	{
		LoginResCheckVersionUpdateUiReflection.ApplyResourceVerifyProgressUI(LoginResCheckVersionUpdateUiReflection.GetCurrentInstance(), progress01);
		onProgress?.Invoke(progress01);
	}
}
