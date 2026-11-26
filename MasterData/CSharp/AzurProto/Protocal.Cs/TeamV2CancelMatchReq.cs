using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2CancelMatchReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private CampaignType? __pbn__typ;

	private uint? __pbn__dungeonSystemId;

	[ProtoMember(1, Name = "typ")]
	[DefaultValue(CampaignType.CtScene)]
	public CampaignType typ
	{
		get
		{
			return __pbn__typ ?? CampaignType.CtScene;
		}
		set
		{
			__pbn__typ = value;
		}
	}

	[ProtoMember(2, Name = "dungeon_system_id")]
	public uint dungeonSystemId
	{
		get
		{
			return __pbn__dungeonSystemId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonSystemId = value;
		}
	}

	[ProtoMember(3, Name = "target")]
	public TeamV2MatchTarget target { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTyp(CampaignType typ)
	{
		if (!ProtoPoolBase.CheckDefault(in typ))
		{
			this.typ = typ;
		}
	}

	public bool ShouldSerializeTyp()
	{
		return __pbn__typ.HasValue;
	}

	public void ResetTyp()
	{
		__pbn__typ = null;
	}

	public void SetDungeonSystemId(uint dungeonSystemId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonSystemId))
		{
			this.dungeonSystemId = dungeonSystemId;
		}
	}

	public bool ShouldSerializeDungeonSystemId()
	{
		return __pbn__dungeonSystemId.HasValue;
	}

	public void ResetDungeonSystemId()
	{
		__pbn__dungeonSystemId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTyp();
		ResetDungeonSystemId();
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
	}
}
