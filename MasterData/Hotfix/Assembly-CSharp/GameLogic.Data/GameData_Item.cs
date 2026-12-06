using System;
using System.IO;
using System.Text;
using Framework.Data;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.Data;

public class GameData_Item : DataBase
{
	public int ID;

	public string _name;

	public string icon;

	public string _intro;

	public string _desc;

	public int itemSort;

	public int itemType;

	public int showType;

	public int itemSortType;

	public int itemGachaType;

	public int rare;

	public int overlap;

	public int maxquantity;

	public int canSell;

	public int forceUse;

	public int batchUse;

	public string extraTip;

	public string extraTipDesc;

	public int isLock;

	public string decomposeGet;

	public string _getDesc;

	public string gotoUI;

	public int exchangeId;

	public int Hint;

	public Sprite Icon => MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(icon);

	public Sprite Coin => MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(icon);

	public Sprite SuitIcon => MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(icon);

	public int ItemNum => Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(ID);

	public Sprite RewardBg => MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite("RewardBg" + rare);

	public Sprite TypeIcon
	{
		get
		{
			if (itemType == 103)
			{
				return SuitIcon;
			}
			return Icon;
		}
	}

	public string name => Localization.Get(_name) ?? string.Empty;

	public string intro => Localization.Get(_intro) ?? string.Empty;

	public string desc => Localization.Get(_desc) ?? string.Empty;

	public string getDesc => Localization.Get(_getDesc) ?? string.Empty;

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
		_name = Encoding.GetEncoding("unicode").GetString(array3, 0, array3.Length);
		s.Read(array, 0, 2);
		short num2 = BitConverter.ToInt16(array, 0);
		byte[] array4 = new byte[num2 * 2];
		s.Read(array4, 0, num2 * 2);
		icon = Encoding.GetEncoding("unicode").GetString(array4, 0, array4.Length);
		s.Read(array, 0, 2);
		short num3 = BitConverter.ToInt16(array, 0);
		byte[] array5 = new byte[num3 * 2];
		s.Read(array5, 0, num3 * 2);
		_intro = Encoding.GetEncoding("unicode").GetString(array5, 0, array5.Length);
		s.Read(array, 0, 2);
		short num4 = BitConverter.ToInt16(array, 0);
		byte[] array6 = new byte[num4 * 2];
		s.Read(array6, 0, num4 * 2);
		_desc = Encoding.GetEncoding("unicode").GetString(array6, 0, array6.Length);
		s.Read(array2, 0, 4);
		itemSort = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		itemType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		showType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		itemSortType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		itemGachaType = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		rare = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		overlap = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		maxquantity = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		canSell = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		forceUse = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		batchUse = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num5 = BitConverter.ToInt16(array, 0);
		byte[] array7 = new byte[num5 * 2];
		s.Read(array7, 0, num5 * 2);
		extraTip = Encoding.GetEncoding("unicode").GetString(array7, 0, array7.Length);
		s.Read(array, 0, 2);
		short num6 = BitConverter.ToInt16(array, 0);
		byte[] array8 = new byte[num6 * 2];
		s.Read(array8, 0, num6 * 2);
		extraTipDesc = Encoding.GetEncoding("unicode").GetString(array8, 0, array8.Length);
		s.Read(array2, 0, 4);
		isLock = BitConverter.ToInt32(array2, 0);
		s.Read(array, 0, 2);
		short num7 = BitConverter.ToInt16(array, 0);
		byte[] array9 = new byte[num7 * 2];
		s.Read(array9, 0, num7 * 2);
		decomposeGet = Encoding.GetEncoding("unicode").GetString(array9, 0, array9.Length);
		s.Read(array, 0, 2);
		short num8 = BitConverter.ToInt16(array, 0);
		byte[] array10 = new byte[num8 * 2];
		s.Read(array10, 0, num8 * 2);
		_getDesc = Encoding.GetEncoding("unicode").GetString(array10, 0, array10.Length);
		s.Read(array, 0, 2);
		short num9 = BitConverter.ToInt16(array, 0);
		byte[] array11 = new byte[num9 * 2];
		s.Read(array11, 0, num9 * 2);
		gotoUI = Encoding.GetEncoding("unicode").GetString(array11, 0, array11.Length);
		s.Read(array2, 0, 4);
		exchangeId = BitConverter.ToInt32(array2, 0);
		s.Read(array2, 0, 4);
		Hint = BitConverter.ToInt32(array2, 0);
	}
}
