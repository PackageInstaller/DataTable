using System;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_BuffGroup : DataBase
{
	public int[] buffID = new int[10];

	public float[] buffTime = new float[10];

	public int ID;

	public string buffDesc;

	public string buffGroupAlias;

	public string levelSource;

	public string LevelSource => GLMisc.GetUnlockString(levelSource);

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
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		buffDesc = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		buffGroupAlias = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		levelSource = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 4);
		buffID[0] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[0] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[1] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[1] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[2] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[2] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[3] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[3] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[4] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[4] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[5] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[5] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[6] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[6] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[7] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[7] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[8] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[8] = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		buffID[9] = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		buffTime[9] = BitConverter.ToSingle(array2, 0);
	}
}
