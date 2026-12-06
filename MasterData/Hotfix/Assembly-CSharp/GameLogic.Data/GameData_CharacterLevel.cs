using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_CharacterLevel : DataBase
{
	public int ID;

	public int characterID;

	public int level;

	public int needExp;

	public int hp;

	public int rp;

	public int attack;

	public int defence;

	public int critical;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		_ = new byte[1];
		_ = new byte[2];
		byte[] array = new byte[4];
		s.Read(array, 0, 4);
		ID = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		characterID = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		level = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		needExp = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		hp = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		rp = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		attack = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		defence = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		critical = BitConverter.ToInt32(array, 0);
	}
}
