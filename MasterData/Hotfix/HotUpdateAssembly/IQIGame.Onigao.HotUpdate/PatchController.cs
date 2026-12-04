using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.HotUpdate;

public class PatchController : IDisposable
{
	private readonly Dictionary<Type, IPatchLogic> patchLogics = new Dictionary<Type, IPatchLogic>();

	public PatchLogicContext patchLogicContext { get; private set; }

	public PatchController Init()
	{
		patchLogicContext = new PatchLogicContext(this);
		AddPatchLogic<PatchLogic_RequstVersionInfo>();
		AddPatchLogic<PatchLogic_LoadLocalCacheVersionData>();
		AddPatchLogic<PatchLogic_RequestPatchManifest>();
		AddPatchLogic<PatchLogic_VerifyExistResourceFiles>();
		AddPatchLogic<PatchLogic_CreatePatchDownloader>();
		AddPatchLogic<PatchLogic_DownloadPatchFiles>();
		AddPatchLogic<PatchLogic_AfterDownloadComplete>();
		AddPatchLogic<PatchLogic_FinishPatchDone>();
		return this;
	}

	private void AddPatchLogic<T>() where T : IPatchLogic, new()
	{
		T val = new T();
		patchLogics.Add(typeof(T), val);
	}

	private void GetPatchLogic<T>(out T logic) where T : IPatchLogic
	{
		if (patchLogics.TryGetValue(typeof(T), out var value))
		{
			logic = (T)value;
		}
		else
		{
			logic = default;
		}
	}

	public UniTask RunPatchLogic<T>() where T : IPatchLogic
	{
		if (PatchLogicUtility.IsQuitting || PatchLogicUtility.RequiresRestart)
		{
			return UniTask.FromCanceled();
		}
		if (patchLogics.TryGetValue(typeof(T), out var value))
		{
			return value.Run(patchLogicContext);
		}
		return UniTask.CompletedTask;
	}

	internal UniTask StartPatch(bool requestLatestVersion, params int[] tags)
	{
		patchLogicContext.SetUpdateTags(tags);
		Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchLogicContext, 201);
		if (!requestLatestVersion)
		{
			return RunPatchLogic<PatchLogic_LoadLocalCacheVersionData>();
		}
		return RunPatchLogic<PatchLogic_RequstVersionInfo>();
	}

	public void Dispose()
	{
		if (patchLogicContext != null)
		{
			patchLogicContext.Dispose();
			patchLogicContext = null;
		}
		foreach (KeyValuePair<Type, IPatchLogic> patchLogic in patchLogics)
		{
			patchLogic.Value.Dispose();
		}
		patchLogics.Clear();
	}
}
