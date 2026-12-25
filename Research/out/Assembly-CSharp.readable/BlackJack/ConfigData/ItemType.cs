using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ItemType
{
	[OriginalName("ItemType_Unknow")]
	ItemType_Unknow = 0,
	[OriginalName("ItemType_CharacterFragment")]
	ItemType_CharacterFragment = 1,
	[OriginalName("ItemType_Item")]
	ItemType_Item = 2,
	[OriginalName("ItemType_Material")]
	ItemType_Material = 3,
	[OriginalName("ItemType_Soul")]
	ItemType_Soul = 4,
	[OriginalName("ItemType_Character")]
	ItemType_Character = 5,
	[OriginalName("ItemType_EnchantmentScroll")]
	ItemType_EnchantmentScroll = 6,
	[OriginalName("ItemType_Currency")]
	ItemType_Currency = 7,
	[OriginalName("ItemType_SpecialItem")]
	ItemType_SpecialItem = 8,
	[OriginalName("ItemType_Recipe")]
	ItemType_Recipe = 9,
	[OriginalName("ItemType_WeaponRecipe")]
	ItemType_WeaponRecipe = 11,
	[OriginalName("ItemType_MountainArtifact")]
	ItemType_MountainArtifact = 12,
	[OriginalName("ItemType_CharacterSkin")]
	ItemType_CharacterSkin = 14,
	[OriginalName("ItemType_Voucher")]
	ItemType_Voucher = 15,
	[OriginalName("ItemType_HomeIngredient")]
	ItemType_HomeIngredient = 16,
	[OriginalName("ItemType_HomeMaterial")]
	ItemType_HomeMaterial = 17,
	[OriginalName("ItemType_HomeFood")]
	ItemType_HomeFood = 18,
	[OriginalName("ItemType_HomeSceneCustomizeObject")]
	ItemType_HomeSceneCustomizeObject = 19,
	[OriginalName("ItemType_HomeCookingRecipes")]
	ItemType_HomeCookingRecipes = 20,
	[OriginalName("ItemType_HomeSeed")]
	ItemType_HomeSeed = 21,
	[OriginalName("ItemType_HomeGift")]
	ItemType_HomeGift = 22,
	[OriginalName("ItemType_CommonCharacterFrag")]
	ItemType_CommonCharacterFrag = 23,
	[OriginalName("ItemType_Shenlinjindan")]
	ItemType_Shenlinjindan = 24,
	[OriginalName("ItemType_TearlessGateSecret")]
	ItemType_TearlessGateSecret = 25,
	[OriginalName("ItemType_FabaoLinbao")]
	ItemType_FabaoLinbao = 26,
	[OriginalName("ItemType_HuanShouCrystal")]
	ItemType_HuanShouCrystal = 30,
	[OriginalName("ItemType_SouShenYaoChen")]
	ItemType_SouShenYaoChen = 31,
	[OriginalName("ItemType_SouShenOriginalCard")]
	ItemType_SouShenOriginalCard = 32,
	[OriginalName("ItemType_ShowItem")]
	ItemType_ShowItem = 33,
	[OriginalName("ItemType_ULRBoxItem")]
	ItemType_ULRBoxItem = 34,
	[OriginalName("ItemType_KillEffectSkin")]
	ItemType_KillEffectSkin = 35,
	[OriginalName("ItemType_CrosswordChar")]
	ItemType_CrosswordChar = 37,
	[OriginalName("ItemType_SkillEffect")]
	ItemType_SkillEffect = 38,
	[OriginalName("ItemType_ShrineShowItem")]
	ItemType_ShrineShowItem = 39,
	[OriginalName("ItemType_TianYaoYiGetEnchantmentScroll")]
	ItemType_TianYaoYiGetEnchantmentScroll = 40
}
