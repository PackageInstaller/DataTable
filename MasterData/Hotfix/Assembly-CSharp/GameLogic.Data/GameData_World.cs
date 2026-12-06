using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_World : DataBase
{
	public string[] _mainScene = new string[2];

	public string[] _gameScene = new string[2];

	public int ID;

	public string name;

	public string desc;

	public string icon;

	public byte playerSync;

	public int city;

	public string cityName;

	public string iconPosition;

	public int iconDotPosition;

	public int iconNamePosition;

	public int type;

	public string charLightAngle;

	public string playerMarker;

	public string loadingTex;

	public string bgm;

	public float bgmVol;

	public int quitType;

	public string scenePic;

	public string[] mainScene => _mainScene;

	public string[] gameScene => _gameScene;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		byte[] array = new byte[1];
		byte[] array2 = new byte[2];
		byte[] array3 = new byte[4];
		s.Read(array3, 0, 4);
		ID = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num = BitConverter.ToInt16(array2, 0);
		byte[] array4 = new byte[num * 2];
		s.Read(array4, 0, num * 2);
		name = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 2);
		short num2 = BitConverter.ToInt16(array2, 0);
		byte[] array5 = new byte[num2 * 2];
		s.Read(array5, 0, num2 * 2);
		desc = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 2);
		short num3 = BitConverter.ToInt16(array2, 0);
		byte[] array6 = new byte[num3 * 2];
		s.Read(array6, 0, num3 * 2);
		icon = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 1);
		playerSync = array[0];
		s.Read(array3, 0, 4);
		city = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num4 = BitConverter.ToInt16(array2, 0);
		byte[] array7 = new byte[num4 * 2];
		s.Read(array7, 0, num4 * 2);
		cityName = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 2);
		short num5 = BitConverter.ToInt16(array2, 0);
		byte[] array8 = new byte[num5 * 2];
		s.Read(array8, 0, num5 * 2);
		iconPosition = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array3, 0, 4);
		iconDotPosition = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		iconNamePosition = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		type = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num6 = BitConverter.ToInt16(array2, 0);
		byte[] array9 = new byte[num6 * 2];
		s.Read(array9, 0, num6 * 2);
		charLightAngle = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array2, 0, 2);
		short num7 = BitConverter.ToInt16(array2, 0);
		byte[] array10 = new byte[num7 * 2];
		s.Read(array10, 0, num7 * 2);
		mainScene[0] = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array2, 0, 2);
		short num8 = BitConverter.ToInt16(array2, 0);
		byte[] array11 = new byte[num8 * 2];
		s.Read(array11, 0, num8 * 2);
		mainScene[1] = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 2);
		short num9 = BitConverter.ToInt16(array2, 0);
		byte[] array12 = new byte[num9 * 2];
		s.Read(array12, 0, num9 * 2);
		gameScene[0] = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array2, 0, 2);
		short num10 = BitConverter.ToInt16(array2, 0);
		byte[] array13 = new byte[num10 * 2];
		s.Read(array13, 0, num10 * 2);
		gameScene[1] = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 2);
		short num11 = BitConverter.ToInt16(array2, 0);
		byte[] array14 = new byte[num11 * 2];
		s.Read(array14, 0, num11 * 2);
		playerMarker = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
		s.Read(array2, 0, 2);
		short num12 = BitConverter.ToInt16(array2, 0);
		byte[] array15 = new byte[num12 * 2];
		s.Read(array15, 0, num12 * 2);
		loadingTex = Encoding.GetEncoding("unicode").GetString(array15, 0, array15.Length);
		s.Read(array2, 0, 2);
		short num13 = BitConverter.ToInt16(array2, 0);
		byte[] array16 = new byte[num13 * 2];
		s.Read(array16, 0, num13 * 2);
		bgm = Encoding.GetEncoding("unicode").GetString(array16, 0, array16.Length);
		s.Read(array3, 0, 4);
		bgmVol = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		quitType = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num14 = BitConverter.ToInt16(array2, 0);
		byte[] array17 = new byte[num14 * 2];
		s.Read(array17, 0, num14 * 2);
		scenePic = Encoding.GetEncoding("unicode").GetString(array17, 0, array17.Length);
	}
}
