using CustomGamePlay;

namespace CSnap.Client;

public struct FAkGameObjParam(EAkGameObjType type, EAudioAction audioAction)
{
	public EAkGameObjType Type = type;

	public EAudioAction AudioAction = audioAction;
}
