using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class MusicGameUIUtils
{
	public static void SetNoteEvaluateIcon(Image p1, MusicalEvaluateType p2)
	{
		p1.SetSpriteSafely(AssetUtility.GetSprite(GetNoteEvaluateIcon(p2)));
	}

	public static string GetNoteEvaluateIcon(MusicalEvaluateType p1)
	{
		return p1 switch
		{
			MusicalEvaluateType.MusicalEvaluateType_Good => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R", 
			MusicalEvaluateType.MusicalEvaluateType_Perfect => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR", 
			MusicalEvaluateType.MusicalEvaluateType_Excellent => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_N.png@Font_N", 
		};
	}

	public static void SetSongEvaluateIcon(Image p1, MusicalEvaluateType p2)
	{
		p1.SetSpriteSafely(AssetUtility.GetSprite(GetSongEvaluateIcon(p2)));
	}

	public static string GetSongEvaluateIcon(MusicalEvaluateType p1)
	{
		return p1 switch
		{
			MusicalEvaluateType.MusicalEvaluateType_Good => "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_shangke.png@Font_shangke", 
			MusicalEvaluateType.MusicalEvaluateType_Perfect => "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_chuchen.png@Font_chuchen", 
			MusicalEvaluateType.MusicalEvaluateType_Excellent => "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_tianlai.png@Font_tianlai", 
			_ => string.Empty, 
		};
	}

	public static string GetSongUnlockTimeFormatText(DateTime p1)
	{
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SpringFestivalTip4), p1.Year, p1.Month, p1.Day, p1.Hour.ToString("D2"), p1.Minute.ToString("D2"));
	}

	public static void PlayNoteSound(ConfigDataMusicalSongInfo p1, MusicalNoteType p2, MusicGamePointerEvt p3)
	{
		if (p1 != null && p3 != MusicGamePointerEvt.None)
		{
			string musicalNoteSoundEffect = p1.GetMusicalNoteSoundEffect(p2, p3);
			if (!string.IsNullOrEmpty(musicalNoteSoundEffect))
			{
				AudioPlayUtility.PlayUISound(musicalNoteSoundEffect);
			}
		}
	}
}
