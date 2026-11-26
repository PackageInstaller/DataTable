using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ReplyChangeDungeon : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private bool? __pbn__accept;

	[ProtoMember(1, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(2, Name = "accept")]
	public bool accept
	{
		get
		{
			return __pbn__accept == true;
		}
		set
		{
			__pbn__accept = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetAccept(bool accept)
	{
		if (!ProtoPoolBase.CheckDefault(accept))
		{
			this.accept = accept;
		}
	}

	public bool ShouldSerializeAccept()
	{
		return __pbn__accept.HasValue;
	}

	public void ResetAccept()
	{
		__pbn__accept = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetAccept();
	}
}
