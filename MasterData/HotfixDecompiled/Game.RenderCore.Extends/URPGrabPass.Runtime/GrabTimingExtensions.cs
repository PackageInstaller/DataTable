namespace URPGrabPass.Runtime
{
	public static class GrabTimingExtensions
	{
		public static RenderPassEvent ToRenderPassEvent(this GrabTiming grabTiming)
		{
			int num;
			switch (grabTiming)
			{
			default:
				num = 0;
				goto IL_0008;
			case GrabTiming.AfterTransparents:
				return (RenderPassEvent)500;
			case GrabTiming.AfterPostProcessing:
				num = 3;
				goto IL_0008;
			case GrabTiming.AfterOpaques:
				num = 2;
				goto IL_0008;
			case GrabTiming.AfterEffectOffTheScreen:
				{
					num = 1;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					1 => (RenderPassEvent)ExprUtility.Xor((-166043175), (-166042625)), 
					3 => (RenderPassEvent)(600), 
					0 => throw new ArgumentOutOfRangeException("grabTiming", grabTiming, null), 
					_ => (RenderPassEvent)(400), 
				};
			}
		}
	}
}
