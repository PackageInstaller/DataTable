using System.Collections.Generic;
using CfgTable;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIPet
{
	private static List<string> _localizedGetStrSortTypes;

	private static List<string> _localizedGetStrMergeSortTypes;

	public static readonly Color PetColorBarBlue = new Color32(0, 208, byte.MaxValue, byte.MaxValue);

	public static readonly Color PetColorBarPurple = new Color32(245, 0, byte.MaxValue, byte.MaxValue);

	public static readonly Color PetColorBarGold = new Color32(byte.MaxValue, 248, 0, byte.MaxValue);

	public static Quaternion PetUIModelQuaternion = Quaternion.Euler(0f, -15f, 0f);

	public static readonly int PetHatchingEffectId = 100040;

	public static readonly int PetHatchEndEffectId = 100041;

	public static readonly int PabilityGroupNum = 3;

	public static readonly int NoticeCid_PetFreedom = 20071;

	public static readonly int NoticeCid_SlotUnlockLv = 20072;

	public static readonly int NoticeCid_GroupUnlockLv = 20073;

	public static readonly int NoticeCid_SlotUnlockItem = 20074;

	public static readonly int NoticeCid_MixPet = 20090;

	public static readonly int NoticeCid_MixPetSelect = 20092;

	public static readonly int NoticeCid_PetBagFull = 20091;

	public static readonly int NoticeCid_PetCantFree = 20096;

	public static readonly int NoticeCid_PetCantMerge = 20095;

	public static readonly int NoticeCid_PetCantFreeWorn = 20118;

	public static readonly int NoticeCid_PetLock = 20121;

	public static readonly int NoticeCid_PetUnLock = 20122;

	public static readonly int NoticeCid_PetIncurbate = 20167;

	public static readonly int NoticeCid_PetDiscard = 20168;

	public static readonly int NoticeCid_PetDiscard2 = 20169;

	public static readonly int NoticeCid_PetIncubateError = 20170;

	public static List<string> GetStrSortTypes
	{
		get
		{
			List<string> list = _localizedGetStrSortTypes;
			if (list == null)
			{
				list = new List<string>
				{
					UIAPI.GetText(1000067),
					UIAPI.GetText(1000186),
					UIAPI.GetText(1000065)
				};
				_localizedGetStrSortTypes = list;
			}
			return list;
		}
		set
		{
			_localizedGetStrSortTypes = value;
		}
	}

	public static List<string> GetStrMergeSortTypes
	{
		get
		{
			List<string> list = _localizedGetStrMergeSortTypes;
			if (list == null)
			{
				list = new List<string>
				{
					UIAPI.GetText(1000067),
					UIAPI.GetText(1000186)
				};
				_localizedGetStrMergeSortTypes = list;
			}
			return list;
		}
		set
		{
			_localizedGetStrMergeSortTypes = value;
		}
	}

	public static string GetStrInitialCoolDown(int cooldown)
	{
		if (cooldown == 0)
		{
			return UIAPI.GetText(1000177);
		}
		return string.Format(UIAPI.GetText(1000178), cooldown);
	}

	public static string GetStrCoolDown(int cooldown)
	{
		if (cooldown == 0)
		{
			return UIAPI.GetText(1000179);
		}
		return string.Format(UIAPI.GetText(1000180), cooldown);
	}

	public static string GetStrType(PetType type)
	{
		return type switch
		{
			PetType.OriginalSin => UIAPI.GetText(1000181), 
			PetType.Forest => UIAPI.GetText(1000166), 
			PetType.Abyss => UIAPI.GetText(1000165), 
			_ => "", 
		};
	}

	public static string GetImgType(PetType type)
	{
		return type switch
		{
			PetType.OriginalSin => "Res/05_Images/Sprite/Icon_Type/UIPetFilter_Icon05.png", 
			PetType.Forest => "Res/05_Images/Sprite/Icon_Type/UIPetFilter_Icon04.png", 
			PetType.Abyss => "Res/05_Images/Sprite/Icon_Type/UIPetFilter_Icon06.png", 
			_ => "", 
		};
	}

	public static string GetPetTypeBgSmall(PetType type)
	{
		return type switch
		{
			PetType.OriginalSin => "Res/05_Images/Sprite/ComImage/PetTypeBg_01.png", 
			PetType.Forest => "Res/05_Images/Sprite/ComImage/PetTypeBg_02.png", 
			PetType.Abyss => "Res/05_Images/Sprite/ComImage/PetTypeBg_03.png", 
			_ => "", 
		};
	}

	public static string GetPetTypeBgBig(PetType type)
	{
		return type switch
		{
			PetType.OriginalSin => "Res/05_Images/Sprite/ComImage/PetTypeBigBg_01.png", 
			PetType.Forest => "Res/05_Images/Sprite/ComImage/PetTypeBigBg_02.png", 
			PetType.Abyss => "Res/05_Images/Sprite/ComImage/PetTypeBigBg_03.png", 
			_ => "", 
		};
	}

	public static string GetStrFilterStatus(int status)
	{
		return ((PetFilterStatus)status) switch
		{
			PetFilterStatus.All => UIAPI.GetText(1000018), 
			PetFilterStatus.Wear => UIAPI.GetText(1000182), 
			PetFilterStatus.UnWear => UIAPI.GetText(1000183), 
			PetFilterStatus.Lock => UIAPI.GetText(1000184), 
			PetFilterStatus.Unlocked => UIAPI.GetText(1000185), 
			_ => "", 
		};
	}

	public static string GetStrFilterWear(int state)
	{
		return ((PetFiterWearType)state) switch
		{
			PetFiterWearType.UnWear => UIAPI.GetText(1000183), 
			PetFiterWearType.Wear => UIAPI.GetText(1000182), 
			_ => "", 
		};
	}

	public static string GetImgFilterWear(int state)
	{
		return ((PetFiterWearType)state) switch
		{
			PetFiterWearType.UnWear => "Res/05_Images/Sprite/UIPet/UIPetFilter_Icon07.png", 
			PetFiterWearType.Wear => "Res/05_Images/Sprite/UIPet/UIPetFilter_Icon08.png", 
			_ => "", 
		};
	}

	public static string GetStrFilterLock(int state)
	{
		return ((PetFiterLockType)state) switch
		{
			PetFiterLockType.Unlocked => UIAPI.GetText(1000185), 
			PetFiterLockType.Lock => UIAPI.GetText(1000184), 
			_ => "", 
		};
	}

	public static string GetImgFilterLock(int state)
	{
		return ((PetFiterLockType)state) switch
		{
			PetFiterLockType.Unlocked => "Res/05_Images/Sprite/UIPet/UIPetFilter_Icon09.png", 
			PetFiterLockType.Lock => "Res/05_Images/Sprite/UIPet/UIPetFilter_Icon10.png", 
			_ => "", 
		};
	}

	public static string GetOrderName(int index)
	{
		return APICommon.GetOrderName(index);
	}

	public static string GetStrSortType(int type)
	{
		return ((PetSortType)type) switch
		{
			PetSortType.Lv => UIAPI.GetText(1000067), 
			PetSortType.CreateTime => UIAPI.GetText(1000186), 
			PetSortType.Type => UIAPI.GetText(1000065), 
			_ => "", 
		};
	}

	public static string GetPetNameCountOutOfLimitError(string strName)
	{
		return string.Format(UIAPI.GetText(1000187), TableCenter.global.PetNameMaxLen);
	}

	public static string GetPetNameNullError()
	{
		return UIAPI.GetText(1000188);
	}

	public static string GetPetHatchingQualityName(int quality)
	{
		return quality switch
		{
			2 => UIAPI.GetText(1000181), 
			3 => UIAPI.GetText(1000189), 
			4 => UIAPI.GetText(1000190), 
			5 => UIAPI.GetText(1000191), 
			_ => UIAPI.GetText(1000018), 
		};
	}

	public static Color GetPetColorBarColor(int tier, Color defaultColor)
	{
		return tier switch
		{
			1 => PetColorBarBlue, 
			2 => PetColorBarPurple, 
			3 => PetColorBarGold, 
			_ => defaultColor, 
		};
	}
}
