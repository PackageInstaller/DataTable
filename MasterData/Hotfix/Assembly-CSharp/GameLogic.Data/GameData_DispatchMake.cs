using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_DispatchMake : DataBase
{
	public int ID;

	public int playerLevel;

	public int apMax;

	public int apRecovery;

	public int teamMax;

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
		playerLevel = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		apMax = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		apRecovery = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		teamMax = BitConverter.ToInt32(array, 0);
	}
}
