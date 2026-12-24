namespace VGame.UniScript.Impl
{
	public class CLIP_WwiseHitSoundEventHandler : AActionClipHandler<CLIP_WwiseHitSoundEvent>
	{
		private Dictionary<CLIP_WwiseHitSoundEvent, HashSet<ulong>> sndInstances = new Dictionary<CLIP_WwiseHitSoundEvent, HashSet<ulong>>();

		private bool bRegister;

		public unsafe override void OnEnter(CLIP_WwiseHitSoundEvent clip)
		{
			if (clip == null)
			{
				return;
			}
			int num = 7;
			Scene scene2 = default;
			UnitView unitView = default;
			int num2 = default;
			GameObjectComponent gameObjectComponent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			GameObject gameObject = default;
			object obj3 = default;
			object obj2 = default;
			EVTypeWeaponType eVTypeWeaponType = default;
			while (true)
			{
				object obj;
				object obj4;
				switch (num)
				{
				case 5:
					obj = null;
					goto IL_0213;
				case 13:
				{
					Scene scene = BattleViewActor.Scene;
					if (scene == null)
					{
						scene2 = scene;
						num = 2;
					}
					else
					{
						scene2 = scene;
						num = 4;
					}
					break;
				}
				case 0:
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView == null)
					{
						return;
					}
					num = 12;
					break;
				default:
					if (clip.soundId == 0)
					{
						return;
					}
					num = 8;
					break;
				case 3:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 5;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 10;
					}
					break;
				}
				case 9:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PauseBattleView>)(new Action<Evt_PauseBattleView>(OnPause)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ResumeBattleView>)(new Action<Evt_ResumeBattleView>(OnResume)), (((byte)(0))) != 0);
					bRegister = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0171;
				case 2:
					obj4 = null;
					goto IL_023d;
				case 4:
					obj4 = ((Entity)(scene2)).RootDispatcher();
					goto IL_023d;
				case 1:
					gameObject = (GameObject)obj3;
					if (!bRegister)
					{
						num = 13;
						break;
					}
					goto IL_0171;
				case 8:
					num2 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (num2 != 0)
					{
						num = 0;
						break;
					}
					return;
				case 11:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent != null)
					{
						num = 9;
						break;
					}
					goto IL_0171;
				case 12:
					if (!CLIP_WwiseHitSoundEventHandler.TryGetWeaponType((CLIP_WwiseHitSoundEvent)(clip), (UnitView)(unitView), out *(EVTypeWeaponType*)((UIntPtr)(&eVTypeWeaponType))))
					{
						return;
					}
					num = 3;
					break;
				case 10:
					obj = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_0213;
				case 6:
					{
						HashSet<ulong> hashSet = new HashSet<ulong>();
						((VGameAudioManager)(VGameAudioManager.Instance)).PlayVTypeHitSound((clip.soundId), (((UnitView)(unitView)).ConfigId), (EVTypeWeaponType)((int)eVTypeWeaponType), (HashSet<ulong>)(hashSet), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(gameObject));
						sndInstances[clip] = hashSet;
						TraceRt.ViewEnter((ExprUtility.Multiply((-22839535), (663434183))));
						((AActionClipHandler<CLIP_WwiseHitSoundEvent>)(this)).OnEnter((CLIP_WwiseHitSoundEvent)(clip));
						TraceRt.ViewExit();
						return;
					}
					IL_023d:
					obj2 = obj4;
					num = 11;
					break;
					IL_0171:
					num = 6;
					break;
					IL_0213:
					obj3 = obj;
					num = 1;
					break;
				}
			}
		}

		private static bool TryGetWeaponType(CLIP_WwiseHitSoundEvent clip, UnitView view, out EVTypeWeaponType weaponType)
		{
			int num = 0;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					weaponType = ((UnitView)(unitView)).AttackWeaponType;
					num = ((weaponType == EVTypeWeaponType.Null) ? 2 : 1);
					break;
				case 2:
					Log.Error((string)(ZString.Format((string)("受击音效取到的武器类型为空，攻击者漏配武器类型标记 soundId={0} defender={1} attacker={2}"), (clip.soundId), (((UnitView)(view)).LogicId), (((UnitView)(unitView)).LogicId))));
					return (byte)(0) != 0;
				case 4:
					Log.Error((string)(ZString.Format((string)("受击音效取不到攻击者 soundId={0} defender={1} weaponOwnerId={2}"), (clip.soundId), (((UnitView)(view)).LogicId), (((UnitView)(view)).HurtWeaponOwnerId))));
					return (byte)(0) != 0;
				default:
					weaponType = (EVTypeWeaponType)ExprUtility.Multiply((-1691519837), (0));
					unitView = UnitViewRegistry.ViewOf((((UnitView)(view)).HurtWeaponOwnerId));
					num = ((unitView != null) ? 3 : 4);
					break;
				case 1:
					return (byte)(1) != 0;
				}
			}
		}

		public override void OnReverseEnter(CLIP_WwiseHitSoundEvent clip)
		{
		}

		public override void OnExit(CLIP_WwiseHitSoundEvent clip)
		{
			int num;
			if (clip != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0066;
			IL_0066:
			num = 2;
			goto IL_0008;
			IL_0008:
			HashSet<ulong> value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (sndInstances.TryGetValue(clip, out value))
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					CLIP_WwiseHitSoundEventHandler.StopAll((HashSet<ulong>)(value));
					sndInstances.Remove(clip);
					break;
				default:
					if (clip.needStopWhenClipEnd)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					TraceRt.ViewEnter((130357042));
					((AActionClipHandler<CLIP_WwiseHitSoundEvent>)(this)).OnExit((CLIP_WwiseHitSoundEvent)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_0066;
		}

		public override void OnRootDisabled(CLIP_WwiseHitSoundEvent clip)
		{
			int num;
			if (clip != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0025;
			IL_0025:
			num = 3;
			goto IL_0008;
			IL_0008:
			HashSet<ulong> value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					CLIP_WwiseHitSoundEventHandler.StopAll((HashSet<ulong>)(value));
					sndInstances.Remove(clip);
					break;
				case 1:
					if (sndInstances.TryGetValue(clip, out value))
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (clip.needStopWhenTimelineEnd)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					TraceRt.ViewEnter((63937756 ^ 0x7A239FF));
					((AActionClipHandler<CLIP_WwiseHitSoundEvent>)(this)).OnRootDisabled((CLIP_WwiseHitSoundEvent)(clip));
					TraceRt.ViewExit();
					return;
				}
				break;
			}
			goto IL_0025;
		}

		public override void OnRootDestroyed(CLIP_WwiseHitSoundEvent clip)
		{
			if (clip == null)
			{
				return;
			}
			int num = 1;
			HashSet<ulong> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (sndInstances.TryGetValue(clip, out value))
					{
						break;
					}
					return;
				case 0:
					CLIP_WwiseHitSoundEventHandler.StopAll((HashSet<ulong>)(value));
					sndInstances.Remove(clip);
					return;
				}
				num = 0;
			}
		}

		private unsafe static void StopAll(HashSet<ulong> list)
		{
			if (list == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<ulong>.Enumerator enumerator = list.GetEnumerator();
				try
				{
					ulong num2 = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							default:
								num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->Current;
								if (num2 != 0L)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((num2), (((byte)(1))) != 0);
								break;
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
			}
		}

		private unsafe void OnPause(Evt_PauseBattleView args)
		{
			switch (0)
			{
			default:
			{
				Dictionary<CLIP_WwiseHitSoundEvent, HashSet<ulong>>.ValueCollection.Enumerator enumerator = sndInstances.Values.GetEnumerator();
				try
				{
					HashSet<ulong> current = default;
					ulong num2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									goto IL_0066;
								}
								break;
							case 1:
							{
								HashSet<ulong>.Enumerator enumerator2 = current.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00da:
										num = 1;
										while (true)
										{
											switch (num)
											{
											default:
												num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator2)))->Current;
												if (num2 != 0L)
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												((VGameAudioManager)(VGameAudioManager.Instance)).PauseByInstanceID((num2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
												break;
											case 1:
												if (((HashSet<ulong>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
												{
													num = 0;
													continue;
												}
												goto end_IL_007f;
											}
											goto IL_00da;
											continue;
											end_IL_007f:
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
							IL_0066:
							num = 1;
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
			}
		}

		private unsafe void OnResume(Evt_ResumeBattleView args)
		{
			switch (0)
			{
			default:
			{
				Dictionary<CLIP_WwiseHitSoundEvent, HashSet<ulong>>.ValueCollection.Enumerator enumerator = sndInstances.Values.GetEnumerator();
				try
				{
					HashSet<ulong> current = default;
					ulong num2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (!enumerator.MoveNext())
						{
							return;
						}
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									goto IL_005d;
								}
								break;
							case 1:
							{
								HashSet<ulong>.Enumerator enumerator2 = current.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00cf:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!((HashSet<ulong>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
												{
													goto end_IL_007f;
												}
												num = 2;
												continue;
											case 1:
												((VGameAudioManager)(VGameAudioManager.Instance)).ResumeByInstanceID((num2), (((byte)(1))) != 0);
												break;
											default:
												num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator2)))->Current;
												if (num2 != 0L)
												{
													num = 1;
													continue;
												}
												break;
											}
											goto IL_00cf;
											continue;
											end_IL_007f:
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
							IL_005d:
							num = 1;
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
			}
		}
	}
}
