using System;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_Buff : DataBase
{
	public string[] _effectName = new string[3];

	public string[] _bindPoint = new string[3];

	public int[] intParam = new int[4];

	public float[] floatParam = new float[4];

	public string[] _stringParam = new string[4];

	public int ID;

	public string name;

	public string desc;

	public string icon;

	public string buffAlias;

	public string font;

	public string _rankshow;

	public float life;

	public float maxLife;

	public int maxCount;

	public string levelSource;

	public string buffTransfer;

	public string buffEffectTarget;

	public int tickType;

	public int overlyingType;

	public string effectAlias;

	public string matMod;

	public string matMod2;

	public byte type;

	public byte show;

	public byte qteType;

	public byte instant;

	public float cycle;

	public string LevelSource => GLMisc.GetUnlockString(levelSource);

	public string[] effectName => _effectName;

	public string[] bindPoint => _bindPoint;

	public string[] stringParam => _stringParam;

	public string rankshow => Localization.Get(_rankshow) ?? string.Empty;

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
		name = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 2);
		short num2 = BitConverter.ToInt16(array2, 0);
		byte[] array5 = new byte[num2 * 2];
		s.Read(array5, 0, num2 * 2);
		desc = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 2);
		short num3 = BitConverter.ToInt16(array2, 0);
		byte[] array6 = new byte[num3 * 2];
		s.Read(array6, 0, num3 * 2);
		icon = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 2);
		short num4 = BitConverter.ToInt16(array2, 0);
		byte[] array7 = new byte[num4 * 2];
		s.Read(array7, 0, num4 * 2);
		buffAlias = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 2);
		short num5 = BitConverter.ToInt16(array2, 0);
		byte[] array8 = new byte[num5 * 2];
		s.Read(array8, 0, num5 * 2);
		font = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array2, 0, 2);
		short num6 = BitConverter.ToInt16(array2, 0);
		byte[] array9 = new byte[num6 * 2];
		s.Read(array9, 0, num6 * 2);
		_rankshow = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array3, 0, 4);
		life = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		maxLife = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		maxCount = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num7 = BitConverter.ToInt16(array2, 0);
		byte[] array10 = new byte[num7 * 2];
		s.Read(array10, 0, num7 * 2);
		levelSource = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array2, 0, 2);
		short num8 = BitConverter.ToInt16(array2, 0);
		byte[] array11 = new byte[num8 * 2];
		s.Read(array11, 0, num8 * 2);
		buffTransfer = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 2);
		short num9 = BitConverter.ToInt16(array2, 0);
		byte[] array12 = new byte[num9 * 2];
		s.Read(array12, 0, num9 * 2);
		buffEffectTarget = Encoding.GetEncoding("unicode").GetString(array12, 0, array12.Length);
		s.Read(array3, 0, 4);
		tickType = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		overlyingType = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num10 = BitConverter.ToInt16(array2, 0);
		byte[] array13 = new byte[num10 * 2];
		s.Read(array13, 0, num10 * 2);
		effectAlias = Encoding.GetEncoding("unicode").GetString(array13, 0, array13.Length);
		s.Read(array2, 0, 2);
		short num11 = BitConverter.ToInt16(array2, 0);
		byte[] array14 = new byte[num11 * 2];
		s.Read(array14, 0, num11 * 2);
		effectName[0] = Encoding.GetEncoding("unicode").GetString(array14, 0, array14.Length);
		s.Read(array2, 0, 2);
		short num12 = BitConverter.ToInt16(array2, 0);
		byte[] array15 = new byte[num12 * 2];
		s.Read(array15, 0, num12 * 2);
		bindPoint[0] = Encoding.GetEncoding("unicode").GetString(array15, 0, array15.Length);
		s.Read(array2, 0, 2);
		short num13 = BitConverter.ToInt16(array2, 0);
		byte[] array16 = new byte[num13 * 2];
		s.Read(array16, 0, num13 * 2);
		effectName[1] = Encoding.GetEncoding("unicode").GetString(array16, 0, array16.Length);
		s.Read(array2, 0, 2);
		short num14 = BitConverter.ToInt16(array2, 0);
		byte[] array17 = new byte[num14 * 2];
		s.Read(array17, 0, num14 * 2);
		bindPoint[1] = Encoding.GetEncoding("unicode").GetString(array17, 0, array17.Length);
		s.Read(array2, 0, 2);
		short num15 = BitConverter.ToInt16(array2, 0);
		byte[] array18 = new byte[num15 * 2];
		s.Read(array18, 0, num15 * 2);
		effectName[2] = Encoding.GetEncoding("unicode").GetString(array18, 0, array18.Length);
		s.Read(array2, 0, 2);
		short num16 = BitConverter.ToInt16(array2, 0);
		byte[] array19 = new byte[num16 * 2];
		s.Read(array19, 0, num16 * 2);
		bindPoint[2] = Encoding.GetEncoding("unicode").GetString(array19, 0, array19.Length);
		s.Read(array2, 0, 2);
		short num17 = BitConverter.ToInt16(array2, 0);
		byte[] array20 = new byte[num17 * 2];
		s.Read(array20, 0, num17 * 2);
		matMod = Encoding.GetEncoding("unicode").GetString(array20, 0, array20.Length);
		s.Read(array2, 0, 2);
		short num18 = BitConverter.ToInt16(array2, 0);
		byte[] array21 = new byte[num18 * 2];
		s.Read(array21, 0, num18 * 2);
		matMod2 = Encoding.GetEncoding("unicode").GetString(array21, 0, array21.Length);
		s.Read(array, 0, 1);
		type = array[0];
		s.Read(array, 0, 1);
		show = array[0];
		s.Read(array, 0, 1);
		qteType = array[0];
		s.Read(array, 0, 1);
		instant = array[0];
		s.Read(array3, 0, 4);
		cycle = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		intParam[0] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		intParam[1] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		intParam[2] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		intParam[3] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		floatParam[0] = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		floatParam[1] = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		floatParam[2] = BitConverter.ToSingle(array3, 0);
		s.Read(array3, 0, 4);
		floatParam[3] = BitConverter.ToSingle(array3, 0);
		s.Read(array2, 0, 2);
		short num19 = BitConverter.ToInt16(array2, 0);
		byte[] array22 = new byte[num19 * 2];
		s.Read(array22, 0, num19 * 2);
		stringParam[0] = Encoding.GetEncoding("unicode").GetString(array22, 0, array22.Length);
		s.Read(array2, 0, 2);
		short num20 = BitConverter.ToInt16(array2, 0);
		byte[] array23 = new byte[num20 * 2];
		s.Read(array23, 0, num20 * 2);
		stringParam[1] = Encoding.GetEncoding("unicode").GetString(array23, 0, array23.Length);
		s.Read(array2, 0, 2);
		short num21 = BitConverter.ToInt16(array2, 0);
		byte[] array24 = new byte[num21 * 2];
		s.Read(array24, 0, num21 * 2);
		stringParam[2] = Encoding.GetEncoding("unicode").GetString(array24, 0, array24.Length);
		s.Read(array2, 0, 2);
		short num22 = BitConverter.ToInt16(array2, 0);
		byte[] array25 = new byte[num22 * 2];
		s.Read(array25, 0, num22 * 2);
		stringParam[3] = Encoding.GetEncoding("unicode").GetString(array25, 0, array25.Length);
	}
}
