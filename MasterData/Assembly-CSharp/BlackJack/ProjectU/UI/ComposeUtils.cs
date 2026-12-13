using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class ComposeUtils
{
	public const string ReceiptAskNImage = "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999991.png@I439999991";

	public const string ReceiptAskRImage = "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999991.png@I439999991";

	public const string ReceiptAskSRImage = "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999992.png@I439999992";

	public const string ReceiptAskSSRImage = "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999993.png@I439999993";

	public static string GetAskRaraIconImg(Rarity _1)
	{
		return _1 switch
		{
			Rarity.Rarity_N => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999991.png@I439999991", 
			Rarity.Rarity_R => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999991.png@I439999991", 
			Rarity.Rarity_SR => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999992.png@I439999992", 
			Rarity.Rarity_SSR => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999993.png@I439999993", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999992.png@I439999992", 
		};
	}

	public static void GetAllEnchantItems(List<BagItem> _1, List<BagItem> _1, EnchantmentResonanceInfoFliter _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_Recipe);
		List<BagItem> list = new List<BagItem>();
		if (enumerable != null)
		{
			list.AddRange(enumerable);
		}
		foreach (BagItem item2 in list)
		{
			ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(item2.m_itemId);
			BagItem recipeItemByItemId = GetRecipeItemByItemId(item2.m_itemId);
			if (recipeItemByItemId != null && configDataRecipeInfo != null && (!configDataRecipeInfo.IsComsumed || recipeItemByItemId.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll))
			{
				_1.Add(item2);
			}
		}
		foreach (KeyValuePair<int, ConfigDataRecipeInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataRecipeInfo())
		{
			ConfigDataRecipeInfo confReceipt = item3.Value;
			if (!confReceipt.IsComsumed && list.Find((BagItem bagItem) => bagItem.m_itemId == confReceipt.ID) == null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(confReceipt.ID);
				BagItem item = new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, 0);
				_1.Add(item);
			}
		}
	}

	public static bool FliterNoBagItem(ConfigDataRecipeInfo _1, EnchantmentResonanceInfoFliter _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ID);
		if (configDataItemInfo == null)
		{
			return false;
		}
		BagItem recipeItemByItemId = GetRecipeItemByItemId(configDataItemInfo.ID);
		if (recipeItemByItemId == null)
		{
			return false;
		}
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(recipeItemByItemId.m_itemId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(recipeItemByItemId.m_itemId);
		if (!_1.m_rarityAll)
		{
			if (configDataItemInfo2.Rarity == Rarity.Rarity_SSR && !_1.m_raritySSR)
			{
				return false;
			}
			if (configDataItemInfo2.Rarity == Rarity.Rarity_SR && !_1.m_raritySR)
			{
				return false;
			}
			if (configDataItemInfo2.Rarity == Rarity.Rarity_R && !_1.m_rarityR)
			{
				return false;
			}
			if (configDataItemInfo2.Rarity == Rarity.Rarity_N && !_1.m_rarityN)
			{
				return false;
			}
		}
		if (!_1.m_characterEquipAll)
		{
			if (configDataEnchantmentScrollInfo.Equip == CharacterEquipType.CharacterEquipType_Cuirass && !_1.m_characterCuirass)
			{
				return false;
			}
			if (configDataEnchantmentScrollInfo.Equip == CharacterEquipType.CharacterEquipType_Helmet && !_1.m_characterHelmet)
			{
				return false;
			}
			if (configDataEnchantmentScrollInfo.Equip == CharacterEquipType.CharacterEquipType_Hangings && !_1.m_characterHangings)
			{
				return false;
			}
			if (configDataEnchantmentScrollInfo.Equip == CharacterEquipType.CharacterEquipType_Utensil && !_1.m_characterUtensil)
			{
				return false;
			}
		}
		return true;
	}

	public static void FliterEnchantmentItem(BagItem _1, List<BagItem> _1, BagItem _1, EnchantmentResonanceInfoFliter _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(_1.m_itemId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		if ((_1.m_rarityAll || ((configDataItemInfo.Rarity != Rarity.Rarity_SSR || _1.m_raritySSR) && (configDataItemInfo.Rarity != Rarity.Rarity_SR || _1.m_raritySR) && (configDataItemInfo.Rarity != Rarity.Rarity_R || _1.m_rarityR) && (configDataItemInfo.Rarity != Rarity.Rarity_N || _1.m_rarityN))) && (_1.m_characterEquipAll || ((configDataEnchantmentScrollInfo.Equip != CharacterEquipType.CharacterEquipType_Cuirass || _1.m_characterCuirass) && (configDataEnchantmentScrollInfo.Equip != CharacterEquipType.CharacterEquipType_Helmet || _1.m_characterHelmet) && (configDataEnchantmentScrollInfo.Equip != CharacterEquipType.CharacterEquipType_Hangings || _1.m_characterHangings) && (configDataEnchantmentScrollInfo.Equip != CharacterEquipType.CharacterEquipType_Utensil || _1.m_characterUtensil))) && (_1.m_allRecipeInfo || !_1.m_recipeMatEnough || projectUPlayerContext.GamePlayer._0024ShD(configDataRecipeInfo.NeedItems)))
		{
			_1.Add(_1);
		}
	}

	public static BagItem GetRecipeItemByItemId(int _1)
	{
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(_1);
		if (configDataRecipeInfo == null)
		{
			Debug.LogWarning("in UpdateCenterItem, get confRecipeInfo error!");
			return null;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(configDataRecipeInfo.ComposeDrop, out var _2);
		if (_2 != null && _2.Count > 0)
		{
			return _2.get_Item(0);
		}
		return null;
	}

	public static ConfigDataEnchantmentScrollInfo GetEnchantmentScrollByItemId(int _1)
	{
		BagItem recipeItemByItemId = GetRecipeItemByItemId(_1);
		if (recipeItemByItemId == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(recipeItemByItemId.m_itemId);
	}

	public static int GetDecomposeItemCurrencyCount(BagItem _1, CurrencyType _1, bool _1 = false)
	{
		int num = BagItemHelper._0024jLB(_1);
		if (num == 0)
		{
			return 0;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var _2);
		int num2 = 0;
		foreach (BagItem item in _2)
		{
			if (item.m_type == ItemType.ItemType_Currency)
			{
				ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(item.m_itemId);
				if (configDataCurrencyInfo != null && configDataCurrencyInfo.CurrencyType == _1)
				{
					num2 += item.m_count;
				}
			}
		}
		return _1 ? num2 : (num2 * _1.m_count);
	}

	public static int GetScrollItemCount(BagItem _1)
	{
		int num = 0;
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024QmD())
		{
			foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item2 in item._0024fLd())
			{
				if (item2.Value != null && item2.Value.m_itemId == _1.m_itemId)
				{
					num++;
				}
			}
		}
		return num;
	}

	public static void GetComposeItems(Dictionary<BagItem, int> _1, List<BagItem> _1, ref int _1, ref int _1)
	{
		_1.Clear();
		foreach (KeyValuePair<BagItem, int> item in _1)
		{
			int value = item.Value;
			_1 += value;
			int decomposeItemCurrencyCount = GetDecomposeItemCurrencyCount(item.Key, CurrencyType.CurrencyType_HeavenDust, _1: true);
			decomposeItemCurrencyCount *= value;
			_1 += decomposeItemCurrencyCount;
			CommonLogicUtil.ConvertDropIdToBagItemBase(BagItemHelper._0024jLB(item.Key), out var _2);
			foreach (BagItem reward in _2)
			{
				if (reward.m_type != ItemType.ItemType_Currency || reward.m_itemId != 7)
				{
					reward.m_count *= value;
					BagItem bagItem = _1.Find((BagItem bagItem2) => bagItem2.m_itemId == reward.m_itemId && bagItem2.m_type == reward.m_type);
					if (bagItem != null)
					{
						bagItem.m_count += reward.m_count;
					}
					else
					{
						_1.Add(reward);
					}
				}
			}
		}
	}

	public static void UpdateComposeWorldRedPoint()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulStoneSelect, _1: false))
		{
			UpdateRedPoint();
		}
	}

	public static void UpdateRedPoint()
	{
		UpdateComposeSelectCardRedPoint();
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemCompose, _1: false))
		{
			UpdateComposeReceiptRedPoint();
			UpdateSpeicalReceiptRedPoint();
			UpdateComposeWeaponRedPoint();
		}
	}

	private static bool UpdateComposeSelectCardRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return false;
		}
		int  = 0;
		bool flag = projectUPlayerContext.GamePlayer.CanTripodSelect(1, _1: false, out );
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_SELECTRECIPE, flag ? 1 : 0);
		return flag;
	}

	private static void UpdateComposeReceiptRedPoint()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeEnchantment, _1: false))
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int  = 0;
		bool flag = false;
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_Recipe);
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(item.m_itemId);
				BagItem recipeItemByItemId = GetRecipeItemByItemId(item.m_itemId);
				if (configDataRecipeInfo == null || recipeItemByItemId == null)
				{
					continue;
				}
				bool flag2 = false;
				if (!configDataRecipeInfo.IsComsumed || recipeItemByItemId.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll)
				{
					bool flag3 = IsInComposeEnhanctReceiptSelectIds(item);
					string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_RECEIPT_ID, item.m_itemId);
					if (!flag3)
					{
						flag2 = projectUPlayerContext.GamePlayer.CanComposeItem(item.m_itemId, 1, out );
					}
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0);
					if (flag2)
					{
						flag = true;
					}
					text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_RECEIPT_NEW_ID, item.m_itemId);
					flag2 = !IsInComposeEnhanctReceiptIds(item);
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0);
					if (flag2)
					{
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_RECEIPT, 0);
		}
	}

	private static void UpdateSpeicalReceiptRedPoint()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeSpecial, _1: false))
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int  = 0;
		bool flag = false;
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_Recipe);
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(item.m_itemId);
				BagItem recipeItemByItemId = GetRecipeItemByItemId(item.m_itemId);
				if (configDataRecipeInfo == null || recipeItemByItemId == null)
				{
					continue;
				}
				BagType bagTypeByItemType = UIUtility.GetBagTypeByItemType(recipeItemByItemId.m_type);
				if (configDataRecipeInfo.IsComsumed && bagTypeByItemType == BagType.BagType_Special)
				{
					bool flag2 = projectUPlayerContext.GamePlayer.CanComposeItem(item.m_itemId, 1, out );
					string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_Speical_ID, item.m_itemId);
					Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0);
					if (flag2)
					{
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_Speical, 0);
		}
	}

	private static void UpdateComposeWeaponRedPoint()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int  = 0;
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeWeaponAtlas, _1: false))
		{
			return;
		}
		bool flag = false;
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_WeaponRecipe);
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataWeaponGradeInfo weaponGradeInfoByItemId = CharacterUtil.GetWeaponGradeInfoByItemId(item.m_itemId);
				if (weaponGradeInfoByItemId == null)
				{
					continue;
				}
				int charId = weaponGradeInfoByItemId.CharId;
				IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(charId);
				bool flag2 = false;
				if (staticActor == null)
				{
					flag2 = false;
				}
				else
				{
					int grade = staticActor._0024HMd().Grade;
					if (weaponGradeInfoByItemId.Grade != grade)
					{
						flag2 = false;
					}
					else if (projectUPlayerContext.GamePlayer._0024iND(charId, out ) & !IsInComposeWeaponGradeIds(weaponGradeInfoByItemId.ID))
					{
						flag2 = true;
					}
				}
				string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_WEAPON_ID, item.m_itemId);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0);
				if (flag2)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_WEAPON, 0);
		}
	}

	public static void AddComposeEnhantReceiptIds()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_Recipe);
		if (enumerable == null)
		{
			return;
		}
		foreach (BagItem item in enumerable)
		{
			LocalUserConfig.Instance.AddComposeReceiptId(item.m_itemId);
		}
	}

	public static bool IsInComposeEnhanctReceiptIds(BagItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int[] composeEnhantReceiptIds = LocalUserConfig.Instance.Data.ComposeEnhantReceiptIds;
		if (composeEnhantReceiptIds == null)
		{
			return false;
		}
		int[] array = composeEnhantReceiptIds;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == _1.m_itemId)
			{
				return true;
			}
		}
		return false;
	}

	public static void AddComposeEnhantReceiptSelectIds()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		int  = 0;
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Rtd<BagItem>(ItemType.ItemType_Recipe);
		if (enumerable == null)
		{
			return;
		}
		foreach (BagItem item in enumerable)
		{
			ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(item.m_itemId);
			if (configDataRecipeInfo != null)
			{
				bool flag = projectUPlayerContext.GamePlayer.CanComposeItem(item.m_itemId, 1, out );
				if (!configDataRecipeInfo.IsComsumed & flag)
				{
					LocalUserConfig.Instance.AddComposeReceiptSelectId(item.m_itemId);
				}
			}
		}
	}

	public static bool IsInComposeEnhanctReceiptSelectIds(BagItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int[] composeEnhantReceiptSelectIds = LocalUserConfig.Instance.Data.ComposeEnhantReceiptSelectIds;
		if (composeEnhantReceiptSelectIds == null)
		{
			return false;
		}
		int[] array = composeEnhantReceiptSelectIds;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == _1.m_itemId)
			{
				return true;
			}
		}
		return false;
	}

	public static void ClearEnhanctReceiptSelectIds()
	{
		List<int> list = ((LocalUserConfig.Instance.Data.ComposeEnhantReceiptSelectIds == null) ? new List<int>() : new List<int>(LocalUserConfig.Instance.Data.ComposeEnhantReceiptSelectIds));
		int  = 0;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in list)
		{
			if (GameStaticVar.gamePlayer.CanComposeItem(item, 1, out ))
			{
				hashSet.Add(item);
			}
		}
		LocalUserConfig.Instance.Data.ComposeEnhantReceiptSelectIds = hashSet.ToArray();
	}

	public static bool IsInComposeWeaponGradeIds(int _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		int[] composeWeaponGradeIds = LocalUserConfig.Instance.Data.ComposeWeaponGradeIds;
		if (composeWeaponGradeIds == null)
		{
			return false;
		}
		int[] array = composeWeaponGradeIds;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == _1)
			{
				return true;
			}
		}
		return false;
	}
}
