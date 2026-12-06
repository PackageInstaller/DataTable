using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_Equip : DataBase
{
	public int ID;

	public int charaId;

	public int charType;

	public string skillId;

	public string bulletMechId;

	public int uniSkillId;

	public int model1;

	public int model2;

	public int model3;

	public int model4;

	public string effectName;

	public string bind;

	public int recommand;

	public int open;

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
		charaId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		charType = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		skillId = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		bulletMechId = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		uniSkillId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		model1 = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		model2 = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		model3 = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		model4 = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		effectName = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		bind = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		recommand = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		open = BitConverter.ToInt32(array2, 0);
	}
}
