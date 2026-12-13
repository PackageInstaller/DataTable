using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CharPropertyQuality
{
	[OriginalName("CharPropertyQuality_Unknow")]
	CharPropertyQuality_Unknow,
	[OriginalName("CharPropertyQuality_D")]
	CharPropertyQuality_D,
	[OriginalName("CharPropertyQuality_C")]
	CharPropertyQuality_C,
	[OriginalName("CharPropertyQuality_B")]
	CharPropertyQuality_B,
	[OriginalName("CharPropertyQuality_A")]
	CharPropertyQuality_A
}
