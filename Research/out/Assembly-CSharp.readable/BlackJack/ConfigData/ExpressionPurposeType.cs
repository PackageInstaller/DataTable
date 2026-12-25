using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ExpressionPurposeType
{
	[OriginalName("ExpressionPurposeType_Unknow")]
	ExpressionPurposeType_Unknow,
	[OriginalName("ExpressionPurposeType_Chat")]
	ExpressionPurposeType_Chat,
	[OriginalName("ExpressionPurposeType_Combat")]
	ExpressionPurposeType_Combat
}
