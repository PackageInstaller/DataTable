using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Networking;

namespace IQIGame.Onigao.HotUpdate;

internal class PatchLogic_VerifyExistResourceFiles : IPatchLogic, IDisposable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadBuildinPatchManifest_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<PatchManifestData> _003C_003Et__builder;

		public PatchLogicContext patchContext;

		private UnityWebRequest _003Crequest_003E5__2;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			PatchManifestData result;
			try
			{
				try
				{
					if (num != 0)
					{
						string streamingPathForWWW = Singleton<FilePathHelper>.Instance.GetStreamingPathForWWW("patch/" + PatchLogicUtility.GetPatchManfistFileName(patchContext.localAppVersion.ToString()));
						_003Crequest_003E5__2 = UnityWebRequest.Get(streamingPathForWWW);
					}
					try
					{
						UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter;
						if (num != 0)
						{
							awaiter = _003Crequest_003E5__2.SendWebRequest().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter.GetResult();
						if (_003Crequest_003E5__2.result != UnityWebRequest.Result.Success || _003Crequest_003E5__2.responseCode != 200)
						{
							UnityEngine.Debug.LogWarning("[PatchLogic_VerifyExistResourceFiles|LoadBuildinPatchManifest] Error: " + _003Crequest_003E5__2.error);
							result = null;
						}
						else
						{
							MemoryStream memoryStream = new MemoryStream(_003Crequest_003E5__2.downloadHandler.data);
							try
							{
								BinaryReader binaryReader = new BinaryReader(memoryStream);
								try
								{
									PatchManifestData patchManifestData = new PatchManifestData();
									patchManifestData.Read4Binary(binaryReader);
									result = patchManifestData;
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)binaryReader)?.Dispose();
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)memoryStream)?.Dispose();
								}
							}
						}
					}
					finally
					{
						if (num < 0 && _003Crequest_003E5__2 != null)
						{
							((IDisposable)_003Crequest_003E5__2).Dispose();
						}
					}
				}
				catch (UnityWebRequestException)
				{
					LogGame.LogWarning("[PatchLogic_VerifyExistResourceFiles|LoadBuildinPatchManifest] build in config not found");
					result = null;
				}
				catch (Exception arg)
				{
					LogGame.LogError(string.Format("[{0}|{1}] Exception: {2}", "PatchLogic_VerifyExistResourceFiles", "LoadBuildinPatchManifest", arg));
					goto IL_0183;
				}
				goto end_IL_0007;
				IL_0183:
				result = null;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public async UniTask Run(PatchLogicContext patchContext)
	{
		patchContext.existResourceFiles.Clear();
		PatchManifestData patchManifestData = await LoadBuildinPatchManifest(patchContext);
		if (patchManifestData != null)
		{
			foreach (PatchFileInfo fileInfo2 in patchManifestData.fileInfoList)
			{
				patchContext.existResourceFiles.set_Item(fileInfo2.filePath, fileInfo2);
			}
		}
		PatchManifestData patchManifestData2 = patchContext.installedPatchManifest;
		if (patchManifestData2 == null && patchContext.localVersionInfo != null && PatchLogicUtility.TryLoadInstalledPatchManifestFile(patchContext.localVersionInfo.resVersion, out var patchManifestData3))
		{
			patchManifestData2 = patchManifestData3;
			patchContext.installedPatchManifest = patchManifestData3;
		}
		if (patchManifestData2 != null)
		{
			foreach (PatchFileInfo fileInfo3 in patchManifestData2.fileInfoList)
			{
				FileInfo fileInfo = new FileInfo(Singleton<FilePathHelper>.Instance.GetPersistentDataPath(fileInfo3.filePath));
				if (fileInfo.Exists && fileInfo.Length == fileInfo3.fileSize)
				{
					patchContext.existResourceFiles.set_Item(fileInfo3.filePath, fileInfo3);
				}
			}
		}
		await patchContext.RunPatchLogic<PatchLogic_CreatePatchDownloader>();
	}

	[AsyncStateMachine(typeof(_003CLoadBuildinPatchManifest_003Ed__1))]
	public UniTask<PatchManifestData> LoadBuildinPatchManifest(PatchLogicContext patchContext)
	{
		_003CLoadBuildinPatchManifest_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<PatchManifestData>.Create();
		stateMachine.patchContext = patchContext;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void Dispose()
	{
	}
}
