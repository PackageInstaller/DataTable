using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_Task : DataBase
{
	public int ID;

	public int taskType;

	public string taskNumber;

	public string _name;

	public string _taskDetail;

	public string gotoUI;

	public string goal;

	public string costItem;

	public int rewardId;

	public string rewardShow;

	public int autoComplete;

	public int autoNextStepId;

	public int showCondition;

	public int alwaysShow;

	public string lvLimit;

	public int refreshFlag;

	public string acquireCond;

	public int ext1;

	public int ext2;

	public int playerExp;

	public string name => Localization.Get(_name) ?? string.Empty;

	public string taskDetail => Localization.Get(_taskDetail) ?? string.Empty;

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
		taskType = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		taskNumber = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		_name = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		_taskDetail = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		gotoUI = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		goal = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		costItem = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array2, 0, 4);
		rewardId = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		rewardShow = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array2, 0, 4);
		autoComplete = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		autoNextStepId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		showCondition = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		alwaysShow = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		lvLimit = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array2, 0, 4);
		refreshFlag = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		acquireCond = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 4);
		ext1 = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		ext2 = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		playerExp = BitConverter.ToInt32(array2, 0);
	}
}
