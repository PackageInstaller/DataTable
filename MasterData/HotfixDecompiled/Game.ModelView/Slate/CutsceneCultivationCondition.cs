namespace Slate
{
	public readonly struct CutsceneCultivationCondition
	{
		public readonly EWeatherType WeatherType;

		public readonly EScheduleMomentType ScheduleMomentType;

		public readonly bool LocalMomentOnly;

		private CutsceneCultivationCondition(EWeatherType weatherType, EScheduleMomentType scheduleMomentType, bool localMomentOnly)
		{
			WeatherType = weatherType;
			ScheduleMomentType = scheduleMomentType;
			LocalMomentOnly = localMomentOnly;
		}

		public unsafe static CutsceneCultivationCondition Resolve(Cutscene cutscene)
		{
			int num = 3;
			ET.EventSystem eventSystem2 = default;
			ET.Scene scene = default;
			Evt_GetCultivationInfo evt_GetCultivationInfo = default;
			EScheduleMomentType scheduleMomentType = default;
			while (true)
			{
				switch (num)
				{
				case 10:
				{
					ET.EventSystem eventSystem3 = eventSystem2;
					ET.Scene scene2 = scene;
					Evt_GetCultivationInfo evt_GetCultivationInfo2 = evt_GetCultivationInfo;
					TraceRt.ViewEnter((41426902));
					((ET.EventSystem)(eventSystem3)).Publish((ET.Scene)(scene2), (Evt_GetCultivationInfo)(evt_GetCultivationInfo2));
					TraceRt.ViewExit();
					goto case 7;
				}
				case 2:
					if (((Cutscene)(cutscene)).HasLocalMomentOverride)
					{
						num = 4;
						break;
					}
					goto IL_0154;
				case 9:
					return new CutsceneCultivationCondition((EWeatherType)(0), scheduleMomentType, (byte)(1) != 0);
				case 12:
					evt_GetCultivationInfo = new Evt_GetCultivationInfo();
					scene = SceneUtil.FirstClientScene();
					if (scene != null)
					{
						num = 0;
						break;
					}
					goto case 7;
				case 6:
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00db;
				case 5:
					return new CutsceneCultivationCondition(evt_GetCultivationInfo.WeatherType, evt_GetCultivationInfo.ScheduleMomentType, (byte)(0) != 0);
				case 14:
					num = (Threader.applicationIsPlaying ? 12 : 8);
					break;
				case 1:
					if (((Cutscene)(cutscene)).HasCapturedCultivationData)
					{
						num = 13;
						break;
					}
					goto IL_00db;
				case 7:
					num = 5;
					break;
				case 13:
				{
					CutsceneCultivationDataCache cultivationDataCache = cutscene.CultivationDataCache;
					return new CutsceneCultivationCondition(cultivationDataCache.WeatherType, cultivationDataCache.ScheduleMomentType, cultivationDataCache.LocalMomentOnly);
				}
				case 4:
					return new CutsceneCultivationCondition((EWeatherType)(0), ((Cutscene)(cutscene)).LocalMomentOverride, (byte)(1) != 0);
				case 11:
					num = (CutsceneLocalMomentScope.TryGet(out *(EScheduleMomentType*)((UIntPtr)(&scheduleMomentType))) ? 9 : 6);
					break;
				case 0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					if (eventSystem == null)
					{
						eventSystem2 = eventSystem;
						num = 7;
					}
					else
					{
						eventSystem2 = eventSystem;
						num = 10;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0154;
				case 8:
					{
						return default;
					}
					IL_0154:
					num = 11;
					break;
					IL_00db:
					num = 14;
					break;
				}
			}
		}
	}
}
