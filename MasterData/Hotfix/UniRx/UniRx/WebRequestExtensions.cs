using System;
using System.IO;
using System.Net;
using System.Threading;

namespace UniRx;

public static class WebRequestExtensions
{
	private static IObservable<TResult> AbortableDeferredAsyncRequest<TResult>(Func<AsyncCallback, object, IAsyncResult> begin, Func<IAsyncResult, TResult> end, WebRequest request)
	{
		return Observable.Create((IObserver<TResult> observer) =>
		{
			int isCompleted = -1;
			IDisposable subscription = Observable.FromAsyncPattern(begin, (IAsyncResult ar) =>
			{
				try
				{
					Interlocked.Increment(ref isCompleted);
					return end(ar);
				}
				catch (WebException ex)
				{
					if (ex.Status != WebExceptionStatus.RequestCanceled)
					{
						throw;
					}
					return default;
				}
			})().Subscribe(observer);
			return Disposable.Create(() =>
			{
				if (Interlocked.Increment(ref isCompleted) == 0)
				{
					subscription.Dispose();
					request.Abort();
				}
			});
		});
	}

	public static IObservable<WebResponse> GetResponseAsObservable(this WebRequest request)
	{
		return AbortableDeferredAsyncRequest(request.BeginGetResponse, request.EndGetResponse, request);
	}

	public static IObservable<HttpWebResponse> GetResponseAsObservable(this HttpWebRequest request)
	{
		return AbortableDeferredAsyncRequest(request.BeginGetResponse, (IAsyncResult ar) => (HttpWebResponse)request.EndGetResponse(ar), request);
	}

	public static IObservable<Stream> GetRequestStreamAsObservable(this WebRequest request)
	{
		return AbortableDeferredAsyncRequest(request.BeginGetRequestStream, request.EndGetRequestStream, request);
	}
}
