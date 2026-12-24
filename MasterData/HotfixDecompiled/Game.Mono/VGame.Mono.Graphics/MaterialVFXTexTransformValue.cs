namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct MaterialVFXTexTransformValue
	{
		public MaterialVFXFloatValue Rotation;

		public MaterialVFXFloatValue UScroll;

		public MaterialVFXFloatValue VScroll;

		public unsafe TexTransformData Evaluate(float normalizedTime)
		{
			return new TexTransformData
			{
				Rotation = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Rotation)))->Evaluate((normalizedTime)),
				UScroll = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref UScroll)))->Evaluate((normalizedTime)),
				VScroll = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VScroll)))->Evaluate((normalizedTime))
			};
		}

		public unsafe MaterialVFXTexTransformValue Clone()
		{
			return new MaterialVFXTexTransformValue
			{
				Rotation = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref Rotation)))->Clone(),
				UScroll = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref UScroll)))->Clone(),
				VScroll = ((MaterialVFXFloatValue*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref VScroll)))->Clone()
			};
		}
	}
}
