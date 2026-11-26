using System;
using System.Diagnostics;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmShaderWarmUp : IStateNode
{
	private StateMachine _machine;

	private VersionUpdateUI _proxy;

	private int warmUpStep = 1;

	private int totalCnt = 1;

	private int curCnt;

	private float frameTimeGap = 6f;

	private AssetInfo[] m_allShaderInfo;

	private Stopwatch m_stopwatch;

	private const string SAVEKEY_INPUT_SERVER = "MJ_SAVEKEY_INPUT_SERVER";

	public const string SVC_SHADER_LIST_PATH = "Shaders/ast_svc_shader_list.asset";

	public const string SVC_FORCE_WARM_LIST_PATH = "Shaders/ast_ForceWarm_Variant.shadervariants";

	private bool IsEnableCustomShaderWarmUp;

	private string customSVCPath = "Assets/ResourcesAssets/Shaders/CustomShaderInfo/ShaderVariants{0}.shadervariants";

	private string ssvcAssetPath = "Assets/ResourcesAssets/Shaders/CustomShaderInfo/SerializedShaderVariantCollection{0}.ssvc.bytes";

	private string srpcAssetPath = "Assets/ResourcesAssets/Shaders/CustomShaderInfo/SerializedRenderPassCollection{0}.srpc.bytes";

	private ShaderVariantCollection cutomSVC;

	private AssetHandle cutomSVCHandle;

	private AssetInfo[] allShaderInfo
	{
		get
		{
			if (m_allShaderInfo == null)
			{
				m_allShaderInfo = AzurAssets.GetAssetInfos(AzurAssets.DefaultPackageName, YooAssetSettings.AssetTagFlag.Shader);
			}
			return m_allShaderInfo;
		}
	}

	private Stopwatch stopwatch
	{
		get
		{
			if (m_stopwatch == null)
			{
				m_stopwatch = Stopwatch.StartNew();
			}
			return m_stopwatch;
		}
	}

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
		IsEnableCustomShaderWarmUp = true;
	}

	void IStateNode.OnEnter()
	{
		if (Application.isEditor)
		{
			_machine.ChangeState<FsmVersionUpdateEnd>();
			return;
		}
		if (VersionCheckHelper.GetGamePackageVersionType() == EVersionType.LineReview)
		{
			_machine.ChangeState<FsmVersionUpdateEnd>();
			return;
		}
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		if (!fsmInfoData.GameConfig.options.enableShaderWarmUp)
		{
			_machine.ChangeState<FsmVersionUpdateEnd>();
			return;
		}
		IsEnableCustomShaderWarmUp = IsEnableCustomShaderWarmUp && fsmInfoData.GameConfig.options.enableCustomShader;
		bool flag = false;
		string versionConstSting = GetVersionConstSting(InfoManager.AppVersion, InfoManager.JobName);
		if (PlayerPrefs.HasKey(versionConstSting))
		{
			flag = PlayerPrefs.GetInt(versionConstSting, 0) == 1;
		}
		if ((fsmInfoData.TotalDownloadShaderCount == 0) & flag)
		{
			if (!IsEnableCustomShaderWarmUp)
			{
				ForceWarmupCriticalShaders().Forget();
			}
			_machine.ChangeState<FsmVersionUpdateEnd>();
		}
		else
		{
			TryToWarmUp().Forget();
		}
	}

	public static string GetVersionConstSting(string version, string jobName)
	{
		return "MJ_SAVEKEY_INPUT_SERVER" + version + jobName;
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTaskVoid TryToWarmUp()
	{
		await InitShaderInfo();
		await OnShaderWarmUpStateChanged(isStart: true);
		await CheckAllShaderWarmUP();
		await OnShaderWarmUpStateChanged(isStart: false);
		if (!IsEnableCustomShaderWarmUp)
		{
			ForceWarmupCriticalShaders().Forget();
		}
		MarkShaderWarmedUp();
		_machine.ChangeState<FsmVersionUpdateEnd>();
	}

	private static void MarkShaderWarmedUp()
	{
		PlayerPrefs.SetInt(GetVersionConstSting(InfoManager.AppVersion, InfoManager.JobName), 1);
		PlayerPrefs.Save();
	}

	private async UniTaskVoid ForceWarmupCriticalShaders()
	{
		AssetHandle forceWarmCollectionHdl = AzurAssets.LoadAssetAsync<ShaderVariantCollection>("Shaders/ast_ForceWarm_Variant.shadervariants");
		await forceWarmCollectionHdl.ToUniTask();
		if (forceWarmCollectionHdl.Status != EOperationStatus.Succeed)
		{
			return;
		}
		ShaderVariantCollection collection = forceWarmCollectionHdl.GetAssetObject<ShaderVariantCollection>();
		if (!collection.isWarmedUp)
		{
			while (!collection.WarmUpProgressively(warmUpStep))
			{
				await UniTask.Yield();
			}
		}
	}

	private async UniTask OnShaderWarmUpStateChanged(bool isStart)
	{
		if (Application.platform != RuntimePlatform.IPhonePlayer)
		{
			if (_proxy != null)
			{
				_proxy.UpdateCompilerShaderTips(isStart);
			}
			return;
		}
		if (!isStart)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(0.5));
			await LoginMovieHelper.ResumeLoginMovie(fromLoop: true);
		}
		else
		{
			await LoginMovieHelper.PauseLoginMovie(playLoop: true);
		}
		if (!(_proxy == null))
		{
			_proxy.CompilerCellShow(isStart);
			_proxy.UpdateCompilerShaderTips(isStart);
		}
	}

	private void OnWarmUpProgressCallback(DownloadUpdateData updateData)
	{
		if (!(_proxy == null))
		{
			long currentDownloadBytes = updateData.CurrentDownloadBytes;
			_proxy.DownloadSizeChange(currentDownloadBytes);
		}
	}

	private void ReportWarmUpProgress(int finishedCount)
	{
		float progress = ((totalCnt > 0) ? ((float)finishedCount * 100f / (float)totalCnt) : 100f);
		DownloadUpdateData updateData = new DownloadUpdateData
		{
			PackageName = cutomSVC.name,
			Progress = progress,
			TotalDownloadCount = totalCnt,
			CurrentDownloadCount = finishedCount,
			TotalDownloadBytes = totalCnt,
			CurrentDownloadBytes = finishedCount
		};
		OnWarmUpProgressCallback(updateData);
	}

	private async UniTask InitShaderInfo()
	{
		curCnt = 0;
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		_proxy = fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		if (IsEnableCustomShaderWarmUp)
		{
			string arg = "Android";
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				arg = "iOS";
			}
			else if (Application.platform == RuntimePlatform.WindowsPlayer)
			{
				arg = "Pc";
			}
			cutomSVCHandle = AzurAssets.LoadAssetAsync<ShaderVariantCollection>(string.Format(customSVCPath, arg));
			AssetHandle ssvcAssetHandle = AzurAssets.LoadAssetAsync<TextAsset>(string.Format(ssvcAssetPath, arg));
			AssetHandle srpcAssetHandle = AzurAssets.LoadAssetAsync<TextAsset>(string.Format(srpcAssetPath, arg));
			await UniTask.WhenAll(cutomSVCHandle.ToUniTask(), ssvcAssetHandle.ToUniTask(), srpcAssetHandle.ToUniTask());
			cutomSVC = cutomSVCHandle?.AssetObject as ShaderVariantCollection;
			TextAsset textAsset = ssvcAssetHandle?.AssetObject as TextAsset;
			TextAsset textAsset2 = srpcAssetHandle?.AssetObject as TextAsset;
			if (cutomSVCHandle == null || cutomSVCHandle.Status != EOperationStatus.Succeed || ssvcAssetHandle == null || ssvcAssetHandle.Status != EOperationStatus.Succeed || srpcAssetHandle == null || srpcAssetHandle.Status != EOperationStatus.Succeed || cutomSVC == null || textAsset == null || textAsset2 == null)
			{
				MJLog.LogError("[ShaderManager] 自定义Shader预热资源加载失败，回退默认预热", ELogModule.GameSetting);
				cutomSVCHandle?.Dispose();
				ssvcAssetHandle?.Dispose();
				srpcAssetHandle?.Dispose();
				cutomSVCHandle = null;
				cutomSVC = null;
				IsEnableCustomShaderWarmUp = false;
				totalCnt = 100;
				return;
			}
			MarkShaderWarmedUp();
			cutomSVC.ManjuuInitTable(textAsset.bytes, textAsset2.bytes);
			totalCnt = ReadSsvcVariantCount(textAsset.bytes);
			if (totalCnt <= 0)
			{
				MJLog.LogError("[ShaderManager] ssvc变体数量异常:{0}，回退默认预热", totalCnt, ELogModule.GameSetting);
				cutomSVCHandle.Dispose();
				ssvcAssetHandle.Dispose();
				srpcAssetHandle.Dispose();
				cutomSVCHandle = null;
				cutomSVC = null;
				IsEnableCustomShaderWarmUp = false;
				totalCnt = allShaderInfo.Length;
			}
			else
			{
				totalCnt += cutomSVC.variantCount;
				warmUpStep = fsmInfoData.GameConfig.options.customShaderWarmUpStep;
				srpcAssetHandle.Dispose();
				ssvcAssetHandle.Dispose();
			}
		}
		else
		{
			totalCnt = allShaderInfo.Length;
		}
	}

	private async UniTask CheckAllShaderWarmUP()
	{
		if (_proxy != null)
		{
			_proxy?.OnDownloadStart(totalCnt);
		}
		if (IsEnableCustomShaderWarmUp)
		{
			int lightVariantCount = cutomSVC.variantCount;
			int progress = totalCnt;
			for (int i = 0; i < lightVariantCount; i++)
			{
				await UniTask.Yield();
				cutomSVC.ManjuuLightWeightWarmupProgressively(1, force: true);
				progress--;
				ReportWarmUpProgress(totalCnt - progress);
			}
			progress = cutomSVC.ManjuuBeginWarmup(warmUpStep);
			while (progress != 0)
			{
				await UniTask.Yield();
				progress = cutomSVC.ManjuuUpdateWarmup(warmUpStep);
				ReportWarmUpProgress(totalCnt - progress);
			}
			if (cutomSVCHandle != null)
			{
				cutomSVCHandle.Dispose();
			}
			return;
		}
		for (int progress = 0; progress < totalCnt; progress++)
		{
			string assetPath = allShaderInfo[progress].AssetPath;
			try
			{
				stopwatch.Restart();
				AssetHandle mainHdl = AzurAssets.LoadAssetAsync<ShaderVariantCollection>(assetPath);
				await mainHdl.ToUniTask();
				stopwatch.Stop();
				_ = (float)stopwatch.ElapsedMilliseconds / 1000f;
				if (mainHdl.Status == EOperationStatus.Succeed)
				{
					ShaderVariantCollection assetObject = mainHdl.GetAssetObject<ShaderVariantCollection>();
					if (!assetObject.isWarmedUp)
					{
						await StartWarmUP(assetObject, progress);
					}
					await UniTask.Yield();
					mainHdl.Release();
				}
				else
				{
					mainHdl.GetAssetInfo();
					mainHdl.Release();
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private async UniTask StartWarmUP(ShaderVariantCollection shaderCollection, int index)
	{
		if (!(shaderCollection != null) || shaderCollection.isWarmedUp)
		{
			return;
		}
		long num = 0L;
		stopwatch.Restart();
		while (!shaderCollection.WarmUpProgressively(warmUpStep))
		{
			stopwatch.Stop();
			num += stopwatch.ElapsedMilliseconds;
			if ((float)num >= frameTimeGap)
			{
				await UniTask.Yield();
				num = 0L;
			}
			stopwatch.Restart();
		}
		stopwatch.Stop();
		float progress = ((totalCnt > 0) ? ((float)index * 100f / (float)totalCnt) : 100f);
		DownloadUpdateData updateData = new DownloadUpdateData
		{
			PackageName = shaderCollection.name,
			Progress = progress,
			TotalDownloadCount = totalCnt,
			CurrentDownloadCount = index,
			TotalDownloadBytes = totalCnt,
			CurrentDownloadBytes = index
		};
		OnWarmUpProgressCallback(updateData);
	}

	private static int ReadSsvcVariantCount(byte[] ssvcBytes)
	{
		if (ssvcBytes == null || ssvcBytes.Length < 20)
		{
			return -1;
		}
		return BitConverter.ToInt32(ssvcBytes, 16);
	}
}
