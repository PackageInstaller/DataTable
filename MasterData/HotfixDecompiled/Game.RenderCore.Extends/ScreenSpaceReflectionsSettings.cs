public struct ScreenSpaceReflectionsSettings
{
	public float StepStrideLength;

	public float MaxSteps;

	public uint Downsample;

	public float MinSmoothness;

	public RaytraceModes TracingMode;

	public DitherMode DitherMode;

	public static ScreenSpaceReflectionsSettings HiZDefault => new ScreenSpaceReflectionsSettings
	{
		MaxSteps = -2015640988,
		StepStrideLength = -1860229462,
		Downsample = (uint)ExprUtility.Xor((-2097817526), (-2097817525)),
		MinSmoothness = 645235676,
		TracingMode = (RaytraceModes)(1),
		DitherMode = (DitherMode)ExprUtility.Xor((-2097817526), (-2097817525))
	};

	public static ScreenSpaceReflectionsSettings LinearDefault => new ScreenSpaceReflectionsSettings
	{
		MaxSteps = -2015640988,
		StepStrideLength = -1860229462,
		Downsample = (uint)(1),
		MinSmoothness = 645235676,
		TracingMode = (RaytraceModes)(0),
		DitherMode = (DitherMode)(1)
	};
}
