[ProtoContract]
public class LogTrackPdbItem
{
	[ProtoMember(1)]
	public int hash;

	[ProtoMember(2)]
	public int argCount;

	[ProtoMember(3)]
	public string file;

	[ProtoMember(4)]
	public int line;

	[ProtoMember(5)]
	public string dbgStr = "";
}
