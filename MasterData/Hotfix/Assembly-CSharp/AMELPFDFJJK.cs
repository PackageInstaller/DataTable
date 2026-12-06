using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using AVG3D.Common;
using CommonFrameWork;
using LogEngine;
using Newtonsoft.Json;
using UnityEngine;

public class AMELPFDFJJK : CLEIBNPMJNL
{
	[CompilerGenerated]
	private sealed class OHONEKIBCHD<T>
	{
		public string filePath;

		public Action<T> onCompleted;

		public TaskScheduler mainScheduler;

		public Action<Task<AVG3DScenarioData>> _003C_003E9__1;

		internal void AMPCHBMGDNG(string path, UnityEngine.Object asset, object _)
		{
			TextAsset textAsset = asset as TextAsset;
			if (!textAsset)
			{
				LoggerHelper.Error("3DAVG配置文件加载失败！filePath=" + filePath);
				onCompleted?.Invoke(default);
				return;
			}
			string text = textAsset.text;
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
			if (typeof(T) == typeof(AVG3DScenarioData))
			{
				EFHBIICLJPM.DJCFHGABFNF(text).ContinueWith((Task<AVG3DScenarioData> t) =>
				{
					if (t.IsFaulted)
					{
						DIOLHIBEPLC.HCACLDKOOCC($"LoadScenario 异常: {t.Exception}");
						onCompleted?.Invoke(default);
					}
					else
					{
						onCompleted?.Invoke((T)(object)t.Result);
					}
				}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, mainScheduler);
			}
			else
			{
				DIOLHIBEPLC.HCACLDKOOCC($"Deserialize 不支持类型: {typeof(T)}");
				onCompleted?.Invoke(default);
			}
		}

		internal void BNNEBEMEFEH(Task<AVG3DScenarioData> t)
		{
			if (t.IsFaulted)
			{
				DIOLHIBEPLC.HCACLDKOOCC($"LoadScenario 异常: {t.Exception}");
				onCompleted?.Invoke(default);
			}
			else
			{
				onCompleted?.Invoke((T)(object)t.Result);
			}
		}

		public OHONEKIBCHD()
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
	}

	public void MKIEONJGBHJ<T>(string FBIHLBMACFJ, Action<T> HNLPNIFPNNG)
	{
		OHONEKIBCHD<T> CS_0024_003C_003E8__locals10 = new OHONEKIBCHD<T>();
		CS_0024_003C_003E8__locals10.filePath = FBIHLBMACFJ;
		CS_0024_003C_003E8__locals10.onCompleted = HNLPNIFPNNG;
		CS_0024_003C_003E8__locals10.mainScheduler = TaskScheduler.FromCurrentSynchronizationContext();
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<TextAsset>(CS_0024_003C_003E8__locals10.filePath, (string path, UnityEngine.Object asset, object _) =>
		{
			TextAsset textAsset = asset as TextAsset;
			if (!textAsset)
			{
				LoggerHelper.Error("3DAVG配置文件加载失败！filePath=" + CS_0024_003C_003E8__locals10.filePath);
				CS_0024_003C_003E8__locals10.onCompleted?.Invoke(default);
			}
			else
			{
				string text = textAsset.text;
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
				if (typeof(T) == typeof(AVG3DScenarioData))
				{
					EFHBIICLJPM.DJCFHGABFNF(text).ContinueWith((Task<AVG3DScenarioData> t) =>
					{
						if (t.IsFaulted)
						{
							DIOLHIBEPLC.HCACLDKOOCC($"LoadScenario 异常: {t.Exception}");
							CS_0024_003C_003E8__locals10.onCompleted?.Invoke(default);
						}
						else
						{
							CS_0024_003C_003E8__locals10.onCompleted?.Invoke((T)(object)t.Result);
						}
					}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, CS_0024_003C_003E8__locals10.mainScheduler);
				}
				else
				{
					DIOLHIBEPLC.HCACLDKOOCC($"Deserialize 不支持类型: {typeof(T)}");
					CS_0024_003C_003E8__locals10.onCompleted?.Invoke(default);
				}
			}
		});
	}

	public T KAHDGHAEOPC<T>(string FBIHLBMACFJ)
	{
		TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>(FBIHLBMACFJ);
		if (!textAsset)
		{
			LoggerHelper.Error("3DAVG配置文件加载失败！filePath=" + FBIHLBMACFJ);
			return default;
		}
		string text = textAsset.text;
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		if (typeof(T) == typeof(AVG3DScenarioData))
		{
			return (T)(object)EFHBIICLJPM.KDANCAMPKIB(text);
		}
		DIOLHIBEPLC.HCACLDKOOCC($"Deserialize 不支持类型: {typeof(T)}");
		return default;
	}

	public void NDOOMPLEEBK(object DMLAAAJAFLL, string FBIHLBMACFJ)
	{
		string contents = JsonConvert.SerializeObject(DMLAAAJAFLL, Formatting.Indented, new JsonSerializerSettings());
		File.WriteAllText(FBIHLBMACFJ, contents);
	}

	public AMELPFDFJJK()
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
}
