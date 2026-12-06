using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace UniRx;

[Obsolete("Use UnityWebRequest, a fully featured replacement which is more efficient and has additional features")]
public static class ObservableWWW
{
	[CompilerGenerated]
	private sealed class _003CFetch_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WWW www;

		public IProgress<float> reportProgress;

		public IObserver<WWW> observer;

		public CancellationToken cancel;

		private WWW _003C_003E7__wrap1;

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
				if ((int)/*Error near IL_0005: Stack underflow*/ > (int)checked((uint)/*Error near IL_0003: Stack underflow*/))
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
				if ((int)/*Error near IL_0005: Stack underflow*/ > (int)checked((uint)/*Error near IL_0003: Stack underflow*/))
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
		public _003CFetch_003Ed__20(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || (uint)(num - 1) <= 1u)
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
			bool result;
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = www;
					_003C_003E1__state = -3;
					if (reportProgress != null)
					{
						goto IL_008f;
					}
					if (www.isDone)
					{
						goto IL_00da;
					}
					_003C_003E2__current = www;
					_003C_003E1__state = 2;
					result = true;
					goto end_IL_0000;
				case 1:
					_003C_003E1__state = -3;
					goto IL_008f;
				case 2:
					{
						_003C_003E1__state = -3;
						goto IL_00da;
					}
					IL_008f:
					if (www.isDone || cancel.IsCancellationRequested)
					{
						goto IL_00da;
					}
					try
					{
						reportProgress.Report(www.progress);
					}
					catch (Exception error)
					{
						observer.OnError(error);
						result = false;
						break;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					result = true;
					goto end_IL_0000;
					IL_00da:
					if (cancel.IsCancellationRequested)
					{
						result = false;
						break;
					}
					if (reportProgress != null)
					{
						try
						{
							reportProgress.Report(www.progress);
						}
						catch (Exception error2)
						{
							observer.OnError(error2);
							result = false;
							break;
						}
					}
					if (!string.IsNullOrEmpty(www.error))
					{
						observer.OnError(new WWWErrorException(www, www.text));
					}
					else
					{
						observer.OnNext(www);
						observer.OnCompleted();
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					result = false;
					goto end_IL_0000;
				}
				_003C_003Em__Finally1();
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				((IDisposable)_003C_003E7__wrap1).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003CFetchText_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WWW www;

		public IProgress<float> reportProgress;

		public IObserver<string> observer;

		public CancellationToken cancel;

		private WWW _003C_003E7__wrap1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xBF*/;
			}
		}

		[DebuggerHidden]
		public _003CFetchText_003Ed__21(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || (uint)(num - 1) <= 1u)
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
			bool result;
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = www;
					_003C_003E1__state = -3;
					if (reportProgress != null)
					{
						goto IL_008f;
					}
					if (www.isDone)
					{
						goto IL_00da;
					}
					_003C_003E2__current = www;
					_003C_003E1__state = 2;
					result = true;
					goto end_IL_0000;
				case 1:
					_003C_003E1__state = -3;
					goto IL_008f;
				case 2:
					{
						_003C_003E1__state = -3;
						goto IL_00da;
					}
					IL_008f:
					if (www.isDone || cancel.IsCancellationRequested)
					{
						goto IL_00da;
					}
					try
					{
						reportProgress.Report(www.progress);
					}
					catch (Exception error)
					{
						observer.OnError(error);
						result = false;
						break;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					result = true;
					goto end_IL_0000;
					IL_00da:
					if (cancel.IsCancellationRequested)
					{
						result = false;
						break;
					}
					if (reportProgress != null)
					{
						try
						{
							reportProgress.Report(www.progress);
						}
						catch (Exception error2)
						{
							observer.OnError(error2);
							result = false;
							break;
						}
					}
					if (!string.IsNullOrEmpty(www.error))
					{
						observer.OnError(new WWWErrorException(www, www.text));
					}
					else
					{
						observer.OnNext(www.text);
						observer.OnCompleted();
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					result = false;
					goto end_IL_0000;
				}
				_003C_003Em__Finally1();
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				((IDisposable)_003C_003E7__wrap1).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003CFetchBytes_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WWW www;

		public IProgress<float> reportProgress;

		public IObserver<byte[]> observer;

		public CancellationToken cancel;

		private WWW _003C_003E7__wrap1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA6*/;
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
				/*Error near IL_0002: Unknown opcode: 0xA6*/;
			}
		}

		[DebuggerHidden]
		public _003CFetchBytes_003Ed__22(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || (uint)(num - 1) <= 1u)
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
			bool result;
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = www;
					_003C_003E1__state = -3;
					if (reportProgress != null)
					{
						goto IL_008f;
					}
					if (www.isDone)
					{
						goto IL_00da;
					}
					_003C_003E2__current = www;
					_003C_003E1__state = 2;
					result = true;
					goto end_IL_0000;
				case 1:
					_003C_003E1__state = -3;
					goto IL_008f;
				case 2:
					{
						_003C_003E1__state = -3;
						goto IL_00da;
					}
					IL_008f:
					if (www.isDone || cancel.IsCancellationRequested)
					{
						goto IL_00da;
					}
					try
					{
						reportProgress.Report(www.progress);
					}
					catch (Exception error)
					{
						observer.OnError(error);
						result = false;
						break;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					result = true;
					goto end_IL_0000;
					IL_00da:
					if (cancel.IsCancellationRequested)
					{
						result = false;
						break;
					}
					if (reportProgress != null)
					{
						try
						{
							reportProgress.Report(www.progress);
						}
						catch (Exception error2)
						{
							observer.OnError(error2);
							result = false;
							break;
						}
					}
					if (!string.IsNullOrEmpty(www.error))
					{
						observer.OnError(new WWWErrorException(www, www.text));
					}
					else
					{
						observer.OnNext(www.bytes);
						observer.OnCompleted();
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					result = false;
					goto end_IL_0000;
				}
				_003C_003Em__Finally1();
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				((IDisposable)_003C_003E7__wrap1).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003CFetchAssetBundle_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WWW www;

		public IProgress<float> reportProgress;

		public IObserver<AssetBundle> observer;

		public CancellationToken cancel;

		private WWW _003C_003E7__wrap1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAD*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAD*/;
			}
		}

		[DebuggerHidden]
		public _003CFetchAssetBundle_003Ed__23(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || (uint)(num - 1) <= 1u)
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
			bool result;
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = www;
					_003C_003E1__state = -3;
					if (reportProgress != null)
					{
						goto IL_008f;
					}
					if (www.isDone)
					{
						goto IL_00da;
					}
					_003C_003E2__current = www;
					_003C_003E1__state = 2;
					result = true;
					goto end_IL_0000;
				case 1:
					_003C_003E1__state = -3;
					goto IL_008f;
				case 2:
					{
						_003C_003E1__state = -3;
						goto IL_00da;
					}
					IL_008f:
					if (www.isDone || cancel.IsCancellationRequested)
					{
						goto IL_00da;
					}
					try
					{
						reportProgress.Report(www.progress);
					}
					catch (Exception error)
					{
						observer.OnError(error);
						result = false;
						break;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					result = true;
					goto end_IL_0000;
					IL_00da:
					if (cancel.IsCancellationRequested)
					{
						result = false;
						break;
					}
					if (reportProgress != null)
					{
						try
						{
							reportProgress.Report(www.progress);
						}
						catch (Exception error2)
						{
							observer.OnError(error2);
							result = false;
							break;
						}
					}
					if (!string.IsNullOrEmpty(www.error))
					{
						observer.OnError(new WWWErrorException(www, ""));
					}
					else
					{
						observer.OnNext(www.assetBundle);
						observer.OnCompleted();
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					result = false;
					goto end_IL_0000;
				}
				_003C_003Em__Finally1();
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				((IDisposable)_003C_003E7__wrap1).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public static IObservable<string> Get(string url, Dictionary<string, string> headers = null, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<string> observer, CancellationToken cancellation) => FetchText(new WWW(url, null, headers ?? new Dictionary<string, string>()), observer, progress, cancellation));
	}

	public static IObservable<byte[]> GetAndGetBytes(string url, Dictionary<string, string> headers = null, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<byte[]> observer, CancellationToken cancellation) => FetchBytes(new WWW(url, null, headers ?? new Dictionary<string, string>()), observer, progress, cancellation));
	}

	public static IObservable<WWW> GetWWW(string url, Dictionary<string, string> headers = null, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<WWW> observer, CancellationToken cancellation) => Fetch(new WWW(url, null, headers ?? new Dictionary<string, string>()), observer, progress, cancellation));
	}

	public static IObservable<string> Post(string url, byte[] postData, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<string> observer, CancellationToken cancellation) => FetchText(new WWW(url, postData), observer, progress, cancellation));
	}

	public static IObservable<string> Post(string url, byte[] postData, Dictionary<string, string> headers, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<string> observer, CancellationToken cancellation) => FetchText(new WWW(url, postData, headers), observer, progress, cancellation));
	}

	public static IObservable<string> Post(string url, WWWForm content, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<string> observer, CancellationToken cancellation) => FetchText(new WWW(url, content), observer, progress, cancellation));
	}

	public static IObservable<string> Post(string url, WWWForm content, Dictionary<string, string> headers, IProgress<float> progress = null)
	{
		Dictionary<string, string> contentHeaders = content.headers;
		return Observable.FromCoroutine((IObserver<string> observer, CancellationToken cancellation) => FetchText(new WWW(url, content.data, MergeHash(contentHeaders, headers)), observer, progress, cancellation));
	}

	public static IObservable<byte[]> PostAndGetBytes(string url, byte[] postData, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<byte[]> observer, CancellationToken cancellation) => FetchBytes(new WWW(url, postData), observer, progress, cancellation));
	}

	public static IObservable<byte[]> PostAndGetBytes(string url, byte[] postData, Dictionary<string, string> headers, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<byte[]> observer, CancellationToken cancellation) => FetchBytes(new WWW(url, postData, headers), observer, progress, cancellation));
	}

	public static IObservable<byte[]> PostAndGetBytes(string url, WWWForm content, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<byte[]> observer, CancellationToken cancellation) => FetchBytes(new WWW(url, content), observer, progress, cancellation));
	}

	public static IObservable<byte[]> PostAndGetBytes(string url, WWWForm content, Dictionary<string, string> headers, IProgress<float> progress = null)
	{
		Dictionary<string, string> contentHeaders = content.headers;
		return Observable.FromCoroutine((IObserver<byte[]> observer, CancellationToken cancellation) => FetchBytes(new WWW(url, content.data, MergeHash(contentHeaders, headers)), observer, progress, cancellation));
	}

	public static IObservable<WWW> PostWWW(string url, byte[] postData, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<WWW> observer, CancellationToken cancellation) => Fetch(new WWW(url, postData), observer, progress, cancellation));
	}

	public static IObservable<WWW> PostWWW(string url, byte[] postData, Dictionary<string, string> headers, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<WWW> observer, CancellationToken cancellation) => Fetch(new WWW(url, postData, headers), observer, progress, cancellation));
	}

	public static IObservable<WWW> PostWWW(string url, WWWForm content, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<WWW> observer, CancellationToken cancellation) => Fetch(new WWW(url, content), observer, progress, cancellation));
	}

	public static IObservable<WWW> PostWWW(string url, WWWForm content, Dictionary<string, string> headers, IProgress<float> progress = null)
	{
		Dictionary<string, string> contentHeaders = content.headers;
		return Observable.FromCoroutine((IObserver<WWW> observer, CancellationToken cancellation) => Fetch(new WWW(url, content.data, MergeHash(contentHeaders, headers)), observer, progress, cancellation));
	}

	public static IObservable<AssetBundle> LoadFromCacheOrDownload(string url, int version, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<AssetBundle> observer, CancellationToken cancellation) => FetchAssetBundle(WWW.LoadFromCacheOrDownload(url, version), observer, progress, cancellation));
	}

	public static IObservable<AssetBundle> LoadFromCacheOrDownload(string url, int version, uint crc, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<AssetBundle> observer, CancellationToken cancellation) => FetchAssetBundle(WWW.LoadFromCacheOrDownload(url, version, crc), observer, progress, cancellation));
	}

	public static IObservable<AssetBundle> LoadFromCacheOrDownload(string url, Hash128 hash128, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<AssetBundle> observer, CancellationToken cancellation) => FetchAssetBundle(WWW.LoadFromCacheOrDownload(url, hash128), observer, progress, cancellation));
	}

	public static IObservable<AssetBundle> LoadFromCacheOrDownload(string url, Hash128 hash128, uint crc, IProgress<float> progress = null)
	{
		return Observable.FromCoroutine((IObserver<AssetBundle> observer, CancellationToken cancellation) => FetchAssetBundle(WWW.LoadFromCacheOrDownload(url, hash128, crc), observer, progress, cancellation));
	}

	private static Dictionary<string, string> MergeHash(Dictionary<string, string> wwwFormHeaders, Dictionary<string, string> externalHeaders)
	{
		foreach (KeyValuePair<string, string> externalHeader in externalHeaders)
		{
			wwwFormHeaders.set_Item(externalHeader.Key, externalHeader.Value);
		}
		return wwwFormHeaders;
	}

	[IteratorStateMachine(typeof(_003CFetch_003Ed__20))]
	private static IEnumerator Fetch(WWW www, IObserver<WWW> observer, IProgress<float> reportProgress, CancellationToken cancel)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CFetch_003Ed__20(0)
		{
			www = www,
			observer = observer,
			reportProgress = reportProgress,
			cancel = cancel
		};
	}

	[IteratorStateMachine(typeof(_003CFetchText_003Ed__21))]
	private static IEnumerator FetchText(WWW www, IObserver<string> observer, IProgress<float> reportProgress, CancellationToken cancel)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CFetchText_003Ed__21(0)
		{
			www = www,
			observer = observer,
			reportProgress = reportProgress,
			cancel = cancel
		};
	}

	[IteratorStateMachine(typeof(_003CFetchBytes_003Ed__22))]
	private static IEnumerator FetchBytes(WWW www, IObserver<byte[]> observer, IProgress<float> reportProgress, CancellationToken cancel)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CFetchBytes_003Ed__22(0)
		{
			www = www,
			observer = observer,
			reportProgress = reportProgress,
			cancel = cancel
		};
	}

	[IteratorStateMachine(typeof(_003CFetchAssetBundle_003Ed__23))]
	private static IEnumerator FetchAssetBundle(WWW www, IObserver<AssetBundle> observer, IProgress<float> reportProgress, CancellationToken cancel)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CFetchAssetBundle_003Ed__23(0)
		{
			www = www,
			observer = observer,
			reportProgress = reportProgress,
			cancel = cancel
		};
	}
}
