using System.Diagnostics;

namespace Lens.Gameplay.Tools.Face;

public static class AzurFaceDebugTrace
{
	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG")]
	[Conditional("RELEASE_ENABLE_GM")]
	public static void Kibo(KiboExpression source, string operation, bool eye, int value, int layer, bool control = false)
	{
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG")]
	[Conditional("RELEASE_ENABLE_GM")]
	public static void Face(FaceExpression source, string operation, EmojiPart part, EmojiProperty property, EmojiTransformSource origin, float value)
	{
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEBUG")]
	[Conditional("RELEASE_ENABLE_GM")]
	public static void FaceClear(FaceExpression source)
	{
	}
}
