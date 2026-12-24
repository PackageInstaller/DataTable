namespace VGame.YIUI.VtuberChallenge
{
	internal static class VtuberChallengeOss
	{
		public static void SubmitEnterLive(string liveUrl)
		{
			int num = 2;
			Scene scene = default;
			DataAnalysisComponent dataAnalysisComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(liveUrl))
					{
						return;
					}
					num = 4;
					break;
				case 6:
					Log.LogError((string)("[VtuberChallenge][OssReport] 进入直播间上报失败：DataAnalysisComponent 为空"));
					return;
				case 3:
					obj = null;
					goto IL_00a3;
				case 4:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 3;
					}
					else
					{
						scene = clientScene;
						num = 5;
					}
					break;
				}
				case 0:
					dataAnalysisComponent = (DataAnalysisComponent)obj2;
					num = ((dataAnalysisComponent != null) ? 1 : 6);
					break;
				case 5:
					obj = ((Entity)(scene)).DataAnalysisComp();
					goto IL_00a3;
				case 1:
					{
						((DataAnalysisComponent)(dataAnalysisComponent)).SafeSubmitOssLog((6), (string)(liveUrl));
						return;
					}
					IL_00a3:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}
	}
}
