namespace VGame.YIUI
{
	public static class NewbieGuideLocator
	{
		private static readonly Vector3[] s_corners = new Vector3[4];

		private static PointerEventData s_pointerData;

		private static readonly List<RaycastResult> s_raycastResults = new List<RaycastResult>();

		private static readonly Dictionary<(string panel, string path), RectTransform> s_rectCache = new Dictionary<(string, string), RectTransform>();

		private static readonly Vector3[] s_worldPoints = new Vector3[4];

		public static void ClearCache()
		{
			s_rectCache.Clear();
		}

		private static Camera GetCanvasCamera(Canvas canvas)
		{
						goto __obf_state_104_default;
			__obf_state_104_1:
				return ((Canvas)(canvas)).worldCamera;
			__obf_state_104_default:
				if (!(UnityEngine.Object)(canvas) == (UnityEngine.Object)(null))
				{
					goto __obf_state_104_2;
				}
				return null;
			__obf_state_104_2:
				if (((Canvas)(canvas)).renderMode != RenderMode.ScreenSpaceOverlay)
				{
					goto __obf_state_104_1;
				}
				return null;


		}

		public static RectTransform FindTargetRect(string panelName, string relPath)
		{
			int num = 2;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			(string, string) key = default;
			PanelMgr panelMgr = default;
			RectTransform value = default;
			object obj2 = default;
			BasePanel basePanel = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					rectTransform2 = ((Transform)(rectTransform)).Find((string)(relPath)) as RectTransform;
					num = ((!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null)) ? 3 : 14);
					break;
				case 14:
					s_rectCache.Remove(key);
					return null;
				default:
					if (!string.IsNullOrEmpty(panelName))
					{
						num = 7;
						break;
					}
					goto IL_004e;
				case 11:
					panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr != null)
					{
						num = 5;
						break;
					}
					return null;
				case 4:
					if (!((GameObject)(((UnityEngine.Component)(value)).gameObject)).activeInHierarchy)
					{
						return null;
					}
					return value;
				case 5:
					if (((PanelMgr)(panelMgr)).HasOpened((string)(panelName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
					{
						num = 9;
						break;
					}
					return null;
				case 1:
					rectTransform = (RectTransform)obj2;
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 13;
					break;
				case 3:
					s_rectCache[key] = rectTransform2;
					if (!((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).activeInHierarchy)
					{
						return null;
					}
					return rectTransform2;
				case 13:
					key = (panelName, relPath);
					if (s_rectCache.TryGetValue(key, out value))
					{
						num = 12;
						break;
					}
					goto IL_01bd;
				case 10:
					if (((Transform)(value)).IsChildOf((Transform)(rectTransform)))
					{
						num = 4;
						break;
					}
					goto IL_01bd;
				case 0:
					obj = null;
					goto IL_0254;
				case 7:
					if (!string.IsNullOrEmpty(relPath))
					{
						num = 11;
						break;
					}
					goto IL_004e;
				case 12:
					if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_01bd;
				case 9:
				{
					BasePanel basePanel2 = ((PanelMgr)(panelMgr)).GetPanel((string)(panelName));
					if (basePanel2 == null)
					{
						basePanel = basePanel2;
						num = 0;
					}
					else
					{
						basePanel = basePanel2;
						num = 8;
					}
					break;
				}
				case 8:
					{
						obj = basePanel.OwnerRectTransform;
						goto IL_0254;
					}
					IL_0254:
					obj2 = obj;
					num = 1;
					break;
					IL_004e:
					return null;
					IL_01bd:
					num = 6;
					break;
				}
			}
		}

		public unsafe static bool TryGetLocalRect(string panelName, IReadOnlyList<string> relPaths, Vector2 expand, RectTransform space, Canvas spaceCanvas, out Rect localRect)
		{
			int num = 9;
			RectTransform rectTransform = default;
			int num6 = default;
			bool flag = default;
			Camera camera = default;
			float num2 = default;
			float num4 = default;
			float num3 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					rectTransform = NewbieGuideLocator.FindTargetRect((string)(panelName), (string)(relPaths[num6]));
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_012a;
				case 10:
					if (num6 < relPaths.Count)
					{
						num = 4;
					}
					else
					{
						num = ((!flag) ? 8 : 3);
					}
					break;
				default:
					localRect = default;
					if (!string.IsNullOrEmpty(panelName) && relPaths != null)
					{
						num = 5;
						break;
					}
					goto IL_0040;
				case 1:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_012a;
				case 11:
					num6 += 1;
					goto IL_01c2;
				case 7:
					return (byte)(0) != 0;
				case 2:
					camera = NewbieGuideLocator.GetCanvasCamera((Canvas)(spaceCanvas));
					flag = (byte)(0) != 0;
					num2 = 198212703;
					num4 = 198212703;
					num3 = -1069793968;
					num5 = -1069793968;
					num6 = 0;
					goto IL_01c2;
				case 0:
					if (NewbieGuideLocator.AppendLocalCorners((RectTransform)(rectTransform), (RectTransform)(space), (Camera)(camera), ref num2, ref num4, ref num3, ref num5))
					{
						num = 1;
						break;
					}
					goto IL_012a;
				case 5:
					if (relPaths.Count != 0)
					{
						num = 6;
						break;
					}
					goto IL_0040;
				case 8:
					return (byte)(0) != 0;
				case 6:
					if (!(UnityEngine.Object)(space) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0040;
				case 3:
					{
						num2 -= expand.x;
						num3 = ExprUtility.Add((num3), (expand.x));
						num4 -= expand.y;
						num5 += expand.y;
						localRect = new Rect(num2, num4, num3 - num2, ExprUtility.Subtract((num5), (num4)));
						return (byte)(1) != 0;
					}
					IL_0040:
					num = 7;
					break;
					IL_01c2:
					num = 10;
					break;
					IL_012a:
					num = 11;
					break;
				}
			}
		}

