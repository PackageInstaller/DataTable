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

	public static string GetAskRaraIconImg(Rarity p1)
	{
		return p1 switch
		{
			Rarity.Rarity_N => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999991.png@I439999991", 
			Rarity.Rarity_R => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999991.png@I439999991", 
			Rarity.Rarity_SR => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999992.png@I439999992", 
			Rarity.Rarity_SSR => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999993.png@I439999993", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/Icon/Item_ABS/I439999992.png@I439999992", 
		};
	}

	public static void GetAllEnchantItems(List<BagItem> p1, List<BagItem> p2, EnchantmentResonanceInfoFliter p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Tud<BagItem>(ItemType.ItemType_Recipe);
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
				p1.Add(item2);
			}
		}
		foreach (KeyValuePair<int, ConfigDataRecipeInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataRecipeInfo())
		{
			ConfigDataRecipeInfo confReceipt = item3.Value;
			if (!confReceipt.IsComsumed && list.Find((BagItem bagItem) => bagItem.m_itemId == confReceipt.ID) == null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(confReceipt.ID);
				BagItem item = new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, 0);
				p2.Add(item);
			}
		}
	}

	public static bool FliterNoBagItem(ConfigDataRecipeInfo p1, EnchantmentResonanceInfoFliter p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ID);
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
		if (!p2.m_rarityAll)
		{
			if (configDataItemInfo2.Rarity == Rarity.Rarity_SSR && !p2.m_raritySSR)
			{
				return false;
			}
			if (configDataItemInfo2.Rarity == Rarity.Rarity_SR && !p2.m_raritySR)
			{
				return false;
			}
			if (configDataItemInfo2.Rarity == Rarity.Rarity_R && !p2.m_rarityR)
			{
				return false;
			}
			if (configDataItemInfo2.Rarity == Rarity.Rarity_N && !p2.m_rarityN)
			{
				return false;
			}
		}
		if (!p2.m_characterEquipAll)
		{
			if (configDataEnchantmentScrollInfo.Equip == CharacterEquipType.CharacterEquipType_Cuirass && !p2.m_characterCuirass)
			{
				return false;
			}
			if (configDataEnchantmentScrollInfo.Equip == CharacterEquipType.CharacterEquipType_Helmet && !p2.m_characterHelmet)
			{
				return false;
			}
			if (configDataEnchantmentScrollInfo.Equip == CharacterEquipType.CharacterEquipType_Hangings && !p2.m_characterHangings)
			{
				return false;
			}
			if (configDataEnchantmentScrollInfo.Equip == CharacterEquipType.CharacterEquipType_Utensil && !p2.m_characterUtensil)
			{
				return false;
			}
		}
		return true;
	}

	public static void FliterEnchantmentItem(BagItem p1, List<BagItem> p2, BagItem p3, EnchantmentResonanceInfoFliter p4)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(p1.m_itemId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3.m_itemId);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p3.m_itemId);
		if ((p4.m_rarityAll || ((configDataItemInfo.Rarity != Rarity.Rarity_SSR || p4.m_raritySSR) && (configDataItemInfo.Rarity != Rarity.Rarity_SR || p4.m_raritySR) && (configDataItemInfo.Rarity != Rarity.Rarity_R || p4.m_rarityR) && (configDataItemInfo.Rarity != Rarity.Rarity_N || p4.m_rarityN))) && (p4.m_characterEquipAll || ((configDataEnchantmentScrollInfo.Equip != CharacterEquipType.CharacterEquipType_Cuirass || p4.m_characterCuirass) && (configDataEnchantmentScrollInfo.Equip != CharacterEquipType.CharacterEquipType_Helmet || p4.m_characterHelmet) && (configDataEnchantmentScrollInfo.Equip != CharacterEquipType.CharacterEquipType_Hangings || p4.m_characterHangings) && (configDataEnchantmentScrollInfo.Equip != CharacterEquipType.CharacterEquipType_Utensil || p4.m_characterUtensil))) && (p4.m_allRecipeInfo || !p4.m_recipeMatEnough || projectUPlayerContext.GamePlayer._0024UiD(configDataRecipeInfo.NeedItems)))
		{
			p2.Add(p1);
		}
	}

	public static BagItem GetRecipeItemByItemId(int p1)
	{
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(p1);
		if (configDataRecipeInfo == null)
		{
			Debug.LogWarning("in UpdateCenterItem, get confRecipeInfo error!");
			return null;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(configDataRecipeInfo.ComposeDrop, out var p2);
		if (p2 != null && p2.Count > 0)
		{
			return p2.get_Item(0);
		}
		return null;
	}

	public static ConfigDataEnchantmentScrollInfo GetEnchantmentScrollByItemId(int p1)
	{
		BagItem recipeItemByItemId = GetRecipeItemByItemId(p1);
		if (recipeItemByItemId == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(recipeItemByItemId.m_itemId);
	}

	public static int GetDecomposeItemCurrencyCount(BagItem p1, CurrencyType p2, bool p3 = false)
	{
		int num = BagItemHelper._0024RmB(p1);
		if (num == 0)
		{
			return 0;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var p4);
		int num2 = 0;
		foreach (BagItem item in p4)
		{
			if (item.m_type == ItemType.ItemType_Currency)
			{
				ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(item.m_itemId);
				if (configDataCurrencyInfo != null && configDataCurrencyInfo.CurrencyType == p2)
				{
					num2 += item.m_count;
				}
			}
		}
		return p3 ? num2 : (num2 * p1.m_count);
	}

	public static int GetScrollItemCount(BagItem p1)
	{
		int num = 0;
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024SnD())
		{
			foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item2 in item._0024hMd())
			{
				if (item2.Value != null && item2.Value.m_itemId == p1.m_itemId)
				{
					num++;
				}
			}
		}
		return num;
	}

	public static void GetComposeItems(Dictionary<BagItem, int> p1, List<BagItem> p2, ref int p3, ref int p4)
	{
		p2.Clear();
		foreach (KeyValuePair<BagItem, int> item in p1)
		{
			int value = item.Value;
			p3 += value;
			int decomposeItemCurrencyCount = GetDecomposeItemCurrencyCount(item.Key, CurrencyType.CurrencyType_HeavenDust, p3: true);
			decomposeItemCurrencyCount *= value;
			p4 += decomposeItemCurrencyCount;
			CommonLogicUtil.ConvertDropIdToBagItemBase(BagItemHelper._0024RmB(item.Key), out var p5);
			foreach (BagItem reward in p5)
			{
				if (reward.m_type != ItemType.ItemType_Currency || reward.m_itemId != 7)
				{
					reward.m_count *= value;
					BagItem bagItem = p2.Find((BagItem bagItem2) => bagItem2.m_itemId == reward.m_itemId && bagItem2.m_type == reward.m_type);
					if (bagItem != null)
					{
						bagItem.m_count += reward.m_count;
					}
					else
					{
						p2.Add(reward);
					}
				}
			}
		}
	}

	public static void UpdateComposeWorldRedPoint()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulStoneSelect, p2: false))
		{
			UpdateRedPoint();
		}
	}

	public static void UpdateRedPoint()
	{
		UpdateComposeSelectCardRedPoint();
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemCompose, p2: false))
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
		int p = 0;
		bool flag = projectUPlayerContext.GamePlayer.CanTripodSelect(1, p2: false, out p);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_SELECTRECIPE, flag ? 1 : 0);
		return flag;
	}

	private static void UpdateComposeReceiptRedPoint()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeEnchantment, p2: false))
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int p = 0;
		bool flag = false;
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Tud<BagItem>(ItemType.ItemType_Recipe);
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
					string p2 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_RECEIPT_ID, item.m_itemId);
					if (!flag3)
					{
						flag2 = projectUPlayerContext.GamePlayer.CanComposeItem(item.m_itemId, 1, out p);
					}
					Singleton<RedPointSystem>.Instance._0024WPb(p2, flag2 ? 1 : 0);
					if (flag2)
					{
						flag = true;
					}
					p2 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_RECEIPT_NEW_ID, item.m_itemId);
					flag2 = !IsInComposeEnhanctReceiptIds(item);
					Singleton<RedPointSystem>.Instance._0024WPb(p2, flag2 ? 1 : 0);
					if (flag2)
					{
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_RECEIPT, 0);
		}
	}

	private static void UpdateSpeicalReceiptRedPoint()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeSpecial, p2: false))
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int p = 0;
		bool flag = false;
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Tud<BagItem>(ItemType.ItemType_Recipe);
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
					bool flag2 = projectUPlayerContext.GamePlayer.CanComposeItem(item.m_itemId, 1, out p);
					string p2 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_Speical_ID, item.m_itemId);
					Singleton<RedPointSystem>.Instance._0024WPb(p2, flag2 ? 1 : 0);
					if (flag2)
					{
						flag = true;
					}
				}
			}
		}
		if (!flag)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_Speical, 0);
		}
	}

	private static void UpdateComposeWeaponRedPoint()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int p = 0;
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemComposeWeaponAtlas, p2: false))
		{
			return;
		}
		bool flag = false;
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Tud<BagItem>(ItemType.ItemType_WeaponRecipe);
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
				IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024snD(charId);
				bool flag2 = false;
				if (staticActor == null)
				{
					flag2 = false;
				}
				else
				{
					int grade = staticActor._0024JNd().Grade;
					if (weaponGradeInfoByItemId.Grade != grade)
					{
						flag2 = false;
					}
					else if (projectUPlayerContext.GamePlayer._0024kOD(charId, out p) & !IsInComposeWeaponGradeIds(weaponGradeInfoByItemId.ID))
					{
						flag2 = true;
					}
				}
				string p2 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_WEAPON_ID, item.m_itemId);
				Singleton<RedPointSystem>.Instance._0024WPb(p2, flag2 ? 1 : 0);
				if (flag2)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_WEAPON, 0);
		}
	}

	public static void AddComposeEnhantReceiptIds()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Tud<BagItem>(ItemType.ItemType_Recipe);
		if (enumerable == null)
		{
			return;
		}
		foreach (BagItem item in enumerable)
		{
			LocalUserConfig.Instance.AddComposeReceiptId(item.m_itemId);
		}
	}

	public static bool IsInComposeEnhanctReceiptIds(BagItem p1)
	{
		if (p1 == null)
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
			if (array[i] == p1.m_itemId)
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
		int p = 0;
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Tud<BagItem>(ItemType.ItemType_Recipe);
		if (enumerable == null)
		{
			return;
		}
		foreach (BagItem item in enumerable)
		{
			ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(item.m_itemId);
			if (configDataRecipeInfo != null)
			{
				bool flag = projectUPlayerContext.GamePlayer.CanComposeItem(item.m_itemId, 1, out p);
				if (!configDataRecipeInfo.IsComsumed & flag)
				{
					LocalUserConfig.Instance.AddComposeReceiptSelectId(item.m_itemId);
				}
			}
		}
	}

	public static bool IsInComposeEnhanctReceiptSelectIds(BagItem p1)
	{
		if (p1 == null)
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
			if (array[i] == p1.m_itemId)
			{
				return true;
			}
		}
		return false;
	}

	public static void ClearEnhanctReceiptSelectIds()
	{
		List<int> list = ((LocalUserConfig.Instance.Data.ComposeEnhantReceiptSelectIds == null) ? new List<int>() : new List<int>(LocalUserConfig.Instance.Data.ComposeEnhantReceiptSelectIds));
		int p = 0;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in list)
		{
			if (GameStaticVar.gamePlayer.CanComposeItem(item, 1, out p))
			{
				hashSet.Add(item);
			}
		}
		LocalUserConfig.Instance.Data.ComposeEnhantReceiptSelectIds = hashSet.ToArray();
	}

	public static bool IsInComposeWeaponGradeIds(int p1)
	{
		if (p1 == 0)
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
			if (array[i] == p1)
			{
				return true;
			}
		}
		return false;
	}
}
