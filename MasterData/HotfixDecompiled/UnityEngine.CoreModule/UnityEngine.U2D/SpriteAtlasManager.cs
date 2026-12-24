namespace UnityEngine.U2D
{
	[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlasManager.h")]
	[StaticAccessor("GetSpriteAtlasManager()", StaticAccessorType.Dot)]
	[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlas.h")]
	public class SpriteAtlasManager
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<string, Action<SpriteAtlas>> atlasRequested;

		public static event Action<SpriteAtlas> atlasRegistered;

		[RequiredByNativeCode]
		private static bool RequestAtlas(string tag)
		{
			if (atlasRequested != null)
			{
				atlasRequested(tag, Register);
				return true;
			}
			return false;
		}

		[RequiredByNativeCode]
		private static void PostRegisteredAtlas(SpriteAtlas spriteAtlas)
		{
			atlasRegistered?.Invoke(spriteAtlas);
		}

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern void Register(SpriteAtlas spriteAtlas);
	}
}
