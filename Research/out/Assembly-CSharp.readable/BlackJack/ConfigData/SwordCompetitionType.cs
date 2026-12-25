using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SwordCompetitionType
{
	[OriginalName("SwordCompetitionType_None")]
	SwordCompetitionType_None,
	[OriginalName("SwordCompetitionType_Battle")]
	SwordCompetitionType_Battle,
	[OriginalName("SwordCompetitionType_Dialog")]
	SwordCompetitionType_Dialog
}
