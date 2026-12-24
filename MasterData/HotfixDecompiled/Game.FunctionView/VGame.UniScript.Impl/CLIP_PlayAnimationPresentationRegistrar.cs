namespace VGame.UniScript.Impl
{
	[FlowNodeHandlerRegistrar]
	public sealed class CLIP_PlayAnimationPresentationRegistrar : IFlowNodeHandlerRegistrar
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CLIP_PlayAnimation, IClipPlayAnimationView> <>9__0_0;

			internal IClipPlayAnimationView <Register>b__0_0(CLIP_PlayAnimation clip)
			{
				return new CLIP_PlayAnimationView(clip);
			}
		}

		public void Register()
		{
			int num = 1;
			Func<CLIP_PlayAnimation, IClipPlayAnimationView> func = default;
			while (true)
			{
				Func<CLIP_PlayAnimation, IClipPlayAnimationView> func2;
				switch (num)
				{
				case 0:
					func2 = (<>c.<>9__0_0 = (CLIP_PlayAnimation clip) => new CLIP_PlayAnimationView(clip));
					goto IL_004f;
				default:
					func2 = <>c.<>9__0_0;
					if (func2 == null)
					{
						func = func2;
						num = 0;
						break;
					}
					goto IL_004f;
				case 2:
					{
						Func<CLIP_PlayAnimation, IClipPlayAnimationView> viewFactory = func;
						TraceRt.ViewDirect((261710868));
						CLIP_PlayAnimation.ViewFactory = viewFactory;
						CLIP_PlayAnimationViewHandler presentation = new CLIP_PlayAnimationViewHandler();
						TraceRt.ViewDirect((331050986));
						CLIP_PlayAnimation.Presentation = presentation;
						return;
					}
					IL_004f:
					func = func2;
					num = 2;
					break;
				}
			}
		}
	}
}
