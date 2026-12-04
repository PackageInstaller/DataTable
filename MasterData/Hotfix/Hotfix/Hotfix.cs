using System;
using CSnap.Client;
using CSnap.Hotfix.UI;
using Com.CSnapHotfix.Hotfix;
using UnityEngine;

public class Hotfix : HotfixService
{
	private HotfixLoading _hotfixLoading;

	private HotfixMessageBoxController _hotfixConfirm;

	private const ulong HotfixLoadingInit = 9154uL;

	private const ulong HotfixLoadingChecking = 9155uL;

	private const ulong HotfixLoadingIsDownloading = 9156uL;

	private const ulong HotfixLoadingExtracting = 9157uL;

	private const ulong HotfixLoadingUpdating = 9158uL;

	private const ulong HotfixLoadingFinished = 9159uL;

	private float _speed;

	private float _lastsize;

	private float _lastTime;

	private bool _startCalSpeed;

	public Hotfix(HotfixLoading hotfixLoading, HotfixMessageBoxController hotfixConfirm)
	{
		_hotfixLoading = hotfixLoading;
		_hotfixConfirm = hotfixConfirm;
		_hotfixConfirm.gameObject.SetActive(value: false);
	}

	public override void OnProcess(HotfixStep step, long current, long target)
	{
		base.OnProcess(step, current, target);
		try
		{
			if (!_startCalSpeed)
			{
				_speed = 0f;
				_lastTime = Time.realtimeSinceStartup;
				_startCalSpeed = true;
				_lastsize = current;
			}
			else if (Time.realtimeSinceStartup - _lastTime > 0.1f)
			{
				_lastTime = Time.realtimeSinceStartup;
				_speed = ((float)current - _lastsize) / 104857.6f;
				_lastsize = current;
			}
			float num = (float)current / 1048576f;
			float num2 = (float)target / 1048576f;
			switch (step)
			{
			case HotfixStep.Init:
				if (_hotfixLoading.title != null)
				{
					_hotfixLoading.title.text = GetText(9154uL) ?? "";
				}
				if (_hotfixLoading.speed != null)
				{
					_hotfixLoading.speed.text = "";
				}
				break;
			case HotfixStep.Check:
				if (_hotfixLoading.title != null)
				{
					_hotfixLoading.title.text = GetText(9155uL) ?? "";
				}
				if (_hotfixLoading.speed != null)
				{
					_hotfixLoading.speed.text = "";
				}
				break;
			case HotfixStep.Download:
			{
				_hotfixLoading.groupProgress.gameObject.SetActive(value: true);
				float value2 = num / num2;
				Mathf.Clamp01(value2);
				_hotfixLoading.slider.value = value2;
				if (_hotfixLoading.title != null)
				{
					_hotfixLoading.title.text = $"{GetText(9156uL)} {num:F2}MB / {num2:F2}MB";
				}
				if (_hotfixLoading.speed != null)
				{
					_hotfixLoading.speed.text = $"{_speed:F2}  MB/S";
				}
				break;
			}
			case HotfixStep.Unzip:
			{
				if (_hotfixLoading.groupProgress != null)
				{
					_hotfixLoading.groupProgress.gameObject.SetActive(value: true);
				}
				float value = num / num2;
				float num3 = Mathf.Clamp01(value);
				if (_hotfixLoading.title != null)
				{
					_hotfixLoading.title.text = $"{num:F2}MB / {num2:F2}MB" + $"  {num3:0%}";
				}
				if (_hotfixLoading.slider != null)
				{
					_hotfixLoading.slider.value = value;
				}
				if (_hotfixLoading.title != null)
				{
					_hotfixLoading.title.text = GetText(9157uL) ?? "";
				}
				if (_hotfixLoading.speed != null)
				{
					_hotfixLoading.speed.text = "";
				}
				break;
			}
			case HotfixStep.ClearAndUpdateLocalVersion:
				if (_hotfixLoading.title != null)
				{
					_hotfixLoading.title.text = GetText(9158uL) ?? "";
				}
				if (_hotfixLoading.speed != null)
				{
					_hotfixLoading.speed.text = "";
				}
				break;
			case HotfixStep.Finish:
				if (_hotfixLoading.title != null)
				{
					_hotfixLoading.title.text = GetText(9159uL) ?? "";
				}
				if (_hotfixLoading.speed != null)
				{
					_hotfixLoading.speed.text = "";
				}
				_hotfixLoading.gameObject.SetActive(value: false);
				break;
			case HotfixStep.Report:
				break;
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	public override void OnFinish(bool needReInit)
	{
		_hotfixLoading.gameObject.SetActive(value: false);
		_hotfixConfirm.gameObject.SetActive(value: false);
		base.OnFinish();
		Debug.Log("hotfix finished" + needReInit);
		if (!needReInit)
		{
			return;
		}
		try
		{
			AssetBundleManager.UnloadBundleAndReInit();
			GameObject gameObject = GameObject.Find("Canvas");
			GameObject gameObject2 = GameObject.Find("Canvas/LaunchVideoBg(Clone)");
			if (gameObject2 != null)
			{
				UnityEngine.Object.Destroy(gameObject2);
			}
			AssetBundleManager.Instantiate(AssetBundleManager.LoadAssetSync("Assets/GameRes/Hotfix/HotfixVideo/LaunchVideoBg.prefab"), gameObject.transform).obj.GetComponent<LaunchVideoBg>();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	private string GetText(ulong ulongID)
	{
		LocalizationManager.Instance.TryGetLanguage(ulongID, out var value);
		return value;
	}

	public override void OnErrorConfirm(HotfixError error, WaitForTrigger trigger, object param)
	{
		if (error == HotfixError.NetError)
		{
			_hotfixConfirm.OnErrorConfirm(error, trigger, param);
		}
		else
		{
			trigger.Trigger();
		}
		Debug.LogError("[Hotfix]  OnErrorConfirm " + error);
	}

	public override void OnErrorChoice(HotfixError error, WaitForYesOrNo yesOrNo, object param)
	{
		if (_hotfixConfirm != null)
		{
			_hotfixConfirm.OnErrorChoice(error, yesOrNo, param);
			return;
		}
		Debug.LogError("[Hotfix]  OnErrorChoice" + error);
		yesOrNo.YesOrNo(yes: true);
	}

	public override void OnChoice(HotfixTips tips, WaitForYesOrNo yesOrNo, object param)
	{
		if (_hotfixConfirm != null)
		{
			_hotfixConfirm.OnChoice(tips, yesOrNo, param);
			return;
		}
		Debug.LogError("[Hotfix]  OnChoice" + tips);
		yesOrNo.YesOrNo(yes: true);
	}

	public override void OnConfirm(HotfixTips tips, WaitForTrigger trigger, object param)
	{
		if (_hotfixConfirm != null)
		{
			_hotfixConfirm.OnConfirm(tips, trigger, param);
			return;
		}
		Debug.LogError("[Hotfix]  OnConfirm" + tips);
		trigger.Trigger();
	}
}
