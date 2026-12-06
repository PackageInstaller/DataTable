using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_PhoneMode : DataBase
{
	public int ID;

	public int chatId;

	public string _chatName;

	public int isPrivate;

	public int enterChat;

	public string chatName => Localization.Get(_chatName) ?? string.Empty;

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
		chatId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		_chatName = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		isPrivate = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		enterChat = BitConverter.ToInt32(array2, 0);
	}
}
