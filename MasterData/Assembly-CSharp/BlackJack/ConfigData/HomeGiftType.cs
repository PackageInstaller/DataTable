using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HomeGiftType
{
	[OriginalName("HomeGiftType_None")]
	HomeGiftType_None,
	[OriginalName("HomeGiftType_FoodDrink")]
	HomeGiftType_FoodDrink,
	[OriginalName("HomeGiftType_GiftMackup")]
	HomeGiftType_GiftMackup,
	[OriginalName("HomeGiftType_Wenwan")]
	HomeGiftType_Wenwan,
	[OriginalName("HomeGiftType_Jewelry")]
	HomeGiftType_Jewelry
}
