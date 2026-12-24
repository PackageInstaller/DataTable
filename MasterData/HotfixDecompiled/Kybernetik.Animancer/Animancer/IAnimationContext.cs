namespace Animancer
{
	public interface IAnimationContext
	{
		TransformStreamHandle RootHandle { get; set; }

		NativeArray<TransformStreamHandle> Handles { get; set; }

		string[] HandleNames { get; set; }

		uint[] HandleHashCodes { get; set; }

		NativeArray<PropertyStreamHandle> CurveHandles { get; set; }

		string[] CurveHandleNames { get; set; }

		uint[] CurveHandleHashCodes { get; set; }

		void Dispose();
	}
}
