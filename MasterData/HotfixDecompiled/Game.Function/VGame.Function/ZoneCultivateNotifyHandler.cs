namespace VGame.Function
{
	public static class ZoneCultivateNotifyHandler
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<int, int> <>9__2_0;

			internal int <NotifyWithoutDomainLimit>b__2_0(int x)
			{
				return x;
			}
		}

		public static void Apply(Scene scene, ZoneCultivatInfoMsg info)
		{
			if (info != null)
			{
				switch (0)
				{
				}
				CultivationComponent cultivationComponent = ((Entity)(scene)).CultivationComp();
				ZoneCultivateNotifyHandler.SyncStoryVariable((Scene)(scene), (ZoneCultivatInfoMsg)(info));
				ZoneCultivateNotifyHandler.NotifyWithoutDomainLimit((CultivationComponent)(cultivationComponent), (ZoneCultivatInfoMsg)(info));
				ZoneCultivateNotifyHandler.NotifyInsideCultivationDomain((CultivationComponent)(cultivationComponent), (ZoneCultivatInfoMsg)(info));
			}
		}

		private static void SyncStoryVariable(Scene scene, ZoneCultivatInfoMsg info)
		{
			StoryVariableComponent storyVariableComponent = default;
						goto __obf_state_57_default;
			__obf_state_57_1:
				storyVariableComponent = ((Entity)(scene)).GetComponent<StoryVariableComponent>();
				if (storyVariableComponent != null)
				{
					goto __obf_state_57_2;
				}
				return;
			__obf_state_57_default:
				if (((ZoneCultivatInfoMsg)(info)).StoryRecordFieldInfo == null)
				{
					return;
				}
				goto __obf_state_57_1;
			__obf_state_57_2:
				((StoryVariableComponent)(storyVariableComponent)).SyncFromServer((ZoneCultivateStoryRecordFieldInfo)(((ZoneCultivatInfoMsg)(info)).StoryRecordFieldInfo));
				return;


		}

		private unsafe static void NotifyWithoutDomainLimit(CultivationComponent cultivationComp, ZoneCultivatInfoMsg info)
		{
			int num = 26;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_CultivationActiveAssistCardChanged reference4 = default;
			ref CultivationActiveAssistCardChangeInfo reference3 = default;
			RepeatedField<int> repeatedField3 = default;
			int num21 = default;
			int num14 = default;
			int num39 = default;
			object obj12 = default;
			int num38 = default;
			int num37 = default;
			ZoneCultivateExplosionPointInfo zoneCultivateExplosionPointInfo = default;
			int num24 = default;
			DungeonComponent dungeonComponent = default;
			int num41 = default;
			ZoneCultivateAssistEffectChangeInfo zoneCultivateAssistEffectChangeInfo2 = default;
			Evt_CultivationActiveAssistCardChanged evt_CultivationActiveAssistCardChanged = default;
			CultivationActiveAssistCardChangeInfo cultivationActiveAssistCardChangeInfo = default;
			RepeatedField<int> repeatedField2 = default;
			Func<int, int> func2 = default;
			int num53 = default;
			int num19 = default;
			int num27 = default;
			object obj9 = default;
			int num29 = default;
			object obj6 = default;
			int num13 = default;
			object obj3 = default;
			int num12 = default;
			int num11 = default;
			int num10 = default;
			int num55 = default;
			object obj15 = default;
			int num56 = default;
			int num57 = default;
			int num58 = default;
			int num59 = default;
			int num17 = default;
			int num32 = default;
			object obj11 = default;
			int num34 = default;
			int num36 = default;
			int num25 = default;
			object obj7 = default;
			int num3 = default;
			object obj2 = default;
			int num5 = default;
			int num7 = default;
			int num9 = default;
			while (true)
			{
				EventSystem eventSystem;
				Scene scene;
				ref Evt_CultivationActiveAssistCardChanged reference;
				ref CultivationActiveAssistCardChangeInfo reference2;
				RepeatedField<int> repeatedField;
				Func<int, int> func;
				int num15;
				int num43;
				object obj13;
				int num44;
				int num45;
				int num46;
				int num54;
				int num20;
				object obj5;
				int num23;
				object obj4;
				int num18;
				int num52;
				int num26;
				object obj8;
				int num28;
				int num30;
				int num47;
				object obj14;
				int num48;
				int num49;
				int num50;
				int num51;
				int num16;
				switch (num)
				{
				case 9:
					eventSystem = eventSystem2;
					scene = scene2;
					reference = ref reference4;
					reference2 = ref reference3;
					repeatedField = repeatedField3;
					func = (<>c.<>9__2_0 = (int x) => x);
					goto IL_09a7;
				case 25:
					num15 = num21;
					if (num15 != 0)
					{
						num14 = num15;
						num = 30;
						break;
					}
					goto IL_08f5;
				case 35:
					num43 = num39;
					obj13 = obj12;
					num44 = num38;
					num45 = num37;
					num46 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07fb;
				case 30:
				{
					int num60 = num14;
					ZoneCultivateExplosionPointInfo zoneCultivateExplosionPointInfo2 = ((ZoneCultivatInfoMsg)(info)).SexplosionPointInfo;
					if (zoneCultivateExplosionPointInfo2 == null)
					{
						zoneCultivateExplosionPointInfo = zoneCultivateExplosionPointInfo2;
						num24 = num60;
						num = 19;
					}
					else
					{
						zoneCultivateExplosionPointInfo = zoneCultivateExplosionPointInfo2;
						num24 = num60;
						num = 20;
					}
					break;
				}
				default:
					dungeonComponent = ((Entity)(cultivationComp)).DungeonComp();
					num54 = (((ZoneCultivateNotifyHandler.IsPvpOrBattleDomain((CultivationComponent)(cultivationComp)) ? 1 : 0) == 0) ? 1 : 0);
					if (num54 == 0)
					{
						num41 = num54;
						num = 40;
						break;
					}
					goto IL_0855;
				case 37:
					num54 = num41;
					if (((ZoneCultivatInfoMsg)(info)).PlayerTeamInfo == null)
					{
						num41 = num54;
						num = 21;
						break;
					}
					goto IL_078d;
				case 10:
					if (((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(info)).OpponentTeamInfo)).Info != null)
					{
						num = 17;
						break;
					}
					goto IL_05f4;
				case 18:
					if (((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(info)).OpponentTeamInfo)).TeamExtraBuildData != null)
					{
						num = 1;
						break;
					}
					goto IL_01c3;
				case 38:
					num20 = num21;
					if (((ZoneCultivatInfoMsg)(info)).DungeonInfo != null)
					{
						num21 = num20;
						num = 39;
						break;
					}
					goto IL_089b;
				case 27:
					obj5 = ((ZoneCultivateAssistEffectChangeInfo)(zoneCultivateAssistEffectChangeInfo2)).CardList;
					goto IL_0981;
				case 17:
				{
					TeamSaveData teamSaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(info)).OpponentTeamInfo)).Info), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ESaveDataSource)(2));
					((DungeonComponent)(dungeonComponent)).SetDungeonTeamSaveData((TeamSaveData)(teamSaveData), (((byte)(0))) != 0);
					goto IL_05f4;
				}
				case 3:
					eventSystem = Singleton<EventSystem>.Instance;
					scene = ((Entity)(cultivationComp)).ClientScene();
					evt_CultivationActiveAssistCardChanged = default;
					((Evt_CultivationActiveAssistCardChanged*)((nint)(&evt_CultivationActiveAssistCardChanged)))->CmdID = (((ZoneCultivatInfoMsg)(info)).CmdId);
					reference = ref evt_CultivationActiveAssistCardChanged;
					cultivationActiveAssistCardChangeInfo = default;
					reference2 = ref cultivationActiveAssistCardChangeInfo;
					repeatedField = repeatedField2;
					func = <>c.<>9__2_0;
					if (func == null)
					{
						func2 = func;
						repeatedField3 = repeatedField;
						reference3 = ref reference2;
						reference4 = ref reference;
						scene2 = scene;
						eventSystem2 = eventSystem;
						num = 9;
						break;
					}
					goto IL_09a7;
				case 19:
					num23 = num24;
					obj4 = null;
					goto IL_08d7;
				case 13:
					num18 = num53;
					if (((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(info)).PlayerTeamInfo)).Info != null)
					{
						num19 = num18;
						num = 33;
						break;
					}
					goto IL_093b;
				case 31:
				{
					num52 = num53;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(info)).PlayerTeamInfo)).TeamExtraBuildData));
					((DungeonComponent)(dungeonComponent)).SetDungeonTeamExtraBuildData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData2), (((byte)(1))) != 0);
					goto IL_0957;
				}
				case 6:
					num26 = num27;
					obj8 = obj9;
					num28 = num29;
					num30 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07bf;
				case 11:
					obj5 = null;
					goto IL_0981;
				case 8:
					num52 = num53;
					if (ZoneCultivateNotifyHandler.ShouldUpdatePlayerTeamInfo((((ZoneCultivatInfoMsg)(info)).CmdId)))
					{
						num53 = num52;
						num = 13;
						break;
					}
					goto IL_0957;
				case 5:
					num15 = num14;
					((DungeonComponent)(dungeonComponent)).SetExplosionData((List<DungeonExplosionData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateExplosionPointDetailInfo>)(((ZoneCultivateExplosionPointInfo)(((ZoneCultivatInfoMsg)(info)).SexplosionPointInfo)).ExplosionPointList), (Func<ZoneCultivateExplosionPointDetailInfo, DungeonExplosionData>)(new Func<ZoneCultivateExplosionPointDetailInfo, DungeonExplosionData>(ServerDataConverter.GetExplosionData)))));
					goto IL_08f5;
				case 1:
				{
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(info)).OpponentTeamInfo)).TeamExtraBuildData));
					((DungeonComponent)(dungeonComponent)).SetDungeonTeamExtraBuildData((VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_01c3;
				}
				case 2:
					num52 = num53;
					if (((ZoneCultivatInfoMsg)(info)).PlayerTeamInfo != null)
					{
						num53 = num52;
						num = 8;
						break;
					}
					goto IL_0957;
				case 44:
					repeatedField2 = (RepeatedField<int>)obj6;
					if (repeatedField2 != null)
					{
						num = 34;
						break;
					}
					return;
				case 12:
					if (num53 != 0)
					{
						num = 16;
						break;
					}
					goto IL_01c3;
				case 36:
					num47 = num13;
					obj14 = obj3;
					num48 = num12;
					num49 = num11;
					num50 = num10;
					num51 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_083d;
				case 21:
					num54 = num41;
					if (((ZoneCultivatInfoMsg)(info)).OpponentTeamInfo != null)
					{
						goto IL_078d;
					}
					goto IL_0855;
				case 32:
					num54 = num55;
					Log.LogInfo((string)(obj15), (num56), (num57), (num58), (num59));
					goto IL_0855;
				case 40:
					num54 = num41;
					if (((ZoneCultivatInfoMsg)(info)).DungeonInfo == null)
					{
						num41 = num54;
						num = 37;
						break;
					}
					goto IL_078d;
				case 14:
				{
					EventSystem eventSystem3 = eventSystem2;
					Scene scene3 = scene2;
					ref Evt_CultivationActiveAssistCardChanged reference5 = ref reference4;
					reference3.AssistCards = ServerDataConverter.ToList((IEnumerable<int>)(repeatedField3), (Func<int, int>)(func2));
					((Evt_CultivationActiveAssistCardChanged*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference5)))->ChangeInfo = (cultivationActiveAssistCardChangeInfo);
					Evt_CultivationActiveAssistCardChanged evt_CultivationActiveAssistCardChanged2 = evt_CultivationActiveAssistCardChanged;
					TraceRt.ViewEnter((ExprUtility.Xor((-1264267), (-470427113))));
					((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_CultivationActiveAssistCardChanged2));
					TraceRt.ViewExit();
					return;
				}
				case 43:
					num52 = num14;
					if (num52 != 0)
					{
						num53 = num52;
						num = 2;
						break;
					}
					goto IL_0957;
				case 24:
					num52 = num19;
					if (((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(info)).PlayerTeamInfo)).TeamExtraBuildData != null)
					{
						num53 = num52;
						num = 31;
						break;
					}
					goto IL_0957;
				case 29:
					num16 = num41;
					if (((ZoneCultivatInfoMsg)(info)).HasPreviewOpponentMask)
					{
						num17 = num16;
						num = 45;
						break;
					}
					goto IL_0871;
				case 7:
					num43 = num39;
					obj13 = obj12;
					num44 = num38;
					num45 = num37;
					num46 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_07fb;
				case 22:
					num20 = num17;
					if (num20 != 0)
					{
						num21 = num20;
						num = 38;
						break;
					}
					goto IL_089b;
				case 16:
					if (((ZoneCultivatInfoMsg)(info)).OpponentTeamInfo != null)
					{
						num = 10;
						break;
					}
					goto IL_01c3;
				case 42:
					num47 = num13;
					obj14 = obj3;
					num48 = num12;
					num49 = num11;
					num50 = num10;
					num51 = 0;
					goto IL_083d;
				case 41:
				{
					int num40 = num41;
					int num42 = ((ZoneCultivatInfoMsg)(info)).CmdId;
					if (((ZoneCultivatInfoMsg)(info)).DungeonInfo == null)
					{
						num29 = num42;
						obj9 = "[Cultivation][Network] PVP/战斗域内忽略养成战斗数据 cmd={0} dungeon={1} playerTeam={2} opponentTeam={3}";
						num27 = num40;
						num = 6;
					}
					else
					{
						num29 = num42;
						obj9 = "[Cultivation][Network] PVP/战斗域内忽略养成战斗数据 cmd={0} dungeon={1} playerTeam={2} opponentTeam={3}";
						num27 = num40;
						num = 28;
					}
					break;
				}
				case 15:
				{
					int num31 = num32;
					object obj10 = obj11;
					int num33 = num34;
					int num35 = num36;
					if (((ZoneCultivatInfoMsg)(info)).PlayerTeamInfo == null)
					{
						num37 = num35;
						num38 = num33;
						obj12 = obj10;
						num39 = num31;
						num = 35;
					}
					else
					{
						num37 = num35;
						num38 = num33;
						obj12 = obj10;
						num39 = num31;
						num = 7;
					}
					break;
				}
				case 28:
					num26 = num27;
					obj8 = obj9;
					num28 = num29;
					num30 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_07bf;
				case 23:
					num15 = num25;
					if (obj7 != null)
					{
						num14 = num15;
						num = 5;
						break;
					}
					goto IL_08f5;
				case 0:
				{
					ZoneCultivateAssistEffectChangeInfo zoneCultivateAssistEffectChangeInfo = ((ZoneCultivatInfoMsg)(info)).AssistEffectChangeInfo;
					if (zoneCultivateAssistEffectChangeInfo == null)
					{
						zoneCultivateAssistEffectChangeInfo2 = zoneCultivateAssistEffectChangeInfo;
						num = 11;
					}
					else
					{
						zoneCultivateAssistEffectChangeInfo2 = zoneCultivateAssistEffectChangeInfo;
						num = 27;
					}
					break;
				}
				case 20:
					num23 = num24;
					obj4 = ((ZoneCultivateExplosionPointInfo)(zoneCultivateExplosionPointInfo)).ExplosionPointList;
					goto IL_08d7;
				case 39:
				{
					num20 = num21;
					int num22 = ((ZoneCultivateDungeonInfo)(((ZoneCultivatInfoMsg)(info)).DungeonInfo)).DungeonId;
					((DungeonComponent)(dungeonComponent)).SetDungeonBasicData((num22), (EDungeonType)(((ZoneCultivateDungeonInfo)(((ZoneCultivatInfoMsg)(info)).DungeonInfo)).DungeonType), (((ZoneCultivateDungeonInfo)(((ZoneCultivatInfoMsg)(info)).DungeonInfo)).LevelId));
					goto IL_089b;
				}
				case 33:
				{
					num18 = num19;
					TeamSaveData teamSaveData2 = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(((ZoneCultivatInfoMsg)(info)).PlayerTeamInfo)).Info), (((byte)(1))) != 0, (ESaveDataSource)(2));
					((DungeonComponent)(dungeonComponent)).SetDungeonTeamSaveData((TeamSaveData)(teamSaveData2), (((byte)(1))) != 0);
					goto IL_093b;
				}
				case 34:
					if (((RepeatedField<int>)(repeatedField2)).Count != 0)
					{
						num = 3;
						break;
					}
					return;
				case 45:
				{
					num16 = num17;
					EBattleIntelType eBattleIntelType = (EBattleIntelType)((ZoneCultivatInfoMsg)(info)).PreviewOpponentMask;
					((DungeonComponent)(dungeonComponent)).SetEnemyInfoUnlockStatus((EBattleIntelType)((int)eBattleIntelType), (((byte)(1))) != 0);
					goto IL_0871;
				}
				case 4:
					{
						int num2 = num3;
						object obj = obj2;
						int num4 = num5;
						int num6 = num7;
						int num8 = num9;
						if (((ZoneCultivatInfoMsg)(info)).OpponentTeamInfo == null)
						{
							num10 = num8;
							num11 = num6;
							num12 = num4;
							obj3 = obj;
							num13 = num2;
							num = 42;
						}
						else
						{
							num10 = num8;
							num11 = num6;
							num12 = num4;
							obj3 = obj;
							num13 = num2;
							num = 36;
						}
						break;
					}
					IL_08f5:
					num14 = num15;
					num = 43;
					break;
					IL_0981:
					obj6 = obj5;
					num = 44;
					break;
					IL_089b:
					num21 = num20;
					num = 25;
					break;
					IL_01c3:
					num = 0;
					break;
					IL_07fb:
					num9 = num46;
					num7 = num45;
					num5 = num44;
					obj2 = obj13;
					num3 = num43;
					num = 4;
					break;
					IL_0871:
					num17 = num16;
					num = 22;
					break;
					IL_05f4:
					num = 18;
					break;
					IL_083d:
					num59 = num51;
					num58 = num50;
					num57 = num49;
					num56 = num48;
					obj15 = obj14;
					num55 = num47;
					num = 32;
					break;
					IL_078d:
					num41 = num54;
					num = 41;
					break;
					IL_09a7:
					func2 = func;
					repeatedField3 = repeatedField;
					reference3 = ref reference2;
					reference4 = ref reference;
					scene2 = scene;
					eventSystem2 = eventSystem;
					num = 14;
					break;
					IL_0855:
					num41 = num54;
					num = 29;
					break;
					IL_07bf:
					num36 = num30;
					num34 = num28;
					obj11 = obj8;
					num32 = num26;
					num = 15;
					break;
					IL_0957:
					num53 = num52;
					num = 12;
					break;
					IL_093b:
					num19 = num18;
					num = 24;
					break;
					IL_08d7:
					obj7 = obj4;
					num25 = num23;
					num = 23;
					break;
				}
			}
		}

		private static bool IsPvpOrBattleDomain(CultivationComponent cultivationComp)
		{
			int num = 1;
			SystemDomainComponent systemDomainComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(5))) ? 2 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return ((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(201));
				default:
					systemDomainComponent = ((Entity)(cultivationComp)).SystemDomainComp();
					num = ((systemDomainComponent == null) ? 3 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
				}
			}
		}

		private static bool ShouldUpdatePlayerTeamInfo(int cmdID)
		{
			return ((cmdID == (0xDD9742C ^ 248075327)) ? 1 : 0) == 0;
		}

		private static void NotifyInsideCultivationDomain(CultivationComponent cultivationComp, ZoneCultivatInfoMsg info)
		{
			switch (0)
			{
			}
			CultivationSnapshotComponent cultivationSnapshotComponent = ((CultivationComponent)(cultivationComp)).SnapshotComp();
			if (cultivationSnapshotComponent == null)
			{
				return;
			}
			using CultivationEffectInspector cultivationEffectInspector = new CultivationEffectInspector();
			switch (0)
			{
			}
			ZoneCultivateNotifyHandler.SyncTeamDataFromCultivateNotify((CultivationComponent)(cultivationComp), (ZoneCultivatInfoMsg)(info), (CultivationEffectInspector)(cultivationEffectInspector));
			ZoneCultivateNotifyHandler.SyncCharacterDataFromCultivateNotify((CultivationComponent)(cultivationComp), (ZoneCultivatInfoMsg)(info), (CultivationEffectInspector)(cultivationEffectInspector));
			((CultivationSnapshotComponent)(cultivationSnapshotComponent)).RefreshEffectSnapshots((ICultivationEffectInspector)(cultivationEffectInspector));
		}

		private static void SyncTeamDataFromCultivateNotify(CultivationComponent cultivationComp, ZoneCultivatInfoMsg info, CultivationEffectInspector effectInspector)
		{
			switch (0)
			{
			}
			using CultivationTeamPropertyChangeCheckScope cultivationTeamPropertyChangeCheckScope = new CultivationTeamPropertyChangeCheckScope(((CultivationComponent)(cultivationComp)).CheckerComp(), ((ZoneCultivatInfoMsg)(info)).CmdId, effectInspector, (ECultivationTeamPropertyType)-1);
			switch (0)
			{
			}
			((CultivationTeamPropertyChangeCheckScope)(cultivationTeamPropertyChangeCheckScope)).CheckAndApply((ZoneCultivatInfoMsg)(info));
			((CultivationTeamPropertyChangeCheckScope)(cultivationTeamPropertyChangeCheckScope)).CustomNotify();
		}

		private static void SyncCharacterDataFromCultivateNotify(CultivationComponent cultivationComp, ZoneCultivatInfoMsg info, CultivationEffectInspector effectInspector)
		{
			int num = 6;
			ZoneCultivateNotifyCharacterInfoMsg zoneCultivateNotifyCharacterInfoMsg2 = default;
			CultivationCheckerComponent cultivationCheckerComponent3 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo> repeatedField = default;
			object obj2 = default;
			CultivationCheckerComponent cultivationCheckerComponent = default;
			object obj = default;
			CultivationCharacterData cultivationCharacterData = default;
			ZoneCultivateNotifyCharacterInfoDetailInfo current = default;
			while (true)
			{
				object obj4;
				CultivationCheckerComponent cultivationCheckerComponent2;
				object obj3;
				switch (num)
				{
				case 7:
					obj4 = ((ZoneCultivateNotifyCharacterInfoMsg)(zoneCultivateNotifyCharacterInfoMsg2)).CharacterList;
					goto IL_00db;
				case 1:
					cultivationCheckerComponent2 = cultivationCheckerComponent3;
					obj3 = ((Entity)(((Entity)(cultivationComp)).ClientScene())).GetComponent<DungeonComponent>();
					goto IL_0105;
				case 2:
					cultivationCheckerComponent2 = cultivationCheckerComponent3;
					obj3 = null;
					goto IL_0105;
				default:
				{
					ZoneCultivateNotifyCharacterInfoMsg zoneCultivateNotifyCharacterInfoMsg = ((ZoneCultivatInfoMsg)(info)).CharacterInfo;
					if (zoneCultivateNotifyCharacterInfoMsg == null)
					{
						zoneCultivateNotifyCharacterInfoMsg2 = zoneCultivateNotifyCharacterInfoMsg;
						num = 0;
					}
					else
					{
						zoneCultivateNotifyCharacterInfoMsg2 = zoneCultivateNotifyCharacterInfoMsg;
						num = 7;
					}
					break;
				}
				case 0:
					obj4 = null;
					goto IL_00db;
				case 4:
				{
					cultivationScriptComponent = ((CultivationComponent)(cultivationComp)).ScriptComp();
					CultivationCheckerComponent cultivationCheckerComponent4 = ((CultivationComponent)(cultivationComp)).CheckerComp();
					if (!ZoneCultivateNotifyHandler.IsPvpOrBattleDomain((CultivationComponent)(cultivationComp)))
					{
						cultivationCheckerComponent3 = cultivationCheckerComponent4;
						num = 1;
					}
					else
					{
						cultivationCheckerComponent3 = cultivationCheckerComponent4;
						num = 2;
					}
					break;
				}
				case 5:
					repeatedField = (RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>)obj2;
					if (repeatedField != null)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					{
						CultivationCheckerComponent owner = cultivationCheckerComponent;
						DungeonComponent dungeonComponent = (DungeonComponent)obj;
						using CultivationCharacterPropertyChangeCheckScope cultivationCharacterPropertyChangeCheckScope = new CultivationCharacterPropertyChangeCheckScope(owner, ((ZoneCultivatInfoMsg)(info)).CmdId, effectInspector, (ECultivationCharacterPropertyType)-1);
						switch (0)
						{
						}
						using (IEnumerator<ZoneCultivateNotifyCharacterInfoDetailInfo> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_01ee:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										((DungeonComponent)(dungeonComponent)).SyncStandbyState((CultivationCharacterData)(cultivationCharacterData));
										break;
									default:
										current = enumerator.Current;
										cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)(((ZoneCultivateNotifyCharacterInfoDetailInfo)(current)).IpId));
										if (cultivationCharacterData != null)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										((CultivationCharacterPropertyChangeCheckScope)(cultivationCharacterPropertyChangeCheckScope)).CheckAndApply((CultivationCharacterData)(cultivationCharacterData), (ZoneCultivateNotifyCharacterInfoDetailInfo)(current));
										if (dungeonComponent != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_015f;
									}
									goto IL_01ee;
									continue;
									end_IL_015f:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						}
						((CultivationCharacterPropertyChangeCheckScope)(cultivationCharacterPropertyChangeCheckScope)).CustomNotify();
						return;
					}
					IL_0105:
					obj = obj3;
					cultivationCheckerComponent = cultivationCheckerComponent2;
					num = 3;
					break;
					IL_00db:
					obj2 = obj4;
					num = 5;
					break;
				}
			}
		}
	}
}
