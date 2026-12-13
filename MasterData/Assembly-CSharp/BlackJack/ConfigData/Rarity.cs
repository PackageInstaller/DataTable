using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum Rarity
{
	[OriginalName("Rarity_None")]
	Rarity_None,
	[OriginalName("Rarity_N")]
	Rarity_N,
	[OriginalName("Rarity_R")]
	Rarity_R,
	[OriginalName("Rarity_SR")]
	Rarity_SR,
	[OriginalName("Rarity_SSR")]
	Rarity_SSR,
	[OriginalName("Rarity_LLR")]
	Rarity_LLR
}
