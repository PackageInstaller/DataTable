namespace VGame.FunctionView
{
	[FriendOf(typeof(UnitView))]
	[Event(SceneType.Current)]
	public class TimelineTickEvent : AEvent<Evt_TimelineTick>
	{
		protected override void Run(Scene scene, Evt_TimelineTick args)
		{
			int num = 0;
			Timeline timeline2 = default;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 5;
					break;
				case 1:
				{
					Timeline timeline = args.timeline;
					if (timeline == null)
					{
						timeline2 = timeline;
						num = 6;
					}
					else
					{
						timeline2 = timeline;
						num = 3;
					}
					break;
				}
				case 5:
					if (!args.changeFrame)
					{
						return;
					}
					num = 4;
					break;
				case 3:
				{
					Timeline timeline3 = timeline2;
					TraceRt.ViewEnter((163503182));
					((Timeline)(timeline3)).SampleDeferredViewClips();
					TraceRt.ViewExit();
					goto case 6;
				}
				case 2:
					((UnitView)(unitView)).ActiveTimeline = (Timeline)(args.timeline);
					((UnitView)(unitView)).FixedTime = (args.logicFixedTime);
					((UnitView)(unitView)).CutBlend = ((args.CutBlend ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0082;
				default:
					unitView = UnitViewRegistry.ViewOf((args.UnitId));
					if (unitView != null)
					{
						num = 2;
						break;
					}
					goto IL_0082;
				case 4:
					{
						((TimelineTickEvent)(this)).ProcessEffect((Scene)(scene), (args.UnitId), (UnitView)(unitView), (Timeline)(args.timeline), (args.presentationTime), (args.logicFixedTime), (string)(args.OverrideEffectJsonPath));
						return;
					}
					IL_0082:
					num = 1;
					break;
				}
			}
		}

		private void ProcessEffect(Scene scene, int casterId, UnitView view, Timeline timeline, FP presentationTime, FP logicFixedTime, string overrideEffectJsonPath)
		{
			int num;
			if (view != null)
			{
				num = 5;
				goto IL_000b;
			}
			object obj = null;
			goto IL_00f2;
			IL_000b:
			EffectInfo effectInfo = default;
			EffectComponent effectComponent = default;
			object obj2 = default;
			while (true)
			{
				EffectInfo effectInfo2;
				switch (num)
				{
				case 1:
					if (effectInfo != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TimelineTickEvent)(this)).ProcessTimelineEffect((Scene)(scene), (casterId), (Timeline)(timeline), (presentationTime), (logicFixedTime));
					return;
				case 3:
				{
					string text = PathUtil.ToRuntimeExt((string)(overrideEffectJsonPath));
					TraceRt.ViewEnter((372339151));
					effectInfo2 = GameCfgDataCache.Load<EffectInfo>((string)(text));
					TraceRt.ViewExit();
					goto IL_00fe;
				}
				case 2:
					effectComponent = (EffectComponent)obj2;
					if (effectComponent == null)
					{
						return;
					}
					num = 6;
					continue;
				case 4:
					effectInfo2 = ((EffectComponent)(effectComponent)).EffectInfo;
					goto IL_00fe;
				case 6:
					{
						num = ((!string.IsNullOrEmpty(overrideEffectJsonPath)) ? 3 : 4);
						continue;
					}
					IL_00fe:
					effectInfo = effectInfo2;
					num = 1;
					continue;
				}
				break;
			}
			obj = ((Entity)(view)).GetComponent<EffectComponent>();
			goto IL_00f2;
			IL_00f2:
			obj2 = obj;
			num = 2;
			goto IL_000b;
		}

		private void ProcessTimelineEffect(Scene scene, int casterId, Timeline timeline, FP presentationTime, FP logicFixedTime)
		{
			if (timeline == null)
			{
				return;
			}
			int num = 1;
			int num3 = default;
			IActionClip actionClip = default;
			List<IActionClip> list2 = default;
			int num4 = default;
			CLIP_PlayAnimation cLIP_PlayAnimation = default;
			TimelineTrack timelineTrack = default;
			List<TimelineTrack> list = default;
			int num2 = default;
			TimelineGroup timelineGroup = default;
			CLIP_TimelineReference cLIP_TimelineReference = default;
			List<TimelineGroup> groups = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num3 = 0;
					goto IL_0183;
				case 9:
					actionClip = list2[num4];
					cLIP_PlayAnimation = actionClip as CLIP_PlayAnimation;
					num = ((cLIP_PlayAnimation != null) ? 16 : 12);
					continue;
				case 3:
					timelineTrack = list[num2];
					if (timelineTrack != null)
					{
						num = 8;
						continue;
					}
					goto IL_00cf;
				case 4:
					if (num2 >= list.Count)
					{
						goto IL_0060;
					}
					num = 3;
					continue;
				case 8:
					list2 = ((TimelineTrack)(timelineTrack)).clips;
					if (list2 != null)
					{
						num = 17;
						continue;
					}
					goto IL_00cf;
				case 13:
					num4 += 1;
					goto IL_00db;
				case 14:
					if (num4 < list2.Count)
					{
						num = 9;
						continue;
					}
					goto IL_00cf;
				case 17:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00db;
				case 16:
					((TimelineTickEvent)(this)).ProcessPlayAnimation((Scene)(scene), (casterId), (CLIP_PlayAnimation)(cLIP_PlayAnimation), (presentationTime), (logicFixedTime));
					goto IL_00e7;
				case 7:
					list = ((TimelineGroup)(timelineGroup)).tracks;
					if (list != null)
					{
						num = 10;
						continue;
					}
					goto IL_0060;
				case 12:
					cLIP_TimelineReference = actionClip as CLIP_TimelineReference;
					if (cLIP_TimelineReference != null)
					{
						num = 0;
						continue;
					}
					goto IL_00e7;
				case 5:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0183;
				case 6:
					num2 += 1;
					goto IL_00f3;
				case 15:
					timelineGroup = groups[num3];
					if (timelineGroup != null)
					{
						num = 7;
						continue;
					}
					goto IL_0060;
				case 10:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f3;
				case 2:
					if (num3 < groups.Count)
					{
						num = 15;
						continue;
					}
					return;
				case 0:
					{
						((TimelineTickEvent)(this)).ProcessTimelineReference((Scene)(scene), (casterId), (CLIP_TimelineReference)(cLIP_TimelineReference), (presentationTime), (logicFixedTime));
						goto IL_00e7;
					}
					IL_0060:
					num = 5;
					continue;
					IL_00f3:
					num = 4;
					continue;
					IL_0183:
					num = 2;
					continue;
					IL_00e7:
					num = 13;
					continue;
					IL_00cf:
					num = 6;
					continue;
					IL_00db:
					num = 14;
					continue;
				}
				TraceRt.ViewEnter((117485696));
				((Timeline)(timeline)).SampleDeferredViewClips();
				TraceRt.ViewExit();
				groups = timeline.groups;
				if (groups == null)
				{
					return;
				}
				num = 11;
			}
		}

		private void ProcessTimelineReference(Scene scene, int casterId, CLIP_TimelineReference reference, FP presentationTime, FP logicFixedTime)
		{
			Timeline timeline = default;
						goto __obf_state_354_default;
			__obf_state_354_default:
				if (!(presentationTime) < (((Game.Base.UniScript.TL.ActionClip)(reference)).startTime))
				{
					goto __obf_state_354_1;
				}
				return;
			__obf_state_354_1:
				{
					TraceRt.ViewEnter((ExprUtility.Add((1792074426), (-1434481129))));
					FP fP2 = ((Game.Base.UniScript.TL.ActionClip)(reference)).endTime;
					TraceRt.ViewExit();
					if (!(presentationTime) >= (fP2))
					{
						goto __obf_state_354_2;
					}
					return;
				}
			__obf_state_354_2:
				{
					TraceRt.ViewEnter((249437365));
					Timeline timeline2 = ((CLIP_TimelineReference)(reference)).RefTimeline;
					TraceRt.ViewExit();
					timeline = timeline2;
					if (timeline == null)
					{
						return;
					}
					goto __obf_state_354_0;
				}
			__obf_state_354_0:
				{
					FP fP = TSMath.Clamp(((presentationTime) - (((Game.Base.UniScript.TL.ActionClip)(reference)).startTime)), (FP.Zero), (((Timeline)(timeline)).length));
					((TimelineTickEvent)(this)).ProcessTimelineEffect((Scene)(scene), (casterId), (Timeline)(timeline), (fP), (logicFixedTime));
					return;
				}


		}

		private unsafe void ProcessPlayAnimation(Scene scene, int casterId, CLIP_PlayAnimation playAnimationClip, FP presentationTime, FP logicFixedTime)
		{
			int num = 15;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent2 = default;
			CharacterEffect characterEffect = default;
			int num2 = default;
			CameraComponent cameraComponent = default;
			TerrainViewComponent terrainViewComponent = default;
			VirtualSkeletonPointComponent virtualSkeletonPointComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			SerializableUnit serializableUnit = default;
			GameObject gameObject = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
				{
					GameObjectComponent gameObjectComponent = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent == null)
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 12;
					}
					else
					{
						gameObjectComponent2 = gameObjectComponent;
						num = 3;
					}
					break;
				}
				case 9:
				{
					CharacterEffect characterEffect2 = characterEffect;
					int num5 = num2;
					TraceRt.ViewEnter((68196001));
					string text = ((CLIP_PlayAnimation)(playAnimationClip)).AnimationClipKey;
					TraceRt.ViewExit();
					((CharacterEffect)(characterEffect2)).UpdateEffect((num5), (string)(text), (presentationTime), (((Game.Base.UniScript.TL.ActionClip)(playAnimationClip)).startTime), (playAnimationClip.startCutFrame), (Transform)(((UnityEngine.Component)(((CameraComponent)(cameraComponent)).GetMainCamera())).transform), (GameObject)(((TerrainViewComponent)(terrainViewComponent)).TerrainRoot), (Dictionary<string, Transform>)(((VirtualSkeletonPointComponent)(virtualSkeletonPointComponent)).EffectVirtualPointsByName), (string)(playAnimationClip.variantEffectKey), (logicFixedTime));
					return;
				}
				default:
					if (!playAnimationClip.playEffect)
					{
						return;
					}
					num = 10;
					break;
				case 16:
				{
					TraceRt.ViewEnter((185385239));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 14;
						break;
					}
					goto IL_0359;
				}
				case 8:
					((CharacterEffect)(characterEffect)).SetCameraTransform((Transform)(((UnityEngine.Component)(((CameraComponent)(cameraComponent)).GetMainCamera())).transform));
					return;
				case 11:
					if ((UnityEngine.Object)(characterEffect) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_023a;
				case 10:
				{
					TraceRt.ViewEnter((53553873));
					FP fP = ((Game.Base.UniScript.TL.ActionClip)(playAnimationClip)).endTime;
					TraceRt.ViewExit();
					if ((presentationTime) >= (fP))
					{
						return;
					}
					num = 0;
					break;
				}
				case 4:
					if (result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num3)).Pause)
					{
						return;
					}
					goto IL_0359;
				case 3:
					obj = ((GameObjectComponent)(gameObjectComponent2)).GameObject;
					goto IL_03b7;
				case 0:
					if ((presentationTime) < (((Game.Base.UniScript.TL.ActionClip)(playAnimationClip)).startTime))
					{
						return;
					}
					num = 7;
					break;
				case 2:
				{
					SerializableUnit serializableUnit2 = serializableUnit;
					TraceRt.ViewEnter((305512031));
					int num4 = ((SerializableUnit)(serializableUnit2)).LogicId;
					TraceRt.ViewExit();
					num2 = num4;
					goto IL_0211;
				}
				case 6:
					gameObject = (GameObject)obj2;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					return;
				case 1:
					terrainViewComponent = ((Entity)(scene)).GetComponent<TerrainViewComponent>();
					virtualSkeletonPointComponent = ((Entity)(unitView)).GetComponent<VirtualSkeletonPointComponent>();
					cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					characterEffect = ((GameObject)(gameObject)).GetComponent<CharacterEffect>();
					if (terrainViewComponent != null && virtualSkeletonPointComponent != null)
					{
						num = 11;
						break;
					}
					goto IL_023a;
				case 7:
					serializableUnit = ((Game.Base.UniScript.TL.ActionClip)(playAnimationClip)).actor as SerializableUnit;
					if (serializableUnit != null)
					{
						num = 2;
						break;
					}
					num2 = casterId;
					goto IL_0211;
				case 14:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).TryGetUnitIndex((((UnitView)(unitView)).LogicId), out *(int*)((UIntPtr)(&num3))))
					{
						num = 4;
						break;
					}
					goto IL_0359;
				case 13:
					unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView != null)
					{
						num = 5;
						break;
					}
					return;
				case 12:
					{
						obj = null;
						goto IL_03b7;
					}
					IL_0359:
					num = 1;
					break;
					IL_023a:
					if ((object)characterEffect != null)
					{
						num = 8;
						break;
					}
					return;
					IL_0211:
					num = 13;
					break;
					IL_03b7:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}
	}
}
