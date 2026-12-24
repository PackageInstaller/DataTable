namespace VGame.ModelView.Profile.PlatformPerformance
{
	public readonly struct SuperResolutionDetailBinding(SuperResolutionPlatformMask platforms, string propertyPath, SuperResolutionEditorValueKind valueKind)
	{
		public readonly SuperResolutionPlatformMask Platforms = platforms;

		public readonly string PropertyPath = propertyPath;

		public readonly SuperResolutionEditorValueKind ValueKind = valueKind;
	}
}
