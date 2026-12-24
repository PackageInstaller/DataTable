namespace YIUIFramework
{
	public static class ResolutionConvertTool
	{
		public static float GetCanvasScaleFactor(Canvas targetCanvas)
		{
			if (WrappersManagerImpl.IsPatched(2249))
			{
				return WrappersManagerImpl.GetPatch(2249).__Gen_Wrap_15(targetCanvas);
			}
			if (targetCanvas == null)
			{
				return 1f;
			}
			CanvasScaler component = targetCanvas.GetComponent<CanvasScaler>();
			if (component == null)
			{
				return 1f;
			}
			if (component.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
			{
				return 1f;
			}
			Vector2 referenceResolution = component.referenceResolution;
			Vector2 vector = new Vector2(Screen.width, Screen.height);
			float t = Mathf.Clamp01(component.matchWidthOrHeight);
			float a = vector.x / referenceResolution.x;
			float b = vector.y / referenceResolution.y;
			return Mathf.Lerp(a, b, t);
		}

		public static Vector2 RealToDesignPos(Canvas targetCanvas, Vector2 realScreenPos)
		{
			if (WrappersManagerImpl.IsPatched(2250))
			{
				return WrappersManagerImpl.GetPatch(2250).__Gen_Wrap_213(targetCanvas, realScreenPos);
			}
			float canvasScaleFactor = GetCanvasScaleFactor(targetCanvas);
			return new Vector2(realScreenPos.x / canvasScaleFactor, realScreenPos.y / canvasScaleFactor);
		}

		public static Vector2 RealToDesignSize(Canvas targetCanvas, Vector2 realSize)
		{
			if (WrappersManagerImpl.IsPatched(2251))
			{
				return WrappersManagerImpl.GetPatch(2251).__Gen_Wrap_213(targetCanvas, realSize);
			}
			float canvasScaleFactor = GetCanvasScaleFactor(targetCanvas);
			return new Vector2(realSize.x / canvasScaleFactor, realSize.y / canvasScaleFactor);
		}

		public static Rect RealToDesignRect(Canvas targetCanvas, Rect realRect)
		{
			if (WrappersManagerImpl.IsPatched(2252))
			{
				return WrappersManagerImpl.GetPatch(2252).__Gen_Wrap_405(targetCanvas, realRect);
			}
			float canvasScaleFactor = GetCanvasScaleFactor(targetCanvas);
			return new Rect(realRect.xMin / canvasScaleFactor, realRect.yMin / canvasScaleFactor, realRect.width / canvasScaleFactor, realRect.height / canvasScaleFactor);
		}

		public static Vector2 DesignToRealPos(Canvas targetCanvas, Vector2 designPos)
		{
			if (WrappersManagerImpl.IsPatched(2253))
			{
				return WrappersManagerImpl.GetPatch(2253).__Gen_Wrap_213(targetCanvas, designPos);
			}
			float canvasScaleFactor = GetCanvasScaleFactor(targetCanvas);
			return new Vector2(designPos.x * canvasScaleFactor, designPos.y * canvasScaleFactor);
		}

		public static Vector2 DesignToRealSize(Canvas targetCanvas, Vector2 designSize)
		{
			if (WrappersManagerImpl.IsPatched(2254))
			{
				return WrappersManagerImpl.GetPatch(2254).__Gen_Wrap_213(targetCanvas, designSize);
			}
			float canvasScaleFactor = GetCanvasScaleFactor(targetCanvas);
			return new Vector2(designSize.x * canvasScaleFactor, designSize.y * canvasScaleFactor);
		}

		public static Rect DesignToRealRect(Canvas targetCanvas, Rect designRect)
		{
			if (WrappersManagerImpl.IsPatched(2255))
			{
				return WrappersManagerImpl.GetPatch(2255).__Gen_Wrap_405(targetCanvas, designRect);
			}
			float canvasScaleFactor = GetCanvasScaleFactor(targetCanvas);
			return new Rect(designRect.xMin * canvasScaleFactor, designRect.yMin * canvasScaleFactor, designRect.width * canvasScaleFactor, designRect.height * canvasScaleFactor);
		}
	}
}
