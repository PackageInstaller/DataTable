namespace VGame.FunctionView
{
	public static class DisplayVirtualCameraAnimHelper
	{
		public static Slate.ActorGroup GetTargetGroup(Cutscene cutscene)
		{
			switch (0)
			{
			default:
			{
				List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
				try
				{
					Slate.ActorGroup actorGroup = default;
					while (true)
					{
						IL_0042:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return actorGroup;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 1;
								continue;
							}
							actorGroup = enumerator.Current as Slate.ActorGroup;
							if ((object)actorGroup != null)
							{
								num = 0;
								continue;
							}
							goto IL_0042;
							continue;
							end_IL_002e:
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
				return null;
			}
			}
		}

		public static Slate.ActorActionTrack GetTargetTrack(Slate.ActorGroup targetGroup)
		{
			switch (0)
			{
			default:
			{
				List<CutsceneTrack>.Enumerator enumerator = ((CutsceneGroup)(targetGroup)).tracks.GetEnumerator();
				try
				{
					Slate.ActorActionTrack actorActionTrack = default;
					while (true)
					{
						IL_0074:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0033;
							case 1:
								return actorActionTrack;
							}
							actorActionTrack = enumerator.Current as Slate.ActorActionTrack;
							if ((object)actorActionTrack != null)
							{
								num = 1;
								continue;
							}
							goto IL_0074;
							continue;
							end_IL_0033:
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
				return null;
			}
			}
		}

		public static BasePlayAnimationClip GetInClip(Slate.ActorActionTrack track)
		{
			switch (0)
			{
			default:
			{
				List<Slate.ActionClip>.Enumerator enumerator = ((CutsceneTrack)(track)).clips.GetEnumerator();
				try
				{
					BasePlayAnimationClip basePlayAnimationClip = default;
					while (true)
					{
						IL_0053:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							case 0:
								return basePlayAnimationClip;
							case 3:
								if (basePlayAnimationClip.animationKey == ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).DisplayInAnim)
								{
									num = 0;
									continue;
								}
								break;
							default:
								basePlayAnimationClip = enumerator.Current as BasePlayAnimationClip;
								if ((object)basePlayAnimationClip != null)
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_0053;
							continue;
							end_IL_0033:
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
				return null;
			}
			}
		}

		public static BasePlayAnimationClip GetIdleClip(Slate.ActorActionTrack track)
		{
			switch (0)
			{
			default:
			{
				List<Slate.ActionClip>.Enumerator enumerator = ((CutsceneTrack)(track)).clips.GetEnumerator();
				try
				{
					BasePlayAnimationClip basePlayAnimationClip = default;
					while (true)
					{
						IL_004b:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0033;
							case 1:
								if (basePlayAnimationClip.animationKey == ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).DisplayIdleAnim)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								return basePlayAnimationClip;
							default:
								basePlayAnimationClip = enumerator.Current as BasePlayAnimationClip;
								if ((object)basePlayAnimationClip != null)
								{
									num = 1;
									continue;
								}
								break;
							}
							goto IL_004b;
							continue;
							end_IL_0033:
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
				return null;
			}
			}
		}

		public static BasePlayAnimationClip GetOutClip(Slate.ActorActionTrack track)
		{
			switch (0)
			{
			default:
			{
				List<Slate.ActionClip>.Enumerator enumerator = ((CutsceneTrack)(track)).clips.GetEnumerator();
				try
				{
					BasePlayAnimationClip basePlayAnimationClip = default;
					while (true)
					{
						IL_007f:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								return basePlayAnimationClip;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 2;
								continue;
							default:
								basePlayAnimationClip = enumerator.Current as BasePlayAnimationClip;
								if ((object)basePlayAnimationClip != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (basePlayAnimationClip.animationKey == ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).DisplayOutAnim)
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_007f;
							continue;
							end_IL_0033:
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
				return null;
			}
			}
		}

		public static bool TryGetIdleOutClips(Cutscene cutscene, out BasePlayAnimationClip idleClip, out BasePlayAnimationClip outClip)
		{
			int num = 5;
			Slate.ActorGroup actorGroup = default;
			Slate.ActorActionTrack actorActionTrack = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				default:
					idleClip = null;
					outClip = null;
					num = ((!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null)) ? 0 : 4);
					break;
				case 2:
					obj2 = DisplayVirtualCameraAnimHelper.GetTargetTrack((Slate.ActorGroup)(actorGroup));
					goto IL_00cc;
				case 0:
					actorGroup = DisplayVirtualCameraAnimHelper.GetTargetGroup((Cutscene)(cutscene));
					if ((UnityEngine.Object)(actorGroup) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					obj2 = null;
					goto IL_00cc;
				case 1:
					actorActionTrack = (Slate.ActorActionTrack)obj;
					num = ((UnityEngine.Object)(actorActionTrack) == (UnityEngine.Object)(null) ? 3 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					{
						idleClip = DisplayVirtualCameraAnimHelper.GetIdleClip((Slate.ActorActionTrack)(actorActionTrack));
						outClip = DisplayVirtualCameraAnimHelper.GetOutClip((Slate.ActorActionTrack)(actorActionTrack));
						return (UnityEngine.Object)(idleClip) != (UnityEngine.Object)(null);
					}
					IL_00cc:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		public unsafe static bool IsPlayingCameraInOut(DisplayContext context)
		{
			int num;
			if (context != null)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_00ec;
			IL_00ec:
			num = 0;
			goto IL_0008;
			IL_0008:
			Cutscene cutscene = default;
			object obj2 = default;
			DisplayCameraContext displayCameraContext = default;
			BasePlayAnimationClip basePlayAnimationClip2 = default;
			BasePlayAnimationClip basePlayAnimationClip = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					cutscene = (Cutscene)obj2;
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_012f;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
				{
					DisplayCameraContext displayCameraContext2 = ((DisplayContext)(context)).GetCameraContext((((DisplayContext)(context)).PlayingCameraIndex));
					if (displayCameraContext2 == null)
					{
						displayCameraContext = displayCameraContext2;
						num = 8;
					}
					else
					{
						displayCameraContext = displayCameraContext2;
						num = 7;
					}
					continue;
				}
				case 7:
					obj = ((DisplayCameraContext)(displayCameraContext)).Cutscene;
					goto IL_0154;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					obj = null;
					goto IL_0154;
				case 1:
					if (!(UnityEngine.Object)(basePlayAnimationClip2) == (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					goto IL_012f;
				case 4:
					if (DisplayVirtualCameraAnimHelper.TryGetIdleOutClips((Cutscene)(cutscene), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip)), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip2))))
					{
						num = 1;
						continue;
					}
					goto IL_012f;
				case 9:
					{
						return ((!(((Cutscene)(cutscene)).currentTime >= ((Slate.ActionClip)(basePlayAnimationClip)).startTime + ((Slate.ActionClip)(basePlayAnimationClip)).length)) ? 1 : 0) == 0;
					}
					IL_012f:
					num = 5;
					continue;
					IL_0154:
					obj2 = obj;
					num = 2;
					continue;
				}
				if (((DisplayContext)(context)).HasPlayingCamera)
				{
					num = 3;
					continue;
				}
				break;
			}
			goto IL_00ec;
		}
	}
}
