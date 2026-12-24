namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleVoiceControlComponent))]
	public static class BattleVoiceControlComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_BattleVoiceControlComponent_AwakeSystem : AwakeSystem<BattleVoiceControlComponent>
		{
			protected override void Awake(BattleVoiceControlComponent self)
			{
				BattleVoiceControlComponentSystem.Awake((BattleVoiceControlComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleVoiceControlComponent_DestroySystem : DestroySystem<BattleVoiceControlComponent>
		{
			protected override void Destroy(BattleVoiceControlComponent self)
			{
				BattleVoiceControlComponentSystem.Destroy((BattleVoiceControlComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_ModelView_BattleVoiceControlComponent_UpdateSystem : UpdateSystem<BattleVoiceControlComponent>
		{
			protected override void Update(BattleVoiceControlComponent self)
			{
				BattleVoiceControlComponentSystem.Update((BattleVoiceControlComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<string, int> <>9__13_0;

			internal int <HandleReplaceMode>b__13_0(string p)
			{
				return int.Parse(p);
			}
		}

		private static Vector3[] _posInfo = new Vector3[ExprUtility.Xor((-2097817526), (-2097817525))];

		private static GameObject _followEntity = null;

		[EntitySystem]
		private static void Awake(this BattleVoiceControlComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePointEvent)), (((byte)(0))) != 0);
			((BattleVoiceControlComponent)(self)).InitData();
			int num = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((336798419));
			((Entity)(self)).AddComponent<BattleCommentaryVoiceComponent>((((byte)num)) != 0);
			TraceRt.ViewExit();
			BattleVoiceCheckHandlerManager.InitConditionHandlerQue();
		}

		[EntitySystem]
		private static void Destroy(this BattleVoiceControlComponent self)
		{
			((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattlePointEvent)));
			((BattleVoiceControlComponent)(self)).ClearData();
		}

		public static void ClearData(this BattleVoiceControlComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.CharacterVVoiceBattleDataDic != null)
					{
						break;
					}
					return;
				case 0:
					self.CharacterVVoiceBattleDataDic.Clear();
					self.CharacterVVoiceBattleDataDic = null;
					return;
				}
				num = 0;
			}
		}

		public static void InitData(this BattleVoiceControlComponent self)
		{
			self.GlobalCooldown = ((VoiceBattleCommon)(((TbVoiceBattleCommon)(((Tables)(CfgManager.tables)).TbVoiceBattleCommon)).Get((100001)))).GlobalCooldown;
			self.MaxQueueSize = ((VoiceBattleCommon)(((TbVoiceBattleCommon)(((Tables)(CfgManager.tables)).TbVoiceBattleCommon)).Get((100001)))).MaxQueueSize;
			self.CharacterVVoiceBattleDataDic = new Dictionary<int, Dictionary<int, List<VVoiceBattleData>>>();
			BattleVoiceControlComponentSystem.AddCharacter((BattleVoiceControlComponent)(self), (90003001), (List<VVoiceBattle>)(((TbVoiceBattle)(((Tables)(CfgManager.tables)).TbVoiceBattle)).DataList));
			BattleVoiceControlComponentSystem.AddCharacter((BattleVoiceControlComponent)(self), (ExprUtility.Multiply((-1239703737), (1359246587))), (List<VVoiceBattle>)(((TbVoiceBattle)(((Tables)(CfgManager.tables)).TbVoiceBattle)).DataList));
			BattleVoiceControlComponentSystem.AddCharacter((BattleVoiceControlComponent)(self), (90004001), (List<VVoiceBattle>)(((QHVoiceBattle)(((Tables)(CfgManager.tables)).QHVoiceBattle)).DataList));
			BattleVoiceControlComponentSystem.AddCharacter((BattleVoiceControlComponent)(self), (90005001), (List<VVoiceBattle>)(((SBVoiceBattle)(((Tables)(CfgManager.tables)).SBVoiceBattle)).DataList));
			BattleVoiceControlComponentSystem.AddCharacter((BattleVoiceControlComponent)(self), (ExprUtility.Multiply((-1466093349), (1665358883))), (List<VVoiceBattle>)(((TDVoiceBattle)(((Tables)(CfgManager.tables)).TDVoiceBattle)).DataList));
		}

		private static void AddCharacter(BattleVoiceControlComponent self, int characterId, List<VVoiceBattle> cfgDataList)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, List<VVoiceBattleData>> dictionary = new Dictionary<int, List<VVoiceBattleData>>();
				self.CharacterVVoiceBattleDataDic[characterId] = dictionary;
				List<VVoiceBattle>.Enumerator enumerator = cfgDataList.GetEnumerator();
				try
				{
					VVoiceBattle current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (!dictionary.ContainsKey(((VVoiceBattle)(current)).TriggerPoint))
								{
									num = 2;
									continue;
								}
								goto IL_007f;
							case 3:
								break;
							case 2:
								dictionary[((VVoiceBattle)(current)).TriggerPoint] = new List<VVoiceBattleData>();
								goto IL_007f;
							case 1:
								{
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								IL_007f:
								num = 3;
								continue;
							}
							break;
						}
						VVoiceBattleData vVoiceBattleData = new VVoiceBattleData();
						vVoiceBattleData.VVoiceBattle = current;
						dictionary[((VVoiceBattle)(current)).TriggerPoint].Add(vVoiceBattleData);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe static void OnBattlePointEvent(this BattleVoiceControlComponent self, Evt_PointEvent args)
		{
			List<VVoiceBattleData> list = default;
			int num2 = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num4 = default;
			Dictionary<int, List<VVoiceBattleData>> dictionary = default;
						goto __obf_state_91_default;
			__obf_state_91_7:
				list[num2].LogicId = args.UnitId;
				BattleVoiceCheckHandlerManager.HandleSound((BattleVoiceControlComponent)(self), (VVoiceBattleData)(list[num2]));
				num2 += 1;
				goto IL_0139;
			__obf_state_91_default:
				BattleVoiceControlComponentSystem.PlayBattleAudio((BattleVoiceControlComponent)(self), (args.EventID));
				if (args.UnitId == 0)
				{
					return;
				}
				goto __obf_state_91_5;
			__obf_state_91_0:
				num3 = result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num4)).ConfigId;
				goto IL_0145;
			__obf_state_91_5:
				{
					num3 = 0;
					Scene scene = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((150995305));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_91_8;
					}
					goto IL_0145;
				}
			__obf_state_91_8:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((args.UnitId), out *(int*)((UIntPtr)(&num4))))
				{
					goto __obf_state_91_0;
				}
				goto IL_0145;
			__obf_state_91_2:
				if (!self.CharacterVVoiceBattleDataDic.ContainsKey(num3))
				{
					return;
				}
				goto __obf_state_91_6;
			__obf_state_91_6:
				dictionary = self.CharacterVVoiceBattleDataDic[num3];
				if (!dictionary.ContainsKey(args.EventID))
				{
					return;
				}
				goto __obf_state_91_3;
			__obf_state_91_3:
				list = dictionary[args.EventID];
				num2 = 0;
				goto IL_0139;
			__obf_state_91_1:
				{
					if (num2 < list.Count)
					{
						goto __obf_state_91_7;
					}
					return;
				}
			IL_0145:
				if (num3 != 0)
				{
					goto __obf_state_91_2;
				}
				return;
			IL_0139:
				goto __obf_state_91_1;


		}

		private static void PlayBattleAudio(this BattleVoiceControlComponent self, int evtID)
		{
			if (evtID == 0)
			{
				return;
			}
			Scene scene2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			CBattlePoint cBattlePoint = default;
			List<EBPTag> list = default;
						goto __obf_state_92_default;
			__obf_state_92_1:
				{
					scene2 = ((Entity)(self)).ClientScene();
					Scene scene3 = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((ExprUtility.Xor((2011018481), (2083105167))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene3));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					goto __obf_state_92_3;
				}
			__obf_state_92_default:
				cBattlePoint = ((TbBattlePoint)(((Tables)(CfgManager.tables)).TbBattlePoint)).GetOrDefault((evtID));
				if (cBattlePoint == null)
				{
					return;
				}
				goto __obf_state_92_2;
			__obf_state_92_2:
				list = ((CBattlePoint)(cBattlePoint)).Tags;
				if (list != null)
				{
					goto __obf_state_92_0;
				}
				return;
			__obf_state_92_0:
				if (list.Count > 0)
				{
					goto __obf_state_92_1;
				}
				return;
			__obf_state_92_3:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = scene2;
					Evt_BattleBGM evt_BattleBGM = new Evt_BattleBGM
					{
						dungeonID = ((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId,
						stageTypeList = list,
						signalState = (SignalStateType)(0)
					};
					TraceRt.ViewEnter((1456850));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_BattleBGM));
					TraceRt.ViewExit();
					return;
				}


		}

		public static void AddVoiceToQueue(this BattleVoiceControlComponent self, VVoiceBattleData newData)
		{
			int num = 7;
			LinkedListNode<VVoiceBattleData> linkedListNode2 = default;
			LinkedListNode<VVoiceBattleData> linkedListNode = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).Count >= self.MaxQueueSize)
					{
						num = 3;
						break;
					}
					goto IL_0032;
				case 2:
					((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).AddLast((LinkedListNode<VVoiceBattleData>)(linkedListNode2));
					return;
				case 8:
					linkedListNode = ((LinkedListNode<VVoiceBattleData>)(linkedListNode)).Next;
					goto IL_011e;
				case 0:
					linkedListNode2 = new LinkedListNode<VVoiceBattleData>(newData);
					num = ((((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).Count == 0) ? 6 : 5);
					break;
				case 6:
					((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).AddFirst((LinkedListNode<VVoiceBattleData>)(linkedListNode2));
					return;
				case 4:
					if (((VVoiceBattle)(((LinkedListNode<VVoiceBattleData>)(linkedListNode)).Value.VVoiceBattle)).Priority >= ((VVoiceBattle)(newData.VVoiceBattle)).Priority)
					{
						num = 8;
						break;
					}
					goto IL_007a;
				case 3:
					((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).RemoveLast();
					goto IL_0032;
				case 5:
					linkedListNode = ((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).First;
					goto IL_011e;
				case 1:
					{
						((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).AddBefore((LinkedListNode<VVoiceBattleData>)(linkedListNode), (LinkedListNode<VVoiceBattleData>)(linkedListNode2));
						return;
					}
					IL_007a:
					num = ((linkedListNode != null) ? 1 : 2);
					break;
					IL_0032:
					num = 0;
					break;
					IL_011e:
					if (linkedListNode != null)
					{
						num = 4;
						break;
					}
					goto IL_007a;
				}
			}
		}

		[EntitySystem]
		private static void Update(this BattleVoiceControlComponent self)
		{
			long num2 = default;
						goto __obf_state_93_default;
			__obf_state_93_0:
				if (((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).Count == 0)
				{
					return;
				}
				goto __obf_state_93_1;
			__obf_state_93_1:
				num2 = TimeHelper.ServerNow();
				if (num2 - self.LastPlayTime < self.GlobalCooldown + self.CurrentVoiceCooldown)
				{
					return;
				}
				goto __obf_state_93_3;
			__obf_state_93_default:
				if (TimeHelper.ServerNow() >= self.QueueLockTime)
				{
					goto __obf_state_93_0;
				}
				return;
			__obf_state_93_3:
				{
					VVoiceBattleData vVoiceBattleData = ((LinkedListNode<VVoiceBattleData>)(((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).First)).Value;
					BattleVoiceControlComponentSystem.PlayVoice((BattleVoiceControlComponent)(self), (VVoiceBattleData)(vVoiceBattleData));
					self.LastPlayTime = num2;
					self.CurrentVoiceCooldown = ((VVoiceBattle)(vVoiceBattleData.VVoiceBattle)).Duration;
					((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).RemoveFirst();
					return;
				}


		}

		private unsafe static void PlayVoice(this BattleVoiceControlComponent self, VVoiceBattleData data)
		{
			Vector3[] array = default;
			VVoiceBattle vVoiceBattle = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
						goto __obf_state_94_default;
			__obf_state_94_6:
				if (data.LogicId != 0)
				{
					goto __obf_state_94_5;
				}
				goto IL_0079;
			__obf_state_94_3:
				array = null;
				if (((VVoiceBattle)(vVoiceBattle)).SoundType == (cfg.VoiceBattle.ESoundType)(1))
				{
					goto __obf_state_94_6;
				}
				goto IL_0079;
			__obf_state_94_5:
				{
					Scene scene = ((Entity)(self)).DomainScene();
					TraceRt.ViewEnter((8641795));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						goto __obf_state_94_2;
					}
					goto IL_0079;
				}
			__obf_state_94_default:
				vVoiceBattle = data.VVoiceBattle;
				if (!string.IsNullOrWhiteSpace(((VVoiceBattle)(vVoiceBattle)).WwiseEventName))
				{
					goto __obf_state_94_3;
				}
				return;
			__obf_state_94_2:
				if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((data.LogicId), out *(int*)((UIntPtr)(&num2))))
				{
					goto __obf_state_94_4;
				}
				goto IL_0079;
			__obf_state_94_4:
				{
					ref BattleWorldUnit reference = ref result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2));
					ref Vector3 reference2 = ref _posInfo[0];
					FP fP = reference.Position.x;
					reference2.x = ((FP*)((nint)(&fP)))->AsFloat();
					ref Vector3 reference3 = ref _posInfo[0];
					fP = reference.Position.y;
					reference3.y = ((FP*)((nint)(&fP)))->AsFloat();
					ref Vector3 reference4 = ref _posInfo[ExprUtility.Multiply((-1691519837), (0))];
					fP = reference.Position.z;
					reference4.z = ((FP*)((nint)(&fP)))->AsFloat();
					array = _posInfo;
					goto IL_0079;
				}
			__obf_state_94_0:
				{
					((VVoiceBattle)(vVoiceBattle)).SoundFollowType;
					_ = 1;
					BattleAudioManager.Play((SoundType)(2), (string)(((VVoiceBattle)(vVoiceBattle)).WwiseEventName), ((ulong)(0)), (((byte)(0))) != 0, (array), (((VVoiceBattle)(vVoiceBattle)).FadeOutTime), (((VVoiceBattle)(vVoiceBattle)).FadeOutCurve), (GameObject)(_followEntity), (string)(null));
					data.CanAddQueTime = ((VVoiceBattle)(data.VVoiceBattle)).TriggerCooling + TimeHelper.ServerNow();
					data.CurProbabilityRevise = ExprUtility.Multiply((-1691519837), (0));
					data.Count = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
			IL_0079:
				goto __obf_state_94_0;


		}

		public static bool CheckQueueUp0Condition(this BattleVoiceControlComponent self, VVoiceBattleData data)
		{
			int num = 8;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (self.CurrentVoiceCooldown > 0)
					{
						goto IL_00be;
					}
					num = 7;
					break;
				case 1:
					num = ((VVoiceBattle)(data.VVoiceBattle)).QueueUp switch
					{
						2 => 3, 
						3 => 2, 
						1 => 6, 
						4 => 4, 
						0 => 0, 
						_ => 9, 
					};
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return BattleVoiceControlComponentSystem.HandleRemoveMode((BattleVoiceControlComponent)(self), (VVoiceBattleData)(data));
				case 4:
					return BattleVoiceControlComponentSystem.HandleInsertMode((BattleVoiceControlComponent)(self), (VVoiceBattleData)(data));
				case 3:
					return BattleVoiceControlComponentSystem.HandleReplaceMode((BattleVoiceControlComponent)(self), (VVoiceBattleData)(data));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				default:
					if (((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).Count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_00be;
				case 7:
					{
						return (byte)(1) != 0;
					}
					IL_00be:
					num = 1;
					break;
				}
			}
		}

		private static bool HandleReplaceMode(BattleVoiceControlComponent self, VVoiceBattleData data)
		{
			int num = 3;
			LinkedListNode<VVoiceBattleData> linkedListNode3 = default;
			LinkedListNode<VVoiceBattleData> linkedListNode5 = default;
			IEnumerable<int> enumerable = default;
			bool flag = default;
			Func<string, int> func2 = default;
			string[] array2 = default;
			LinkedListNode<VVoiceBattleData> linkedListNode2 = default;
			while (true)
			{
				LinkedListNode<VVoiceBattleData> linkedListNode4;
				string[] array;
				Func<string, int> func;
				LinkedListNode<VVoiceBattleData> linkedListNode;
				switch (num)
				{
				case 5:
					linkedListNode3 = linkedListNode5;
					goto IL_00ec;
				case 4:
					linkedListNode4 = ((LinkedListNode<VVoiceBattleData>)(linkedListNode3)).Next;
					if (((IEnumerable<int>)(enumerable)).Contains((((VVoiceBattle)(((LinkedListNode<VVoiceBattleData>)(linkedListNode3)).Value.VVoiceBattle)).NodeID)))
					{
						linkedListNode5 = linkedListNode4;
						num = 7;
						break;
					}
					goto IL_01aa;
				default:
					flag = (byte)(0) != 0;
					linkedListNode3 = ((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).First;
					array = ((VVoiceBattle)(data.VVoiceBattle)).QueueRevise.Split(",", (StringSplitOptions)(1));
					func = <>c.<>9__13_0;
					if (func == null)
					{
						func2 = func;
						array2 = array;
						num = 1;
						break;
					}
					goto IL_0174;
				case 6:
					enumerable = ((IEnumerable<string>)(array2)).Select((Func<string, int>)(func2));
					goto IL_00ec;
				case 7:
					linkedListNode = linkedListNode5;
					if (!flag)
					{
						linkedListNode2 = linkedListNode;
						num = 0;
						break;
					}
					goto IL_019d;
				case 1:
					array = array2;
					func = (<>c.<>9__13_0 = (string p) => int.Parse(p));
					goto IL_0174;
				case 8:
					linkedListNode4 = linkedListNode2;
					((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).Remove((LinkedListNode<VVoiceBattleData>)(linkedListNode3));
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_01aa;
				case 0:
					linkedListNode = linkedListNode2;
					((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).AddAfter((LinkedListNode<VVoiceBattleData>)(linkedListNode3), (VVoiceBattleData)(data));
					goto IL_019d;
				case 2:
					{
						return (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_01aa:
					linkedListNode5 = linkedListNode4;
					num = 5;
					break;
					IL_019d:
					linkedListNode2 = linkedListNode;
					num = 8;
					break;
					IL_0174:
					func2 = func;
					array2 = array;
					num = 6;
					break;
					IL_00ec:
					num = ((linkedListNode3 == null) ? 2 : 4);
					break;
				}
			}
		}

		private static bool HandleRemoveMode(BattleVoiceControlComponent self, VVoiceBattleData data)
		{
			((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).Clear();
			((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).AddFirst((VVoiceBattleData)(data));
			int.TryParse(((VVoiceBattle)(data.VVoiceBattle)).QueueRevise, out var result);
			self.QueueLockTime = TimeHelper.ServerNow() + result;
			return (byte)(0) != 0;
		}

		private static bool HandleInsertMode(BattleVoiceControlComponent self, VVoiceBattleData data)
		{
			int num = 2;
			LinkedListNode<VVoiceBattleData> linkedListNode = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((VVoiceBattle)(((LinkedListNode<VVoiceBattleData>)(linkedListNode)).Value.VVoiceBattle)).NodeID != result) ? 1 : 4);
					break;
				case 4:
					((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).AddAfter((LinkedListNode<VVoiceBattleData>)(linkedListNode), (VVoiceBattleData)(data));
					return (byte)(0) != 0;
				case 1:
					linkedListNode = ((LinkedListNode<VVoiceBattleData>)(linkedListNode)).Next;
					goto IL_00cd;
				default:
					linkedListNode = ((LinkedList<VVoiceBattleData>)(self.VoiceQueue)).First;
					int.TryParse(((VVoiceBattle)(data.VVoiceBattle)).QueueRevise, out result);
					goto IL_00cd;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_00cd:
					num = ((linkedListNode == null) ? 0 : 3);
					break;
				}
			}
		}
	}
}
