namespace VGame.FunctionView
{
	public static class DisplayCameraIdleHold
	{
		private const string LogTag = "[CamIdleHold]";

		public const float ShowEndOutBlendInTime = 0.3f;

		private static readonly List<DisplayVirtualCameraNode> s_heldNodes = new List<DisplayVirtualCameraNode>();

		public static bool IsHeld(DisplayVirtualCameraNode node)
		{
			int num = ((node == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return node.showHolding;
				case 2:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
				num = ((!node.guideHolding) ? 1 : 2);
			}
		}

		public static bool IsHolding(Cutscene cutscene)
		{
			int num = 4;
			DisplayVirtualCameraNode displayVirtualCameraNode = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(displayVirtualCameraNode)).cutscene) == (UnityEngine.Object)(cutscene))
					{
						num = 1;
						break;
					}
					goto IL_0079;
				case 0:
					num2 = 0;
					goto IL_0069;
				case 3:
					num = ((num2 >= s_heldNodes.Count) ? 2 : 8);
					break;
				case 8:
					displayVirtualCameraNode = s_heldNodes[num2];
					if (displayVirtualCameraNode != null)
					{
						num = 7;
						break;
					}
					goto IL_0079;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (DisplayCameraIdleHold.IsHeld((DisplayVirtualCameraNode)(displayVirtualCameraNode)))
					{
						num = 6;
						break;
					}
					goto IL_0079;
				case 6:
					return (byte)(1) != 0;
				case 9:
					num2 += 1;
					goto IL_0069;
				default:
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 5 : 0);
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0079:
					num = 9;
					break;
					IL_0069:
					num = 3;
					break;
				}
			}
		}

		public unsafe static bool Hold(DisplayVirtualCameraNode node, EDisplayCameraHoldSource source, string reason)
		{
			int num = ((node != null) ? 5 : 10);
			float num2 = default;
			Cutscene cutscene = default;
			BasePlayAnimationClip basePlayAnimationClip = default;
			BasePlayAnimationClip basePlayAnimationClip2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.Info((string)(ZString.Format((string)("{0} 扣住({1}/{2})，已在扣住中，忽略"), (string)("[CamIdleHold]"), (EDisplayCameraHoldSource)((int)source), (string)(reason))));
					return (byte)(0) != 0;
				case 8:
					node.holdLoops = 0;
					DisplayCameraIdleHold.AddPausePoint((DisplayVirtualCameraNode)(node), (num2));
					if (!s_heldNodes.Contains(node))
					{
						num = 11;
						break;
					}
					goto IL_0147;
				case 3:
					cutscene = ((CutsceneNodeBase)(node)).cutscene;
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00e3;
				case 11:
					s_heldNodes.Add(node);
					goto IL_0147;
				case 6:
					if (((Cutscene)(cutscene)).isActive)
					{
						num = 1;
						break;
					}
					goto IL_00e3;
				default:
					return (byte)(0) != 0;
				case 1:
					if (!DisplayVirtualCameraAnimHelper.TryGetIdleOutClips((Cutscene)(cutscene), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip)), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip2))))
					{
						goto IL_00e3;
					}
					num = 2;
					break;
				case 12:
					num = ((!(((Cutscene)(cutscene)).currentTime >= num2)) ? 8 : 4);
					break;
				case 4:
					Log.Info((string)(ZString.Format((string)("{0} 扣住({1}/{2})，已进入 Out 段(当前:{3:F3} Idle结束:{4:F3})，来晚忽略"), (string)("[CamIdleHold]"), (EDisplayCameraHoldSource)((int)source), (string)(reason), (((Cutscene)(cutscene)).currentTime), (num2))));
					return (byte)(0) != 0;
				case 5:
					num = (DisplayCameraIdleHold.GetFlag((DisplayVirtualCameraNode)(node), (EDisplayCameraHoldSource)((int)source)) ? 0 : 3);
					break;
				case 2:
					num2 = ExprUtility.Add((((Slate.ActionClip)(basePlayAnimationClip)).startTime), (((Slate.ActionClip)(basePlayAnimationClip)).length));
					if (!DisplayCameraIdleHold.IsHeld((DisplayVirtualCameraNode)(node)))
					{
						num = 12;
						break;
					}
					goto IL_0147;
				case 9:
					Log.Warning((string)(ZString.Format((string)("{0} 扣住({1}/{2})，镜头 cutscene/Idle clip 不可用，忽略"), (string)("[CamIdleHold]"), (EDisplayCameraHoldSource)((int)source), (string)(reason))));
					return (byte)(0) != 0;
				case 7:
					{
						DisplayCameraIdleHold.SetFlag((DisplayVirtualCameraNode)(node), (EDisplayCameraHoldSource)((int)source), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						Log.Info((string)(ZString.Format((string)("{0} 扣住镜头({1}/{2}) 槽位:{3} cam:{4} 当前:{5:F3} Idle结束:{6:F3}"), (string)("[CamIdleHold]"), (EDisplayCameraHoldSource)((int)source), (string)(reason), (string)(DisplayCameraIdleHold.FormatSlots((DisplayVirtualCameraNode)(node))), (node.cameraSlotIndex), (((Cutscene)(cutscene)).currentTime), (num2))));
						return (byte)(1) != 0;
					}
					IL_0147:
					num = 7;
					break;
					IL_00e3:
					num = 9;
					break;
				}
			}
		}

		public static void Release(DisplayVirtualCameraNode node, EDisplayCameraHoldSource source, bool cutToOut, string reason)
		{
			int num;
			if (node != null)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00b0;
			IL_00b0:
			num = 3;
			goto IL_000b;
			IL_000b:
			object obj16 = default;
			object obj15 = default;
			int num17 = default;
			object obj14 = default;
			object obj13 = default;
			int num16 = default;
			int num15 = default;
			float num14 = default;
			float num22 = default;
			int num23 = default;
			int num24 = default;
			object obj21 = default;
			object obj22 = default;
			int num25 = default;
			object obj23 = default;
			object obj24 = default;
			int num12 = default;
			int num10 = default;
			object obj12 = default;
			object obj10 = default;
			int num8 = default;
			object obj8 = default;
			object obj6 = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			object obj3 = default;
			object obj4 = default;
			int num3 = default;
			int num4 = default;
			float num5 = default;
			float num6 = default;
			while (true)
			{
				object obj25;
				object obj26;
				int num26;
				object obj27;
				object obj28;
				int num27;
				int num28;
				float num29;
				float num30;
				object obj5;
				object obj7;
				int num7;
				object obj9;
				object obj11;
				int num9;
				int num11;
				float num13;
				switch (num)
				{
				case 11:
				{
					object obj17 = obj16;
					object obj18 = obj15;
					int num18 = num17;
					object obj19 = obj14;
					object obj20 = obj13;
					int num19 = num16;
					int num20 = num15;
					float num21 = num14;
					if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
					{
						num22 = num21;
						num23 = num20;
						num24 = num19;
						obj21 = obj20;
						obj22 = obj19;
						num25 = num18;
						obj23 = obj18;
						obj24 = obj17;
						num = 1;
					}
					else
					{
						num22 = num21;
						num23 = num20;
						num24 = num19;
						obj21 = obj20;
						obj22 = obj19;
						num25 = num18;
						obj23 = obj18;
						obj24 = obj17;
						num = 5;
					}
					continue;
				}
				case 3:
					Log.Info((string)(ZString.Format((string)("{0} 放行({1}/{2})，该来源未扣住，忽略"), (string)("[CamIdleHold]"), (EDisplayCameraHoldSource)((int)source), (string)(reason))));
					return;
				case 9:
					DisplayCameraIdleHold.RemovePausePoint((DisplayVirtualCameraNode)(node));
					s_heldNodes.Remove(node);
					if (cutToOut)
					{
						num = 12;
						continue;
					}
					goto IL_00bb;
				case 7:
				{
					string text = DisplayCameraIdleHold.FormatSlots((DisplayVirtualCameraNode)(node));
					bool flag = cutToOut;
					int holdLoops = node.holdLoops;
					if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
					{
						num12 = holdLoops;
						num10 = (flag ? 1 : 0);
						obj12 = text;
						obj10 = reason;
						num8 = (int)source;
						obj8 = "[CamIdleHold]";
						obj6 = "{0} 放行镜头({1}/{2}) 槽位:{3} 截断:{4} 已循环:{5} 当前:{6:F3} 总长:{7:F3}";
						num = 0;
					}
					else
					{
						num12 = holdLoops;
						num10 = (flag ? 1 : 0);
						obj12 = text;
						obj10 = reason;
						num8 = (int)source;
						obj8 = "[CamIdleHold]";
						obj6 = "{0} 放行镜头({1}/{2}) 槽位:{3} 截断:{4} 已循环:{5} 当前:{6:F3} 总长:{7:F3}";
						num = 6;
					}
					continue;
				}
				case 5:
					obj25 = obj24;
					obj26 = obj23;
					num26 = num25;
					obj27 = obj22;
					obj28 = obj21;
					num27 = num24;
					num28 = num23;
					num29 = num22;
					num30 = ((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).length;
					goto IL_02b1;
				case 1:
					obj25 = obj24;
					obj26 = obj23;
					num26 = num25;
					obj27 = obj22;
					obj28 = obj21;
					num27 = num24;
					num28 = num23;
					num29 = num22;
					num30 = 943836882;
					goto IL_02b1;
				case 8:
					DisplayCameraIdleHold.SetFlag((DisplayVirtualCameraNode)(node), (EDisplayCameraHoldSource)((int)source), (((byte)(0))) != 0);
					num = ((!DisplayCameraIdleHold.IsHeld((DisplayVirtualCameraNode)(node))) ? 9 : 4);
					continue;
				case 0:
					obj5 = obj6;
					obj7 = obj8;
					num7 = num8;
					obj9 = obj10;
					obj11 = obj12;
					num9 = num10;
					num11 = num12;
					num13 = 943836882;
					goto IL_0260;
				case 6:
					obj5 = obj6;
					obj7 = obj8;
					num7 = num8;
					obj9 = obj10;
					obj11 = obj12;
					num9 = num10;
					num11 = num12;
					num13 = ((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).currentTime;
					goto IL_0260;
				case 12:
					DisplayCameraIdleHold.CutIdleToOut((DisplayVirtualCameraNode)(node));
					goto IL_00bb;
				case 4:
					Log.Info((string)(ZString.Format((string)("{0} 放行({1}/{2})，仍被其它来源扣住 槽位:{3}"), (string)("[CamIdleHold]"), (EDisplayCameraHoldSource)((int)source), (string)(reason), (string)(DisplayCameraIdleHold.FormatSlots((DisplayVirtualCameraNode)(node))))));
					return;
				case 10:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (EDisplayCameraHoldSource)(num2), (string)(obj3), (string)(obj4), (((byte)num3)) != 0, (num4), (num5), (num6))));
						node.holdLoops = ExprUtility.Multiply((-1691519837), (0));
						return;
					}
					IL_0260:
					num14 = num13;
					num15 = num11;
					num16 = num9;
					obj13 = obj11;
					obj14 = obj9;
					num17 = num7;
					obj15 = obj7;
					obj16 = obj5;
					num = 11;
					continue;
					IL_02b1:
					num6 = num30;
					num5 = num29;
					num4 = num28;
					num3 = num27;
					obj4 = obj28;
					obj3 = obj27;
					num2 = num26;
					obj2 = obj26;
					obj = obj25;
					num = 10;
					continue;
					IL_00bb:
					num = 7;
					continue;
				}
				if (DisplayCameraIdleHold.GetFlag((DisplayVirtualCameraNode)(node), (EDisplayCameraHoldSource)((int)source)))
				{
					num = 8;
					continue;
				}
				break;
			}
			goto IL_00b0;
		}

		public static void Clear(DisplayVirtualCameraNode node)
		{
			if (node == null)
			{
				return;
			}
						goto __obf_state_185_default;
			__obf_state_185_1:
				if (node.holdPausePoint >= 1913848805)
				{
					goto IL_00ce;
				}
				goto IL_00d9;
			__obf_state_185_0:
				Log.Info((string)(ZString.Format((string)("{0} 镜头结束，清理扣住状态 槽位:{1} 已循环:{2}"), (string)("[CamIdleHold]"), (string)(DisplayCameraIdleHold.FormatSlots((DisplayVirtualCameraNode)(node))), (node.holdLoops))));
				DisplayCameraIdleHold.RemovePausePoint((DisplayVirtualCameraNode)(node));
				node.guideHolding = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				node.showHolding = (byte)(0) != 0;
				node.holdLoops = 0;
				goto IL_00d9;
			__obf_state_185_default:
				if (!DisplayCameraIdleHold.IsHeld((DisplayVirtualCameraNode)(node)))
				{
					goto __obf_state_185_1;
				}
				goto IL_00ce;
			__obf_state_185_2:
				{
					s_heldNodes.Remove(node);
					return;
				}
			IL_00d9:
				goto __obf_state_185_2;
			IL_00ce:
				goto __obf_state_185_0;


		}

		private unsafe static void CutIdleToOut(DisplayVirtualCameraNode node)
		{
			Cutscene cutscene2 = default;
			float num4 = default;
			BasePlayAnimationClip basePlayAnimationClip3 = default;
			float num2 = default;
			BasePlayAnimationClip basePlayAnimationClip2 = default;
						goto __obf_state_186_default;
			__obf_state_186_1:
				{
					float num3 = ((Cutscene)(cutscene2)).cutsceneDeltaTime;
					num4 = Mathf.Max((((Cutscene)(cutscene2)).currentTime - ((Slate.ActionClip)(basePlayAnimationClip3)).startTime), (1913848805)) + num3;
					if (num4 < ((Slate.ActionClip)(basePlayAnimationClip3)).length)
					{
						goto __obf_state_186_0;
					}
					goto IL_003c;
				}
			__obf_state_186_0:
				num2 = ExprUtility.Subtract((num4), (((Slate.ActionClip)(basePlayAnimationClip3)).length));
				((Slate.ActionClip)(basePlayAnimationClip3)).length = (num4);
				if ((UnityEngine.Object)(basePlayAnimationClip2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_186_5;
				}
				goto IL_00f7;
			__obf_state_186_7:
				basePlayAnimationClip2.EnterBlendInTime = -1530698754;
				return;
			__obf_state_186_6:
				if ((UnityEngine.Object)(basePlayAnimationClip2) != (UnityEngine.Object)(null))
				{
					goto __obf_state_186_7;
				}
				return;
			__obf_state_186_default:
				cutscene2 = ((CutsceneNodeBase)(node)).cutscene;
				if ((UnityEngine.Object)(cutscene2) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_186_3;
			__obf_state_186_3:
				if (DisplayVirtualCameraAnimHelper.TryGetIdleOutClips((Cutscene)(cutscene2), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip3)), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip2))))
				{
					goto __obf_state_186_1;
				}
				return;
			__obf_state_186_5:
				{
					BasePlayAnimationClip basePlayAnimationClip = basePlayAnimationClip2;
					((Slate.ActionClip)(basePlayAnimationClip)).startTime = (((Slate.ActionClip)(basePlayAnimationClip)).startTime + num2);
					goto IL_00f7;
				}
			__obf_state_186_4:
				{
					Cutscene cutscene = cutscene2;
					((Cutscene)(cutscene)).length = (((Cutscene)(cutscene)).length + num2);
					((Cutscene)(cutscene2)).playTimeMax = (((Cutscene)(cutscene2)).length);
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_186_6;
			IL_00f7:
				goto __obf_state_186_4;


		}

		private unsafe static bool OnReachIdleEnd(DisplayVirtualCameraNode node)
		{
			int num = 5;
			float num4 = default;
			float num8 = default;
			BasePlayAnimationClip basePlayAnimationClip = default;
			float num9 = default;
			Cutscene cutscene2 = default;
			BasePlayAnimationClip basePlayAnimationClip3 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num5;
				switch (num)
				{
				case 1:
					num4 = ExprUtility.Add((num4), (num8));
					goto IL_0168;
				case 10:
					Log.Warning((string)(ZString.Format((string)("{0} Idle 动画长度无效，无法循环，放行"), (string)("[CamIdleHold]"))));
					node.guideHolding = (byte)(0) != 0;
					node.showHolding = (byte)(0) != 0;
					s_heldNodes.Remove(node);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (!(UnityEngine.Object)(basePlayAnimationClip.animationClip) != (UnityEngine.Object)(null))
					{
						num5 = 1913848805;
						goto IL_02b6;
					}
					num = 2;
					break;
				case 3:
					num8 = num9;
					num = ((num8 <= 1913848805) ? 10 : 12);
					break;
				default:
					node.holdPausePoint = 943836882;
					cutscene2 = ((CutsceneNodeBase)(node)).cutscene;
					if (DisplayCameraIdleHold.IsHeld((DisplayVirtualCameraNode)(node)))
					{
						num = 9;
						break;
					}
					goto IL_0280;
				case 9:
					if (!(UnityEngine.Object)(cutscene2) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0280;
				case 11:
					if (!DisplayVirtualCameraAnimHelper.TryGetIdleOutClips((Cutscene)(cutscene2), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip)), out *(BasePlayAnimationClip*)((UIntPtr)(&basePlayAnimationClip3))))
					{
						goto IL_0280;
					}
					num = 0;
					break;
				case 6:
					num2 = num4 - ((Slate.ActionClip)(basePlayAnimationClip)).length;
					((Slate.ActionClip)(basePlayAnimationClip)).length = (num4);
					if ((UnityEngine.Object)(basePlayAnimationClip3) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00f9;
				case 4:
				{
					BasePlayAnimationClip basePlayAnimationClip2 = basePlayAnimationClip3;
					((Slate.ActionClip)(basePlayAnimationClip2)).startTime = (((Slate.ActionClip)(basePlayAnimationClip2)).startTime + num2);
					goto IL_00f9;
				}
				case 12:
				{
					num3 = ((Slate.ActionClip)(basePlayAnimationClip)).startTime;
					float num6 = ((Cutscene)(cutscene2)).currentTime - num3;
					float num7 = ((BasePlayAnimationClip)(basePlayAnimationClip)).PhaseOffset;
					num4 = ExprUtility.Multiply((Mathf.Ceil((ExprUtility.Divide((num6 + num7), (num8))))), (num8)) - num7;
					if (num4 - num6 < ((Cutscene)(cutscene2)).cutsceneDeltaTime)
					{
						num = 1;
						break;
					}
					goto IL_0168;
				}
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num5 = ((AnimationClip)(basePlayAnimationClip.animationClip)).length;
					goto IL_02b6;
				case 7:
					{
						Cutscene cutscene = cutscene2;
						((Cutscene)(cutscene)).length = (((Cutscene)(cutscene)).length + num2);
						((Cutscene)(cutscene2)).playTimeMax = (((Cutscene)(cutscene2)).length);
						node.holdLoops += 1;
						DisplayCameraIdleHold.AddPausePoint((DisplayVirtualCameraNode)(node), (num3 + num4));
						return (byte)(0) != 0;
					}
					IL_0168:
					num = 6;
					break;
					IL_00f9:
					num = 7;
					break;
					IL_02b6:
					num9 = num5;
					num = 3;
					break;
					IL_0280:
					num = 8;
					break;
				}
			}
		}

		private static void AddPausePoint(DisplayVirtualCameraNode node, float time)
		{
			node.holdPausePoint = time;
			((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).AddPausePoint((time), (Func<bool>)((Func<bool>)(() => DisplayCameraIdleHold.OnReachIdleEnd((DisplayVirtualCameraNode)(node)))));
		}

		private static void RemovePausePoint(DisplayVirtualCameraNode node)
		{
						goto __obf_state_187_default;
			__obf_state_187_default:
				if (node.holdPausePoint >= 1913848805)
				{
					goto __obf_state_187_2;
				}
				goto IL_0026;
			__obf_state_187_3:
				((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).RemovePausePoint((node.holdPausePoint));
				goto IL_0026;
			__obf_state_187_2:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_187_3;
				}
				goto IL_0026;
			__obf_state_187_1:
				{
					node.holdPausePoint = 943836882;
					return;
				}
			IL_0026:
				goto __obf_state_187_1;


		}

		private static bool GetFlag(DisplayVirtualCameraNode node, EDisplayCameraHoldSource source)
		{
			return ((source != EDisplayCameraHoldSource.Guide) ? 0 : 1) switch
			{
				1 => node.guideHolding, 
				_ => node.showHolding, 
			};
		}

		private static void SetFlag(DisplayVirtualCameraNode node, EDisplayCameraHoldSource source, bool value)
		{
			switch ((source != EDisplayCameraHoldSource.Guide) ? 0 : 1)
			{
			default:
				node.guideHolding = value;
				break;
			case 0:
				node.showHolding = value;
				break;
			}
		}

		public static string FormatSlots(DisplayVirtualCameraNode node)
		{
			object obj = node?.slotIndices;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj == null)
					{
						return "";
					}
					break;
				case 1:
					return ZString.Join((string)(","), (List<int>)(node.slotIndices));
				}
				num = 1;
			}
		}
	}
}
