using System;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_BulletMech : DataBase
{
	public int ID;

	public string desc;

	public string unlockParam;

	public int effectType;

	public string condition;

	public int effectAttribute;

	public int effectTarget;

	public string conditionValueMath;

	public string effectMath;

	public string elseMath;

	public int checksum;

	public string UnlockParam => GLMisc.GetUnlockString(unlockParam);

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
		desc = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		unlockParam = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		effectType = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		condition = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 4);
		effectAttribute = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		effectTarget = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		conditionValueMath = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		effectMath = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		elseMath = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array2, 0, 4);
		checksum = BitConverter.ToInt32(array2, 0);
	}
}
