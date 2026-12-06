using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace Utage;

[AddComponentMenu("Utage/Lib/File/AssetFileManager")]
[RequireComponent(typeof(StaticAssetManager))]
public class AssetFileManager : MonoBehaviour
{
	internal enum UnloadType
	{
		None,
		UnloadUnusedAsset,
		UnloadUnusedAssetAlways,
		NoneAndUnloadAssetBundleTrue
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass58_0
	{
		public AssetFileManager _003C_003E4__this;

		public AssetFileBase errorFile;

		public _003C_003Ec__DisplayClass58_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CCallbackFileLoadError_003Eb__0()
		{
			_003C_003E4__this.isWaitingRetry = false;
			_003C_003E4__this.ReloadFileSub(errorFile);
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoWaitRetry_003Ed__59 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileManager _003C_003E4__this;

		public AssetFileBase file;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public _003CCoWaitRetry_003Ed__59(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AssetFileManager assetFileManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (assetFileManager.isWaitingRetry)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			assetFileManager.ReloadFileSub(file);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoLoadWait_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileBase file;

		public Action<AssetFile> onComplete;

		public AssetFileManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ < -checked((long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ < -checked((long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoLoadWait_003Ed__73(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AssetFileManager assetFileManager = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
				if (file.IsLoadEnd)
				{
					onComplete(file);
					goto IL_0083;
				}
				assetFileManager.LoadSub(file, assetFileManager);
			}
			if (!file.IsLoadEnd)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			onComplete(file);
			goto IL_0083;
			IL_0083:
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass76_0
	{
		public AssetFileManager _003C_003E4__this;

		public AssetFileBase file;

		public _003C_003Ec__DisplayClass76_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CLoadAsync_003Eb__0()
		{
			if (_003C_003E4__this.isOutPutDebugLog)
			{
				UnityEngine.Debug.Log("Load End :" + file.FileName);
			}
			_003C_003E4__this.loadingFileList.Remove(file);
			_003C_003E4__this.LoadNextFile();
		}

		internal void _003CLoadAsync_003Eb__1()
		{
			if (_003C_003E4__this.dummyFiles.isEnable)
			{
				if (_003C_003E4__this.dummyFiles.outputErrorLog)
				{
					UnityEngine.Debug.LogError("Load Failed. Dummy file loaded:" + file.FileName + "\n" + file.LoadErrorMsg);
				}
				file.LoadDummy(_003C_003E4__this.dummyFiles);
				_003C_003E4__this.loadingFileList.Remove(file);
				_003C_003E4__this.LoadNextFile();
			}
			else
			{
				UnityEngine.Debug.LogError("Load Failed :" + file.FileName + "\n" + file.LoadErrorMsg);
				if (_003C_003E4__this.CallbackError != null)
				{
					_003C_003E4__this.CallbackError(file);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAsync_003Ed__76 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileManager _003C_003E4__this;

		public AssetFileBase file;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAsync_003Ed__76(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003Ec__DisplayClass76_0 CS_0024_003C_003E8__locals22 = new _003C_003Ec__DisplayClass76_0();
				CS_0024_003C_003E8__locals22._003C_003E4__this = _003C_003E4__this;
				CS_0024_003C_003E8__locals22.file = file;
				_003C_003E2__current = CS_0024_003C_003E8__locals22.file.LoadAsync(() =>
				{
					if (CS_0024_003C_003E8__locals22._003C_003E4__this.isOutPutDebugLog)
					{
						UnityEngine.Debug.Log("Load End :" + CS_0024_003C_003E8__locals22.file.FileName);
					}
					CS_0024_003C_003E8__locals22._003C_003E4__this.loadingFileList.Remove(CS_0024_003C_003E8__locals22.file);
					CS_0024_003C_003E8__locals22._003C_003E4__this.LoadNextFile();
				}, () =>
				{
					if (CS_0024_003C_003E8__locals22._003C_003E4__this.dummyFiles.isEnable)
					{
						if (CS_0024_003C_003E8__locals22._003C_003E4__this.dummyFiles.outputErrorLog)
						{
							UnityEngine.Debug.LogError("Load Failed. Dummy file loaded:" + CS_0024_003C_003E8__locals22.file.FileName + "\n" + CS_0024_003C_003E8__locals22.file.LoadErrorMsg);
						}
						CS_0024_003C_003E8__locals22.file.LoadDummy(CS_0024_003C_003E8__locals22._003C_003E4__this.dummyFiles);
						CS_0024_003C_003E8__locals22._003C_003E4__this.loadingFileList.Remove(CS_0024_003C_003E8__locals22.file);
						CS_0024_003C_003E8__locals22._003C_003E4__this.LoadNextFile();
					}
					else
					{
						UnityEngine.Debug.LogError("Load Failed :" + CS_0024_003C_003E8__locals22.file.FileName + "\n" + CS_0024_003C_003E8__locals22.file.LoadErrorMsg);
						if (CS_0024_003C_003E8__locals22._003C_003E4__this.CallbackError != null)
						{
							CS_0024_003C_003E8__locals22._003C_003E4__this.CallbackError(CS_0024_003C_003E8__locals22.file);
						}
					}
				});
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CReloadFileSubAsync_003Ed__78 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileManager _003C_003E4__this;

		public AssetFileBase file;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF0*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF0*/;
			}
		}

		[DebuggerHidden]
		public _003CReloadFileSubAsync_003Ed__78(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AssetFileManager assetFileManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = assetFileManager.StartCoroutine(assetFileManager.LoadAsync(file));
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CUnloadUnusedAssetsAsync_003Ed__86 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF4*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF4*/;
			}
		}

		[DebuggerHidden]
		public _003CUnloadUnusedAssetsAsync_003Ed__86(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AssetFileManager assetFileManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (assetFileManager.isOutPutDebugLog)
				{
					UnityEngine.Debug.Log("UnloadUnusedAssets");
				}
				assetFileManager.unloadingUnusedAssets = true;
				_003C_003E2__current = Resources.UnloadUnusedAssets();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				assetFileManager.unloadingUnusedAssets = false;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	[FormerlySerializedAs("fileIOManger")]
	private FileIOManager fileIOManager;

	[SerializeField]
	private bool enableResourcesLoadAsync = true;

	[SerializeField]
	private float timeOutDownload = 10f;

	[SerializeField]
	private int autoRetryCountOnDonwloadError = 5;

	[SerializeField]
	private int loadFileMax = 5;

	[SerializeField]
	[MinMax(0f, 100f, "min", "max")]
	private MinMaxInt rangeOfFilesOnMemory = new MinMaxInt
	{
		Min = 10,
		Max = 20
	};

	[SerializeField]
	private UnloadType unloadType = UnloadType.UnloadUnusedAsset;

	[SerializeField]
	internal bool loadLegacySoundExt;

	[SerializeField]
	internal bool isOutPutDebugLog;

	[SerializeField]
	internal bool isDebugCacheFileName;

	[SerializeField]
	internal bool isDebugBootDeleteChacheTextAndBinary;

	[SerializeField]
	internal bool isDebugBootDeleteChacheAll;

	[SerializeField]
	private AssetFileManagerSettings settings;

	[SerializeField]
	private AssetBundleInfoManager assetBundleInfoManager;

	[SerializeField]
	private AssetFileDummyOnLoadError dummyFiles = new AssetFileDummyOnLoadError();

	private List<AssetFileBase> loadingFileList = new List<AssetFileBase>();

	private List<AssetFileBase> loadWaitFileList = new List<AssetFileBase>();

	private List<AssetFileBase> usingFileList = new List<AssetFileBase>();

	private Dictionary<string, AssetFileBase> fileTbl = new Dictionary<string, AssetFileBase>();

	private CustomLoadManager customLoadManager;

	private StaticAssetManager staticAssetManager;

	private AssetFileManagerCheckerInEditor checkerInEditor = new AssetFileManagerCheckerInEditor();

	private Action<AssetFile> callbackError;

	private bool isWaitingRetry;

	private bool unloadingUnusedAssets;

	private static bool isEditorErrorCheck;

	private static AssetFileManager instance;

	public FileIOManager FileIOManager
	{
		get
		{
			return LHNGKALMHLN.MCJFCCOOKJM(this, ref fileIOManager);
		}
		set
		{
			fileIOManager = value;
		}
	}

	public bool EnableResourcesLoadAsync
	{
		get
		{
			return enableResourcesLoadAsync;
		}
		set
		{
			enableResourcesLoadAsync = value;
		}
	}

	public float TimeOutDownload
	{
		get
		{
			return timeOutDownload;
		}
		set
		{
			timeOutDownload = value;
		}
	}

	public int AutoRetryCountOnDonwloadError
	{
		get
		{
			return autoRetryCountOnDonwloadError;
		}
		set
		{
			autoRetryCountOnDonwloadError = value;
		}
	}

	public int MaxFilesOnMemory => rangeOfFilesOnMemory.Max;

	public int MinFilesOnMemory => rangeOfFilesOnMemory.Min;

	internal UnloadType UnloadUnusedType => unloadType;

	public AssetFileManagerSettings Settings
	{
		get
		{
			return settings;
		}
		set
		{
			settings = value;
		}
	}

	public AssetBundleInfoManager AssetBundleInfoManager
	{
		get
		{
			return LHNGKALMHLN.EDMFCKNEDOJ(this, ref assetBundleInfoManager);
		}
		set
		{
			assetBundleInfoManager = value;
		}
	}

	private CustomLoadManager CustomLoadManager => LHNGKALMHLN.EDMFCKNEDOJ(this, ref customLoadManager);

	private StaticAssetManager StaticAssetManager => LHNGKALMHLN.EDMFCKNEDOJ(this, ref staticAssetManager);

	private AssetFileManagerCheckerInEditor CheckerInEditor => checkerInEditor;

	public Action<AssetFile> CallbackError
	{
		get
		{
			return callbackError ?? (callbackError = CallbackFileLoadError);
		}
		set
		{
			callbackError = value;
		}
	}

	public static bool IsEditorErrorCheck
	{
		get
		{
			return isEditorErrorCheck;
		}
		set
		{
			isEditorErrorCheck = value;
		}
	}

	private void CallbackFileLoadError(AssetFile file)
	{
		_003C_003Ec__DisplayClass58_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass58_0();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.errorFile = file as AssetFileBase;
		string text = file.LoadErrorMsg + "\n" + file.FileName;
		UnityEngine.Debug.LogError(text);
		if (SystemUi.GetInstance() != null)
		{
			if (isWaitingRetry)
			{
				StartCoroutine(CoWaitRetry(CS_0024_003C_003E8__locals7.errorFile));
				return;
			}
			isWaitingRetry = true;
			SystemUi.GetInstance().OpenDialog1Button(text, LanguageSystemText.LocalizeText(SystemText.Retry), () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.isWaitingRetry = false;
				CS_0024_003C_003E8__locals7._003C_003E4__this.ReloadFileSub(CS_0024_003C_003E8__locals7.errorFile);
			});
		}
		else
		{
			ReloadFileSub(CS_0024_003C_003E8__locals7.errorFile);
		}
	}

	[IteratorStateMachine(typeof(_003CCoWaitRetry_003Ed__59))]
	private IEnumerator CoWaitRetry(AssetFileBase file)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoWaitRetry_003Ed__59(0)
		{
			_003C_003E4__this = this,
			file = file
		};
	}

	private void Awake()
	{
		if (null == instance)
		{
			instance = this;
		}
	}

	private AssetFileBase FindFromSoundKey(string path, string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}
		AssetFileBase assetFileBase = FindFromTbl(path, "", null);
		if (assetFileBase != null)
		{
			return assetFileBase;
		}
		foreach (KeyValuePair<string, AssetFileBase> item in fileTbl)
		{
			assetFileBase = item.Value;
			if (assetFileBase.SettingData is IAssetFileSoundSettingDataKey assetFileSoundSettingDataKey && assetFileSoundSettingDataKey.Key == key)
			{
				return assetFileBase;
			}
		}
		return null;
	}

	private AssetFileBase AddSub(string path, IAssetFileSettingData settingData)
	{
		string pathChangedSoundExt = GetPathChangedSoundExt(path);
		AssetFileBase assetFileBase = FindFromTbl(path, pathChangedSoundExt, settingData);
		if (assetFileBase != null)
		{
			return assetFileBase;
		}
		AssetBundleInfo assetBundleInfo = FindAssetBundleInfo(path, pathChangedSoundExt);
		AssetFileInfo fileInfo = new AssetFileInfo(path, settings, assetBundleInfo);
		assetFileBase = StaticAssetManager.FindAssetFile(this, fileInfo, settingData);
		if (assetFileBase == null)
		{
			assetFileBase = CustomLoadManager.Find(this, fileInfo, settingData);
			if (assetFileBase == null)
			{
				assetFileBase = new AssetFileUtage(this, fileInfo, settingData);
			}
		}
		fileTbl.Add(path, assetFileBase);
		return assetFileBase;
	}

	private void AddFileCheckerInEditor(string path, IAssetFileSettingData settingData)
	{
		if (!StaticAssetManager.Contains(path))
		{
			CheckerInEditor.AddFile(path, settingData);
		}
	}

	private string GetPathChangedSoundExt(string path)
	{
		if (!loadLegacySoundExt)
		{
			return "";
		}
		string extension = FilePathUtil.GetExtension(path);
		if (string.Compare(extension, ".ogg", ignoreCase: true) == 0)
		{
			return FilePathUtil.ChangeExtension(path, ".mp3");
		}
		if (string.Compare(extension, ".mp3", ignoreCase: true) == 0)
		{
			return FilePathUtil.ChangeExtension(path, ".ogg");
		}
		return "";
	}

	private AssetFileBase FindFromTbl(string path, string path2, IAssetFileSettingData settingData)
	{
		if (fileTbl.TryGetValue(path, out var value))
		{
			return value;
		}
		if (string.IsNullOrEmpty(path2))
		{
			return null;
		}
		if (fileTbl.TryGetValue(path2, out value))
		{
			UnityEngine.Debug.Log("find from path2  = " + path2);
			return value;
		}
		return null;
	}

	private AssetBundleInfo FindAssetBundleInfo(string path, string path2)
	{
		AssetBundleInfo assetBundleInfo = AssetBundleInfoManager.FindAssetBundleInfo(path);
		if (assetBundleInfo != null)
		{
			return assetBundleInfo;
		}
		if (string.IsNullOrEmpty(path2))
		{
			return null;
		}
		assetBundleInfo = AssetBundleInfoManager.FindAssetBundleInfo(path2);
		if (assetBundleInfo != null)
		{
			UnityEngine.Debug.Log("find from path2  = " + path2);
			return assetBundleInfo;
		}
		return null;
	}

	private void DownloadSub(AssetFileBase file)
	{
		if (!file.CheckCacheOrLocal())
		{
			file.ReadyToLoad(AssetFileLoadPriority.DownloadOnly, null);
			AddLoadFile(file);
		}
	}

	private void PreloadSub(AssetFileBase file, object referenceObj)
	{
		AddUseList(file);
		file.ReadyToLoad(AssetFileLoadPriority.Preload, referenceObj);
		AddLoadFile(file);
	}

	private AssetFile BackGroundLoadSub(AssetFileBase file, object referenceObj)
	{
		AddUseList(file);
		file.ReadyToLoad(AssetFileLoadPriority.BackGround, referenceObj);
		AddLoadFile(file);
		return file;
	}

	private AssetFile LoadSub(AssetFileBase file, object referenceObj)
	{
		AddUseList(file);
		file.ReadyToLoad(AssetFileLoadPriority.Default, referenceObj);
		AddLoadFile(file);
		return file;
	}

	private void AddUseList(AssetFileBase file)
	{
		if (!usingFileList.Contains(file))
		{
			usingFileList.Add(file);
		}
	}

	private void LoadSub(AssetFileBase file, Action<AssetFile> onComplete)
	{
		StartCoroutine(CoLoadWait(file, onComplete));
	}

	[IteratorStateMachine(typeof(_003CCoLoadWait_003Ed__73))]
	private IEnumerator CoLoadWait(AssetFileBase file, Action<AssetFile> onComplete)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoLoadWait_003Ed__73(0)
		{
			_003C_003E4__this = this,
			file = file,
			onComplete = onComplete
		};
	}

	private void AddLoadFile(AssetFileBase file)
	{
		TryAddLoadingFileList(file);
	}

	private bool TryAddLoadingFileList(AssetFileBase file)
	{
		if (file.IsLoadEnd)
		{
			return false;
		}
		if (loadingFileList.Contains(file))
		{
			return false;
		}
		if (loadingFileList.Count < loadFileMax)
		{
			loadingFileList.Add(file);
			if (isOutPutDebugLog)
			{
				UnityEngine.Debug.Log("Load Start :" + file.FileName);
			}
			StartCoroutine(LoadAsync(file));
			return true;
		}
		if (!loadWaitFileList.Contains(file))
		{
			loadWaitFileList.Add(file);
			return false;
		}
		return false;
	}

	[IteratorStateMachine(typeof(_003CLoadAsync_003Ed__76))]
	private IEnumerator LoadAsync(AssetFileBase file)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAsync_003Ed__76(0)
		{
			_003C_003E4__this = this,
			file = file
		};
	}

	private void ReloadFileSub(AssetFileBase file)
	{
		StartCoroutine(ReloadFileSubAsync(file));
	}

	[IteratorStateMachine(typeof(_003CReloadFileSubAsync_003Ed__78))]
	private IEnumerator ReloadFileSubAsync(AssetFileBase file)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CReloadFileSubAsync_003Ed__78(0)
		{
			_003C_003E4__this = this,
			file = file
		};
	}

	private void LoadNextFile()
	{
		AssetFileBase assetFileBase = null;
		foreach (AssetFileBase loadWaitFile in loadWaitFileList)
		{
			if (assetFileBase == null)
			{
				assetFileBase = loadWaitFile;
			}
			else if (loadWaitFile.Priority < assetFileBase.Priority)
			{
				assetFileBase = loadWaitFile;
			}
		}
		if (assetFileBase != null)
		{
			if (assetFileBase.IsLoadEnd)
			{
				loadWaitFileList.Remove(assetFileBase);
			}
			else if (TryAddLoadingFileList(assetFileBase))
			{
				loadWaitFileList.Remove(assetFileBase);
			}
		}
	}

	private void LateUpdate()
	{
		int totalOnMemoryFileCount = GetTotalOnMemoryFileCount();
		if (totalOnMemoryFileCount > MaxFilesOnMemory)
		{
			UnloadUnusedFileList(totalOnMemoryFileCount - MinFilesOnMemory);
		}
	}

	private void OnDestroy()
	{
		UnloadUnusedFileList(int.MaxValue, all: true);
		instance = null;
	}

	private int GetTotalOnMemoryFileCount()
	{
		int num = loadingFileList.Count;
		foreach (AssetFileBase usingFile in usingFileList)
		{
			if (!usingFile.IgnoreUnload && usingFile.IsLoadEnd)
			{
				num++;
			}
		}
		return num;
	}

	private void UnloadUnusedFileList(int count, bool all = false)
	{
		if (usingFileList.Count <= 0 || count <= 0)
		{
			return;
		}
		int num = 0;
		List<AssetFileBase> list = new List<AssetFileBase>();
		foreach (AssetFileBase usingFile in usingFileList)
		{
			if (count <= 0 || usingFile.IgnoreUnload || !usingFile.IsLoadEnd || usingFile.ReferenceCount > 0)
			{
				list.Add(usingFile);
				continue;
			}
			if (isOutPutDebugLog)
			{
				UnityEngine.Debug.Log("Unload " + usingFile.FileName);
			}
			usingFile.Unload(all);
			count--;
			if (usingFile.FileType == AssetFileType.UnityObject)
			{
				num++;
			}
		}
		UnloadUnusedAssets(num);
		usingFileList = list;
	}

	private void UnloadUnusedAssets(int count)
	{
		switch (unloadType)
		{
		default:
			return;
		case UnloadType.UnloadUnusedAsset:
			if (count <= 0)
			{
				return;
			}
			break;
		case UnloadType.None:
		case UnloadType.NoneAndUnloadAssetBundleTrue:
			return;
		case UnloadType.UnloadUnusedAssetAlways:
			break;
		}
		if (!unloadingUnusedAssets && gameObject.activeInHierarchy)
		{
			StartCoroutine(UnloadUnusedAssetsAsync());
		}
	}

	[IteratorStateMachine(typeof(_003CUnloadUnusedAssetsAsync_003Ed__86))]
	private IEnumerator UnloadUnusedAssetsAsync()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CUnloadUnusedAssetsAsync_003Ed__86(0)
		{
			_003C_003E4__this = this
		};
	}

	private bool IsLoadEnd(AssetFileLoadPriority priority)
	{
		foreach (AssetFileBase loadingFile in loadingFileList)
		{
			if (loadingFile.Priority <= priority && !loadingFile.IsLoadEnd)
			{
				return false;
			}
		}
		foreach (AssetFileBase loadWaitFile in loadWaitFileList)
		{
			if (loadWaitFile.Priority <= priority && !loadWaitFile.IsLoadEnd)
			{
				return false;
			}
		}
		return true;
	}

	private int CountLoading(AssetFileLoadPriority priority)
	{
		int num = 0;
		foreach (AssetFileBase loadingFile in loadingFileList)
		{
			if (loadingFile.Priority <= priority && !loadingFile.IsLoadEnd)
			{
				num++;
			}
		}
		foreach (AssetFileBase loadWaitFile in loadWaitFileList)
		{
			if (loadWaitFile.Priority <= priority && !loadWaitFile.IsLoadEnd)
			{
				num++;
			}
		}
		return num;
	}

	internal static bool IsInitialized()
	{
		return true;
	}

	public static void InitLoadTypeSetting(AssetFileManagerSettings.LoadType loadTypeSetting)
	{
		GetInstance().Settings.BootInit(loadTypeSetting);
	}

	public static void InitError(Action<AssetFile> callbackError)
	{
		GetInstance().CallbackError = callbackError;
	}

	public static void ClearCheckErrorInEditor()
	{
		AssetFileManager assetFileManager = GetInstance();
		if (assetFileManager != null)
		{
			assetFileManager.CheckerInEditor.Clear();
		}
	}

	public static void CheckErrorInEditor(string rootPath, bool checkExt)
	{
		AssetFileManager assetFileManager = GetInstance();
		if (assetFileManager != null)
		{
			assetFileManager.CheckerInEditor.CheckAll(rootPath, checkExt);
		}
	}

	public static AssetFile GetFileCreateIfMissing(string path, IAssetFileSettingData settingData = null)
	{
		if (!IsEditorErrorCheck)
		{
			return GetInstance().AddSub(path, settingData);
		}
		AssetFileManager assetFileManager = GetInstance();
		if (assetFileManager != null)
		{
			assetFileManager.AddFileCheckerInEditor(path, settingData);
		}
		return null;
	}

	public static AssetFile GetSoundFileCreateIfMissing(string path, string key)
	{
		if (!IsEditorErrorCheck)
		{
			AssetFile assetFile = GetInstance().FindFromSoundKey(path, key);
			if (assetFile != null)
			{
				return assetFile;
			}
			return GetInstance().AddSub(path, null);
		}
		return null;
	}

	public static AssetFile Load(string path, object referenceObj)
	{
		return Load(GetFileCreateIfMissing(path), referenceObj);
	}

	public static AssetFile Load(AssetFile file, object referenceObj)
	{
		return GetInstance().LoadSub(file as AssetFileBase, referenceObj);
	}

	public static void Load(AssetFile file, Action<AssetFile> onComplete)
	{
		GetInstance().LoadSub(file as AssetFileBase, onComplete);
	}

	public static void Preload(string path, object referenceObj)
	{
		Preload(GetFileCreateIfMissing(path), referenceObj);
	}

	public static void Preload(AssetFile file, object referenceObj)
	{
		GetInstance().PreloadSub(file as AssetFileBase, referenceObj);
	}

	public static AssetFile BackGroundLoad(string path, object referenceObj)
	{
		return BackGroundLoad(GetFileCreateIfMissing(path), referenceObj);
	}

	public static AssetFile BackGroundLoad(AssetFile file, object referenceObj)
	{
		return GetInstance().BackGroundLoadSub(file as AssetFileBase, referenceObj);
	}

	public static void Download(string path)
	{
		Download(GetFileCreateIfMissing(path));
	}

	public static void Download(AssetFile file)
	{
		GetInstance().DownloadSub(file as AssetFileBase);
	}

	public static bool IsLoadEnd()
	{
		return GetInstance().IsLoadEnd(AssetFileLoadPriority.Preload);
	}

	public static bool IsDownloadEnd()
	{
		return GetInstance().IsLoadEnd(AssetFileLoadPriority.DownloadOnly);
	}

	public static int CountLoading()
	{
		return GetInstance().CountLoading(AssetFileLoadPriority.Preload);
	}

	public static int CountDownloading()
	{
		return GetInstance().CountLoading(AssetFileLoadPriority.DownloadOnly);
	}

	public static void UnloadUnusedAll()
	{
		GetInstance().UnloadUnusedAssets(int.MaxValue);
	}

	public static void UnloadUnused(int count)
	{
		GetInstance().UnloadUnusedAssets(count);
	}

	public static void AddAssetFileTypeExtensions(AssetFileType type, string[] extensions)
	{
		GetInstance().Settings.AddExtensions(type, extensions);
	}

	public static bool ContainsStaticAsset(UnityEngine.Object asset)
	{
		return GetInstance().StaticAssetManager.Contains(asset);
	}

	public static CustomLoadManager GetCustomLoadManager()
	{
		return GetInstance().CustomLoadManager;
	}

	public static void SetLoadErrorCallBack(Action<AssetFile> callbackError)
	{
		GetInstance().callbackError = callbackError;
	}

	public static void ReloadFile(AssetFile file)
	{
		GetInstance().ReloadFileSub(file as AssetFileBase);
	}

	public static AssetFileManager GetInstance()
	{
		if (instance == null)
		{
			instance = UnityEngine.Object.FindObjectOfType<AssetFileManager>();
			if (instance == null && !isEditorErrorCheck)
			{
				UnityEngine.Debug.LogError("Not Found AssetFileManager in current scene");
			}
		}
		return instance;
	}
}
