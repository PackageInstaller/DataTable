using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_MonsterAttribute : DataBase
{
	public int ID;

	public int attributeId;

	public int level;

	public int weight;

	public string weakTime;

	public int toughnessEndure;

	public int toughnessArmorLevel;

	public int toughnessRecover;

	public float toughnessWeakTime;

	public int toughnessDef;

	public int hp;

	public int attack;

	public int defence;

	public int shieldPoint;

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
		attributeId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		level = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		weight = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		weakTime = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array2, 0, 4);
		toughnessEndure = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		toughnessArmorLevel = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		toughnessRecover = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		toughnessWeakTime = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		toughnessDef = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		hp = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		attack = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		defence = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		shieldPoint = BitConverter.ToInt32(array2, 0);
	}
}
