using System;

namespace Azur.Gameplay.PlayerModule;

[Serializable]
public class CardPoolMsg
{
	public int code;

	public string message;

	public long timestamp;

	public string extra;

	public MsgData data;
}
