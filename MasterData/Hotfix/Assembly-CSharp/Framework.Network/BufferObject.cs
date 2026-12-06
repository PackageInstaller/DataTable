namespace Framework.Network;

public class BufferObject
{
	public byte[] Buffer = new byte[20500];

	public bool Submitted;

	public int Length { get; set; }

	public string Desc { get; set; }
}
