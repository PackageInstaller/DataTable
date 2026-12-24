namespace YIUIFramework
{
	public static class YIUIRectFactory
	{
		public static RectTransform CreateUIRect(RectTransform parent)
		{
			if (WrappersManagerImpl.IsPatched(1642))
			{
				return WrappersManagerImpl.GetPatch(1642).__Gen_Wrap_14(parent);
			}
			RectTransform rectTransform = new GameObject().AddComponent<RectTransform>();
			if (parent != null)
			{
				rectTransform.SetParent(parent);
			}
			return rectTransform;
		}

		public static void ResetToFullScreen(this RectTransform self)
		{
			if (WrappersManagerImpl.IsPatched(1604))
			{
				WrappersManagerImpl.GetPatch(1604).__Gen_Wrap_11(self);
				return;
			}
			self.anchorMin = Vector2.zero;
			self.anchorMax = Vector2.one;
			self.anchoredPosition3D = Vector3.zero;
			self.offsetMax = Vector2.zero;
			self.offsetMin = Vector2.zero;
			self.sizeDelta = Vector2.zero;
			self.localEulerAngles = Vector3.zero;
			self.localScale = Vector3.one;
		}

		public static void ResetLocalPosAndRot(this RectTransform self)
		{
			if (WrappersManagerImpl.IsPatched(1605))
			{
				WrappersManagerImpl.GetPatch(1605).__Gen_Wrap_11(self);
				return;
			}
			self.localPosition = Vector3.zero;
			self.localRotation = Quaternion.identity;
		}

		public static void AutoReset(this RectTransform self)
		{
			if (WrappersManagerImpl.IsPatched(1603))
			{
				WrappersManagerImpl.GetPatch(1603).__Gen_Wrap_11(self);
				return;
			}
			if (self.anchorMax == Vector2.one && self.anchorMin == Vector2.zero)
			{
				self.ResetToFullScreen();
			}
			else
			{
				self.localScale = Vector3.one;
			}
			self.ResetLocalPosAndRot();
		}
	}
}
