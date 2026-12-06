using System;
using System.IO;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_Reaction : DataBase
{
	public int[] reaction = new int[16];

	public int ID;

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
		reaction[0] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[1] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[2] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[3] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[4] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[5] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[6] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[7] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[8] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[9] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[10] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[11] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[12] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[13] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[14] = BitConverter.ToInt32(array, 0);
		s.Read(array, 0, 4);
		reaction[15] = BitConverter.ToInt32(array, 0);
	}
}
