namespace VGame.ModelView
{
	public static class VideoPlayerExtensions
	{
		public static void SetUrl(this VideoPlayer videoPlayer, string url, bool forceReplace = false)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ((VideoPlayer)(videoPlayer)).GetUrlFullPath((string)(url));
					num = (forceReplace ? 5 : 4);
					break;
				case 3:
					if (((VideoPlayer)(videoPlayer)).url != text)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					((VideoPlayer)(videoPlayer)).url = (string)(text);
					return;
				case 4:
					if (((VideoPlayer)(videoPlayer)).source != (VideoSource)(1))
					{
						num = 0;
						break;
					}
					goto IL_002e;
				case 5:
					((VideoPlayer)(videoPlayer)).source = (VideoSource)(1);
					((VideoPlayer)(videoPlayer)).url = (string)(text);
					return;
				case 0:
					{
						((VideoPlayer)(videoPlayer)).source = (VideoSource)(1);
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					break;
				}
			}
		}

		public static string GetUrlFullPath(this VideoPlayer videoPlayer, string url)
		{
			return VideoUtils.GetUrlFullPath((string)(url));
		}

		public static string GetUrlPersistentAssets(this VideoPlayer videoPlayer, string url)
		{
			return VideoUtils.GetUrlPersistentAssets((string)(url));
		}

		public static string GetUrlStreamingAssets(this VideoPlayer videoPlayer, string url)
		{
			return VideoUtils.GetUrlStreamingAssets((string)(url));
		}

		public static string GetUrlRelative(this VideoPlayer videoPlayer)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((VideoPlayer)(videoPlayer)).source != (VideoSource)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return null;
					}
					break;
				case 1:
				{
					string text = System.IO.Path.GetFullPath(((VideoPlayer)(videoPlayer)).url).Replace("\\", "/");
					return text.Substring(text.LastIndexOf("Video/"));
				}
				}
				num = 1;
			}
		}
	}
}
