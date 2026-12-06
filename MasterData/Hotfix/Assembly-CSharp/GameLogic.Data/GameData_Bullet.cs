using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_Bullet : DataBase
{
	public int[] atkType = new int[2];

	public string[] _atkParam = new string[2];

	public int[] atkFactor = new int[2];

	public int[] buffID = new int[4];

	public float[] buffTime = new float[4];

	public int ID;

	public byte target;

	public int type;

	public int result;

	public byte supressArmorLevel;

	public byte supressInvincibleLevel;

	public byte hitStrikeTrigger;

	public byte auxInvokeCounter;

	public int damageType;

	public int elementEndureType;

	public int elementEndureValue;

	public int toughnessFactor;

	public int buffGroupId;

	public float buffGroupTime;

	public int attackRpInc;

	public int attackStaminiaInc;

	public int attackSlpInc;

	public int attackCombatRankInc;

	public int hitRpInc;

	public int hitQpInc;

	public int hitSlpInc;

	public int hitHpInc;

	public string summonAttribTransRatio;

	public int shieldBreakRatio;

	public string mechId;

	public string rageBalls;

	public int checksum;

	public string[] atkParam => _atkParam;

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
		s.Read(array, 0, 1);
		target = array[0];
		s.Read(array3, 0, 4);
		type = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		result = BitConverter.ToInt32(array3, 0);
		s.Read(array, 0, 1);
		supressArmorLevel = array[0];
		s.Read(array, 0, 1);
		supressInvincibleLevel = array[0];
		s.Read(array, 0, 1);
		hitStrikeTrigger = array[0];
		s.Read(array, 0, 1);
		auxInvokeCounter = array[0];
		s.Read(array3, 0, 4);
		damageType = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		atkType[0] = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num = BitConverter.ToInt16(array2, 0);
		byte[] array4 = new byte[num * 2];
		s.Read(array4, 0, num * 2);
		atkParam[0] = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array3, 0, 4);
		atkFactor[0] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		atkType[1] = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num2 = BitConverter.ToInt16(array2, 0);
		byte[] array5 = new byte[num2 * 2];
		s.Read(array5, 0, num2 * 2);
		atkParam[1] = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array3, 0, 4);
		atkFactor[1] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		elementEndureType = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		elementEndureValue = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		toughnessFactor = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		buffID[0] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		buffTime[0] = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		buffID[1] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		buffTime[1] = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		buffID[2] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		buffTime[2] = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		buffID[3] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		buffTime[3] = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		buffGroupId = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		buffGroupTime = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		attackRpInc = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		attackStaminiaInc = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		attackSlpInc = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		attackCombatRankInc = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		hitRpInc = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		hitQpInc = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		hitSlpInc = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		hitHpInc = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num3 = BitConverter.ToInt16(array2, 0);
		byte[] array6 = new byte[num3 * 2];
		s.Read(array6, 0, num3 * 2);
		summonAttribTransRatio = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array3, 0, 4);
		shieldBreakRatio = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num4 = BitConverter.ToInt16(array2, 0);
		byte[] array7 = new byte[num4 * 2];
		s.Read(array7, 0, num4 * 2);
		mechId = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 2);
		short num5 = BitConverter.ToInt16(array2, 0);
		byte[] array8 = new byte[num5 * 2];
		s.Read(array8, 0, num5 * 2);
		rageBalls = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array3, 0, 4);
		checksum = BitConverter.ToInt32(array3, 0);
	}
}
