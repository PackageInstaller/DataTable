namespace VGame.FunctionView
{
	[FriendOf(typeof(VirtualSkeletonPointComponent))]
	public static class VirtualSkeletonPointComponentSystem
	{
		[EntitySystem]
		public class VGame_ModelView_VirtualSkeletonPointComponent_AwakeSystem : AwakeSystem<VirtualSkeletonPointComponent>
		{
			protected override void Awake(VirtualSkeletonPointComponent self)
			{
				VirtualSkeletonPointComponentSystem.Awake((VirtualSkeletonPointComponent)(self));
			}
		}

		[EntitySystem]
		private unsafe static void Awake(this VirtualSkeletonPointComponent self)
		{
			switch (0)
			{
			default:
			{
				GameObject gameObject = ((GameObjectComponent)(((Entity)(((Entity)(self)).Parent)).GetComponent<GameObjectComponent>())).GameObject;
				Dictionary<string, Transform> dictionary = default;
				VGame.Core.Pool.PooledObject<Dictionary<string, Transform>> pooledObject = VGame.Core.Pool.DictionaryPool<string, Transform>.Get(out *(Dictionary<string, Transform>*)((UIntPtr)(&dictionary)));
				try
				{
					int num = 2;
					Transform[] array = default;
					int num2 = default;
					CCharacterAtkVP current = default;
					Transform value = default;
					CCharacterHurtVP current2 = default;
					Transform value2 = default;
					CCharacterEffectVP current3 = default;
					Transform value3 = default;
					while (true)
					{
						switch (num)
						{
						default:
							array = ((GameObject)(gameObject)).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
							num2 = 0;
							goto IL_006a;
						case 1:
							num = ((num2 < array.Length) ? 0 : 3);
							break;
						case 0:
						{
							Transform transform = array[num2];
							dictionary[((UnityEngine.Object)(transform)).name] = transform;
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_006a;
						}
						case 3:
							{
								List<CCharacterAtkVP>.Enumerator enumerator = ((TbCharacterAtkVP)(((Tables)(CfgManager.tables)).TbCharacterAtkVP)).DataList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0196:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 2:
												self.AtkVirtualPoints[((CCharacterAtkVP)(current)).Id] = value;
												break;
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0126;
												}
												num = 0;
												continue;
											default:
												current = enumerator.Current;
												if (dictionary.TryGetValue(((CCharacterAtkVP)(current)).Name, out value))
												{
													num = 2;
													continue;
												}
												break;
											}
											goto IL_0196;
											continue;
											end_IL_0126:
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
								switch (0)
								{
								default:
								{
									List<CCharacterHurtVP>.Enumerator enumerator2 = ((TbCharacterHurtVP)(((Tables)(CfgManager.tables)).TbCharacterHurtVP)).DataList.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0270:
											num = 1;
											while (true)
											{
												switch (num)
												{
												default:
													current2 = enumerator2.Current;
													dictionary.TryGetValue(((CCharacterHurtVP)(current2)).Name, out value2);
													if ((UnityEngine.Object)(value2))
													{
														num = 0;
														continue;
													}
													break;
												case 1:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0217;
													}
													num = 2;
													continue;
												case 0:
													self.HurtVirtualPoints[((CCharacterHurtVP)(current2)).Id] = value2;
													break;
												}
												goto IL_0270;
												continue;
												end_IL_0217:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									default:
									{
										List<CCharacterEffectVP>.Enumerator enumerator3 = ((TbCharacterEffectVP)(((Tables)(CfgManager.tables)).TbCharacterEffectVP)).DataList.GetEnumerator();
										try
										{
											while (true)
											{
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														current3 = enumerator3.Current;
														dictionary.TryGetValue(((CCharacterEffectVP)(current3)).Name, out value3);
														if ((UnityEngine.Object)(value3))
														{
															num = 0;
															continue;
														}
														break;
													case 0:
														((VirtualSkeletonPointComponent)(self)).EffectVirtualPoints[((CCharacterEffectVP)(current3)).Id] = value3;
														((VirtualSkeletonPointComponent)(self)).EffectVirtualPointsByName[((CCharacterEffectVP)(current3)).Name] = value3;
														break;
													case 1:
														if (enumerator3.MoveNext())
														{
															num = 2;
															continue;
														}
														return;
													}
													break;
												}
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
									}
									}
								}
								}
							}
							IL_006a:
							num = 1;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public static Transform GetHurtPointByID(this VirtualSkeletonPointComponent self, int pointID)
		{
			switch (0)
			{
			default:
			{
				if (!self.HurtVirtualPoints.TryGetValue(pointID, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static Transform GetEffectPointByID(this VirtualSkeletonPointComponent self, int pointID)
		{
			switch (0)
			{
			default:
			{
				if (!((VirtualSkeletonPointComponent)(self)).EffectVirtualPoints.TryGetValue(pointID, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static Transform GetEffectPointByName(this VirtualSkeletonPointComponent self, string name)
		{
			switch (0)
			{
			default:
			{
				if (!((VirtualSkeletonPointComponent)(self)).EffectVirtualPointsByName.TryGetValue(name, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public static Transform GetAtkVirtualPoint(this VirtualSkeletonPointComponent self, int pointID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.AtkVirtualPoints.ContainsKey(pointID))
					{
						return null;
					}
					break;
				case 1:
					return self.AtkVirtualPoints[pointID];
				}
				num = 1;
			}
		}

		public static bool GetAtkVirtualPointPos(this VirtualSkeletonPointComponent self, int pointID, out Vector3 pos)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					pos = Vector3.zero;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (self.AtkVirtualPoints.ContainsKey(pointID) ? 0 : 2);
					break;
				case 0:
				{
					Transform transform = self.AtkVirtualPoints[pointID];
					pos = ((Transform)(transform)).position;
					return (byte)(1) != 0;
				}
				}
			}
		}

		public static bool GetHurtVirtualPointPos(this VirtualSkeletonPointComponent self, int pointID, out Vector3 pos)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!self.HurtVirtualPoints.ContainsKey(pointID)) ? 1 : 2);
					break;
				case 1:
					pos = Vector3.zero;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
				{
					Transform transform = self.HurtVirtualPoints[pointID];
					pos = ((Transform)(transform)).position;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				}
			}
		}
	}
}
