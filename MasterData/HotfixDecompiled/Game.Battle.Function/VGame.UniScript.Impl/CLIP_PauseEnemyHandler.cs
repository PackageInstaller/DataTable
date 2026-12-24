namespace VGame.UniScript.Impl
{
	public class CLIP_PauseEnemyHandler : AActionClipHandler<CLIP_PauseEnemy>
	{
		public override void OnEnter(CLIP_PauseEnemy clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 6;
			goto IL_0008;
			IL_0008:
			Unit unit3 = default;
			int num2 = default;
			CLIP_PauseEnemy cLIP_PauseEnemy = default;
			List<Unit> list3 = default;
			List<Unit> list2 = default;
			List<Unit> list4 = default;
			Unit unit = default;
			Unit current = default;
			while (true)
			{
				CLIP_PauseEnemy cLIP_PauseEnemy2;
				int num3;
				List<Unit> list6;
				List<Unit> list7;
				switch (num)
				{
				case 5:
					if (!((Entity)(unit3)).IsDisposed)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					cLIP_PauseEnemy2 = clip;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_PauseEnemy = cLIP_PauseEnemy2;
						num = 3;
						continue;
					}
					goto IL_0149;
				case 3:
					cLIP_PauseEnemy2 = cLIP_PauseEnemy;
					num3 = TraceRt.WI((num2), (178086145));
					goto IL_0149;
				case 7:
					list6 = ((UnitComponent)(((Entity)(((Entity)(unit3)).CurrentScene())).GetComponent<UnitComponent>())).GetActiveUnits();
					list7 = clip.pauseUnits;
					if (TraceRt.On)
					{
						list3 = list7;
						list2 = list6;
						num = 1;
						continue;
					}
					goto IL_0167;
				case 0:
					cLIP_PauseEnemy.bEnter = (byte)num2 != 0;
					unit3 = ((IActor)(((ActionClip)(clip)).actor)).Parent() as Unit;
					if (unit3 != null)
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					list6 = list2;
					list7 = list3;
					TraceRt.WS((583536926 ^ 0x3D19BC8B));
					goto IL_0167;
				case 4:
					{
						List<Unit> list = list2;
						list3.Clear();
						List<Unit>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									List<Unit> list5;
									Unit unit2;
									switch (num)
									{
									case 0:
										list5 = list4;
										unit2 = unit;
										TraceRt.WS((ExprUtility.Xor((-234540535), (-349442305))));
										goto IL_02af;
									case 5:
										list4.Add(unit);
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 2;
										continue;
									case 3:
										((Unit)(current)).SetBattlePause((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (EPauseFlag)(0));
										list5 = clip.pauseUnits;
										unit2 = current;
										if (TraceRt.On)
										{
											unit = unit2;
											list4 = list5;
											num = 0;
											continue;
										}
										goto IL_02af;
									case 1:
										if (((Unit)(current)).Group != ((Unit)(unit3)).Group)
										{
											num = 3;
											continue;
										}
										break;
									default:
										{
											current = enumerator.Current;
											if (((Unit)(current)).Type != (EEntityType)(4))
											{
												num = 1;
												continue;
											}
											break;
										}
										IL_02af:
										unit = unit2;
										list4 = list5;
										num = 5;
										continue;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0149:
					num2 = num3;
					cLIP_PauseEnemy = cLIP_PauseEnemy2;
					num = 0;
					continue;
					IL_0167:
					list3 = list7;
					list2 = list6;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((156708362));
			goto IL_0033;
		}

		public override void OnExit(CLIP_PauseEnemy clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CLIP_PauseEnemy cLIP_PauseEnemy = default;
			List<Unit> list2 = default;
			while (true)
			{
				CLIP_PauseEnemy cLIP_PauseEnemy2;
				int num3;
				switch (num)
				{
				case 3:
					if (clip.bEnter)
					{
						num = 0;
						continue;
					}
					goto IL_016e;
				case 0:
					cLIP_PauseEnemy2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_PauseEnemy = cLIP_PauseEnemy2;
						num = 4;
						continue;
					}
					goto IL_0099;
				case 4:
					cLIP_PauseEnemy2 = cLIP_PauseEnemy;
					num3 = TraceRt.WI((num2), (439524205));
					goto IL_0099;
				case 2:
					{
						cLIP_PauseEnemy.bEnter = (byte)num2 != 0;
						List<Unit>.Enumerator enumerator = clip.pauseUnits.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00dc:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c1;
										}
										num = 1;
										continue;
									}
									((Unit)(enumerator.Current)).SetBattlePause((((byte)(0))) != 0, (EPauseFlag)(0));
									goto IL_00dc;
									continue;
									end_IL_00c1:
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
						num = 0;
						goto IL_0147;
					}
					IL_0147:
					while (true)
					{
						List<Unit> list;
						switch (num)
						{
						default:
							list = clip.pauseUnits;
							if (TraceRt.On)
							{
								list2 = list;
								num = 1;
								continue;
							}
							goto IL_01aa;
						case 3:
							break;
						case 1:
							list = list2;
							TraceRt.WS((467019122));
							goto IL_01aa;
						case 2:
							{
								((AActionClipHandler<CLIP_PauseEnemy>)(this)).OnExit((CLIP_PauseEnemy)(clip));
								return;
							}
							IL_01aa:
							list2 = list;
							num = 3;
							continue;
						}
						break;
					}
					list2.Clear();
					goto IL_016e;
					IL_016e:
					num = 2;
					goto IL_0147;
					IL_0099:
					num2 = num3;
					cLIP_PauseEnemy = cLIP_PauseEnemy2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((77808686));
			goto IL_0054;
		}

		public override void OnRootDestroyed(CLIP_PauseEnemy clip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 1;
			goto IL_0008;
			IL_0008:
			CLIP_PauseEnemy cLIP_PauseEnemy = default;
			int num2 = default;
			List<Unit> list2 = default;
			while (true)
			{
				CLIP_PauseEnemy cLIP_PauseEnemy2;
				int num3;
				switch (num)
				{
				case 4:
					cLIP_PauseEnemy2 = cLIP_PauseEnemy;
					num3 = TraceRt.WI((num2), (20512365));
					goto IL_009f;
				case 3:
					cLIP_PauseEnemy2 = clip;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						cLIP_PauseEnemy = cLIP_PauseEnemy2;
						num = 4;
						continue;
					}
					goto IL_009f;
				case 1:
					if (clip.bEnter)
					{
						num = 3;
						continue;
					}
					goto IL_017d;
				case 0:
					{
						cLIP_PauseEnemy.bEnter = (byte)num2 != 0;
						List<Unit>.Enumerator enumerator = clip.pauseUnits.GetEnumerator();
						try
						{
							while (true)
							{
								IL_010d:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c7;
										}
										num = 0;
										continue;
									}
									((Unit)(enumerator.Current)).SetBattlePause((((byte)(0))) != 0, (EPauseFlag)(0));
									goto IL_010d;
									continue;
									end_IL_00c7:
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
						num = 2;
						goto IL_014d;
					}
					IL_009f:
					num2 = num3;
					cLIP_PauseEnemy = cLIP_PauseEnemy2;
					num = 0;
					continue;
					IL_017d:
					num = 0;
					goto IL_014d;
					IL_014d:
					while (true)
					{
						List<Unit> list;
						switch (num)
						{
						case 1:
							break;
						default:
							list = clip.pauseUnits;
							if (TraceRt.On)
							{
								list2 = list;
								num = 3;
								continue;
							}
							goto IL_01b0;
						case 3:
							list = list2;
							TraceRt.WS((376583372));
							goto IL_01b0;
						case 0:
							{
								((AActionClipHandler<CLIP_PauseEnemy>)(this)).OnRootDestroyed((CLIP_PauseEnemy)(clip));
								return;
							}
							IL_01b0:
							list2 = list;
							num = 1;
							continue;
						}
						break;
					}
					list2.Clear();
					goto IL_017d;
				}
				break;
			}
			TraceRt.E0((0x61489D78 ^ 2061316135));
			goto IL_003f;
		}
	}
}
