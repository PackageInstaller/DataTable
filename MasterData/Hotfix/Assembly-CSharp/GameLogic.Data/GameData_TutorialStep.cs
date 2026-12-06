using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_TutorialStep : DataBase
{
	public int ID;

	public int tutorialId;

	public int conditionId;

	public string portrait;

	public string voice;

	public string _guideText1;

	public string guideText1Pos;

	public string guideHollowPos;

	public string guideHollowText;

	public int guideFingerEnable;

	public int guideFingerEnableEffect;

	public string effectScale;

	public string guideFingerPos;

	public string highLightPath;

	public int pathSearch;

	public int canSkip;

	public int clickContinue;

	public string finishCond;

	public int mask;

	public string go_to;

	public int dialogAnchor;

	public int arrow;

	public int pin;

	public int pinReverse;

	public int pinDir;

	public string guideText1 => Localization.Get(_guideText1) ?? string.Empty;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		s.Read(array2, 0, 4);
		ID = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		tutorialId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		conditionId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		portrait = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		voice = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		_guideText1 = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		guideText1Pos = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		guideHollowPos = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		guideHollowText = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array2, 0, 4);
		guideFingerEnable = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		guideFingerEnableEffect = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		effectScale = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		guideFingerPos = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		highLightPath = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 4);
		pathSearch = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		canSkip = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		clickContinue = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num10 = BitConverter.ToInt16(array, 0);
		byte[] array12 = new byte[num10 * 2];
		s.Read(array12, 0, num10 * 2);
		finishCond = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array2, 0, 4);
		mask = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num11 = BitConverter.ToInt16(array, 0);
		byte[] array13 = new byte[num11 * 2];
		s.Read(array13, 0, num11 * 2);
		go_to = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 4);
		dialogAnchor = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		arrow = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		pin = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		pinReverse = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		pinDir = BitConverter.ToInt32(array2, 0);
	}
}
