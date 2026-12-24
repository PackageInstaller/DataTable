namespace VGame.ModelView
{
	public static class VideoUtils
	{
		[CompilerGenerated]
		private sealed class <CheckFileInStreamingAssets>d__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public string url;

			private string <filePath>5__2;

			private UnityWebRequest <request>5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CheckFileInStreamingAssets>d__12(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 7:
						UnityEngine.Debug.LogWarning((ZString.Format((string)("文件不存在于StreamingAssets: {0}"), (string)(<filePath>5__2))));
						UnityEngine.Debug.Log((ZString.Format((string)("错误: {0}"), (string)(((UnityWebRequest)(<request>5__3)).error))));
						goto IL_01fa;
					case 3:
						<>1__state = -1;
						<filePath>5__2 = System.IO.Path.Combine(Application.streamingAssetsPath, url);
						<request>5__3 = UnityWebRequest.Get((string)(<filePath>5__2));
						((UnityWebRequest)(<request>5__3)).method = (string)("GET");
						<>2__current = ((UnityWebRequest)(<request>5__3)).SendWebRequest();
						<>1__state = 1;
						return (byte)(1) != 0;
					case 5:
						return (byte)(0) != 0;
					case 1:
						UnityEngine.Debug.Log((ZString.Format((string)("文件存在于StreamingAssets: {0}"), (string)(<filePath>5__2))));
						UnityEngine.Debug.Log((ZString.Format((string)("响应码: {0}"), (((UnityWebRequest)(<request>5__3)).responseCode))));
						goto IL_01fa;
					case 2:
						<>1__state = -1;
						num = ((((UnityWebRequest)(<request>5__3)).result == (UnityWebRequest.Result)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 7);
						break;
					case 6:
						num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 5);
						break;
					default:
						num2 = <>1__state;
						num = ((num2 != 0) ? 6 : 3);
						break;
					case 0:
						{
							Log.Info((string)(ZString.Format((string)("检查路径完成: {0}"), (string)(<filePath>5__2))));
							((UnityWebRequest)(<request>5__3)).Dispose();
							return (byte)(0) != 0;
						}
						IL_01fa:
						num = 0;
						break;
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

		public static string PlatformDirName => HotUpdateDirNames.PlatformDir;

		public static string GetPersistentPath()
		{
			return ZString.Concat((string)(PatchPathLayout.HotUpdatePlatformRoot), (string)("/"));
		}

		public static string GetPersistentRelativePath(string path)
		{
			return path;
		}

		public static string GetUrlFullPath(string url)
		{
			string text = default;
						goto __obf_state_1070_default;
			__obf_state_1070_2:
				text = System.IO.Path.Combine(PatchPathLayout.StreamingAssetsPath, url);
				goto IL_0035;
			__obf_state_1070_default:
				text = PatchPathLayout.GetReadPath((string)(url), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				if (string.IsNullOrEmpty(text))
				{
					goto __obf_state_1070_2;
				}
				goto IL_0035;
			__obf_state_1070_1:
				{
					return VideoUtils.ToPlayableUrl((string)(text));
				}
			IL_0035:
				goto __obf_state_1070_1;


		}

		private static string ToPlayableUrl(string path)
		{
			return path;
		}

		public static string GetUrlForCri(string url)
		{
						goto __obf_state_1071_default;
			__obf_state_1071_2:
				{
					string text = PatchPathLayout.GetReadPath((string)(url), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					if (string.IsNullOrEmpty(text))
					{
						goto __obf_state_1071_0;
					}
					return text;
				}
			__obf_state_1071_default:
				if (string.IsNullOrEmpty(url))
				{
					return url;
				}
				goto __obf_state_1071_2;
			__obf_state_1071_0:
				return url.Replace("\\", "/").TrimStart((char)47);


		}

		public static string GetUrlPersistentAssets(string url)
		{
			return VideoUtils.GetUrlFullPath((string)(url));
		}

		public static string GetUrlStreamingAssets(string url)
		{
			return VideoUtils.ToPlayableUrl((string)(System.IO.Path.Combine(Application.streamingAssetsPath, url)));
		}

		public static string GetUrlRelative(string sourceUrl)
		{
			string text = System.IO.Path.GetFullPath(sourceUrl).Replace("\\", "/");
			return text.Substring(text.LastIndexOf("Video/"));
		}

		public static void LogVideoError(string error, string url)
		{
						goto __obf_state_1072_default;
			__obf_state_1072_7:
				if (error.Contains("prepare"))
				{
					goto __obf_state_1072_6;
				}
				return;
			__obf_state_1072_5:
				if (!error.Contains("format"))
				{
					goto __obf_state_1072_0;
				}
				goto IL_00c1;
			__obf_state_1072_2:
				if (error.Contains("not found"))
				{
					goto IL_0061;
				}
				goto __obf_state_1072_5;
			__obf_state_1072_3:
				Log.Error((string)("文件未找到，请检查文件名和路径"));
				return;
			__obf_state_1072_0:
				if (error.Contains("codec"))
				{
					goto IL_00c1;
				}
				goto __obf_state_1072_7;
			__obf_state_1072_default:
				Log.Error((string)(ZString.Format((string)("视频错误: {0}, URL: {1}"), (string)(error), (string)(url))));
				if (!error.Contains("404"))
				{
					goto __obf_state_1072_2;
				}
				goto IL_0061;
			__obf_state_1072_6:
				Log.Error((string)("视频准备失败，可能是路径或权限问题"));
				return;
			__obf_state_1072_4:
				{
					Log.Error((string)("视频格式不支持，请使用 MP4 H.264 编码"));
					return;
				}
			IL_0061:
				goto __obf_state_1072_3;
			IL_00c1:
				goto __obf_state_1072_4;


		}

		public static bool CheckFileInPersistentDataPath(string url)
		{
			return PatchPathLayout.FileExists((string)(url));
		}

		[IteratorStateMachine(typeof(<CheckFileInStreamingAssets>d__12))]
		public static IEnumerator CheckFileInStreamingAssets(string url)
		{
			return new <CheckFileInStreamingAssets>d__12(ExprUtility.Multiply((-1691519837), (0)))
			{
				url = url
			};
		}

		public static string FormatTime(double totalSeconds)
		{
			int num = 1;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ZString.Format((string)("{0:D2}:{1:D2}:{2:D2}"), (num4), (num2), (num3));
				case 0:
					return ZString.Format((string)("{0:D2}:{1:D2}"), (num2), (num3));
				}
				num4 = (int)(totalSeconds / -1859855907);
				num2 = (int)(ExprUtility.Rem((totalSeconds), (-1859855907)) / -1424615197);
				num3 = (int)ExprUtility.Rem((totalSeconds), (-1424615197));
				num = ((num4 <= 0) ? 0 : 2);
			}
		}

		public static AspectRatioFitter.AspectMode GetVideoAspectMode(float containerRatio)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (containerRatio < -1661333483)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					return (AspectRatioFitter.AspectMode)(4);
				case 2:
					if (containerRatio > 57882019)
					{
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			return (AspectRatioFitter.AspectMode)3;
		}
	}
}
