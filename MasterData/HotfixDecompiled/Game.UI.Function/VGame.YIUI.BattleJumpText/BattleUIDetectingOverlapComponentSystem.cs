namespace VGame.YIUI.BattleJumpText
{
	[FriendOf(typeof(BattleUIDetectingOverlapComponent))]
	public static class BattleUIDetectingOverlapComponentSystem
	{
		[EntitySystem]
		public class VGame_YIUI_BattleUIDetectingOverlapComponent_AwakeSystem : AwakeSystem<BattleUIDetectingOverlapComponent>
		{
			protected override void Awake(BattleUIDetectingOverlapComponent self)
			{
				BattleUIDetectingOverlapComponentSystem.Awake((BattleUIDetectingOverlapComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_YIUI_BattleUIDetectingOverlapComponent_DestroySystem : DestroySystem<BattleUIDetectingOverlapComponent>
		{
			protected override void Destroy(BattleUIDetectingOverlapComponent self)
			{
				BattleUIDetectingOverlapComponentSystem.Destroy((BattleUIDetectingOverlapComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this BattleUIDetectingOverlapComponent self)
		{
			Vector2 vector = ((UICameraMgr)(UICameraMgr.Instance)).GetCanvasSize();
			self.quadTree = new QuadTreeNode(0, new DetectingOverlapRect(1913848805, 1913848805, vector.x, vector.y));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_AddDetectingOverlap>)(new Action<Evt_AddDetectingOverlap>(self.OnEvt_AddDetectingOverlap)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_RemoveDetectingOverlap>)(new Action<Evt_RemoveDetectingOverlap>(self.OnEvt_RemoveDetectingOverlap)), (((byte)(0))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this BattleUIDetectingOverlapComponent self)
		{
			int num = 5;
			EventDispatcherComponent eventDispatcherComponent3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 3;
					break;
				case 4:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent3)).UnRegister((Action<Evt_AddDetectingOverlap>)(new Action<Evt_AddDetectingOverlap>(self.OnEvt_AddDetectingOverlap)));
					goto case 0;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent4 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent4;
						num = 1;
					}
					break;
				}
				default:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent3 = eventDispatcherComponent2;
						num = 2;
					}
					break;
				}
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegister((Action<Evt_RemoveDetectingOverlap>)(new Action<Evt_RemoveDetectingOverlap>(self.OnEvt_RemoveDetectingOverlap)));
					return;
				}
			}
		}

		public static void OnEvt_AddDetectingOverlap(this BattleUIDetectingOverlapComponent self, Evt_AddDetectingOverlap evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.HashRectDic.ContainsKey(evt.Hash))
					{
						return;
					}
					break;
				case 1:
				{
					DetectingOverlapRect detectingOverlapRect = new DetectingOverlapRect((evt.position) - ((evt.Size) / (-1492999995)), evt.Size);
					self.HashRectDic[evt.Hash] = detectingOverlapRect;
					BattleUIDetectingOverlapComponentSystem.AddToQuadTree((BattleUIDetectingOverlapComponent)(self), (detectingOverlapRect));
					return;
				}
				}
				num = 1;
			}
		}

		public static void OnEvt_RemoveDetectingOverlap(this BattleUIDetectingOverlapComponent self, Evt_RemoveDetectingOverlap evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.HashRectDic.ContainsKey(evt.Hash))
					{
						return;
					}
					break;
				case 1:
				{
					DetectingOverlapRect detectingOverlapRect = self.HashRectDic[evt.Hash];
					BattleUIDetectingOverlapComponentSystem.RemoveToQuadTree((BattleUIDetectingOverlapComponent)(self), (detectingOverlapRect));
					return;
				}
				}
				num = 1;
			}
		}

		public static Vector2 DetectingOverlap(this BattleUIDetectingOverlapComponent self, Vector2 position, Vector2 size)
		{
			return BattleUIDetectingOverlapComponentSystem.CheckOverlap((BattleUIDetectingOverlapComponent)(self), (position), (size));
		}

		private unsafe static void AddToQuadTree(this BattleUIDetectingOverlapComponent self, DetectingOverlapRect rect)
		{
			((QuadTreeNode)(self.quadTree)).Insert(in *(DetectingOverlapRect*)((UIntPtr)(&rect)));
		}

		private unsafe static void RemoveToQuadTree(this BattleUIDetectingOverlapComponent self, DetectingOverlapRect rect)
		{
			((QuadTreeNode)(self.quadTree)).Remove(in *(DetectingOverlapRect*)((UIntPtr)(&rect)));
		}

		private unsafe static Vector2 CheckOverlap(this BattleUIDetectingOverlapComponent self, Vector2 position, Vector2 size)
		{
			int num = 0;
			List<DetectingOverlapRect> potentialOverlaps = default;
			float num2 = default;
			float num3 = default;
			int num4 = default;
			Vector2 vector = default;
			DetectingOverlapRect detectingOverlapRect2 = default;
			while (true)
			{
				DetectingOverlapRect detectingOverlapRect;
				switch (num)
				{
				default:
					detectingOverlapRect = new DetectingOverlapRect((position) - ((size) / (-1492999995)), size);
					self.potentialOverlaps.Clear();
					potentialOverlaps = self.potentialOverlaps;
					((QuadTreeNode)(self.quadTree)).Retrieve((List<DetectingOverlapRect>)(potentialOverlaps), in *(DetectingOverlapRect*)((UIntPtr)(&detectingOverlapRect)));
					if (BattleUIDetectingOverlapComponentSystem.IsOverlapping((BattleUIDetectingOverlapComponent)(self), (List<DetectingOverlapRect>)(potentialOverlaps), (detectingOverlapRect)))
					{
						num = 2;
						break;
					}
					return position;
				case 2:
					num2 = self.stepMultiplier * size.x;
					num3 = ExprUtility.Multiply((self.stepMultiplier), (size.y));
					num4 = 0;
					goto IL_0215;
				case 1:
					{
						List<Vector2> list = BattleUIDetectingOverlapComponentSystem.GetRandomDirections((BattleUIDetectingOverlapComponent)(self));
						bool flag = (byte)(0) != 0;
						List<Vector2>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0118:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00f8;
									case 2:
										position = vector;
										detectingOverlapRect = detectingOverlapRect2;
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto end_IL_00f8;
									}
									Vector2 current = enumerator.Current;
									vector = BattleUIDetectingOverlapComponentSystem.GetAdjustedPosition((position), (current), (num2), (num3));
									detectingOverlapRect2 = new DetectingOverlapRect((vector) - ((size) / (-1492999995)), size);
									potentialOverlaps.Clear();
									((QuadTreeNode)(self.quadTree)).Retrieve((List<DetectingOverlapRect>)(potentialOverlaps), in *(DetectingOverlapRect*)((UIntPtr)(&detectingOverlapRect2)));
									if (!BattleUIDetectingOverlapComponentSystem.IsOverlapping((BattleUIDetectingOverlapComponent)(self), (List<DetectingOverlapRect>)(potentialOverlaps), (detectingOverlapRect2)))
									{
										num = 2;
										continue;
									}
									goto IL_0118;
									continue;
									end_IL_00f8:
									break;
								}
								break;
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
						if (!flag)
						{
							num = 2;
							goto IL_0200;
						}
						goto IL_0282;
					}
					IL_0282:
					num = 0;
					goto IL_0200;
					IL_0215:
					num = 1;
					goto IL_0200;
					IL_0200:
					switch (num)
					{
					case 1:
						goto IL_026d;
					case 0:
						goto IL_028e;
					}
					num2 = Mathf.Min((ExprUtility.Multiply((num2), (self.stepMultiplier))), (self.maxMoveStep));
					num3 = Mathf.Min((ExprUtility.Multiply((num3), (self.stepMultiplier))), (self.maxMoveStep));
					goto IL_0282;
					IL_028e:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0215;
					IL_026d:
					if (num4 < self.maxAttempts)
					{
						num = 1;
						break;
					}
					return position;
				}
			}
		}

		private static Vector2 GetAdjustedPosition(Vector2 position, Vector2 direction, float stepX, float stepY)
		{
			return (position) + (new Vector2(direction.x * stepX, ExprUtility.Multiply((direction.y), (stepY))));
		}

		private static List<Vector2> GetRandomDirections(this BattleUIDetectingOverlapComponent self)
		{
			int num2 = default;
			List<Vector2> directions = default;
						goto __obf_state_1027_default;
			__obf_state_1027_0:
				{
					int index = UnityEngine.Random.Range((0), (num2 + (1)));
					Vector2 value = directions[num2];
					directions[num2] = directions[index];
					directions[index] = value;
					num2 -= 1;
					goto IL_009b;
				}
			__obf_state_1027_default:
				directions = self.directions;
				num2 = directions.Count - (1);
				goto IL_009b;
			__obf_state_1027_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1027_0;
					}
					return directions;
				}
			IL_009b:
				goto __obf_state_1027_1;


		}

		private unsafe static bool IsOverlapping(this BattleUIDetectingOverlapComponent self, List<DetectingOverlapRect> potentialOverlaps, DetectingOverlapRect newRect)
		{
			switch (0)
			{
			default:
			{
				List<DetectingOverlapRect>.Enumerator enumerator = potentialOverlaps.GetEnumerator();
				try
				{
					while (true)
					{
						IL_006b:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(1) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0029;
							}
							DetectingOverlapRect current = enumerator.Current;
							if (((DetectingOverlapRect*)((nint)(&newRect)))->Overlaps(in *(DetectingOverlapRect*)((UIntPtr)(&current))))
							{
								num = 0;
								continue;
							}
							goto IL_006b;
							continue;
							end_IL_0029:
							break;
						}
						break;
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}
	}
}
