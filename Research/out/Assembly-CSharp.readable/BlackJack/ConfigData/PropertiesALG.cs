using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PropertiesALG
{
	[OriginalName("PropertiesALG_Unknow")]
	PropertiesALG_Unknow,
	[OriginalName("PropertiesALG_Add")]
	PropertiesALG_Add,
	[OriginalName("PropertiesALG_Min")]
	PropertiesALG_Min,
	[OriginalName("PropertiesALG_Max")]
	PropertiesALG_Max,
	[OriginalName("PropertiesALG_OneAddMulti")]
	PropertiesALG_OneAddMulti,
	[OriginalName("PropertiesALG_OneSubMulti")]
	PropertiesALG_OneSubMulti,
	[OriginalName("PropertiesALG_Custom")]
	PropertiesALG_Custom
}
