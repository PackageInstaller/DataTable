using System;
using System.IO;
using System.Text;
using Framework.Data;
using GameLogic.Helper;

namespace GameLogic.Data;

public class GameData_Skill : DataBase
{
	public int[] action = new int[10];

	public int[] ConsumeItemId = new int[3];

	public int[] ConsumeItemNum = new int[3];

	public int ID;

	public string _name;

	public string desc;

	public string _descEffect;

	public string descEffect2;

	public string icon;

	public int showType;

	public string alias;

	public int type;

	public int pressType;

	public int resultType;

	public int unlock;

	public string auxUnlockParam;

	public byte coolDownType;

	public int cd;

	public int launchRp;

	public int rp;

	public int slp;

	public int maxUsageCount;

	public int aloneConsumeItemId;

	public int aloneConsumeItemNum;

	public int tutorialId;

	public string videoName;

	public int factorTotal;

	public string AuxUnlockParam => GLMisc.GetUnlockString(auxUnlockParam);

	public string name => Localization.Get(_name) ?? string.Empty;

	public string descEffect => Localization.Get(_descEffect) ?? string.Empty;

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
		_name = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array2, 0, 2);
		short num2 = BitConverter.ToInt16(array2, 0);
		byte[] array5 = new byte[num2 * 2];
		s.Read(array5, 0, num2 * 2);
		desc = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array2, 0, 2);
		short num3 = BitConverter.ToInt16(array2, 0);
		byte[] array6 = new byte[num3 * 2];
		s.Read(array6, 0, num3 * 2);
		_descEffect = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 2);
		short num4 = BitConverter.ToInt16(array2, 0);
		byte[] array7 = new byte[num4 * 2];
		s.Read(array7, 0, num4 * 2);
		descEffect2 = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array2, 0, 2);
		short num5 = BitConverter.ToInt16(array2, 0);
		byte[] array8 = new byte[num5 * 2];
		s.Read(array8, 0, num5 * 2);
		icon = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array3, 0, 4);
		showType = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num6 = BitConverter.ToInt16(array2, 0);
		byte[] array9 = new byte[num6 * 2];
		s.Read(array9, 0, num6 * 2);
		alias = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array3, 0, 4);
		type = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		pressType = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		resultType = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		unlock = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num7 = BitConverter.ToInt16(array2, 0);
		byte[] array10 = new byte[num7 * 2];
		s.Read(array10, 0, num7 * 2);
		auxUnlockParam = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array3, 0, 4);
		action[0] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[1] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[2] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[3] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[4] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[5] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[6] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[7] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[8] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		action[9] = BitConverter.ToInt32(array3, 0);
		s.Read(array, 0, 1);
		coolDownType = array[0];
		s.Read(array3, 0, 4);
		cd = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		launchRp = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		rp = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		slp = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		maxUsageCount = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		ConsumeItemId[0] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		ConsumeItemNum[0] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		ConsumeItemId[1] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		ConsumeItemNum[1] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		ConsumeItemId[2] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		ConsumeItemNum[2] = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		aloneConsumeItemId = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		aloneConsumeItemNum = BitConverter.ToInt32(array3, 0);
		s.Read(array3, 0, 4);
		tutorialId = BitConverter.ToInt32(array3, 0);
		s.Read(array2, 0, 2);
		short num8 = BitConverter.ToInt16(array2, 0);
		byte[] array11 = new byte[num8 * 2];
		s.Read(array11, 0, num8 * 2);
		videoName = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array3, 0, 4);
		factorTotal = BitConverter.ToInt32(array3, 0);
	}
}
