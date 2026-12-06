using System;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_SkillAux : DataBase
{
	public string[] _effectName = new string[3];

	public string[] _effectAlias = new string[3];

	public string[] _effectBindPoint = new string[3];

	public int ID;

	public string desc;

	public string triggerConditionInstant;

	public string triggerConditionStatus;

	public string effect_target;

	public int odd;

	public string levelSource;

	public byte actionFlag;

	public int buffID;

	public float buffTime;

	public int buffGroupID;

	public float buffGroupTime;

	public string bulletName;

	public string bulletAlias;

	public float bulletLifeTime;

	public byte bulletType;

	public string bulletBindPoint;

	public byte bulletFollowPos;

	public byte bulletFollowRot;

	public int bulletID;

	public float bulletSpeed;

	public int bulletSkillId;

	public string auxControlBehavior;

	public string LevelSource => GLMisc.GetUnlockString(levelSource);

	public string[] effectName => _effectName;

	public string[] effectAlias => _effectAlias;

	public string[] effectBindPoint => _effectBindPoint;

	public int Key()
	{
		return ID;
	}

	public void Decode(MemoryStream s)
	{
		byte[] array = new byte[1];
		byte[] array2 = new byte[2];
		byte[] array3 = new byte[4];
		s.Read(array3, 0, 4);
		ID = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num = BitConverter.ToInt16(array2, 0);
		byte[] array4 = new byte[num * 2];
		s.Read(array4, 0, num * 2);
		desc = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 2);
		short num2 = BitConverter.ToInt16(array2, 0);
		byte[] array5 = new byte[num2 * 2];
		s.Read(array5, 0, num2 * 2);
		triggerConditionInstant = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 2);
		short num3 = BitConverter.ToInt16(array2, 0);
		byte[] array6 = new byte[num3 * 2];
		s.Read(array6, 0, num3 * 2);
		triggerConditionStatus = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 2);
		short num4 = BitConverter.ToInt16(array2, 0);
		byte[] array7 = new byte[num4 * 2];
		s.Read(array7, 0, num4 * 2);
		effect_target = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array3, 0, 4);
		odd = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num5 = BitConverter.ToInt16(array2, 0);
		byte[] array8 = new byte[num5 * 2];
		s.Read(array8, 0, num5 * 2);
		levelSource = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 1);
		actionFlag = array[0];
		s.Read(array3, 0, 4);
		buffID = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		buffTime = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		buffGroupID = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		buffGroupTime = BitConverter.ToSingle(array3, 0);
		s.Read(array2, 0, 2);
		short num6 = BitConverter.ToInt16(array2, 0);
		byte[] array9 = new byte[num6 * 2];
		s.Read(array9, 0, num6 * 2);
		effectName[0] = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array2, 0, 2);
		short num7 = BitConverter.ToInt16(array2, 0);
		byte[] array10 = new byte[num7 * 2];
		s.Read(array10, 0, num7 * 2);
		effectAlias[0] = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array2, 0, 2);
		short num8 = BitConverter.ToInt16(array2, 0);
		byte[] array11 = new byte[num8 * 2];
		s.Read(array11, 0, num8 * 2);
		effectBindPoint[0] = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 2);
		short num9 = BitConverter.ToInt16(array2, 0);
		byte[] array12 = new byte[num9 * 2];
		s.Read(array12, 0, num9 * 2);
		effectName[1] = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array2, 0, 2);
		short num10 = BitConverter.ToInt16(array2, 0);
		byte[] array13 = new byte[num10 * 2];
		s.Read(array13, 0, num10 * 2);
		effectAlias[1] = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 2);
		short num11 = BitConverter.ToInt16(array2, 0);
		byte[] array14 = new byte[num11 * 2];
		s.Read(array14, 0, num11 * 2);
		effectBindPoint[1] = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
		s.Read(array2, 0, 2);
		short num12 = BitConverter.ToInt16(array2, 0);
		byte[] array15 = new byte[num12 * 2];
		s.Read(array15, 0, num12 * 2);
		effectName[2] = Encoding.GetEncoding("unicode").GetString(array15, 0, array15.Length);
		s.Read(array2, 0, 2);
		short num13 = BitConverter.ToInt16(array2, 0);
		byte[] array16 = new byte[num13 * 2];
		s.Read(array16, 0, num13 * 2);
		effectAlias[2] = Encoding.GetEncoding("unicode").GetString(array16, 0, array16.Length);
		s.Read(array2, 0, 2);
		short num14 = BitConverter.ToInt16(array2, 0);
		byte[] array17 = new byte[num14 * 2];
		s.Read(array17, 0, num14 * 2);
		effectBindPoint[2] = Encoding.GetEncoding("unicode").GetString(array17, 0, array17.Length);
		s.Read(array2, 0, 2);
		short num15 = BitConverter.ToInt16(array2, 0);
		byte[] array18 = new byte[num15 * 2];
		s.Read(array18, 0, num15 * 2);
		bulletName = Encoding.GetEncoding("unicode").GetString(array18, 0, array18.Length);
		s.Read(array2, 0, 2);
		short num16 = BitConverter.ToInt16(array2, 0);
		byte[] array19 = new byte[num16 * 2];
		s.Read(array19, 0, num16 * 2);
		bulletAlias = Encoding.GetEncoding("unicode").GetString(array19, 0, array19.Length);
		s.Read(array3, 0, 4);
		bulletLifeTime = BitConverter.ToSingle(array3, 0);
		s.Read(array, 0, 1);
		bulletType = array[0];
		s.Read(array2, 0, 2);
		short num17 = BitConverter.ToInt16(array2, 0);
		byte[] array20 = new byte[num17 * 2];
		s.Read(array20, 0, num17 * 2);
		bulletBindPoint = Encoding.GetEncoding("unicode").GetString(array20, 0, array20.Length);
		s.Read(array, 0, 1);
		bulletFollowPos = array[0];
		s.Read(array, 0, 1);
		bulletFollowRot = array[0];
		s.Read(array3, 0, 4);
		bulletID = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		bulletSpeed = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		bulletSkillId = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num18 = BitConverter.ToInt16(array2, 0);
		byte[] array21 = new byte[num18 * 2];
		s.Read(array21, 0, num18 * 2);
		auxControlBehavior = Encoding.GetEncoding("unicode").GetString(array21, 0, array21.Length);
	}
}
