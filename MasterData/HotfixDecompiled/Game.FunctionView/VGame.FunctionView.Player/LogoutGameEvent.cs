namespace VGame.FunctionView.Player
{
	[Event(SceneType.Client)]
	public class LogoutGameEvent : AEvent<Evt_LogoutGame>
	{
		protected override void Run(Scene scene, Evt_LogoutGame args)
		{
			int num = 10;
			Scene scene9 = default;
			DataAnalysisComponent dataAnalysisComponent2 = default;
			Scene scene3 = default;
			Scene scene8 = default;
			Scene scene6 = default;
			Scene scene4 = default;
			LocalStorageComponent localStorageComponent = default;
			object obj2 = default;
			while (true)
			{
				Scene scene2;
				object obj;
				switch (num)
				{
				case 0:
					scene2 = scene9;
					((DataAnalysisComponent)(dataAnalysisComponent2)).ClearOssLogQueue();
					goto IL_024c;
				case 7:
				{
					Scene scene7 = scene3;
					DataAnalysisComponent dataAnalysisComponent = ((Entity)(scene8)).DataAnalysisComp();
					if (dataAnalysisComponent == null)
					{
						dataAnalysisComponent2 = dataAnalysisComponent;
						scene9 = scene7;
						num = 3;
					}
					else
					{
						dataAnalysisComponent2 = dataAnalysisComponent;
						scene9 = scene7;
						num = 0;
					}
					continue;
				}
				case 4:
					Log.LogInfo((string)("[Logout]Logout successs   GotoLogin============="));
					TraceRt.ViewEnter((264391692));
					UIHelper.GoToLogin();
					TraceRt.ViewExit();
					return;
				case 2:
					if (((SceneComponent)(SceneUtil.SceneComponent())).GetCurrentSceneType() != (ESceneType)2)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					scene2 = scene9;
					goto IL_024c;
				case 8:
					obj = ((Entity)(scene6)).LocalStorageComp();
					goto IL_0273;
				case 9:
				{
					Scene scene5 = scene4;
					if (scene5 == null)
					{
						scene6 = scene5;
						num = 11;
					}
					else
					{
						scene6 = scene5;
						num = 8;
					}
					continue;
				}
				case 1:
					scene2 = scene3;
					goto IL_024c;
				case 6:
					((LocalStorageComponent)(localStorageComponent)).SetStringGlobalPref((string)("OpenId"), (string)(string.Empty), (string)("OpenId"));
					((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)("ServerID"), (0), (string)("ServerID"));
					((LocalStorageComponent)(localStorageComponent)).SetIntGlobalPref((string)("ZoneID"), (0), (string)("ZoneID"));
					((LocalStorageComponent)(localStorageComponent)).SetLongGlobalPref((string)("GID"), (ExprUtility.Multiply((-1691519837), (0))), (string)("GID"));
					goto IL_00e2;
				case 5:
					localStorageComponent = (LocalStorageComponent)obj2;
					if (localStorageComponent != null)
					{
						num = 6;
						continue;
					}
					goto IL_00e2;
				case 11:
					{
						obj = null;
						goto IL_0273;
					}
					IL_00e2:
					num = 2;
					continue;
					IL_024c:
					scene4 = scene2;
					num = 9;
					continue;
					IL_0273:
					obj2 = obj;
					num = 5;
					continue;
				}
				Log.LogInfo((string)("[Logout]Logout successs============="));
				PerformanceManager.SetCustomSettingApplicationDeferred((PerformanceType)(7), (((byte)(1))) != 0);
				((NewbieGuideComponent)(((Entity)(YIUIComponent.Instance)).NewbieGuideComp())).NewbieGuideCompeteFlag = (BitArray)(null);
				Scene scene10 = SceneUtil.FirstClientScene();
				if (scene10 == null)
				{
					scene8 = scene10;
					scene3 = scene10;
					num = 1;
				}
				else
				{
					scene8 = scene10;
					scene3 = scene10;
					num = 7;
				}
			}
		}
	}
}