		public unsafe static bool TryGetLocalRect(RectTransform targetRect, Vector2 expand, RectTransform space, Canvas spaceCanvas, out Rect localRect)
		{
			int num = 2;
			float num2 = default;
			float num4 = default;
			float num3 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					Camera camera = NewbieGuideLocator.GetCanvasCamera((Canvas)(spaceCanvas));
					num2 = 198212703;
					num4 = 198212703;
					num3 = -1069793968;
					num5 = -1069793968;
					num = ((!NewbieGuideLocator.AppendLocalCorners((RectTransform)(targetRect), (RectTransform)(space), (Camera)(camera), ref num2, ref num4, ref num3, ref num5)) ? 3 : 1);
					break;
				}
				default:
					localRect = default;
					if (!(UnityEngine.Object)(targetRect) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0028;
				case 3:
					return (byte)(0) != 0;
				case 5:
					if ((UnityEngine.Object)(space) == (UnityEngine.Object)(null))
					{
						goto IL_0028;
					}
					num = 4;
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
					{
						num2 -= expand.x;
						num3 += expand.x;
						num4 = ExprUtility.Subtract((num4), (expand.y));
						num5 += expand.y;
						localRect = new Rect(num2, num4, num3 - num2, ExprUtility.Subtract((num5), (num4)));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0028:
					num = 0;
					break;
				}
			}
		}

		public unsafe static bool TryGetLocalRect(IReadOnlyList<RectTransform> targets, Vector2 expand, RectTransform space, Canvas spaceCanvas, out Rect localRect)
		{
			int num = 6;
			bool flag = default;
			RectTransform rectTransform = default;
			Camera camera = default;
			float num2 = default;
			float num4 = default;
			float num3 = default;
			float num5 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 10:
					flag = (byte)(1) != 0;
					goto IL_014c;
				default:
					localRect = default;
					if (targets != null)
					{
						num = 1;
						break;
					}
					goto IL_007a;
				case 2:
					if (NewbieGuideLocator.AppendLocalCorners((RectTransform)(rectTransform), (RectTransform)(space), (Camera)(camera), ref num2, ref num4, ref num3, ref num5))
					{
						num = 10;
						break;
					}
					goto IL_014c;
				case 11:
					camera = NewbieGuideLocator.GetCanvasCamera((Canvas)(spaceCanvas));
					flag = (byte)(0) != 0;
					num2 = 198212703;
					num4 = 198212703;
					num3 = -1069793968;
					num5 = -1069793968;
					num6 = 0;
					goto IL_0055;
				case 3:
					if ((UnityEngine.Object)(space) == (UnityEngine.Object)(null))
					{
						goto IL_007a;
					}
					num = 11;
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num6 += 1;
					goto IL_0055;
				case 7:
					rectTransform = targets[num6];
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_014c;
				case 1:
					if (targets.Count != 0)
					{
						num = 3;
						break;
					}
					goto IL_007a;
				case 4:
					if (num6 < targets.Count)
					{
						num = 7;
					}
					else
					{
						num = (flag ? 9 : 8);
					}
					break;
				case 9:
					{
						num2 = ExprUtility.Subtract((num2), (expand.x));
						num3 += expand.x;
						num4 = ExprUtility.Subtract((num4), (expand.y));
						num5 = ExprUtility.Add((num5), (expand.y));
						localRect = new Rect(num2, num4, num3 - num2, num5 - num4);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0055:
					num = 4;
					break;
					IL_014c:
					num = 0;
					break;
					IL_007a:
					num = 5;
					break;
				}
			}
		}

		public unsafe static bool TryGetLocalAnchorPoint(RectTransform targetRect, EGuideAnchorType anchor, RectTransform space, Canvas spaceCanvas, out Vector2 point)
		{
			int num = 1;
			Rect rect = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					point = NewbieGuideLocator.GetAnchorPoint((rect), (EGuideAnchorType)((int)anchor));
					return (byte)(1) != 0;
				default:
					num = ((!NewbieGuideLocator.TryGetLocalRect((RectTransform)(targetRect), (Vector2.zero), (RectTransform)(space), (Canvas)(spaceCanvas), out rect)) ? 2 : 0);
					break;
				case 2:
					point = default;
					return (byte)(0) != 0;
				}
			}
		}

		public unsafe static bool TryGetChildrenBoundsLocalRect(RectTransform target, RectTransform space, Canvas spaceCanvas, out Rect localRect)
		{
			int num = 8;
			Bounds bounds = default;
			int num6 = default;
			bool flag = default;
			float num5 = default;
			Vector2 vector = default;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			Camera camera2 = default;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					bounds = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(target));
					if (((Bounds*)((nint)(&bounds)))->size.x <= 1913848805)
					{
						num = 17;
						break;
					}
					goto IL_018d;
				default:
					localRect = default;
					if (!(UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_0169;
				case 3:
					if (num6 < ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 19;
					}
					else
					{
						num = ((!flag) ? 4 : 14);
					}
					break;
				case 12:
					num5 = vector.y;
					goto IL_00f6;
				case 17:
					if (((Bounds*)((nint)(&bounds)))->size.y <= 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_018d;
				case 7:
					return (byte)(0) != 0;
				case 9:
					num2 = vector.x;
					goto IL_043d;
				case 18:
					if (vector.y < num3)
					{
						num = 2;
						break;
					}
					goto IL_0137;
				case 16:
					if (!(UnityEngine.Object)(space) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0169;
				case 6:
					if (vector.x > num4)
					{
						num = 15;
						break;
					}
					goto IL_014f;
				case 1:
					if (vector.x < num2)
					{
						num = 9;
						break;
					}
					goto IL_043d;
				case 0:
				{
					float z = ((Bounds*)((nint)(&bounds)))->center.z;
					s_worldPoints[0] = ((Transform)(target)).TransformPoint((new Vector3(((Bounds*)((nint)(&bounds)))->min.x, ((Bounds*)((nint)(&bounds)))->min.y, z)));
					s_worldPoints[1] = ((Transform)(target)).TransformPoint((new Vector3(((Bounds*)((nint)(&bounds)))->max.x, ((Bounds*)((nint)(&bounds)))->min.y, z)));
					s_worldPoints[2] = ((Transform)(target)).TransformPoint((new Vector3(((Bounds*)((nint)(&bounds)))->min.x, ((Bounds*)((nint)(&bounds)))->max.y, z)));
					s_worldPoints[3] = ((Transform)(target)).TransformPoint((new Vector3(((Bounds*)((nint)(&bounds)))->max.x, ((Bounds*)((nint)(&bounds)))->max.y, z)));
					camera2 = NewbieGuideLocator.GetCanvasCamera((Canvas)(spaceCanvas));
					camera = NewbieGuideLocator.GetCanvasCamera((Canvas)(((UnityEngine.Component)(target)).GetComponentInParent<Canvas>()));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 198212703;
					num3 = 198212703;
					num4 = -1069793968;
					num5 = -1069793968;
					num6 = 0;
					goto IL_00d3;
				}
				case 20:
					if (vector.y > num5)
					{
						num = 12;
						break;
					}
					goto IL_00f6;
				case 13:
					num6 += 1;
					goto IL_00d3;
				case 2:
					num3 = vector.y;
					goto IL_0137;
				case 5:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0181;
				case 19:
				{
					Vector2 vector2 = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (s_worldPoints[num6]));
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(space), (vector2), (Camera)(camera2), out vector))
					{
						num = 1;
						break;
					}
					goto IL_0181;
				}
				case 10:
					return (byte)(0) != 0;
				case 15:
					num4 = vector.x;
					goto IL_014f;
				case 4:
					return (byte)(0) != 0;
				case 14:
					{
						localRect = new Rect(num2, num3, num4 - num2, num5 - num3);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0181:
					num = 13;
					break;
					IL_00f6:
					num = 5;
					break;
					IL_00d3:
					num = 3;
					break;
					IL_014f:
					num = 20;
					break;
					IL_0169:
					num = 10;
					break;
					IL_0137:
					num = 6;
					break;
					IL_043d:
					num = 18;
					break;
					IL_018d:
					num = 0;
					break;
				}
			}
		}

		private unsafe static bool AppendLocalCorners(RectTransform targetRect, RectTransform space, Camera spaceCam, ref float minX, ref float minY, ref float maxX, ref float maxY)
		{
			Vector2 vector = default;
			Camera camera = default;
			int num2 = default;
			bool result = default;
						goto __obf_state_105_default;
			__obf_state_105_4:
				if (vector.x < minX)
				{
					goto __obf_state_105_12;
				}
				goto IL_0060;
			__obf_state_105_1:
				{
					Vector2 vector2 = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (s_corners[num2]));
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(space), (vector2), (Camera)(spaceCam), out vector))
					{
						goto __obf_state_105_4;
					}
					goto IL_0084;
				}
			__obf_state_105_2:
				if (vector.y < minY)
				{
					goto __obf_state_105_5;
				}
				goto IL_0116;
			__obf_state_105_9:
				if (vector.x > maxX)
				{
					goto __obf_state_105_11;
				}
				goto IL_0069;
			__obf_state_105_0:
				maxY = vector.y;
				goto IL_0072;
			__obf_state_105_3:
				if (num2 < 4)
				{
					goto __obf_state_105_1;
				}
				return result;
			__obf_state_105_8:
				if (vector.y > maxY)
				{
					goto __obf_state_105_0;
				}
				goto IL_0072;
			__obf_state_105_default:
				result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				camera = NewbieGuideLocator.GetCanvasCamera((Canvas)(((UnityEngine.Component)(targetRect)).GetComponentInParent<Canvas>()));
				((RectTransform)(targetRect)).GetWorldCorners((s_corners));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00d9;
			__obf_state_105_6:
				num2 += 1;
				goto IL_00d9;
			__obf_state_105_5:
				minY = vector.y;
				goto IL_0116;
			__obf_state_105_7:
				result = (byte)(1) != 0;
				goto IL_0084;
			__obf_state_105_12:
				minX = vector.x;
				goto IL_0060;
			__obf_state_105_11:
				{
					maxX = vector.x;
					goto IL_0069;
				}
			IL_00d9:
				goto __obf_state_105_3;
			IL_0116:
				goto __obf_state_105_9;
			IL_0060:
				goto __obf_state_105_2;
			IL_0072:
				goto __obf_state_105_7;
			IL_0084:
				goto __obf_state_105_6;
			IL_0069:
				goto __obf_state_105_8;


		}

		public unsafe static bool TryGetLocalRect(string panelName, string relPath, Vector2 expand, RectTransform space, Canvas spaceCanvas, out Rect localRect)
		{
			string[] array = new string[1];
			array[0] = relPath;
			return NewbieGuideLocator.TryGetLocalRect((string)(panelName), (IReadOnlyList<string>)(array), (expand), (RectTransform)(space), (Canvas)(spaceCanvas), out localRect);
		}

		public unsafe static bool TryGetLocalRect(string panelName, IReadOnlyList<string> relPaths, float expand, RectTransform space, Canvas spaceCanvas, out Rect localRect)
		{
			return NewbieGuideLocator.TryGetLocalRect((string)(panelName), (IReadOnlyList<string>)(relPaths), (new Vector2(expand, expand)), (RectTransform)(space), (Canvas)(spaceCanvas), out localRect);
		}

		public unsafe static bool TryGetLocalCenter(string panelName, IReadOnlyList<string> relPaths, Vector2 expand, RectTransform space, Canvas spaceCanvas, out Vector2 center)
		{
			int num = 2;
			Rect rect = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!NewbieGuideLocator.TryGetLocalRect((string)(panelName), (IReadOnlyList<string>)(relPaths), (expand), (RectTransform)(space), (Canvas)(spaceCanvas), out rect)) ? 0 : 1);
					break;
				case 1:
					center = ((Rect*)((nint)(&rect)))->center;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					center = default;
					return (byte)(0) != 0;
				}
			}
		}

		public unsafe static bool TryGetLocalAnchorPoint(string panelName, IReadOnlyList<string> relPaths, EGuideAnchorType anchor, RectTransform space, Canvas spaceCanvas, out Vector2 point)
		{
			int num = 1;
			Rect rect = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!NewbieGuideLocator.TryGetLocalRect((string)(panelName), (IReadOnlyList<string>)(relPaths), (Vector2.zero), (RectTransform)(space), (Canvas)(spaceCanvas), out rect)) ? 0 : 2);
					break;
				case 2:
					point = NewbieGuideLocator.GetAnchorPoint((rect), (EGuideAnchorType)((int)anchor));
					return (byte)(1) != 0;
				case 0:
					point = default;
					return (byte)(0) != 0;
				}
			}
		}

		public unsafe static Vector2 GetAnchorPoint(Rect rect, EGuideAnchorType anchor)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
					return new Vector2(((Rect*)((nint)(&rect)))->xMin, ((Rect*)((nint)(&rect)))->center.y);
				case 2:
					return new Vector2(((Rect*)((nint)(&rect)))->center.x, ((Rect*)((nint)(&rect)))->yMin);
				case 0:
					return new Vector2(((Rect*)((nint)(&rect)))->center.x, ((Rect*)((nint)(&rect)))->yMax);
				case 3:
					return new Vector2(((Rect*)((nint)(&rect)))->xMax, ((Rect*)((nint)(&rect)))->center.y);
				case 1:
					return ((Rect*)((nint)(&rect)))->center;
				}
				num = (anchor - (1)) switch
				{
					EGuideAnchorType.Left => 3, 
					EGuideAnchorType.Bottom => 5, 
					EGuideAnchorType.Center => 0, 
					EGuideAnchorType.Top => 2, 
					_ => 1, 
				};
			}
		}
	}
}
