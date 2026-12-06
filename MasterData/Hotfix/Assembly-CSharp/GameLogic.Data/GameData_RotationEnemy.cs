using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_RotationEnemy : DataBase
{
	public int ID;

	public int Attack;

	public int Defend;

	public int Hp;

	public int Score;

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
		Attack = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		Defend = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		Hp = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		Score = BitConverter.ToInt32(array, 0);
	}
}
