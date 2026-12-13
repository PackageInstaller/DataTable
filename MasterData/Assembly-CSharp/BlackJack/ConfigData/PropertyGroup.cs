using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PropertyGroup
{
	[OriginalName("PropertyGroup_Static")]
	PropertyGroup_Static,
	[OriginalName("PropertyGroup_Dynamic")]
	PropertyGroup_Dynamic,
	[OriginalName("PropertyGroup_NonCache")]
	PropertyGroup_NonCache
}
