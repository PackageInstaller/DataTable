using System;

[Serializable]
public struct SharedColorDef(string Name, int ChannelCount)
{
	public string name = Name;

	public int count = ChannelCount;

	public ColorDef[] channels = new ColorDef[0];

	public void SetChannels(ColorDef[] Channels)
	{
		channels = Channels;
	}
}
