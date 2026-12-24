public class ShaderTools
{
	public enum RenderingMode
	{
		Opaque,
		Cutout,
		Fade,
		Transparent
	}

	public static void SetMaterialRenderingMode(Material material, RenderingMode renderingMode)
	{
		int num;
		switch (renderingMode)
		{
		case RenderingMode.Opaque:
			num = 0;
			break;
		case RenderingMode.Fade:
			num = 3;
			break;
		case RenderingMode.Cutout:
			num = 1;
			break;
		case RenderingMode.Transparent:
			num = 2;
			break;
		default:
			return;
		}
		switch (num)
		{
		default:
			((Material)(material)).SetOverrideTag((string)("RenderType"), (string)(""));
			((Material)(material)).SetInt((string)("_SrcBlend"), (1));
			((Material)(material)).SetInt((string)("_DstBlend"), (0));
			((Material)(material)).SetInt((string)("_ZWrite"), (1));
			((Material)(material)).DisableKeyword((string)("_ALPHATEST_ON"));
			((Material)(material)).DisableKeyword((string)("_ALPHABLEND_ON"));
			((Material)(material)).DisableKeyword((string)("_ALPHAPREMULTIPLY_ON"));
			((Material)(material)).renderQueue = (-1);
			break;
		case 1:
			((Material)(material)).SetOverrideTag((string)("RenderType"), (string)("TransparentCutout"));
			((Material)(material)).SetInt((string)("_SrcBlend"), (1));
			((Material)(material)).SetInt((string)("_DstBlend"), (0));
			((Material)(material)).SetInt((string)("_ZWrite"), (1));
			((Material)(material)).EnableKeyword((string)("_ALPHATEST_ON"));
			((Material)(material)).DisableKeyword((string)("_ALPHABLEND_ON"));
			((Material)(material)).DisableKeyword((string)("_ALPHAPREMULTIPLY_ON"));
			((Material)(material)).renderQueue = (2450);
			break;
		case 3:
			((Material)(material)).SetOverrideTag((string)("RenderType"), (string)("Transparent"));
			((Material)(material)).SetInt((string)("_SrcBlend"), (5));
			((Material)(material)).SetInt((string)("_DstBlend"), (10));
			((Material)(material)).SetInt((string)("_ZWrite"), (0));
			((Material)(material)).DisableKeyword((string)("_ALPHATEST_ON"));
			((Material)(material)).EnableKeyword((string)("_ALPHABLEND_ON"));
			((Material)(material)).DisableKeyword((string)("_ALPHAPREMULTIPLY_ON"));
			((Material)(material)).renderQueue = (3000);
			break;
		case 2:
			((Material)(material)).SetOverrideTag((string)("RenderType"), (string)("Transparent"));
			((Material)(material)).SetInt((string)("_SrcBlend"), (1));
			((Material)(material)).SetInt((string)("_DstBlend"), (10));
			((Material)(material)).SetInt((string)("_ZWrite"), (0));
			((Material)(material)).DisableKeyword((string)("_ALPHATEST_ON"));
			((Material)(material)).DisableKeyword((string)("_ALPHABLEND_ON"));
			((Material)(material)).EnableKeyword((string)("_ALPHAPREMULTIPLY_ON"));
			((Material)(material)).renderQueue = (3000);
			break;
		}
	}

	public static void SetMaterialCullMode(Material material, CullMode cullMode)
	{
		((Material)(material)).SetInt((string)("_Cull"), ((int)cullMode));
	}

	public static void SetShaderFeature(Material i_mat, string i_name, bool i_flag)
	{
		switch (i_flag ? 0 : 1)
		{
		default:
			((Material)(i_mat)).EnableKeyword((string)(i_name));
			break;
		case 1:
			((Material)(i_mat)).DisableKeyword((string)(i_name));
			break;
		}
	}

	public static void SetGlobalShaderFeature(string i_name, bool i_flag)
	{
		switch (i_flag ? 1 : 0)
		{
		default:
			Shader.EnableKeyword((string)(i_name));
			break;
		case 0:
			Shader.DisableKeyword((string)(i_name));
			break;
		}
	}
}
