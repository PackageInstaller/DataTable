using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Com.CSnapHotfix.Hotfix;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class PackageDownloadWindowController : AWindowController
{
	private const int Tip = 711;

	private const int WaitingText = 862;

	private const int DownloadComplete = 918;

	private const int DownloadingResources = 919;

	private const int NecessaryResourcesTip = 920;

	private const int RestartTip = 921;

	private const int NetworkAbnormal = 922;

	private const int MobileNetwork = 923;

	private const int DownloadFailed = 924;

	private const int ReDownload = 937;

	private MonoPackageDownloadWindowController monoData;

	private List<SubpackageDownloadUnit> necessaryPackages;

	private DownloadAverageCalculator _downloadAverageCalculator;

	private bool isStarted;

	private float lastTime;

	private float lastDownloadSize;

	protected override void OnOpen()
	{
		HotfixNetworkManager.Instance.RegisterOnNetworkDisconnected(OnNetworkChangeNotReachable);
		HotfixNetworkManager.Instance.RegisterOnNetworkConnectedWiFi(OnNetworkChangeLANorWiFi);
		HotfixNetworkManager.Instance.RegisterOnNetworkConnectedMobile(OnNetworkChangeMobileData);
		Signals.Get<UpdateDownloadPackageSignal>().AddListener(OnUpdateDownloadProgressUI);
		Signals.Get<SubpackageUnitCompletedSignal>().AddListener(OnCompleteSignal);
		Signals.Get<DownloadErrorSignal>().AddListener(OnShowErrorSignal);
		MonoSingleton<UIViewManager>.Instance.CloseScreen("LoginWindowController");
		_downloadAverageCalculator = new DownloadAverageCalculator(100);
		CheckNecessaryAssetsDownload();
	}

	protected override void OnClose()
	{
		HotfixNetworkManager.Instance.UnregisterOnNetworkDisconnected(OnNetworkChangeNotReachable);
		HotfixNetworkManager.Instance.UnregisterOnNetworkConnectedWiFi(OnNetworkChangeLANorWiFi);
		HotfixNetworkManager.Instance.UnregisterOnNetworkConnectedMobile(OnNetworkChangeMobileData);
		Signals.Get<UpdateDownloadPackageSignal>().RemoveListener(OnUpdateDownloadProgressUI);
		Signals.Get<SubpackageUnitCompletedSignal>().RemoveListener(OnCompleteSignal);
		Signals.Get<DownloadErrorSignal>().RemoveListener(OnShowErrorSignal);
	}

	private void CheckNecessaryAssetsDownload()
	{
		IEnumerable<SubPackageAllAssets> enumerable = PbConfigManager.GetTables().TbSubPackageAllAssets.DataList.Where((SubPackageAllAssets package) => package.IsEnable && package.IsNecessary);
		necessaryPackages = new List<SubpackageDownloadUnit>();
		foreach (SubPackageAllAssets item in enumerable)
		{
			necessaryPackages.Add(SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(item.PackageName));
		}
		float size = necessaryPackages.Sum((SubpackageDownloadUnit t) => t.GetTotalSize() - t.GetDownloadedSize());
		string message = UIUtils.GetLanguageText(920).Replace("{0}", SubpackageUtils.AutoConvertSize(size));
		MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message, UIUtils.GetLanguageText(711), 0, DownloadNecessary, OnExitGame);
	}

	private void DownloadNecessary()
	{
		isStarted = true;
		_downloadAverageCalculator.Clear();
		monoData.goGrpProgress.SetActive(value: true);
		if (necessaryPackages.Count == 0)
		{
			return;
		}
		foreach (SubpackageDownloadUnit necessaryPackage in necessaryPackages)
		{
			if (necessaryPackage.GetSubpackageDownloadUnitState() != SubpackageDownloadUnitState.Done)
			{
				necessaryPackage.Start();
			}
		}
	}

	private void OnShowErrorSignal()
	{
		if (!isStarted)
		{
			return;
		}
		foreach (SubpackageDownloadUnit necessaryPackage in necessaryPackages)
		{
			necessaryPackage.Pause();
		}
		MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(UIUtils.GetLanguageText(924), UIUtils.GetLanguageText(711), 7, () =>
		{
			foreach (SubpackageDownloadUnit necessaryPackage2 in necessaryPackages)
			{
				SubpackageDownloadUnitManager.Instance.DownloadPackage(necessaryPackage2.UnitName);
			}
		}, OnExitGame);
	}

	private void OnNetworkChangeNotReachable()
	{
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SystemMessageBoxPanelController");
		MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(UIUtils.GetLanguageText(922), UIUtils.GetLanguageText(711), 0, RestartDownload, OnExitGame);
	}

	private void OnNetworkChangeMobileData()
	{
		MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SystemMessageBoxPanelController");
		MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(UIUtils.GetLanguageText(923), UIUtils.GetLanguageText(711), 0, RestartDownload, OnExitGame);
	}

	private void OnNetworkChangeLANorWiFi()
	{
		if (isStarted)
		{
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SystemMessageBoxPanelController");
			MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(UIUtils.GetLanguageText(937), UIUtils.GetLanguageText(711), 0, RestartDownload, OnExitGame);
		}
	}

	private void RestartDownload()
	{
		if (!isStarted)
		{
			return;
		}
		try
		{
			foreach (SubpackageDownloadUnit necessaryPackage in necessaryPackages)
			{
				SubpackageDownloadUnitManager.Instance.DownloadPackage(necessaryPackage.UnitName);
			}
		}
		catch (Exception message)
		{
			MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SystemMessageBoxPanelController");
			MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(UIUtils.GetLanguageText(937), UIUtils.GetLanguageText(711), 0, RestartDownload, OnExitGame);
			Debug.Log(message);
			throw;
		}
	}

	private void OnCompleteSignal(string packageName)
	{
		using List<SubpackageDownloadUnit>.Enumerator enumerator = necessaryPackages.GetEnumerator();
		while (enumerator.MoveNext() && enumerator.Current.GetSubpackageDownloadUnitState() == SubpackageDownloadUnitState.Done)
		{
		}
	}

	private void OnUpdateDownloadProgressUI(string packageName)
	{
		if (isStarted)
		{
			float num = necessaryPackages.Sum((SubpackageDownloadUnit t) => t.GetDownloadedSize());
			float num2 = necessaryPackages.Sum((SubpackageDownloadUnit t) => t.GetTotalSize());
			float num3 = Mathf.Clamp01(num / num2);
			if (lastTime <= 0f)
			{
				lastTime = Time.realtimeSinceStartup;
				lastDownloadSize = num;
			}
			else if (Time.realtimeSinceStartup - lastTime >= 0.05f)
			{
				float value = (num - lastDownloadSize) / (Time.realtimeSinceStartup - lastTime);
				_downloadAverageCalculator.AddValue(value);
				lastTime = Time.realtimeSinceStartup;
				lastDownloadSize = num;
			}
			monoData.sliderValue.value = num3;
			monoData.txtSlider.text = $"{num3:0%}";
			if (num3 >= 1f)
			{
				string text = UIUtils.GetLanguageText(862) ?? "";
				monoData.txtProgressRight.text = text;
				return;
			}
			string text2 = UIUtils.GetLanguageText(919) + " " + SubpackageUtils.AutoConvertSize(num) + " / " + SubpackageUtils.AutoConvertSize(num2);
			monoData.txtProgressRight.text = text2;
			monoData.speed.text = string.Format("{0}MB/s", (_downloadAverageCalculator.GetAverage() / 1048576f).ToString("0.00"));
		}
	}

	private void OnExitGame()
	{
		PlatformAPI.QuitApp();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPackageDownloadWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
