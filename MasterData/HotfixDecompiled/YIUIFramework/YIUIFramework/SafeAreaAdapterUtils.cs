namespace YIUIFramework
{
	public static class SafeAreaAdapterUtils
	{
		public static void ApplyPaddingToRect(this RectTransform childRect, AdaptDiectionSetting adaptDiectionSetting, Vector4 padding, Vector2 aspectPadding, bool includeSafeArea, Vector2 origMin, Vector2 origMax)
		{
			if (WrappersManagerImpl.IsPatched(2230))
			{
				WrappersManagerImpl.GetPatch(2230).__Gen_Wrap_403(childRect, adaptDiectionSetting, padding, aspectPadding, includeSafeArea, origMin, origMax);
				return;
			}
			Vector2 offsetMin = origMin;
			Vector2 offsetMax = origMax;
			float a = Mathf.Max(padding.z, padding.w);
			float num = ((includeSafeArea && adaptDiectionSetting.Left.IsOn) ? Mathf.Max(a, aspectPadding.x) : aspectPadding.x);
			float num2 = ((includeSafeArea && adaptDiectionSetting.Right.IsOn) ? Mathf.Max(a, aspectPadding.x) : aspectPadding.x);
			offsetMin.x = origMin.x + num;
			offsetMax.x = origMax.x - num2;
			offsetMin.y = origMin.y + aspectPadding.y;
			offsetMax.y = origMax.y - aspectPadding.y;
			childRect.offsetMin = offsetMin;
			childRect.offsetMax = offsetMax;
		}

		public static Vector2 CalculateAspectPadding(Vector2 canvasSize, int screenWidth, int screenHeight)
		{
			if (WrappersManagerImpl.IsPatched(2218))
			{
				return WrappersManagerImpl.GetPatch(2218).__Gen_Wrap_398(canvasSize, screenWidth, screenHeight);
			}
			if (canvasSize.x <= 0f || canvasSize.y <= 0f || screenWidth <= 0 || screenHeight <= 0)
			{
				return Vector2.zero;
			}
			bool flag = screenWidth >= screenHeight;
			long num = (flag ? screenWidth : screenHeight);
			long num2 = (flag ? screenHeight : screenWidth);
			int num3 = 0;
			int num4 = 0;
			int num5 = 16;
			int num6 = 9;
			if (num3 > 0 && num4 > 0 && num * num4 > num2 * num3)
			{
				float num7 = (flag ? canvasSize.x : canvasSize.y);
				float num8 = (flag ? canvasSize.y : canvasSize.x);
				float num9 = (float)(((double)num7 - (double)num8 * ((double)num3 / (double)num4)) * 0.5);
				if (num9 >= 0.5f)
				{
					if (!flag)
					{
						return new Vector2(0f, num9);
					}
					return new Vector2(num9, 0f);
				}
			}
			if (num5 > 0 && num6 > 0 && num * num6 < num2 * num5)
			{
				float num10 = (flag ? canvasSize.x : canvasSize.y);
				float num11 = (float)(((double)(flag ? canvasSize.y : canvasSize.x) - (double)num10 * ((double)num6 / (double)num5)) * 0.5);
				if (num11 >= 0.5f)
				{
					if (!flag)
					{
						return new Vector2(num11, 0f);
					}
					return new Vector2(0f, num11);
				}
			}
			return Vector2.zero;
		}

		public static Vector4 CalculateFinalPadding(AdaptDiectionSetting adaptDiectionSetting, Vector2 canvasSize, Rect designSafeArea)
		{
			if (WrappersManagerImpl.IsPatched(2229))
			{
				return WrappersManagerImpl.GetPatch(2229).__Gen_Wrap_402(adaptDiectionSetting, canvasSize, designSafeArea);
			}
			if (designSafeArea.width <= 0f || designSafeArea.height <= 0f)
			{
				return Vector4.zero;
			}
			float x = 0f;
			float y = 0f;
			float z = 0f;
			float w = 0f;
			if (adaptDiectionSetting.Top.IsOn)
			{
				x = Mathf.Max(0f, canvasSize.y - designSafeArea.yMax + adaptDiectionSetting.Top.Offset);
			}
			if (adaptDiectionSetting.Bottom.IsOn)
			{
				y = Mathf.Max(0f, designSafeArea.yMin + adaptDiectionSetting.Bottom.Offset);
			}
			if (adaptDiectionSetting.Left.IsOn)
			{
				z = Mathf.Max(0f, designSafeArea.xMin + adaptDiectionSetting.Left.Offset);
			}
			if (adaptDiectionSetting.Right.IsOn)
			{
				w = Mathf.Max(0f, canvasSize.x - designSafeArea.xMax + adaptDiectionSetting.Right.Offset);
			}
			return new Vector4(x, y, z, w);
		}

		public static void SetAdaptSwitch(AdaptDiectionSetting adaptDiectionSetting, SafeAreaDirection direction, bool enable)
		{
			if (WrappersManagerImpl.IsPatched(2232))
			{
				WrappersManagerImpl.GetPatch(2232).__Gen_Wrap_404(adaptDiectionSetting, direction, enable);
				return;
			}
			switch (direction)
			{
			case SafeAreaDirection.Top:
				adaptDiectionSetting.Top.IsOn = enable;
				break;
			case SafeAreaDirection.Bottom:
				adaptDiectionSetting.Bottom.IsOn = enable;
				break;
			case SafeAreaDirection.Left:
				adaptDiectionSetting.Left.IsOn = enable;
				break;
			case SafeAreaDirection.Right:
				adaptDiectionSetting.Right.IsOn = enable;
				break;
			}
		}

		public static void SetOffset(AdaptDiectionSetting adaptDiectionSetting, Vector2 canvasSize, Rect designSafeArea, float percent)
		{
			if (WrappersManagerImpl.IsPatched(2227))
			{
				WrappersManagerImpl.GetPatch(2227).__Gen_Wrap_401(adaptDiectionSetting, canvasSize, designSafeArea, percent);
				return;
			}
			if (adaptDiectionSetting.Left.IsOn)
			{
				float num = Mathf.Max(0f, designSafeArea.xMin);
				adaptDiectionSetting.Left.Offset = num * percent;
			}
			if (adaptDiectionSetting.Right.IsOn)
			{
				float num2 = Mathf.Max(0f, canvasSize.x - designSafeArea.xMax);
				adaptDiectionSetting.Right.Offset = num2 * percent;
			}
		}
	}
}
