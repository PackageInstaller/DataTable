using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_CharacterInput : DataBase
{
	public int ID;

	public int skillGroupId;

	public int key;

	public int expectSpPoints;

	public int buffId1;

	public int buffId2;

	public int buffId3;

	public int priority;

	public int skillId;

	public int buffCheckType;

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
		skillGroupId = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		key = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		expectSpPoints = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		buffId1 = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		buffId2 = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		buffId3 = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		priority = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		skillId = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		buffCheckType = BitConverter.ToInt32(array, 0);
	}
}
