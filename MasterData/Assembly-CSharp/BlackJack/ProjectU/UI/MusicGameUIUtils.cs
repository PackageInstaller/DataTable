using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class MusicGameUIUtils
{
	public static void SetNoteEvaluateIcon(Image _1, MusicalEvaluateType _1)
	{
		_1.SetSpriteSafely(AssetUtility.GetSprite(GetNoteEvaluateIcon(_1)));
	}

	public static string GetNoteEvaluateIcon(MusicalEvaluateType _1)
	{
		return _1 switch
		{
			MusicalEvaluateType.MusicalEvaluateType_Good => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R", 
			MusicalEvaluateType.MusicalEvaluateType_Perfect => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR", 
			MusicalEvaluateType.MusicalEvaluateType_Excellent => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_N.png@Font_N", 
		};
	}

	public static void SetSongEvaluateIcon(Image _1, MusicalEvaluateType _1)
	{
		_1.SetSpriteSafely(AssetUtility.GetSprite(GetSongEvaluateIcon(_1)));
	}

	public static string GetSongEvaluateIcon(MusicalEvaluateType _1)
	{
		return _1 switch
		{
			MusicalEvaluateType.MusicalEvaluateType_Good => "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_shangke.png@Font_shangke", 
			MusicalEvaluateType.MusicalEvaluateType_Perfect => "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_chuchen.png@Font_chuchen", 
			MusicalEvaluateType.MusicalEvaluateType_Excellent => "Assets/GameProject/RuntimeAssets/UI/UIImage/SpringFestivalImage_ABS/NoTag/Font_tianlai.png@Font_tianlai", 
			_ => string.Empty, 
		};
	}

	public static string GetSongUnlockTimeFormatText(DateTime _1)
	{
		return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringFestivalTip4), _1.Year, _1.Month, _1.Day, _1.Hour.ToString("D2"), _1.Minute.ToString("D2"));
	}

	public static void PlayNoteSound(ConfigDataMusicalSongInfo _1, MusicalNoteType _1, MusicGamePointerEvt _1)
	{
		if (_1 != null && _1 != MusicGamePointerEvt.None)
		{
			string musicalNoteSoundEffect = _1.GetMusicalNoteSoundEffect(_1, _1);
			if (!string.IsNullOrEmpty(musicalNoteSoundEffect))
			{
				AudioPlayUtility.PlayUISound(musicalNoteSoundEffect);
			}
		}
	}
}
