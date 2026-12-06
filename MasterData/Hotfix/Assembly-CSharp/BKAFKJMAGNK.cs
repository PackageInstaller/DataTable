using System.Collections.Generic;
using UnityEngine;

public static class BKAFKJMAGNK
{
	private static CharacterInfo MDEDKNDDDHB;

	private static Dictionary<long, int> LGICKNEJLFI = new Dictionary<long, int>();

	private static TextGenerator FMFIBGPFDGD = new TextGenerator();

	private static Dictionary<long, int> JPPDFCAJCAA = new Dictionary<long, int>();

	public static int MGCKJLAGFFI(Font MHKLKGLANFF, int MICLJJNHJEA, FontStyle BOCMJPANNKH)
	{
		long key = (long)((ulong)BOCMJPANNKH | (ulong)((long)MICLJJNHJEA << 24)) | ((long)MHKLKGLANFF.GetInstanceID() << 32);
		int value = 0;
		if (LGICKNEJLFI.TryGetValue(key, out value))
		{
			return value;
		}
		TextGenerationSettings settings = new TextGenerationSettings
		{
			generationExtents = new Vector2(1000f, 1000f)
		};
		if (MHKLKGLANFF != null && MHKLKGLANFF.dynamic)
		{
			settings.fontSize = MICLJJNHJEA;
		}
		settings.textAnchor = TextAnchor.LowerLeft;
		settings.lineSpacing = 1f;
		settings.alignByGeometry = false;
		settings.scaleFactor = 1f;
		settings.font = MHKLKGLANFF;
		settings.fontSize = MICLJJNHJEA;
		settings.fontStyle = BOCMJPANNKH;
		settings.resizeTextForBestFit = false;
		settings.updateBounds = false;
		settings.horizontalOverflow = HorizontalWrapMode.Overflow;
		settings.verticalOverflow = VerticalWrapMode.Truncate;
		string str = "a\na";
		FMFIBGPFDGD.Populate(str, settings);
		IList<UIVertex> verts = FMFIBGPFDGD.verts;
		value = (int)(verts.get_Item(0).position.y - verts.get_Item(4).position.y);
		LGICKNEJLFI.Add(key, value);
		return value;
	}

	public static int KOCMGFEGBKC(Font MHKLKGLANFF, int MICLJJNHJEA, FontStyle BOCMJPANNKH, char MCALJHENBFF)
	{
		long key = MCALJHENBFF | ((long)BOCMJPANNKH << 16) | ((long)MICLJJNHJEA << 24) | ((long)MHKLKGLANFF.GetInstanceID() << 32);
		int value = 0;
		if (JPPDFCAJCAA.TryGetValue(key, out value))
		{
			return value;
		}
		for (int i = 0; i < 2; i++)
		{
			if (MHKLKGLANFF.GetCharacterInfo(MCALJHENBFF, out MDEDKNDDDHB, MICLJJNHJEA, BOCMJPANNKH))
			{
				value = (short)MDEDKNDDDHB.advance;
				JPPDFCAJCAA.Add(key, value);
				return value;
			}
			MHKLKGLANFF.RequestCharactersInTexture(new string(MCALJHENBFF, 1), MICLJJNHJEA, BOCMJPANNKH);
		}
		JPPDFCAJCAA.Add(key, 0);
		return 0;
	}
}
