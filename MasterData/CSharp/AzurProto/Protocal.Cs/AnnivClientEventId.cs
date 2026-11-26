using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum AnnivClientEventId
{
	AnnivClientEventIdNone = 0,
	AnnivClientEventStackPlay = 5000,
	AnnivClientEventStackEscRestart = 5001,
	AnnivClientEventStackEndlessHighScore = 5002,
	AnnivClientEventPhotoTake = 5003,
	AnnivClientEventPhotoCharacterFirst = 5004,
	AnnivClientEventNpcDialog = 5005,
	AnnivClientEventDormInteract = 5006,
	AnnivClientEventMapExplorRate = 5007,
	AnnivClientEventSocialAction = 5008
}
