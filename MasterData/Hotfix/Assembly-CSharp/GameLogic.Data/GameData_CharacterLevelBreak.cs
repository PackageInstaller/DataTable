using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_CharacterLevelBreak : DataBase
{
	public int ID;

	public int characterId;

	public int rank;

	public int levelLimit;

	public int playerLevel;

	public string breakItem;

	public int hp;

	public int rp;

	public int attack;

	public int defence;

	public int critical;

	public int talent;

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
		characterId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		rank = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		levelLimit = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		playerLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		breakItem = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		hp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		rp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		attack = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		defence = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		critical = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		talent = BitConverter.ToInt32(array2, 0);
	}
}
