namespace VGame.UniScript.Impl
{
	public class AT_EffectEventHandler : ASimpleTaskHandler<AT_EffectEvent>
	{
		protected override void OnExecute(AT_EffectEvent task)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
					goto IL_006c;
				case 2:
					num = ((!task.delEffect) ? 7 : 3);
					break;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (task.checkUnit)
					{
						num = 5;
						break;
					}
					goto IL_006c;
				case 4:
					Log.Error((string)("AT_EffectEventHandler: task.effectKey is empty"));
					return;
				default:
					num = (string.IsNullOrEmpty(task.effectKey) ? 4 : 2);
					break;
				case 6:
					AT_EffectEventHandler.StopGhostEffect((AT_EffectEvent)(task));
					return;
				case 1:
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).RemoveEffectByKey((string)(task.effectKey), (num2), ((task.checkUnit ? ((byte)1) : ((byte)0))) != 0);
					if (!task.stopGhost)
					{
						return;
					}
					num = 6;
					break;
				case 7:
					{
						AT_EffectEventHandler.EachEffect((string)(task.effectKey), (string)(task.eventName));
						return;
					}
					IL_006c:
					num = 1;
					break;
				}
			}
		}

		private unsafe static void EachEffect(string key, string eventName)
		{
			int num = 1;
			HashSet<FxInfo> hashSet = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).TryGetEffectsByKey((string)(key), out *(HashSet<FxInfo>*)((UIntPtr)(&hashSet))))
					{
						return;
					}
					break;
				case 0:
				{
					HashSet<FxInfo>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							AT_EffectEventHandler.ApplyEffectEvent((FxInfo)(((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->Current), (string)(eventName));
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
				num = 0;
			}
		}

		private static void ApplyEffectEvent(FxInfo fx, string eventName)
		{
			int num = 3;
			List<Animator> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Animator)(list[num2])).SetTrigger((string)(eventName));
					num2 += 1;
					goto IL_0058;
				case 2:
					if (num2 < list.Count)
					{
						num = 5;
						break;
					}
					return;
				case 0:
					num = ((((IEffectController)(fx.controller)).AnimatorList.Count == 0) ? 1 : 4);
					break;
				default:
					if ((UnityEngine.Object)(fx.go) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 4:
					list = ((IEffectController)(fx.controller)).AnimatorList;
					num2 = 0;
					goto IL_0058;
				case 1:
					{
						Log.Error((string)(ZString.Format((string)("找不到特效[{0}]的Animator"), (GameObject)(fx.go))));
						return;
					}
					IL_0058:
					num = 2;
					break;
				}
			}
		}

		private static void StopGhostEffect(AT_EffectEvent task)
		{
			int num = 6;
			UnitView unitView2 = default;
			GameObjectComponent gameObjectComponent2 = default;
			GhostEffectController ghostEffectController = default;
			GameObject gameObject = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					obj2 = null;
					goto IL_0123;
				case 4:
					obj2 = null;
					goto IL_0123;
				default:
				{
					UnitView unitView = BattleViewActor.ViewOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 5;
					}
					else
					{
						unitView2 = unitView;
						num = 7;
					}
					break;
				}
				case 0:
					obj2 = ((GameObjectComponent)(gameObjectComponent2)).GameObject;
					goto IL_0123;
				case 7:
				{
					GameObjectComponent gameObjectComponent = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent == null)
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 4;
					}
					else
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 0;
					}
					break;
				}
				case 1:
					AT_EffectEventHandler.StopGhostTimeline((string)(task.effectKey));
					ghostEffectController = ((GameObject)(gameObject)).GetComponentInChildren<GhostEffectController>();
					if ((UnityEngine.Object)(ghostEffectController) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 2:
					((GhostEffectController)(ghostEffectController)).StopGhost();
					return;
				case 3:
					{
						gameObject = (GameObject)obj;
						if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 1;
						break;
					}
					IL_0123:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private unsafe static void StopGhostTimeline(string key)
		{
			int num = 1;
			HashSet<FxInfo> hashSet = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).TryGetEffectsByKey((string)(key), out *(HashSet<FxInfo>*)((UIntPtr)(&hashSet))))
					{
						return;
					}
					break;
				case 0:
				{
					HashSet<FxInfo>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							AT_EffectEventHandler.StopDirector((FxInfo)(((HashSet<FxInfo>.Enumerator*)((nint)(&enumerator)))->Current));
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
				num = 0;
			}
		}

		private static void StopDirector(FxInfo fx)
		{
			PlayableDirector playableDirector = default;
						goto __obf_state_19_default;
			__obf_state_19_1:
				((PlayableDirector)(playableDirector)).Stop();
				return;
			__obf_state_19_default:
				if ((UnityEngine.Object)(fx.go) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_19_2;
			__obf_state_19_2:
				playableDirector = ((GameObject)(fx.go)).GetComponent<PlayableDirector>();
				if ((UnityEngine.Object)(playableDirector) != (UnityEngine.Object)(null))
				{
					goto __obf_state_19_1;
				}
				return;


		}
	}
}
