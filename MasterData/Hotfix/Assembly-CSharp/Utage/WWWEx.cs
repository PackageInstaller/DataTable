using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

namespace Utage;

public class WWWEx
{
	public enum Type
	{
		Default,
		Cache
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public Action onComplete;

		public Action onFailed;

		public _003C_003Ec__DisplayClass53_0()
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

		internal void _003CDownLoadAssetBundleAsync_003Eb__0(UnityWebRequest www)
		{
			onComplete();
		}

		internal void _003CDownLoadAssetBundleAsync_003Eb__1(UnityWebRequest www)
		{
			onFailed();
		}
	}

	[CompilerGenerated]
	private sealed class _003CDownLoadAssetBundleAsync_003Ed__53 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action onComplete;

		public Action onFailed;

		public WWWEx _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < (/*Error near IL_0004: Stack underflow*/ & /*Error near IL_0002: ldloc 1 (out-of-bounds)*/))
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
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < (/*Error near IL_0004: Stack underflow*/ & /*Error near IL_0002: ldloc 1 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CDownLoadAssetBundleAsync_003Ed__53(int _003C_003E1__state)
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
			WWWEx wWWEx = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003Ec__DisplayClass53_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass53_0();
				CS_0024_003C_003E8__locals4.onComplete = onComplete;
				CS_0024_003C_003E8__locals4.onFailed = onFailed;
				_003C_003E2__current = wWWEx.LoadAsync((UnityWebRequest www) =>
				{
					CS_0024_003C_003E8__locals4.onComplete();
				}, (UnityWebRequest www) =>
				{
					CS_0024_003C_003E8__locals4.onFailed();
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
	private sealed class _003C_003Ec__DisplayClass54_0
	{
		public Action<AssetBundle> onComplete;

		public Action onFailed;

		public _003C_003Ec__DisplayClass54_0()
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

		internal void _003CLoadFromCacheOrDownloadAssetBundleAsync_003Eb__0(UnityWebRequest www, AssetBundle assetBundle)
		{
			onComplete(assetBundle);
		}

		internal void _003CLoadFromCacheOrDownloadAssetBundleAsync_003Eb__1(UnityWebRequest www)
		{
			onFailed();
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadFromCacheOrDownloadAssetBundleAsync_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action<AssetBundle> onComplete;

		public Action onFailed;

		public WWWEx _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldarg 95 (out-of-bounds)*/)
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
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldarg 95 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadFromCacheOrDownloadAssetBundleAsync_003Ed__54(int _003C_003E1__state)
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
			WWWEx wWWEx = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003Ec__DisplayClass54_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass54_0();
				CS_0024_003C_003E8__locals4.onComplete = onComplete;
				CS_0024_003C_003E8__locals4.onFailed = onFailed;
				_003C_003E2__current = wWWEx.LoadAssetBundleAsync((UnityWebRequest www, AssetBundle assetBundle) =>
				{
					CS_0024_003C_003E8__locals4.onComplete(assetBundle);
				}, (UnityWebRequest www) =>
				{
					CS_0024_003C_003E8__locals4.onFailed();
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
	private sealed class _003C_003Ec__DisplayClass55_0
	{
		public Action<UnityWebRequest> onComplete;

		public WWWEx _003C_003E4__this;

		public Action<UnityWebRequest> onFailed;

		public _003C_003Ec__DisplayClass55_0()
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

		internal void _003CLoadAsync_003Eb__0(UnityWebRequest www)
		{
			onComplete(www);
		}

		internal void _003CLoadAsync_003Eb__1(UnityWebRequest www)
		{
			if (!_003C_003E4__this.IgnoreDebugLog)
			{
				UnityEngine.Debug.LogError("WWW load error " + www.url + "\n" + www.error);
			}
			if (onFailed != null)
			{
				onFailed(www);
			}
		}

		internal void _003CLoadAsync_003Eb__2(UnityWebRequest www)
		{
			if (!_003C_003E4__this.IgnoreDebugLog)
			{
				UnityEngine.Debug.LogError("WWW timeout " + www.url);
			}
			if (onFailed != null)
			{
				onFailed(www);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAsyncSub_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WWWEx _003C_003E4__this;

		public int retryCount;

		public Action<UnityWebRequest> onTimeOut;

		public Action<UnityWebRequest> onFailed;

		public Action<UnityWebRequest> onComplete;

		private bool _003Cretry_003E5__2;

		private UnityWebRequest _003Cuwr_003E5__3;

		private UnityWebRequestAsyncOperation _003Crequest_003E5__4;

		private float _003Ctime_003E5__5;

		private bool _003CisTimeOut_003E5__6;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < (/*Error near IL_0004: Stack underflow*/ & (double)/*Error near IL_0003: Stack underflow*/))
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
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < (/*Error near IL_0004: Stack underflow*/ & (double)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAsyncSub_003Ed__57(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 2)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				WWWEx wWWEx = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (wWWEx.LoadType == Type.Cache)
					{
						goto IL_0059;
					}
					goto IL_0060;
				case 1:
					_003C_003E1__state = -1;
					goto IL_0059;
				case 2:
					_003C_003E1__state = -3;
					goto IL_0163;
				case 3:
					{
						_003C_003E1__state = -1;
						break;
					}
					IL_0059:
					if (!Caching.ready)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_0060;
					IL_0163:
					if (!_003Crequest_003E5__4.isDone && !_003CisTimeOut_003E5__6)
					{
						if (0f < wWWEx.TimeOut)
						{
							if (wWWEx.Progress == _003Crequest_003E5__4.progress)
							{
								_003Ctime_003E5__5 += Time.unscaledDeltaTime;
								if (_003Ctime_003E5__5 >= wWWEx.TimeOut)
								{
									_003CisTimeOut_003E5__6 = true;
								}
							}
							else
							{
								_003Ctime_003E5__5 = 0f;
							}
						}
						wWWEx.Progress = _003Crequest_003E5__4.progress;
						if (wWWEx.OnUpdate != null)
						{
							wWWEx.OnUpdate(wWWEx);
						}
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
					if (_003CisTimeOut_003E5__6 || _003Cuwr_003E5__3.error == "Request timeout")
					{
						if (retryCount <= 0)
						{
							if (onTimeOut != null)
							{
								onTimeOut(_003Cuwr_003E5__3);
							}
						}
						else
						{
							_003Cretry_003E5__2 = true;
						}
					}
					else if (WrapperUnityVersion.WebRequestResultError(_003Cuwr_003E5__3))
					{
						if (retryCount <= 0)
						{
							if (onFailed != null)
							{
								onFailed(_003Cuwr_003E5__3);
							}
						}
						else
						{
							_003Cretry_003E5__2 = true;
						}
					}
					else
					{
						wWWEx.Progress = _003Crequest_003E5__4.progress;
						if (wWWEx.OnUpdate != null)
						{
							wWWEx.OnUpdate(wWWEx);
						}
						if (onComplete != null)
						{
							onComplete(_003Cuwr_003E5__3);
						}
					}
					_003Crequest_003E5__4 = null;
					_003C_003Em__Finally1();
					_003Cuwr_003E5__3 = null;
					if (_003Cretry_003E5__2)
					{
						_003C_003E2__current = wWWEx.LoadAsyncSub(onComplete, onFailed, onTimeOut, retryCount - 1);
						_003C_003E1__state = 3;
						return true;
					}
					break;
					IL_0060:
					_003Cretry_003E5__2 = false;
					_003Cuwr_003E5__3 = wWWEx.CreateWebRequest();
					_003C_003E1__state = -3;
					if (0f < wWWEx.TimeOut)
					{
						_003Cuwr_003E5__3.timeout = (int)wWWEx.TimeOut;
					}
					_003Crequest_003E5__4 = _003Cuwr_003E5__3.SendWebRequest();
					_003Ctime_003E5__5 = 0f;
					_003CisTimeOut_003E5__6 = false;
					wWWEx.Progress = 0f;
					goto IL_0163;
				}
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003Cuwr_003E5__3 != null)
			{
				((IDisposable)_003Cuwr_003E5__3).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass59_0
	{
		public WWWEx _003C_003E4__this;

		public Action<UnityWebRequest, AssetBundle> onComplete;

		public Action<UnityWebRequest> onFailed;

		public _003C_003Ec__DisplayClass59_0()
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

		internal void _003CLoadAssetBundleAsync_003Eb__0(UnityWebRequest www)
		{
			AssetBundle assetBundle = null;
			if (_003C_003E4__this.WriteLocal)
			{
				_003C_003E4__this.IoManager.CreateDirectory(FilePathUtil.GetDirectoryPath(_003C_003E4__this.WritePath) + "/");
				_003C_003E4__this.IoManager.Write(_003C_003E4__this.WritePath, www.downloadHandler.data);
				assetBundle = AssetBundle.LoadFromFile(_003C_003E4__this.WritePath);
			}
			else
			{
				assetBundle = DownloadHandlerAssetBundle.GetContent(www);
			}
			if (assetBundle != null)
			{
				if (onComplete != null)
				{
					onComplete(www, assetBundle);
				}
				return;
			}
			if (!_003C_003E4__this.IgnoreDebugLog)
			{
				UnityEngine.Debug.LogError(www.url + " is not assetBundle");
			}
			if (onFailed != null)
			{
				onFailed(www);
			}
		}

		internal void _003CLoadAssetBundleAsync_003Eb__1(UnityWebRequest www)
		{
			if (onFailed != null)
			{
				onFailed(www);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass60_0<T> where T : UnityEngine.Object
	{
		public AssetBundle assetBundle;

		public Action onFailed;

		public _003C_003Ec__DisplayClass60_0()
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

		internal void _003CLoadAssetBundleByNameAsync_003Eb__0(UnityWebRequest _www, AssetBundle _assetBundle)
		{
			assetBundle = _assetBundle;
		}

		internal void _003CLoadAssetBundleByNameAsync_003Eb__1(UnityWebRequest _www)
		{
			if (onFailed != null)
			{
				onFailed();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAssetBundleByNameAsync_003Ed__60<T> : IEnumerator<object>, IEnumerator, IDisposable where T : UnityEngine.Object
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action onFailed;

		public WWWEx _003C_003E4__this;

		private _003C_003Ec__DisplayClass60_0<T> _003C_003E8__1;

		public string assetName;

		public Action<T> onComplete;

		public bool unloadAllLoadedObjects;

		private AssetBundleRequest _003Crequest_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error near IL_0003: Read out of bounds.*/;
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
				_ = 6;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAssetBundleByNameAsync_003Ed__60(int _003C_003E1__state)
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
			WWWEx wWWEx = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E8__1 = new _003C_003Ec__DisplayClass60_0<T>();
				_003C_003E8__1.onFailed = onFailed;
				_003C_003E8__1.assetBundle = null;
				_003C_003E2__current = wWWEx.LoadAssetBundleAsync((UnityWebRequest _www, AssetBundle _assetBundle) =>
				{
					_003C_003E8__1.assetBundle = _assetBundle;
				}, (UnityWebRequest _www) =>
				{
					if (_003C_003E8__1.onFailed != null)
					{
						_003C_003E8__1.onFailed();
					}
				});
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (_003C_003E8__1.assetBundle == null)
				{
					return false;
				}
				_003Crequest_003E5__2 = _003C_003E8__1.assetBundle.LoadAssetAsync<T>(assetName);
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Crequest_003E5__2.isDone)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			T val = _003Crequest_003E5__2.asset as T;
			if (val == null)
			{
				if (!wWWEx.IgnoreDebugLog)
				{
					UnityEngine.Debug.LogError(wWWEx.Url + "  " + assetName + " is not AssetBundle of " + typeof(T).Name);
				}
				if (_003C_003E8__1.onFailed != null)
				{
					_003C_003E8__1.onFailed();
				}
			}
			else if (onComplete != null)
			{
				onComplete(val);
			}
			val = null;
			_003Crequest_003E5__2 = null;
			_003C_003E8__1.assetBundle.Unload(unloadAllLoadedObjects);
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
	private sealed class _003C_003Ec__DisplayClass61_0<T> where T : UnityEngine.Object
	{
		public AssetBundle assetBundle;

		public Action onFailed;

		public _003C_003Ec__DisplayClass61_0()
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

		internal void _003CLoadAssetBundleAllAsync_003Eb__0(UnityWebRequest _www, AssetBundle _assetBundle)
		{
			assetBundle = _assetBundle;
		}

		internal void _003CLoadAssetBundleAllAsync_003Eb__1(UnityWebRequest _www)
		{
			if (onFailed != null)
			{
				onFailed();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAssetBundleAllAsync_003Ed__61<T> : IEnumerator<object>, IEnumerator, IDisposable where T : UnityEngine.Object
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action onFailed;

		public WWWEx _003C_003E4__this;

		private _003C_003Ec__DisplayClass61_0<T> _003C_003E8__1;

		public Action<T[]> onComplete;

		public bool unloadAllLoadedObjects;

		private AssetBundleRequest _003Crequest_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
				/*Error near IL_0003: Read out of bounds.*/;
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
				/*Error near IL_0002: stloc 1 (out-of-bounds)*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAssetBundleAllAsync_003Ed__61(int _003C_003E1__state)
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
			WWWEx wWWEx = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E8__1 = new _003C_003Ec__DisplayClass61_0<T>();
				_003C_003E8__1.onFailed = onFailed;
				_003C_003E8__1.assetBundle = null;
				_003C_003E2__current = wWWEx.LoadAssetBundleAsync((UnityWebRequest _www, AssetBundle _assetBundle) =>
				{
					_003C_003E8__1.assetBundle = _assetBundle;
				}, (UnityWebRequest _www) =>
				{
					if (_003C_003E8__1.onFailed != null)
					{
						_003C_003E8__1.onFailed();
					}
				});
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (_003C_003E8__1.assetBundle == null)
				{
					return false;
				}
				_003Crequest_003E5__2 = _003C_003E8__1.assetBundle.LoadAllAssetsAsync<T>();
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Crequest_003E5__2.isDone)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			if (!(_003Crequest_003E5__2.allAssets is T[] array) || array.Length == 0)
			{
				if (!wWWEx.IgnoreDebugLog)
				{
					UnityEngine.Debug.LogError(wWWEx.Url + "   is not AssetBundle of " + typeof(T).Name);
				}
				if (_003C_003E8__1.onFailed != null)
				{
					_003C_003E8__1.onFailed();
				}
			}
			else if (onComplete != null)
			{
				onComplete(array);
			}
			T[] array2 = null;
			_003Crequest_003E5__2 = null;
			_003C_003E8__1.assetBundle.Unload(unloadAllLoadedObjects);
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

	public string Url { get; private set; }

	public Hash128 AssetBundleHash { get; private set; }

	public int AssetBundleVersion { get; private set; }

	public Type LoadType { get; private set; }

	public int RetryCount { get; set; }

	public float TimeOut { get; set; }

	public float Progress { get; private set; }

	public Action<WWWEx> OnUpdate { get; set; }

	public bool IgnoreDebugLog { get; set; }

	public bool WriteLocal { get; set; }

	public string WritePath { get; set; }

	public FileIOManager IoManager { get; set; }

	public WWWEx(string url)
	{
		LoadType = Type.Default;
		InitSub(url);
	}

	public WWWEx(string url, Hash128 assetBundleHash)
	{
		AssetBundleHash = assetBundleHash;
		LoadType = Type.Cache;
		InitSub(url);
	}

	public WWWEx(string url, int assetBundleVersion)
	{
		AssetBundleVersion = assetBundleVersion;
		LoadType = Type.Cache;
		InitSub(url);
	}

	private void InitSub(string url)
	{
		Url = url;
		RetryCount = 5;
		TimeOut = 5f;
		Progress = 0f;
	}

	[IteratorStateMachine(typeof(_003CDownLoadAssetBundleAsync_003Ed__53))]
	public IEnumerator DownLoadAssetBundleAsync(Action onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CDownLoadAssetBundleAsync_003Ed__53(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}

	[IteratorStateMachine(typeof(_003CLoadFromCacheOrDownloadAssetBundleAsync_003Ed__54))]
	public IEnumerator LoadFromCacheOrDownloadAssetBundleAsync(Action<AssetBundle> onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadFromCacheOrDownloadAssetBundleAsync_003Ed__54(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}

	private IEnumerator LoadAsync(Action<UnityWebRequest> onComplete, Action<UnityWebRequest> onFailed = null)
	{
		_003C_003Ec__DisplayClass55_0 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass55_0();
		CS_0024_003C_003E8__locals10.onComplete = onComplete;
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.onFailed = onFailed;
		return LoadAsync((UnityWebRequest www) =>
		{
			CS_0024_003C_003E8__locals10.onComplete(www);
		}, (UnityWebRequest www) =>
		{
			if (!CS_0024_003C_003E8__locals10._003C_003E4__this.IgnoreDebugLog)
			{
				UnityEngine.Debug.LogError("WWW load error " + www.url + "\n" + www.error);
			}
			if (CS_0024_003C_003E8__locals10.onFailed != null)
			{
				CS_0024_003C_003E8__locals10.onFailed(www);
			}
		}, (UnityWebRequest www) =>
		{
			if (!CS_0024_003C_003E8__locals10._003C_003E4__this.IgnoreDebugLog)
			{
				UnityEngine.Debug.LogError("WWW timeout " + www.url);
			}
			if (CS_0024_003C_003E8__locals10.onFailed != null)
			{
				CS_0024_003C_003E8__locals10.onFailed(www);
			}
		});
	}

	private IEnumerator LoadAsync(Action<UnityWebRequest> onComplete, Action<UnityWebRequest> onFailed, Action<UnityWebRequest> onTimeOut)
	{
		return LoadAsyncSub(onComplete, onFailed, onTimeOut, RetryCount);
	}

	[IteratorStateMachine(typeof(_003CLoadAsyncSub_003Ed__57))]
	private IEnumerator LoadAsyncSub(Action<UnityWebRequest> onComplete, Action<UnityWebRequest> onFailed, Action<UnityWebRequest> onTimeOut, int retryCount)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAsyncSub_003Ed__57(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete,
			onFailed = onFailed,
			onTimeOut = onTimeOut,
			retryCount = retryCount
		};
	}

	private UnityWebRequest CreateWebRequest()
	{
		Type loadType = LoadType;
		if (loadType == Type.Cache)
		{
			if (AssetBundleHash.isValid)
			{
				return UnityWebRequestAssetBundle.GetAssetBundle(Url, AssetBundleHash);
			}
			return UnityWebRequestAssetBundle.GetAssetBundle(Url, (uint)AssetBundleVersion);
		}
		if (WriteLocal)
		{
			return UnityWebRequest.Get(Url);
		}
		return UnityWebRequestAssetBundle.GetAssetBundle(Url);
	}

	private IEnumerator LoadAssetBundleAsync(Action<UnityWebRequest, AssetBundle> onComplete, Action<UnityWebRequest> onFailed)
	{
		_003C_003Ec__DisplayClass59_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass59_0();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.onComplete = onComplete;
		CS_0024_003C_003E8__locals16.onFailed = onFailed;
		return LoadAsync((UnityWebRequest www) =>
		{
			AssetBundle assetBundle = null;
			if (CS_0024_003C_003E8__locals16._003C_003E4__this.WriteLocal)
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.IoManager.CreateDirectory(FilePathUtil.GetDirectoryPath(CS_0024_003C_003E8__locals16._003C_003E4__this.WritePath) + "/");
				CS_0024_003C_003E8__locals16._003C_003E4__this.IoManager.Write(CS_0024_003C_003E8__locals16._003C_003E4__this.WritePath, www.downloadHandler.data);
				assetBundle = AssetBundle.LoadFromFile(CS_0024_003C_003E8__locals16._003C_003E4__this.WritePath);
			}
			else
			{
				assetBundle = DownloadHandlerAssetBundle.GetContent(www);
			}
			if (assetBundle != null)
			{
				if (CS_0024_003C_003E8__locals16.onComplete != null)
				{
					CS_0024_003C_003E8__locals16.onComplete(www, assetBundle);
				}
			}
			else
			{
				if (!CS_0024_003C_003E8__locals16._003C_003E4__this.IgnoreDebugLog)
				{
					UnityEngine.Debug.LogError(www.url + " is not assetBundle");
				}
				if (CS_0024_003C_003E8__locals16.onFailed != null)
				{
					CS_0024_003C_003E8__locals16.onFailed(www);
				}
			}
		}, (UnityWebRequest www) =>
		{
			if (CS_0024_003C_003E8__locals16.onFailed != null)
			{
				CS_0024_003C_003E8__locals16.onFailed(www);
			}
		});
	}

	[IteratorStateMachine(typeof(_003CLoadAssetBundleByNameAsync_003Ed__60<>))]
	public IEnumerator LoadAssetBundleByNameAsync<T>(string assetName, bool unloadAllLoadedObjects, Action<T> onComplete, Action onFailed) where T : UnityEngine.Object
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAssetBundleByNameAsync_003Ed__60<T>(0)
		{
			_003C_003E4__this = this,
			assetName = assetName,
			unloadAllLoadedObjects = unloadAllLoadedObjects,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAssetBundleAllAsync_003Ed__61<>))]
	public IEnumerator LoadAssetBundleAllAsync<T>(bool unloadAllLoadedObjects, Action<T[]> onComplete, Action onFailed) where T : UnityEngine.Object
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAssetBundleAllAsync_003Ed__61<T>(0)
		{
			_003C_003E4__this = this,
			unloadAllLoadedObjects = unloadAllLoadedObjects,
			onComplete = onComplete,
			onFailed = onFailed
		};
	}
}
