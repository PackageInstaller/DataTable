namespace YIUIFramework
{
	public class DoTweenExternal
	{
		public class DoTweenExternalHandler : IRefPool, IWaitCallback
		{
			public Action Callback { get; set; }

			public IWaitCallback TweenCallbackToAction<T>(TweenerCore<T, T, FloatOptions> tween)
			{
				tween.onComplete = OnCallback;
				return this;
			}

			private void OnCallback()
			{
				if (WrappersManagerImpl.IsPatched(1565))
				{
					WrappersManagerImpl.GetPatch(1565).__Gen_Wrap_11(this);
					return;
				}
				Callback?.Invoke();
				RefPool.Put(this);
			}

			public void Recycle()
			{
				if (WrappersManagerImpl.IsPatched(1571))
				{
					WrappersManagerImpl.GetPatch(1571).__Gen_Wrap_11(this);
				}
				else
				{
					Callback = null;
				}
			}
		}

		public static IWaitCallback TweenCallbackToAction<T>(TweenerCore<T, T, FloatOptions> tween)
		{
			return RefPool.Get<DoTweenExternalHandler>().TweenCallbackToAction(tween);
		}
	}
}
