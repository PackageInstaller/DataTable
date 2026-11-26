using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCNestCoopCtrl : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__player;

	[ProtoMember(1, Name = "player")]
	public uint player
	{
		get
		{
			return __pbn__player.GetValueOrDefault();
		}
		set
		{
			__pbn__player = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayer(uint player)
	{
		if (!ProtoPoolBase.CheckDefault(player))
		{
			this.player = player;
		}
	}

	public bool ShouldSerializePlayer()
	{
		return __pbn__player.HasValue;
	}

	public void ResetPlayer()
	{
		__pbn__player = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayer();
	}
}
