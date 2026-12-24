namespace VGame.UniScript.Impl
{
	public class AT_PlayRoundEffectHandler : ASimpleTaskHandler<AT_PlayRoundEffect>
	{
		private sealed class RoundPose
		{
			public Scene Scene;

			public bool IgnoreCharacter;

			public float DistOffset;

			public float RandRot;

			public float RandScale;

			public Vector3 CfgOffset;

			public Quaternion CfgRot;

			public Vector3 FinalOffset;

			public bool ScaleInited;
		}

		[PoolManualRelease("轮次特效销毁时归还")]
		private static readonly VGame.Core.Pool.ObjectPool<RoundPose> RoundPosePool = new VGame.Core.Pool.ObjectPool<RoundPose>(CreateRoundPose, null, ResetRoundPose);

		private static readonly Action<FxInfo> UpdateRoundPose = OnUpdateRoundPose;

		private static readonly Action<FxInfo> ReleaseRoundPose = OnReleaseRoundPose;

		internal static CRoundScoreEffect GetScoreEffect(in RoundEffectInput input)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!input.HasScore)
					{
						return null;
					}
					break;
				case 1:
					return ((TbRoundScoreEffect)(((Tables)(CfgManager.tables)).TbRoundScoreEffect)).Get((input.ScoreLeft), (input.ScoreRight), (input.LastLeft), (input.LastRight));
				}
				num = 1;
			}
		}

		private unsafe static void TryPlayRoundScoreEffect(AT_PlayRoundEffect task, Scene scene, BattleWorldSnapshot snapshot, in RoundEffectInput input, int unitFromId, float randRot, float randScale)
		{
			CRoundScoreEffect cRoundScoreEffect = default;
			Vector3 vector = default;
			Vector3 vector4 = default;
			Quaternion quaternion4 = default;
			Vector3 vector3 = default;
			Vector3 finalOffset = default;
			Quaternion quaternion2 = default;
			Quaternion quaternion3 = default;
			Vector3 vector2 = default;
			Vector3 vector5 = default;
			bool ignoreCharacter = default;
			float distOffset = default;
			string text = default;
			string effectKey = default;
						goto __obf_state_30_default;
			__obf_state_30_2:
				if (string.IsNullOrEmpty(((CRoundScoreEffect)(cRoundScoreEffect)).ResPath))
				{
					return;
				}
				goto __obf_state_30_0;
			__obf_state_30_default:
				cRoundScoreEffect = AT_PlayRoundEffectHandler.GetScoreEffect(in *(RoundEffectInput*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)));
				if (cRoundScoreEffect == null)
				{
					return;
				}
				goto __obf_state_30_2;
			__obf_state_30_1:
				vector = ((vector4) + ((quaternion4) * (vector3))) + (finalOffset);
				quaternion2 = (quaternion4) * (quaternion3);
				vector2 = vector5;
				goto IL_01cb;
			__obf_state_30_0:
				{
					FP fP = ((CRoundScoreEffect)(cRoundScoreEffect)).PosX;
					float x = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((CRoundScoreEffect)(cRoundScoreEffect)).PosY;
					float y = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((CRoundScoreEffect)(cRoundScoreEffect)).PosZ;
					vector3 = new Vector3(x, y, ((FP*)((nint)(&fP)))->AsFloat());
					fP = ((CRoundScoreEffect)(cRoundScoreEffect)).RotX;
					float num2 = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((CRoundScoreEffect)(cRoundScoreEffect)).RotY;
					float num3 = ((FP*)((nint)(&fP)))->AsFloat();
					fP = ((CRoundScoreEffect)(cRoundScoreEffect)).RotZ;
					quaternion3 = Quaternion.Euler((num2), (num3), (((FP*)((nint)(&fP)))->AsFloat()));
					ignoreCharacter = task.ignoreCharacter;
					distOffset = task.distOffset;
					finalOffset = task.finalOffset;
					text = ((CRoundScoreEffect)(cRoundScoreEffect)).ResPath;
					effectKey = task.effectKey;
					vector = Vector3.zero;
					quaternion2 = Quaternion.identity;
					vector2 = Vector3.one;
					if (AT_PlayRoundEffectHandler.TryCalcRoundPose((Scene)(scene), (BattleWorldSnapshot)(snapshot), ((ignoreCharacter ? ((byte)1) : ((byte)0))) != 0, (distOffset), (randRot), (randScale), out *(Vector3*)((UIntPtr)(&vector4)), out *(Quaternion*)((UIntPtr)(&quaternion4)), out *(Vector3*)((UIntPtr)(&vector5))))
					{
						goto __obf_state_30_1;
					}
					goto IL_01cb;
				}
			__obf_state_30_3:
				{
					AT_PlayRoundEffectHandler.PublishRoundFx((Scene)(scene), (string)(text), (string)(effectKey), (unitFromId), (vector), (quaternion2), (vector2), (AT_PlayRoundEffectHandler.RoundPose)(AT_PlayRoundEffectHandler.RentRoundPose((Scene)(scene), ((ignoreCharacter ? ((byte)1) : ((byte)0))) != 0, (distOffset), (randRot), (randScale), (vector3), (quaternion3), (finalOffset))));
					return;
				}
			IL_01cb:
				goto __obf_state_30_3;


		}

		private unsafe static bool TryCalcRoundPose(Scene scene, BattleWorldSnapshot snapshot, bool ignoreCharacter, float distOffset, float randRot, float randScale, out Vector3 targetPos, out Quaternion targetRot, out Vector3 targetScale)
		{
			int num = 0;
			TSVector tSVector = default;
			TSVector tSVector2 = default;
			float num18 = default;
			int num19 = default;
			Vector3 vector8 = default;
			float num12 = default;
			float num14 = default;
			float num16 = default;
			Camera camera = default;
			object obj = default;
			CameraComponent cameraComponent2 = default;
			float num10 = default;
			Vector3 vector = default;
			Quaternion quaternion2 = default;
			Vector3 vector5 = default;
			float num6 = default;
			float num7 = default;
			Vector3 vector3 = default;
			Quaternion quaternion3 = default;
			float x = default;
			float num4 = default;
			float num5 = default;
			float num3 = default;
			while (true)
			{
				float num8;
				Vector3 vector7;
				float num11;
				float num13;
				float num15;
				object obj2;
				float num20;
				int num21;
				switch (num)
				{
				case 19:
					return (byte)(0) != 0;
				case 16:
					if (((BattleWorldSnapshot)(snapshot)).TeamCount < 2)
					{
						goto IL_00b7;
					}
					num = 20;
					break;
				case 3:
				{
					TSVector tSVector3 = tSVector;
					tSVector = tSVector2;
					tSVector2 = tSVector3;
					goto IL_045b;
				}
				case 21:
					num8 = num18 + (float)num19;
					goto IL_04f5;
				case 18:
					vector7 = vector8;
					num11 = num12;
					num13 = num14;
					num15 = num16;
					goto IL_04b5;
				case 9:
					return (byte)(0) != 0;
				case 1:
					vector7 = vector8;
					num11 = num12;
					num13 = num14;
					num15 = 1908845755;
					goto IL_04b5;
				case 4:
					camera = (Camera)obj;
					num = ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null) ? 9 : 17);
					break;
				case 12:
					obj2 = ((CameraComponent)(cameraComponent2)).GetMainCamera();
					goto IL_0483;
				case 17:
					if (((BattleWorldSnapshot)(snapshot)).TryPositionOf((((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).TeamAt((0)).TeamId))), out *(TSVector*)((UIntPtr)(&tSVector))))
					{
						num = 8;
						break;
					}
					goto IL_0077;
				case 11:
					num20 = num10;
					num21 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_04e5;
				case 14:
					obj2 = null;
					goto IL_0483;
				case 7:
					num20 = num10;
					num21 = 0;
					goto IL_04e5;
				case 20:
				{
					CameraComponent cameraComponent = ((Entity)(scene)).GetComponent<CameraComponent>();
					if (cameraComponent == null)
					{
						cameraComponent2 = cameraComponent;
						num = 14;
					}
					else
					{
						cameraComponent2 = cameraComponent;
						num = 12;
					}
					break;
				}
				case 13:
					vector = ((Transform)(((UnityEngine.Component)(camera)).transform)).position;
					quaternion2 = ((Transform)(((UnityEngine.Component)(camera)).transform)).rotation;
					if (Vector3.Distance(((tSVector).ToVector3()), (vector)) > Vector3.Distance(((tSVector2).ToVector3()), (vector)))
					{
						num = 3;
						break;
					}
					goto IL_045b;
				case 6:
					return (byte)(0) != 0;
				case 8:
					if (((BattleWorldSnapshot)(snapshot)).TryPositionOf((((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).TeamAt((ExprUtility.Xor((-2097817526), (-2097817525)))).TeamId))), out *(TSVector*)((UIntPtr)(&tSVector2))))
					{
						num = 13;
						break;
					}
					goto IL_0077;
				case 15:
				{
					Vector3 vector9 = (((tSVector) + (tSVector2)) / ((FP)(2))).ToVector3();
					vector5 = ((tSVector2) - (tSVector)).ToVector3();
					num16 = ExprUtility.Multiply((Mathf.Sign((Vector3.Dot((Vector3.Cross((vector5), ((quaternion2) * (Vector3.forward)))), (Vector3.up)))) * 943836882), (1913848805));
					float num17 = 1913848805;
					if (num16 != 1913848805)
					{
						num14 = randRot;
						num12 = num17;
						vector8 = vector9;
						num = 18;
					}
					else
					{
						num14 = randRot;
						num12 = num17;
						vector8 = vector9;
						num = 1;
					}
					break;
				}
				case 10:
				{
					float num9 = num6 * -1492999995;
					if (!(num7 > -954085569))
					{
						num10 = num9;
						num = 7;
					}
					else
					{
						num10 = num9;
						num = 11;
					}
					break;
				}
				default:
					targetPos = Vector3.zero;
					targetRot = Quaternion.identity;
					targetScale = Vector3.one;
					if (scene != null && snapshot != null)
					{
						num = 16;
						break;
					}
					goto IL_00b7;
				case 5:
				{
					Vector3 vector2 = vector3;
					quaternion3 = Quaternion.Euler((new Vector3(x, ExprUtility.Multiply((num4), (num5)), 1913848805)));
					num6 = Vector3.Distance((vector2), (vector));
					Vector3 vector4 = ((Vector3*)((nint)(&vector5)))->normalized;
					Vector3 vector6 = ((quaternion3) * (quaternion2)) * (Vector3.forward);
					num7 = Vector3.Angle((vector4), (((Vector3*)((nint)(&vector6)))->normalized));
					if (ignoreCharacter)
					{
						num8 = 1913848805;
						goto IL_04f5;
					}
					num = 10;
					break;
				}
				case 2:
					{
						float num2 = num3 + distOffset;
						targetPos = (vector) + (((quaternion2) * (Vector3.forward)) * (num2));
						targetRot = Quaternion.LookRotation(((vector) - (targetPos)));
						targetRot = (targetRot) * (quaternion3);
						targetRot = Quaternion.Euler((1913848805), (((Quaternion*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetRot)))->eulerAngles.y), (1913848805));
						targetPos.y = 1913848805;
						targetScale = (num2 * randScale) * (Vector3.one);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0483:
					obj = obj2;
					num = 4;
					break;
					IL_00b7:
					num = 19;
					break;
					IL_04b5:
					num5 = num15;
					num4 = num13;
					x = num11;
					vector3 = vector7;
					num = 5;
					break;
					IL_04f5:
					num3 = num8;
					num = 2;
					break;
					IL_045b:
					num = 15;
					break;
					IL_04e5:
					num19 = num21;
					num18 = num20;
					num = 21;
					break;
					IL_0077:
					num = 6;
					break;
				}
			}
		}

		protected override PresentationTaskInputRequest GetPresentationInput(AT_PlayRoundEffect task)
		{
			return BattlePresentationTaskInputs.Round;
		}

		internal static int GetRoundNumber(int currentRound, int roundOverride = -1)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Math.Max(ExprUtility.Multiply((-1691519837), (0)), currentRound) + (1);
				}
				if (roundOverride < ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 1;
					continue;
				}
				return roundOverride;
			}
		}

		private static void CollectRoundEffects(int roundNum, List<CRoundEffect> results)
		{
			int num = 0;
			CRoundEffect cRoundEffect = default;
			List<CRoundEffect> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					results.Add(cRoundEffect);
					goto IL_011e;
				default:
					list = ((TbRoundEffect)(((Tables)(CfgManager.tables)).TbRoundEffect)).DataList;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 5:
					if (((CRoundEffect)(cRoundEffect)).ConditionList != null)
					{
						num = 4;
						continue;
					}
					goto IL_00c4;
				case 2:
					Log.Error((string)(ZString.Format((string)("AT_PlayRoundEffect 跳过带条件的轮次特效 id={0} round={1}"), (((CRoundEffect)(cRoundEffect)).ID), (roundNum))));
					goto IL_011e;
				case 1:
					if (num2 < list.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					num2 += 1;
					break;
				case 3:
					cRoundEffect = list[num2];
					if (((CRoundEffect)(cRoundEffect)).RoundNum == roundNum)
					{
						num = 5;
						continue;
					}
					goto IL_011e;
				case 4:
					{
						if (((CRoundEffect)(cRoundEffect)).ConditionList.Count > 0)
						{
							num = 2;
							continue;
						}
						goto IL_00c4;
					}
					IL_00c4:
					num = 7;
					continue;
					IL_011e:
					num = 6;
					continue;
				}
				num = 1;
			}
		}

		protected unsafe override void OnExecute(AT_PlayRoundEffect task)
		{
			int num = 2;
			Scene scene = default;
			RoundEffectInput roundEffectInput = default;
			float num3 = default;
			float num4 = default;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			List<CRoundEffect> list = default;
			CRoundEffect cRoundEffect = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (!ASimpleTaskHandler.TryGetPresentationInput<RoundEffectInput>(out *(Scene*)((UIntPtr)(&scene)), out *(RoundEffectInput*)((UIntPtr)(&roundEffectInput))))
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					num3 = UnityEngine.Random.Range((task.randRot.x), (task.randRot.y));
					num4 = UnityEngine.Random.Range((task.randScale.x), (task.randScale.y));
					num2 = BattleViewActor.UnitIdOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
					Scene scene2 = scene;
					TraceRt.ViewEnter((352822583));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 0;
					break;
				}
				case 0:
				{
					AT_PlayRoundEffectHandler.TryPlayRoundScoreEffect((AT_PlayRoundEffect)(task), (Scene)(scene), (BattleWorldSnapshot)(battleWorldSnapshot), in *(RoundEffectInput*)((UIntPtr)(&roundEffectInput)), (num2), (num3), (num4));
					VGame.Core.Pool.PooledObject<List<CRoundEffect>> pooledObject = VGame.Core.Pool.ListPool<CRoundEffect>.Get(out *(List<CRoundEffect>*)((UIntPtr)(&list)));
					try
					{
						num = 2;
						while (true)
						{
							object obj;
							switch (num)
							{
							case 3:
								obj = list[UnityEngine.Random.Range((0), (list.Count))];
								goto IL_01cb;
							case 0:
								cRoundEffect = (CRoundEffect)obj2;
								if (cRoundEffect == null)
								{
									return;
								}
								num = 1;
								break;
							default:
								AT_PlayRoundEffectHandler.CollectRoundEffects((AT_PlayRoundEffectHandler.GetRoundNumber((roundEffectInput.CurrentRound), (task.roundOverride))), (List<CRoundEffect>)(list));
								if (list.Count > 0)
								{
									num = 3;
									break;
								}
								obj = null;
								goto IL_01cb;
							case 1:
								{
									AT_PlayRoundEffectHandler.PublishRoundFx((Scene)(scene), (string)(((CRoundEffect)(cRoundEffect)).ResPath), (string)(task.effectKey), (num2), (Vector3.zero), (Quaternion.identity), (Vector3.one), (AT_PlayRoundEffectHandler.RoundPose)(AT_PlayRoundEffectHandler.RentRoundPose((Scene)(scene), ((task.ignoreCharacter ? ((byte)1) : ((byte)0))) != 0, (task.distOffset), (num3), (num4), (Vector3.zero), (Quaternion.identity), (task.finalOffset))));
									return;
								}
								IL_01cb:
								obj2 = obj;
								num = 0;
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
		}

		private static RoundPose RentRoundPose(Scene scene, bool ignoreCharacter, float distOffset, float randRot, float randScale, Vector3 cfgOffset, Quaternion cfgRot, Vector3 finalOffset)
		{
			EffectSystem effectSystem = default;
						goto __obf_state_31_default;
			__obf_state_31_default:
				effectSystem = ET.Singleton<EffectSystem>.Instance;
				if (effectSystem != null)
				{
					goto __obf_state_31_0;
				}
				goto IL_0046;
			__obf_state_31_0:
				if (effectSystem.debugOffEffect)
				{
					return null;
				}
				goto IL_0046;
			__obf_state_31_2:
				{
					RoundPose roundPose = ((VGame.Core.Pool.ObjectPool<AT_PlayRoundEffectHandler.RoundPose>)(RoundPosePool)).Get();
					roundPose.Scene = scene;
					roundPose.IgnoreCharacter = ignoreCharacter;
					roundPose.DistOffset = distOffset;
					roundPose.RandRot = randRot;
					roundPose.RandScale = randScale;
					roundPose.CfgOffset = cfgOffset;
					roundPose.CfgRot = cfgRot;
					roundPose.FinalOffset = finalOffset;
					roundPose.ScaleInited = (byte)(0) != 0;
					return roundPose;
				}
			IL_0046:
				goto __obf_state_31_2;


		}

		private static void PublishRoundFx(Scene scene, string path, string key, int unitFromId, Vector3 pos, Quaternion rot, Vector3 scale, RoundPose pose)
		{
			FxInfo fxInfo = default;
						goto __obf_state_32_default;
			__obf_state_32_default:
				fxInfo = new FxInfo
				{
					path = path,
					key = key,
					unitFromId = unitFromId,
					pos = pos,
					rot = rot,
					scale = scale
				};
				if (pose != null)
				{
					goto __obf_state_32_1;
				}
				goto IL_007b;
			__obf_state_32_1:
				fxInfo.userData = pose;
				fxInfo.onUpdate = UpdateRoundPose;
				fxInfo.onDestroy = ReleaseRoundPose;
				goto IL_007b;
			__obf_state_32_0:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Evt_ShowFx evt_ShowFx = new Evt_ShowFx
					{
						FxInfo = fxInfo,
						LoadRes = ((byte)(0) != 0)
					};
					TraceRt.ViewEnter((378368413));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowFx));
					TraceRt.ViewExit();
					return;
				}
			IL_007b:
				goto __obf_state_32_0;


		}

		private static RoundPose CreateRoundPose()
		{
			return new RoundPose();
		}

		private static void ResetRoundPose(RoundPose pose)
		{
			pose.Scene = null;
			pose.ScaleInited = (byte)(0) != 0;
		}

		private unsafe static void OnUpdateRoundPose(FxInfo self)
		{
			RoundPose roundPose = default;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Quaternion quaternion2 = default;
						goto __obf_state_33_default;
			__obf_state_33_4:
				roundPose.ScaleInited = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((Transform)(((GameObject)(self.go)).transform)).localScale = (vector);
				return;
			__obf_state_33_3:
				{
					Scene scene = roundPose.Scene;
					TraceRt.ViewEnter((ExprUtility.Multiply((-1271130877), (146554912))));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
					if (!AT_PlayRoundEffectHandler.TryCalcRoundPose((Scene)(roundPose.Scene), (BattleWorldSnapshot)(battleWorldSnapshot2), ((roundPose.IgnoreCharacter ? ((byte)1) : ((byte)0))) != 0, (roundPose.DistOffset), (roundPose.RandRot), (roundPose.RandScale), out *(Vector3*)((UIntPtr)(&vector2)), out *(Quaternion*)((UIntPtr)(&quaternion2)), out *(Vector3*)((UIntPtr)(&vector))))
					{
						return;
					}
					goto __obf_state_33_1;
				}
			__obf_state_33_0:
				roundPose = self.userData as RoundPose;
				if (roundPose == null)
				{
					return;
				}
				goto __obf_state_33_3;
			__obf_state_33_1:
				((Transform)(((GameObject)(self.go)).transform)).position = (((vector2) + ((quaternion2) * (roundPose.CfgOffset))) + (roundPose.FinalOffset));
				((Transform)(((GameObject)(self.go)).transform)).rotation = ((quaternion2) * (roundPose.CfgRot));
				if (!roundPose.ScaleInited)
				{
					goto __obf_state_33_4;
				}
				return;
			__obf_state_33_default:
				if ((UnityEngine.Object)(self.go) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_33_0;


		}

		private static void OnReleaseRoundPose(FxInfo self)
		{
			int num = 0;
			RoundPose roundPose = default;
			while (true)
			{
				switch (num)
				{
				default:
					roundPose = self.userData as RoundPose;
					if (roundPose != null)
					{
						break;
					}
					return;
				case 1:
					self.userData = null;
					((VGame.Core.Pool.ObjectPool<AT_PlayRoundEffectHandler.RoundPose>)(RoundPosePool)).Release((AT_PlayRoundEffectHandler.RoundPose)(roundPose));
					return;
				}
				num = 1;
			}
		}
	}
}
