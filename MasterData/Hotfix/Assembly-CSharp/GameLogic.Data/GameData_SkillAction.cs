using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_SkillAction : DataBase
{
	public string[] _opHint = new string[3];

	public int ID;

	public string name;

	public string icon;

	public int auxID;

	public string actionName;

	public int targetScheme;

	public int turnScheme;

	public int turnSmooth;

	public float turnSmoothLerp;

	public string turnBindpointName;

	public int turnBindpointSmooth;

	public int turnBindpointAngleLimit;

	public float targetPriorRange;

	public float targetPriorRangeAngle;

	public float targetRange;

	public int attackAngle;

	public float shiftSpeed;

	public int priority;

	public string[] opHint => _opHint;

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
		name = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		icon = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 4);
		auxID = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		actionName = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 4);
		targetScheme = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		turnScheme = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		turnSmooth = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		turnSmoothLerp = BitConverter.ToSingle(array2, 0);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		turnBindpointName = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		turnBindpointSmooth = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		turnBindpointAngleLimit = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		targetPriorRange = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		targetPriorRangeAngle = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		targetRange = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		attackAngle = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		shiftSpeed = BitConverter.ToSingle(array2, 0);
		s.Read(array2, 0, 4);
		priority = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		opHint[0] = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		opHint[1] = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		opHint[2] = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
	}
}
