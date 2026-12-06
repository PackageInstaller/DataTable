using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine.Networking;

public static class CNBEDDMEGPA
{
	[CompilerGenerated]
	private sealed class FGLLGHFILJG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action<string> callBack;

		private UnityWebRequest _003CwebRequest_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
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
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FGLLGHFILJG(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					LoggerHelper.Info(" GetIpServer Request  ");
					_003CwebRequest_003E5__2 = UnityWebRequest.Get(FMBBPDFFBOA);
					_003C_003E1__state = -3;
					LoggerHelper.Info(" GetIpServer Request  1111111 ");
					_003C_003E2__current = _003CwebRequest_003E5__2.SendWebRequest();
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -3;
					if (_003CwebRequest_003E5__2.isNetworkError || _003CwebRequest_003E5__2.isHttpError)
					{
						callBack?.Invoke("");
						LoggerHelper.Info("[GetIp] Error: " + _003CwebRequest_003E5__2.error);
					}
					else
					{
						LoggerHelper.Info("[GetIp] Received: " + _003CwebRequest_003E5__2.downloadHandler.text);
						callBack?.Invoke(_003CwebRequest_003E5__2.downloadHandler.text);
					}
					CFLOAMBEKHM();
					_003CwebRequest_003E5__2 = null;
					return false;
				}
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

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			if (_003CwebRequest_003E5__2 != null)
			{
				((IDisposable)_003CwebRequest_003E5__2).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					CFLOAMBEKHM();
				}
			}
		}
	}

	private static string FMBBPDFFBOA = "https://pro.ip-api.com/json/?fields=query,status,continent,country,countryCode,region,regionName,city,zip,lat,lon,timezone,offset,currency,isp,org,as,mobile,proxy,hosting&&key=DJ0XmFnOIXN9CqQ";

	[IteratorStateMachine(typeof(FGLLGHFILJG))]
	public static IEnumerator AKHNNFLIHCK(Action<string> LBMGENDDBAI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FGLLGHFILJG(0)
		{
			callBack = LBMGENDDBAI
		};
	}
}
