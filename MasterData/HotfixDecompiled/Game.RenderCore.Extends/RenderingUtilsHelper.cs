public class RenderingUtilsHelper : MonoBehaviour
{
	public unsafe static bool ReAllocateIfNeeded(ref RTHandle handle, in RenderTextureDescriptor descriptor, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
	{
		return RenderingUtils.ReAllocateIfNeeded(ref handle, in *(RenderTextureDescriptor*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref descriptor)), (FilterMode)((int)filterMode), (TextureWrapMode)((int)wrapMode), ((isShadowMap ? ((byte)1) : ((byte)0))) != 0, (anisoLevel), (mipMapBias), (string)(name));
	}
}
