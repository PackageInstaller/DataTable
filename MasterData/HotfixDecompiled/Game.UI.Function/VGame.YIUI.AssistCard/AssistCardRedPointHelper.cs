namespace VGame.YIUI.AssistCard
{
	public static class AssistCardRedPointHelper
	{
		private static HashSet<int> _sessionNewCardIds;

		private static int _sessionSceneHash;

		private static HashSet<int> _starUpMaterialIds;

		private static RedPointComponent Comp
		{
			get
			{
				int num = 0;
				Scene scene = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 2:
						return ((Entity)(scene)).RedPointComp();
					}
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 2;
					}
				}
			}
		}

		private static void EnsureSession()
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			Scene clientScene = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 2:
					num2 = num3;
					if (num2 != _sessionSceneHash)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0078;
				case 1:
					num4 = clientScene.GetHashCode();
					goto IL_0078;
				default:
					clientScene = YIUIComponent.ClientScene;
					num = ((clientScene == null) ? 0 : 1);
					break;
				case 3:
					{
						_sessionSceneHash = num2;
						_sessionNewCardIds = null;
						return;
					}
					IL_0078:
					num3 = num4;
					num = 2;
					break;
				}
			}
		}

		public static void CaptureNewCardsBeforePull()
		{
			int num = 0;
			HashSet<int> hashSet = default;
			object obj = default;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					hashSet = (HashSet<int>)obj;
					if (hashSet == null)
					{
						return;
					}
					num = 3;
					break;
				case 5:
					obj2 = null;
					goto IL_00b5;
				case 1:
					obj2 = ((RedPointComponent)(redPointComponent)).GetSysList((55));
					goto IL_00b5;
				default:
				{
					AssistCardRedPointHelper.EnsureSession();
					RedPointComponent redPointComponent2 = AssistCardRedPointHelper.Comp;
					if (redPointComponent2 == null)
					{
						redPointComponent = redPointComponent2;
						num = 5;
					}
					else
					{
						redPointComponent = redPointComponent2;
						num = 1;
					}
					break;
				}
				case 3:
					if (((HashSet<int>)(hashSet)).Count == 0)
					{
						return;
					}
					if (_sessionNewCardIds == null)
					{
						_sessionNewCardIds = new HashSet<int>();
					}
					num = 2;
					break;
				case 2:
					{
						((HashSet<int>)(_sessionNewCardIds)).UnionWith((IEnumerable<int>)(hashSet));
						return;
					}
					IL_00b5:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}

		public static bool IsCardNew(int cardId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((HashSet<int>)(_sessionNewCardIds)).Contains((cardId));
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					AssistCardRedPointHelper.EnsureSession();
					num = ((_sessionNewCardIds == null) ? 0 : 3);
					break;
				default:
					num = ((cardId > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public static bool IsStarUpRed(int cardId)
		{
			int num = 2;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((RedPointComponent)(redPointComponent)).HasSys((54), (cardId));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				redPointComponent = AssistCardRedPointHelper.Comp;
				num = ((cardId <= 0 || redPointComponent == null) ? 0 : 1);
			}
		}

		public static void DismissCardNew(int cardId)
		{
			int num = 0;
			HashSet<int> hashSet = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (cardId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					return;
				case 2:
				{
					AssistCardRedPointHelper.EnsureSession();
					HashSet<int> sessionNewCardIds = _sessionNewCardIds;
					if (sessionNewCardIds == null)
					{
						hashSet = sessionNewCardIds;
						num = 1;
					}
					else
					{
						hashSet = sessionNewCardIds;
						num = 3;
					}
					break;
				}
				case 3:
					((HashSet<int>)(hashSet)).Remove((cardId));
					return;
				}
			}
		}

		public static void ConsumeServerNewMarks()
		{
			int num = 0;
			Scene scene = default;
			NetworkComponent networkComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = ((Entity)(scene)).GetComponent<NetworkComponent>();
					goto IL_0069;
				case 3:
					obj2 = null;
					goto IL_0069;
				case 1:
					networkComponent = (NetworkComponent)obj;
					if (networkComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					{
						AssistCardRedPointHelper.CaptureNewCardsBeforePull();
						ZoneAssistCardInfoReq zoneAssistCardInfoReq = new ZoneAssistCardInfoReq();
						((ZoneAssistCardInfoReq)(zoneAssistCardInfoReq)).Source = (1);
						ZoneAssistCardInfoReq zoneAssistCardInfoReq2 = zoneAssistCardInfoReq;
						((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(zoneAssistCardInfoReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).Coroutine();
						return;
					}
					IL_0069:
					obj = obj2;
					num = 1;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 3;
				}
				else
				{
					scene = clientScene;
					num = 4;
				}
			}
		}

		private static HashSet<int> GetStarUpMaterialIds()
		{
			if (_starUpMaterialIds != null)
			{
				return _starUpMaterialIds;
			}
			int num = 0;
			List<CAssistConf> list = default;
			CAssistConf current = default;
			CAssistStarCfg current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					_starUpMaterialIds = new HashSet<int>();
					list = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).DataList;
					if (list == null)
					{
						return _starUpMaterialIds;
					}
					break;
				case 1:
				{
					List<CAssistConf>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (((CAssistConf)(current)).AssistStarList != null)
										{
											goto IL_00b8;
										}
										break;
									case 1:
									{
										List<CAssistStarCfg>.Enumerator enumerator2 = ((CAssistConf)(current)).AssistStarList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_014a:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (((CAssistStarCfg)(current2)).ItemId > 0)
														{
															num = 2;
															continue;
														}
														break;
													case 2:
														((HashSet<int>)(_starUpMaterialIds)).Add((((CAssistStarCfg)(current2)).ItemId));
														break;
													case 0:
														if (enumerator2.MoveNext())
														{
															num = 3;
															continue;
														}
														goto end_IL_00db;
													default:
														current2 = enumerator2.Current;
														if (current2 != null)
														{
															num = 1;
															continue;
														}
														break;
													}
													goto IL_014a;
													continue;
													end_IL_00db:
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
										break;
									}
									}
									break;
									IL_00b8:
									num = 1;
								}
								continue;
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
					return _starUpMaterialIds;
				}
				}
				num = 1;
			}
		}

		public unsafe static bool ContainsStarUpMaterial(HashSet<int> itemIds)
		{
			int num;
			if (itemIds != null)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_0009;
			IL_0009:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
				{
					HashSet<int> hashSet = AssistCardRedPointHelper.GetStarUpMaterialIds();
					HashSet<int>.Enumerator enumerator = itemIds.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ac:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								case 1:
									if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_007d;
									}
									num = 0;
									continue;
								}
								int num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
								if (((HashSet<int>)(hashSet)).Contains((num2)))
								{
									num = 2;
									continue;
								}
								goto IL_00ac;
								continue;
								end_IL_007d:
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
				if (((HashSet<int>)(itemIds)).Count != 0)
				{
					num = 0;
					continue;
				}
				break;
			}
			goto IL_004a;
		}

		public unsafe static void RefreshRedPoint()
		{
			int num = 2;
			HashSet<int> hashSet = default;
			BackpackComponent backpackComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					hashSet = AssistCardRedPointHelper.GetStarUpMaterialIds();
					backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
					if (backpackComponent != null)
					{
						num = 1;
						break;
					}
					goto IL_0020;
				case 3:
					RedDotHelper.SetCount((ERedDot)(ExprUtility.Add((1343776737), (-1343776723))), (0));
					return;
				case 1:
					if (((BackpackComponent)(backpackComponent)).GetBagItems() != null)
					{
						num = 0;
						break;
					}
					goto IL_0020;
				case 0:
					{
						HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
						try
						{
							while (true)
							{
								IL_010d:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_00ad;
										}
										num = 1;
										continue;
									case 0:
										RedDotHelper.SetCount((ERedDot)(14), (1));
										return;
									}
									int num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
									if (((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((num2)) > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 0;
										continue;
									}
									goto IL_010d;
									continue;
									end_IL_00ad:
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
						}
						RedDotHelper.SetCount((ERedDot)(ExprUtility.Add((1343776737), (-1343776723))), (0));
						return;
					}
					IL_0020:
					num = 3;
					break;
				}
			}
		}

		public static void RefreshRedPointPrecise(List<Item_AssistCardData> allCardDatas)
		{
			int num;
			if (allCardDatas != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					RedDotHelper.SetCount((ERedDot)(14), (0));
					return;
				case 1:
				{
					List<Item_AssistCardData>.Enumerator enumerator = allCardDatas.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00f3:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									RedDotHelper.SetCount((ERedDot)(ExprUtility.Add((1343776737), (-1343776723))), (1));
									return;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0076;
									}
									num = 0;
									continue;
								}
								Item_AssistCardData current = enumerator.Current;
								if (AssistCardRedPointHelper.CanStarUp((current.id), (current.star), ((current.isHave ? ((byte)1) : ((byte)0))) != 0))
								{
									num = 1;
									continue;
								}
								goto IL_00f3;
								continue;
								end_IL_0076:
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
					}
					RedDotHelper.SetCount((ERedDot)(ExprUtility.Add((1343776737), (-1343776723))), (0));
					return;
				}
				}
				if (allCardDatas.Count != 0)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_001c;
		}

		public static bool CanStarUp(int cardId, int currentStar, bool isHave)
		{
			int num = ((!isHave) ? 0 : 4);
			CAssistConf cAssistConf = default;
			CAssistStarCfg current = default;
			BackpackComponent backpackComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((CAssistConf)(cAssistConf)).AssistStarList == null)
					{
						goto IL_0026;
					}
					num = 1;
					break;
				case 4:
					cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((cardId));
					if (cAssistConf != null)
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					{
						int num2 = ExprUtility.Add((currentStar), (1));
						CAssistStarCfg cAssistStarCfg = null;
						List<CAssistStarCfg>.Enumerator enumerator = ((CAssistConf)(cAssistConf)).AssistStarList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_012d:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										cAssistStarCfg = current;
										goto end_IL_00de;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00de;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (((CAssistStarCfg)(current)).Star == num2)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_012d;
									continue;
									end_IL_00de:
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
						num = ((cAssistStarCfg != null) ? 2 : 0);
						while (true)
						{
							switch (num)
							{
							case 3:
								return (byte)(0) != 0;
							default:
								return (byte)(0) != 0;
							case 2:
								backpackComponent = ((Entity)(YIUIComponent.ClientScene)).BackpackComp();
								num = ((backpackComponent != null) ? 1 : 3);
								break;
							case 1:
								return ((((BackpackComponent)(backpackComponent)).GetBagItemCountByItemID((((CAssistStarCfg)(cAssistStarCfg)).ItemId)) < ((CAssistStarCfg)(cAssistStarCfg)).Count) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							}
						}
					}
					IL_0026:
					num = 3;
					break;
				}
			}
		}
	}
}
