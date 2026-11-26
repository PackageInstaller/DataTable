using System.IO;
using UnityEngine;

namespace Lens.UIOutline.UIFX;

internal class TextureUtils
{
	private static void ReadTexture(RenderTexture sourceTexture, Texture2D rwTexture)
	{
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = sourceTexture;
		rwTexture.ReadPixels(new Rect(0f, 0f, sourceTexture.width, sourceTexture.height), 0, 0, recalculateMipMaps: false);
		rwTexture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		RenderTexture.active = active;
		rwTexture.IncrementUpdateCount();
	}

	internal static bool WriteToPNG(RenderTexture sourceTexture, Texture2D rwTexture, string outputPath)
	{
		ReadTexture(sourceTexture, rwTexture);
		byte[] bytes = rwTexture.EncodeToPNG();
		string directoryName = Path.GetDirectoryName(outputPath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllBytes(outputPath, bytes);
		return true;
	}

	internal static bool WriteToEXR(RenderTexture sourceTexture, Texture2D rwTexture, string outputPath)
	{
		ReadTexture(sourceTexture, rwTexture);
		byte[] bytes = rwTexture.EncodeToEXR(Texture2D.EXRFlags.CompressZIP);
		string directoryName = Path.GetDirectoryName(outputPath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllBytes(outputPath, bytes);
		return true;
	}
}
