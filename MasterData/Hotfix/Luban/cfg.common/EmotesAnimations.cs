using Luban.Serialization;

namespace cfg.common;

public sealed class EmotesAnimations : BeanBase
{
	public readonly int Id;

	public readonly string LobbyEmotesAnim;

	public readonly string EmotesAnim;

	public readonly int RoleId;

	public readonly int RoleSkinId;

	public readonly int AnimFrames;

	public const int __ID__ = -1427401843;

	public EmotesAnimations(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		LobbyEmotesAnim = _buf.ReadString();
		EmotesAnim = _buf.ReadString();
		RoleId = _buf.ReadInt();
		RoleSkinId = _buf.ReadInt();
		AnimFrames = _buf.ReadInt();
	}

	public static EmotesAnimations DeserializeEmotesAnimations(ByteBuf _buf)
	{
		return new EmotesAnimations(_buf);
	}

	public override int GetTypeId()
	{
		return -1427401843;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",LobbyEmotesAnim:" + LobbyEmotesAnim + ",EmotesAnim:" + EmotesAnim + ",RoleId:" + RoleId + ",RoleSkinId:" + RoleSkinId + ",AnimFrames:" + AnimFrames + ",}";
	}
}
