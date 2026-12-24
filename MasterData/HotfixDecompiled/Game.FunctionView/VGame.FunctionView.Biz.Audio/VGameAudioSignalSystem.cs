namespace VGame.FunctionView.Biz.Audio
{
	public static class VGameAudioSignalSystem
	{
		private static int _cachedDungeonID;

		private static int _cachedMappingID;

		public static void PlayDefault(AudioSignal signal)
		{
			int num = 0;
			CDefaultAudioMusic cDefaultAudioMusic = default;
			while (true)
			{
				switch (num)
				{
				default:
					cDefaultAudioMusic = ((TbDefaultAudioMusic)(((Tables)(CfgManager.tables)).TbDefaultAudioMusic)).GetOrDefault((AudioSignal)((int)signal));
					if (cDefaultAudioMusic == null)
					{
						return;
					}
					break;
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CDefaultAudioMusic)(cDefaultAudioMusic)).AudioList), (HashSet<ulong>)(null));
					return;
				}
				num = 1;
			}
		}

		public static CAudioMusic GetBattleMusic(int dungeonID, AudioSignal signal)
		{
			TbAudioMusic tbAudioMusic = default;
			int num2 = default;
						goto __obf_state_408_default;
			__obf_state_408_3:
				{
					CAudioMusic cAudioMusic = ((TbAudioMusic)(tbAudioMusic)).Get((dungeonID), (0), (0), (0), (AudioSignal)((int)signal));
					if (cAudioMusic != null)
					{
						return cAudioMusic;
					}
					goto __obf_state_408_2;
				}
			__obf_state_408_2:
				num2 = VGameAudioSignalSystem.GetMappingID((dungeonID));
				if (num2 != 0)
				{
					goto __obf_state_408_5;
				}
				goto IL_0097;
			__obf_state_408_default:
				tbAudioMusic = ((Tables)(CfgManager.tables)).TbAudioMusic;
				if (dungeonID != 0)
				{
					goto __obf_state_408_3;
				}
				goto IL_0097;
			__obf_state_408_0:
				{
					CAudioMusic cAudioMusic = ((TbAudioMusic)(tbAudioMusic)).Get((num2), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (AudioSignal)((int)signal));
					if (cAudioMusic != null)
					{
						return cAudioMusic;
					}
					goto IL_0097;
				}
			__obf_state_408_5:
				if (num2 != dungeonID)
				{
					goto __obf_state_408_0;
				}
				goto IL_0097;
			__obf_state_408_1:
				{
					return ((TbAudioMusic)(tbAudioMusic)).Get((0), (0), (0), (0), (AudioSignal)((int)signal));
				}
			IL_0097:
				goto __obf_state_408_1;


		}

		public static CVoiceSys GetBattleVoice(int dungeonID, AudioSignal signal)
		{
			TbVoiceSys tbVoiceSys = default;
			int num2 = default;
						goto __obf_state_409_default;
			__obf_state_409_default:
				tbVoiceSys = ((Tables)(CfgManager.tables)).TbVoiceSys;
				if (dungeonID != 0)
				{
					goto __obf_state_409_1;
				}
				goto IL_00f9;
			__obf_state_409_4:
				{
					CVoiceSys cVoiceSys = ((TbVoiceSys)(tbVoiceSys)).Get((num2), (0), (0), (0), (AudioSignal)((int)signal));
					if (cVoiceSys != null)
					{
						return cVoiceSys;
					}
					goto IL_00f9;
				}
			__obf_state_409_3:
				if (num2 != dungeonID)
				{
					goto __obf_state_409_4;
				}
				goto IL_00f9;
			__obf_state_409_2:
				num2 = VGameAudioSignalSystem.GetMappingID((dungeonID));
				if (num2 != 0)
				{
					goto __obf_state_409_3;
				}
				goto IL_00f9;
			__obf_state_409_1:
				{
					CVoiceSys cVoiceSys = ((TbVoiceSys)(tbVoiceSys)).Get((dungeonID), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (AudioSignal)((int)signal));
					if (cVoiceSys == null)
					{
						goto __obf_state_409_2;
					}
					return cVoiceSys;
				}
			__obf_state_409_5:
				{
					return ((TbVoiceSys)(tbVoiceSys)).Get((0), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (AudioSignal)((int)signal));
				}
			IL_00f9:
				goto __obf_state_409_5;


		}

		private static int GetMappingID(int dungeonID)
		{
			int num = 4;
			CBattleSignalMapping cBattleSignalMapping = default;
			int cachedMappingID = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
				{
					_cachedDungeonID = dungeonID;
					CBattleSignalMapping cBattleSignalMapping2 = ((TbBattleSignalMapping)(((Tables)(CfgManager.tables)).TbBattleSignalMapping)).GetOrDefault((dungeonID));
					if (cBattleSignalMapping2 == null)
					{
						cBattleSignalMapping = cBattleSignalMapping2;
						num = 3;
					}
					else
					{
						cBattleSignalMapping = cBattleSignalMapping2;
						num = 2;
					}
					break;
				}
				default:
					if (dungeonID != _cachedDungeonID)
					{
						num = 0;
						break;
					}
					return _cachedMappingID;
				case 3:
					num2 = 0;
					goto IL_00a0;
				case 2:
					num2 = ((CBattleSignalMapping)(cBattleSignalMapping)).MappingID;
					goto IL_00a0;
				case 1:
					{
						_cachedMappingID = cachedMappingID;
						return _cachedMappingID;
					}
					IL_00a0:
					cachedMappingID = num2;
					num = 1;
					break;
				}
			}
		}

		public static bool TriggerCultivationSignal(AudioSignal signal)
		{
			int num = 6;
			Scene scene = default;
			int num2 = default;
			CultivationComponent cultivationComponent = default;
			int num3 = default;
			CAudioMusic cAudioMusic = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = ((Entity)(scene)).CultivationComp();
					goto IL_023e;
				case 5:
					obj2 = null;
					goto IL_023e;
				case 3:
					num2 = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0);
					num3 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
					cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((ExprUtility.Multiply((-1691519837), (0))), (0), (num2), (num3), (AudioSignal)((int)signal));
					num = ((cAudioMusic == null) ? 0 : 8);
					continue;
				case 8:
					AudioUtils.AudioSignalLogInfo((string)(ZString.Format((string)("[TriggerCultivationSignal] scriptID:{0} scheduleID:{1} signal:{2} "), (num2), (num3), (AudioSignal)((int)signal))), (((byte)(0))) != 0);
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
					return (byte)(1) != 0;
				case 0:
					cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((0), (0), (num2), (0), (AudioSignal)((int)signal));
					if (cAudioMusic != null)
					{
						num = 7;
						continue;
					}
					goto IL_0037;
				case 7:
					AudioUtils.AudioSignalLogInfo((string)(ZString.Format((string)("[TriggerCultivationSignal] scriptID:{0} scheduleID:{1} signal:{2} "), (num2), (0), (AudioSignal)((int)signal))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
					return (byte)(1) != 0;
				case 1:
					cultivationComponent = (CultivationComponent)obj;
					if (cultivationComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0037;
				case 2:
					{
						return VGameAudioSignalSystem.TriggerDefaultSignal((AudioSignal)((int)signal));
					}
					IL_023e:
					obj = obj2;
					num = 1;
					continue;
					IL_0037:
					num = 2;
					continue;
				}
				Scene scene2 = SceneUtil.FirstClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 5;
				}
				else
				{
					scene = scene2;
					num = 4;
				}
			}
		}

		public static void TriggerSceneConditionSignal(int sceneWeatherId)
		{
			int num = 4;
			cfg.Cultivation.EActionStage eActionStage = default;
			cfg.Cultivation.EWeatherType eWeatherType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					VGameAudioSignalSystem.TriggerCultivationSignal((AudioSignal)(700005));
					return;
				case 6:
					if (eActionStage != (cfg.Cultivation.EActionStage)2)
					{
						return;
					}
					num = 0;
					break;
				default:
					eWeatherType = VGameAudioSignalSystem.ResolveSceneWeatherType((sceneWeatherId));
					num = ((eWeatherType == (cfg.Cultivation.EWeatherType)(1)) ? 3 : 2);
					break;
				case 2:
					if (eWeatherType == (cfg.Cultivation.EWeatherType)2)
					{
						num = 5;
						break;
					}
					goto IL_0105;
				case 7:
					eActionStage = VGameTimeUtil.GetCurrentMomentActionStage();
					num = ((eActionStage != (cfg.Cultivation.EActionStage)ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 1);
					break;
				case 3:
					VGameAudioSignalSystem.TriggerCultivationSignal((AudioSignal)(700003));
					goto IL_0105;
				case 5:
					VGameAudioSignalSystem.TriggerCultivationSignal((AudioSignal)(700004));
					goto IL_0105;
				case 0:
					{
						VGameAudioSignalSystem.TriggerCultivationSignal((AudioSignal)(700006));
						return;
					}
					IL_0105:
					num = 7;
					break;
				}
			}
		}

		public static cfg.Cultivation.EWeatherType ResolveSceneWeatherType(int sceneWeatherId)
		{
			int num = 4;
			object obj3 = default;
			object obj = default;
			IStoryDataProvider storyDataProvider2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				object obj2;
				switch (num)
				{
				case 9:
				{
					object obj4 = obj3;
					if (obj4 == null)
					{
						obj = obj4;
						num = 10;
					}
					else
					{
						obj = obj4;
						num = 2;
					}
					break;
				}
				case 7:
					num2 = ((IStoryDataProvider)(storyDataProvider2)).GetWeatherID();
					goto IL_0149;
				case 8:
					num3 = num4;
					if (num3 <= 0)
					{
						obj2 = null;
						goto IL_0155;
					}
					num = 1;
					break;
				case 6:
					if (sceneWeatherId == 2)
					{
						return (cfg.Cultivation.EWeatherType)2;
					}
					num = 0;
					break;
				case 1:
					obj2 = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((num3));
					goto IL_0155;
				case 3:
					return (cfg.Cultivation.EWeatherType)(1);
				default:
					num = ((sceneWeatherId == (1)) ? 3 : 6);
					break;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0149;
				case 0:
				{
					IStoryDataProvider storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider == null)
					{
						storyDataProvider2 = storyDataProvider;
						num = 5;
					}
					else
					{
						storyDataProvider2 = storyDataProvider;
						num = 7;
					}
					break;
				}
				case 10:
					return (cfg.Cultivation.EWeatherType)(1);
				case 2:
					{
						return ((cfg.Cultivation.CWeather)(obj)).WeatherType;
					}
					IL_0149:
					num4 = num2;
					num = 8;
					break;
					IL_0155:
					obj3 = obj2;
					num = 9;
					break;
				}
			}
		}

		public static void TriggerWeatherSignal(cfg.Cultivation.EWeatherType weatherType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (weatherType != (cfg.Cultivation.EWeatherType)2)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					VGameAudioSignalSystem.TriggerCultivationSignal((AudioSignal)(ExprUtility.Xor((-583172438), (-583544629))));
					return;
				default:
					num = ((weatherType != (cfg.Cultivation.EWeatherType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 1);
					break;
				case 2:
					VGameAudioSignalSystem.TriggerCultivationSignal((AudioSignal)(700002));
					return;
				}
			}
		}

		public static bool TriggerDefaultSignal(AudioSignal signal)
		{
			int num = 2;
			CAudioMusic cAudioMusic = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				AudioUtils.AudioSignalLogInfo((string)(ZString.Format((string)("[TriggerDefaultSignal] scriptID:{0} scheduleID:{1} signal:{2} "), (0), (0), (AudioSignal)((int)signal))), (((byte)(0))) != 0);
				cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((0), (0), (0), (0), (AudioSignal)((int)signal));
				num = ((cAudioMusic == null) ? 1 : 0);
			}
		}
	}
}
