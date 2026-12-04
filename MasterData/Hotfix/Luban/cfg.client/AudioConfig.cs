using Luban.Serialization;

namespace cfg.client;

public sealed class AudioConfig : BeanBase
{
	public readonly int Id;

	public readonly string AudioKey;

	public readonly short Priority;

	public readonly short Queue;

	public readonly short ConflictType;

	public readonly short DelayPlayTime;

	public readonly bool Shutdown;

	public const int __ID__ = -381596427;

	public AudioConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		AudioKey = _buf.ReadString();
		Priority = _buf.ReadShort();
		Queue = _buf.ReadShort();
		ConflictType = _buf.ReadShort();
		DelayPlayTime = _buf.ReadShort();
		Shutdown = _buf.ReadBool();
	}

	public static AudioConfig DeserializeAudioConfig(ByteBuf _buf)
	{
		return new AudioConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -381596427;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",audioKey:" + AudioKey + ",priority:" + Priority + ",queue:" + Queue + ",conflictType:" + ConflictType + ",delayPlayTime:" + DelayPlayTime + ",shutdown:" + Shutdown + ",}";
	}
}
