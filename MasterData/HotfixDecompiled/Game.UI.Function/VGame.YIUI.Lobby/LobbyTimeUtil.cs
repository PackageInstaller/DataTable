namespace VGame.YIUI.Lobby
{
	public static class LobbyTimeUtil
	{
		public static (int sceneId, int stateId) GetSceneIdAndStateId(cfg.Cultivation.EScheduleMomentType moment)
		{
			int num = 4;
			CSceneTimePeriod cSceneTimePeriod = default;
			List<CSceneTimePeriod> list = default;
			TbSceneTimePeriod tbSceneTimePeriod = default;
			CSceneTimePeriod cSceneTimePeriod2 = default;
			while (true)
			{
				CSceneTimePeriod cSceneTimePeriod3;
				switch (num)
				{
				case 2:
					return (sceneId: -1, stateId: -1);
				case 6:
					cSceneTimePeriod = list[ExprUtility.Multiply((-1691519837), (0))];
					goto IL_00c7;
				default:
					tbSceneTimePeriod = ((Tables)(CfgManager.tables)).TbSceneTimePeriod;
					cSceneTimePeriod3 = ((TbSceneTimePeriod)(tbSceneTimePeriod)).GetOrDefault((cfg.Cultivation.EScheduleMomentType)((int)moment));
					if (cSceneTimePeriod3 == null)
					{
						cSceneTimePeriod2 = cSceneTimePeriod3;
						num = 7;
						break;
					}
					goto IL_010b;
				case 7:
					cSceneTimePeriod3 = ((TbSceneTimePeriod)(tbSceneTimePeriod)).GetOrDefault((cfg.Cultivation.EScheduleMomentType)(2));
					goto IL_010b;
				case 5:
					list = ((TbSceneTimePeriod)(tbSceneTimePeriod)).DataList;
					if (list != null)
					{
						num = 1;
						break;
					}
					goto IL_003e;
				case 0:
					cSceneTimePeriod = cSceneTimePeriod2;
					if (cSceneTimePeriod == null)
					{
						num = 5;
						break;
					}
					goto IL_00c7;
				case 1:
					if (list.Count == 0)
					{
						goto IL_003e;
					}
					num = 6;
					break;
				case 3:
					{
						return (sceneId: ((CSceneTimePeriod)(cSceneTimePeriod)).SceneId, stateId: ((CSceneTimePeriod)(cSceneTimePeriod)).StateId);
					}
					IL_010b:
					cSceneTimePeriod2 = cSceneTimePeriod3;
					num = 0;
					break;
					IL_00c7:
					num = 3;
					break;
					IL_003e:
					num = 2;
					break;
				}
			}
		}

		public static (int sceneId, int stateId) GetCurrentSceneIdAndStateId()
		{
			return LobbyTimeUtil.GetSceneIdAndStateId((cfg.Cultivation.EScheduleMomentType)((int)VGameTimeUtil.GetCurrentMomentRealtime()));
		}
	}
}
