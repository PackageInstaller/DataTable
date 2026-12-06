using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_HoldUpDialog : DataBase
{
	public int ID;

	public int DialogId;

	public int OptionDialogId;

	public int DialogReward;

	public int DialogChooseQuality;

	public string _DialogOptionText;

	public string _DialogTextAfter;

	public string _DialogTextEnd;

	public string DialogOptionText => Localization.Get(_DialogOptionText) ?? string.Empty;

	public string DialogTextAfter => Localization.Get(_DialogTextAfter) ?? string.Empty;

	public string DialogTextEnd => Localization.Get(_DialogTextEnd) ?? string.Empty;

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
		DialogId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		OptionDialogId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		DialogReward = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		DialogChooseQuality = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		_DialogOptionText = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_DialogTextAfter = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		_DialogTextEnd = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
	}
}
