namespace VGame.ModelView
{
	public static class UIDOTweenPreviewSystem
	{
		public static TweenerCore<Vector3, Vector3, VectorOptions> DoMove(this RectTransform rect, Vector3 toPos, float duraton, Ease ease)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ((RectTransform)(rect)).DOAnchorPos3D((toPos), (duraton), (((byte)(0))) != 0);
			((TweenerCore<Vector3, Vector3, VectorOptions>)(tweenerCore)).SetEase((Ease)((int)ease));
			return tweenerCore;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DoScale(this RectTransform rect, Vector3 toSacle, float duraton, Ease ease)
		{
			TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ((Transform)(rect)).DOScale((toSacle), (duraton));
			((TweenerCore<Vector3, Vector3, VectorOptions>)(tweenerCore)).SetEase((Ease)((int)ease));
			return tweenerCore;
		}

		public static TweenerCore<float, float, FloatOptions> DoFade(this CanvasGroup cg, float a, float duraton, Ease ease)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = ((CanvasGroup)(cg)).DOFade((a), (duraton));
			((TweenerCore<float, float, FloatOptions>)(tweenerCore)).SetEase((Ease)((int)ease));
			return tweenerCore;
		}

		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DoRot(this RectTransform rect, Vector3 toRotate, float duraton, Ease ease)
		{
			TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = ((Transform)(rect)).DORotate((toRotate), (duraton), (RotateMode)(1));
			((TweenerCore<Quaternion, Vector3, QuaternionOptions>)(tweenerCore)).SetEase((Ease)((int)ease));
			return tweenerCore;
		}
	}
}
