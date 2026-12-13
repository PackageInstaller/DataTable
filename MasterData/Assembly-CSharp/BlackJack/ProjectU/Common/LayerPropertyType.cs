namespace BlackJack.ProjectU.Common;

public enum LayerPropertyType : byte
{
	DefaultProperty = 0,
	MinProperty = 1,
	LowProperty = 50,
	NormalProperty = 100,
	HighProperty = 150,
	VeryHighProperty = 200,
	MaxProperty = byte.MaxValue
}
