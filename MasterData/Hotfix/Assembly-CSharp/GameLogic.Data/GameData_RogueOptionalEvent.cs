using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_RogueOptionalEvent : DataBase
{
	public int ID;

	public int Type;

	public string Desc;

	public string _PreDesc;

	public string Icon;

	public string IconTip;

	public string IconBg;

	public string _Name;

	public string Pic;

	public string _MainContent;

	public int Option1;

	public string _Option1Title;

	public string _Option1Desc;

	public string _Option1Content;

	public int Option2;

	public string _Option2Title;

	public string _Option2Desc;

	public string _Option2Content;

	public int Option3;

	public string _Option3Title;

	public string _Option3Desc;

	public string _Option3Content;

	public string PreDesc => Localization.Get(_PreDesc) ?? string.Empty;

	public string Name => Localization.Get(_Name) ?? string.Empty;

	public string MainContent => Localization.Get(_MainContent) ?? string.Empty;

	public string Option1Title => Localization.Get(_Option1Title) ?? string.Empty;

	public string Option1Desc => Localization.Get(_Option1Desc) ?? string.Empty;

	public string Option1Content => Localization.Get(_Option1Content) ?? string.Empty;

	public string Option2Title => Localization.Get(_Option2Title) ?? string.Empty;

	public string Option2Desc => Localization.Get(_Option2Desc) ?? string.Empty;

	public string Option2Content => Localization.Get(_Option2Content) ?? string.Empty;

	public string Option3Title => Localization.Get(_Option3Title) ?? string.Empty;

	public string Option3Desc => Localization.Get(_Option3Desc) ?? string.Empty;

	public string Option3Content => Localization.Get(_Option3Content) ?? string.Empty;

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
		Type = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		Desc = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_PreDesc = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		Icon = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		IconTip = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		IconBg = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		_Name = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		Pic = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		_MainContent = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array2, 0, 4);
		Option1 = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		_Option1Title = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array, 0, 2);
		short num10 = BitConverter.ToInt16(array, 0);
		byte[] array12 = new byte[num10 * 2];
		s.Read(array12, 0, num10 * 2);
		_Option1Desc = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array, 0, 2);
		short num11 = BitConverter.ToInt16(array, 0);
		byte[] array13 = new byte[num11 * 2];
		s.Read(array13, 0, num11 * 2);
		_Option1Content = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 4);
		Option2 = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num12 = BitConverter.ToInt16(array, 0);
		byte[] array14 = new byte[num12 * 2];
		s.Read(array14, 0, num12 * 2);
		_Option2Title = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
		s.Read(array, 0, 2);
		short num13 = BitConverter.ToInt16(array, 0);
		byte[] array15 = new byte[num13 * 2];
		s.Read(array15, 0, num13 * 2);
		_Option2Desc = Encoding.GetEncoding("unicode").GetString(array15, 0, array15.Length);
		s.Read(array, 0, 2);
		short num14 = BitConverter.ToInt16(array, 0);
		byte[] array16 = new byte[num14 * 2];
		s.Read(array16, 0, num14 * 2);
		_Option2Content = Encoding.GetEncoding("unicode").GetString(array16, 0, array16.Length);
		s.Read(array2, 0, 4);
		Option3 = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num15 = BitConverter.ToInt16(array, 0);
		byte[] array17 = new byte[num15 * 2];
		s.Read(array17, 0, num15 * 2);
		_Option3Title = Encoding.GetEncoding("unicode").GetString(array17, 0, array17.Length);
		s.Read(array, 0, 2);
		short num16 = BitConverter.ToInt16(array, 0);
		byte[] array18 = new byte[num16 * 2];
		s.Read(array18, 0, num16 * 2);
		_Option3Desc = Encoding.GetEncoding("unicode").GetString(array18, 0, array18.Length);
		s.Read(array, 0, 2);
		short num17 = BitConverter.ToInt16(array, 0);
		byte[] array19 = new byte[num17 * 2];
		s.Read(array19, 0, num17 * 2);
		_Option3Content = Encoding.GetEncoding("unicode").GetString(array19, 0, array19.Length);
	}
}
