using System;

namespace CSnap.Client;

[Serializable]
public struct SimpleChatMsg
{
	public short msgType;

	public int cfgId;

	public string content;

	public long timeStamp;

	public bool isOwner;

	public int navId;
}
