using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace Utage;

internal class AssetFileUtage : AssetFileBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public AssetFileUtage _003C_003E4__this;

		public Action onComplete;

		public Action onFailed;

		public _003C_003Ec__DisplayClass10_0()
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
			if (_003C_003E4__this.Priority != AssetFileLoadPriority.DownloadOnly)
			{
				_003C_003E4__this.IsLoadEnd = true;
			}
			onComplete();
		}

		internal void _003CLoadAsync_003Eb__1()
		{
			_003C_003E4__this.IsLoadError = true;
			onFailed();
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAsync_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileUtage _003C_003E4__this;

		public Action onComplete;

		public Action onFailed;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAsync_003Ed__10(int _003C_003E1__state)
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
			AssetFileUtage assetFileUtage = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass10_0();
				CS_0024_003C_003E8__locals8._003C_003E4__this = _003C_003E4__this;
				CS_0024_003C_003E8__locals8.onComplete = onComplete;
				CS_0024_003C_003E8__locals8.onFailed = onFailed;
				assetFileUtage.IsLoadEnd = false;
				assetFileUtage.IsLoadError = false;
				_003C_003E2__current = assetFileUtage.LoadAsyncSub(assetFileUtage.LoadPath, () =>
				{
					if (CS_0024_003C_003E8__locals8._003C_003E4__this.Priority != AssetFileLoadPriority.DownloadOnly)
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.IsLoadEnd = true;
					}
					CS_0024_003C_003E8__locals8.onComplete();
				}, () =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.IsLoadError = true;
					CS_0024_003C_003E8__locals8.onFailed();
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
	private sealed class _003CLoadAsyncSub_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileUtage _003C_003E4__this;

		public string path;

		public Action onComplete;

		public Action onFailed;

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
		public _003CLoadAsyncSub_003Ed__11(int _003C_003E1__state)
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
			AssetFileUtage assetFileUtage = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				AssetFileStrageType strageType = assetFileUtage.FileInfo.StrageType;
				if (strageType == AssetFileStrageType.Resources)
				{
					if (assetFileUtage.FileManager.EnableResourcesLoadAsync)
					{
						_003C_003E2__current = assetFileUtage.LoadResourceAsync(path, onComplete, onFailed);
						_003C_003E1__state = 1;
						return true;
					}
					assetFileUtage.LoadResource(path, onComplete, onFailed);
					break;
				}
				_003C_003E2__current = assetFileUtage.LoadAssetBundleAsync(path, onComplete, onFailed);
				_003C_003E1__state = 2;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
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
	private sealed class _003CLoadResourceAsync_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileUtage _003C_003E4__this;

		public string loadPath;

		public Action onComplete;

		public Action onFailed;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAB*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAB*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadResourceAsync_003Ed__15(int _003C_003E1__state)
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
			AssetFileUtage assetFileUtage = _003C_003E4__this;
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
			{
				_003C_003E1__state = -1;
				assetFileUtage.Path = "Assets/" + loadPath;
				AssetFileType fileType = assetFileUtage.FileType;
				if (fileType == AssetFileType.Texture)
				{
					assetFileUtage.LoadAsset(Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture2D>(assetFileUtage.Path), onComplete, onFailed);
				}
				else
				{
					assetFileUtage.LoadAsset(Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(assetFileUtage.Path), onComplete, onFailed);
				}
				return false;
			}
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
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public AssetBundle assetBundle;

		public _003C_003Ec__DisplayClass16_0()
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

		internal void _003CLoadAssetBundleAsync_003Eb__0(AssetBundle x)
		{
			assetBundle = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAssetBundleAsync_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetFileUtage _003C_003E4__this;

		public string path;

		public Action onComplete;

		public Action onFailed;

		private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ == ((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ == ((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAssetBundleAsync_003Ed__16(int _003C_003E1__state)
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
			AssetFileUtage assetFileUtage = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				WWWEx wWWEx = assetFileUtage.MakeWWWEx(path);
				wWWEx.RetryCount = assetFileUtage.FileManager.AutoRetryCountOnDonwloadError;
				wWWEx.TimeOut = assetFileUtage.FileManager.TimeOutDownload;
				assetFileUtage.AssetBundle = null;
				if (assetFileUtage.Priority == AssetFileLoadPriority.DownloadOnly)
				{
					_003C_003E2__current = wWWEx.DownLoadAssetBundleAsync(onComplete, onFailed);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass16_0();
				_003C_003E8__1.assetBundle = null;
				_003C_003E2__current = wWWEx.LoadFromCacheOrDownloadAssetBundleAsync((AssetBundle x) =>
				{
					_003C_003E8__1.assetBundle = x;
				}, onFailed);
				_003C_003E1__state = 2;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				if (_003C_003E8__1.assetBundle != null)
				{
					_003C_003E2__current = assetFileUtage.LoadAssetBundleAsync(_003C_003E8__1.assetBundle, onComplete, onFailed);
					_003C_003E1__state = 3;
					return true;
				}
				goto IL_0129;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_0129;
				}
				IL_0129:
				_003C_003E8__1 = null;
				break;
			}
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
	private sealed class _003CLoadAssetBundleAsync_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetBundle assetBundle;

		public AssetFileUtage _003C_003E4__this;

		public Action onFailed;

		public Action onComplete;

		private AssetBundleRequest _003Crequest_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0005: Stack underflow*/ == ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				//IL_0003: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0005: Stack underflow*/ == ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAssetBundleAsync_003Ed__18(int _003C_003E1__state)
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
			AssetFileUtage assetFileUtage = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Crequest_003E5__2 = assetBundle.LoadAllAssetsAsync(assetFileUtage.GetResourceType());
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Crequest_003E5__2.isDone)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			UnityEngine.Object[] allAssets = _003Crequest_003E5__2.allAssets;
			if (allAssets == null || allAssets.Length == 0)
			{
				assetFileUtage.SetLoadError("AssetBundleType Error");
				assetBundle.Unload(unloadAllLoadedObjects: true);
				onFailed();
			}
			else
			{
				assetFileUtage.LoadAsset(allAssets[0], onComplete, onFailed);
				allAssets = null;
				_003Crequest_003E5__2 = null;
				if (assetFileUtage.FileType == AssetFileType.UnityObject && assetFileUtage.FileManager.UnloadUnusedType == AssetFileManager.UnloadType.NoneAndUnloadAssetBundleTrue)
				{
					assetFileUtage.AssetBundle = assetBundle;
				}
				else
				{
					assetBundle.Unload(unloadAllLoadedObjects: false);
				}
			}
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

	protected string LoadPath { get; set; }

	protected AssetBundle AssetBundle { get; set; }

	public AssetFileUtage(AssetFileManager assetFileManager, AssetFileInfo fileInfo, IAssetFileSettingData settingData)
		: base(assetFileManager, fileInfo, settingData)
	{
		LoadPath = ParseLoadPath();
	}

	public override bool CheckCacheOrLocal()
	{
		if (FileInfo.StrageType == AssetFileStrageType.Server)
		{
			return Caching.IsVersionCached(LoadPath, FileInfo.AssetBundleInfo.Hash);
		}
		return true;
	}

	[IteratorStateMachine(typeof(_003CLoadAsync_003Ed__10))]
	public override IEnumerator LoadAsync(Action onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAsync_003Ed__10(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAsyncSub_003Ed__11))]
	private IEnumerator LoadAsyncSub(string path, Action onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAsyncSub_003Ed__11(0)
		{
			_003C_003E4__this = this,
			path = path,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}

	private Type GetResourceType()
	{
		return FileType switch
		{
			AssetFileType.Text => typeof(TextAsset), 
			AssetFileType.Texture => typeof(Texture2D), 
			AssetFileType.Sound => typeof(AudioClip), 
			_ => typeof(UnityEngine.Object), 
		};
	}

	private void SetLoadError(string errorMsg)
	{
		LoadErrorMsg = errorMsg + " : load from " + LoadPath;
		IsLoadError = true;
	}

	private void LoadResource(string loadPath, Action onComplete, Action onFailed)
	{
		Path = FilePathUtil.GetPathWithoutExtension(loadPath);
		AssetFileType fileType = FileType;
		UnityEngine.Object asset = ((fileType != AssetFileType.Texture) ? Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE(Path) : Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Texture2D>(Path));
		LoadAsset(asset, onComplete, onFailed);
	}

	[IteratorStateMachine(typeof(_003CLoadResourceAsync_003Ed__15))]
	private IEnumerator LoadResourceAsync(string loadPath, Action onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadResourceAsync_003Ed__15(0)
		{
			_003C_003E4__this = this,
			loadPath = loadPath,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAssetBundleAsync_003Ed__16))]
	private IEnumerator LoadAssetBundleAsync(string path, Action onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAssetBundleAsync_003Ed__16(0)
		{
			_003C_003E4__this = this,
			path = path,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}

	private WWWEx MakeWWWEx(string path)
	{
		if (FileInfo.AssetBundleInfo == null)
		{
			return new WWWEx(path);
		}
		if (!FileInfo.AssetBundleInfo.CacheLoad)
		{
			return new WWWEx(path);
		}
		if (FileInfo.AssetBundleInfo.Hash.isValid)
		{
			return new WWWEx(path, FileInfo.AssetBundleInfo.Hash);
		}
		return new WWWEx(path, FileInfo.AssetBundleInfo.Version);
	}

	[IteratorStateMachine(typeof(_003CLoadAssetBundleAsync_003Ed__18))]
	private IEnumerator LoadAssetBundleAsync(AssetBundle assetBundle, Action onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAssetBundleAsync_003Ed__18(0)
		{
			_003C_003E4__this = this,
			assetBundle = assetBundle,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}

	private void LoadAsset(UnityEngine.Object asset, Action onComplete, Action onFailed)
	{
		if (asset == null)
		{
			SetLoadError("LoadResource Error");
			onFailed();
			return;
		}
		switch (FileType)
		{
		case AssetFileType.Text:
			Text = asset as TextAsset;
			if (null == Text)
			{
				SetLoadError("LoadResource Error");
			}
			break;
		case AssetFileType.Texture:
			Texture = asset as Texture2D;
			if (null == Texture)
			{
				SetLoadError("LoadResource Error");
			}
			break;
		case AssetFileType.Sound:
			Sound = asset as AudioClip;
			if (null == Sound)
			{
				SetLoadError("LoadResource Error");
			}
			break;
		default:
			UnityObject = asset;
			if (null == UnityObject)
			{
				SetLoadError("LoadResource Error");
			}
			break;
		}
		if (IsLoadError)
		{
			onFailed();
		}
		else
		{
			onComplete();
		}
	}

	public override void Unload(bool all = false)
	{
		switch (FileType)
		{
		case AssetFileType.Text:
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(Text);
			break;
		case AssetFileType.Texture:
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(Texture);
			break;
		case AssetFileType.Sound:
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(Sound);
			break;
		case AssetFileType.UnityObject:
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(UnityObject);
			break;
		}
		Text = null;
		Texture = null;
		Sound = null;
		UnityObject = null;
		if (AssetBundle != null)
		{
			AssetBundle.Unload(unloadAllLoadedObjects: true);
			AssetBundle = null;
		}
		IsLoadEnd = false;
		Priority = AssetFileLoadPriority.DownloadOnly;
	}
}
