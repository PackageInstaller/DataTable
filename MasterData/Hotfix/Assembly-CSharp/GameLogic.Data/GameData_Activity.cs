using System;
using System.IO;
using System.Text;
using Framework.Data;

namespace GameLogic.Data;

public class GameData_Activity : DataBase
{
	public int ID;

	public int type;

	public int subType;

	public int showType;

	public string subActivitys;

	public string start_date;

	public string end_date;

	public string _activity_name;

	public string _des;

	public string des_pos;

	public string route_activitybanner;

	public string gotoUI;

	public string route_mainbanner;

	public int systemopen;

	public int shop;

	public int recharge;

	public string activity_name => Localization.Get(_activity_name) ?? string.Empty;

	public string des => Localization.Get(_des) ?? string.Empty;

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
		type = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		subType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		showType = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num = BitConverter.ToInt16(array, 0);
		byte[] array3 = new byte[num * 2];
		s.Read(array3, 0, num * 2);
		subActivitys = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		start_date = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		end_date = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		_activity_name = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		_des = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		des_pos = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		route_activitybanner = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		gotoUI = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		route_mainbanner = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 4);
		systemopen = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		shop = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		recharge = BitConverter.ToInt32(array2, 0);
	}
}
