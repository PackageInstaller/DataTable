using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMap : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__creatorId;

	private uint? __pbn__mapId;

	private bool? __pbn__exist;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	[ProtoMember(1, Name = "creator_id")]
	public uint creatorId
	{
		get
		{
			return __pbn__creatorId.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorId = value;
		}
	}

	[ProtoMember(2, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(3, Name = "exist")]
	public bool exist
	{
		get
		{
			return __pbn__exist == true;
		}
		set
		{
			__pbn__exist = value;
		}
	}

	[ProtoMember(4, Name = "players")]
	public List<WorldMapPlayer> players { get; } = new List<WorldMapPlayer>();

	[ProtoMember(9, Name = "objs")]
	public List<WorldObj> objs { get; } = new List<WorldObj>();

	[ProtoMember(10, Name = "default_objs")]
	public uint[] defaultObjs { get; set; }

	[ProtoMember(11, Name = "del_objs")]
	public uint[] delObjs { get; set; }

	[ProtoMember(12, Name = "area_id")]
	public uint areaId
	{
		get
		{
			return __pbn__areaId.GetValueOrDefault();
		}
		set
		{
			__pbn__areaId = value;
		}
	}

	[ProtoMember(13, Name = "area_line")]
	public uint areaLine
	{
		get
		{
			return __pbn__areaLine.GetValueOrDefault();
		}
		set
		{
			__pbn__areaLine = value;
		}
	}

	[ProtoMember(14, Name = "campaign_start")]
	public CSCampaignStart campaignStart { get; set; }

	[ProtoMember(15, Name = "map_ele")]
	public WolrdMapElement mapEle { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCreatorId(uint creatorId)
	{
		if (!ProtoPoolBase.CheckDefault(creatorId))
		{
			this.creatorId = creatorId;
		}
	}

	public bool ShouldSerializeCreatorId()
	{
		return __pbn__creatorId.HasValue;
	}

	public void ResetCreatorId()
	{
		__pbn__creatorId = null;
	}

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public void SetExist(bool exist)
	{
		if (!ProtoPoolBase.CheckDefault(exist))
		{
			this.exist = exist;
		}
	}

	public bool ShouldSerializeExist()
	{
		return __pbn__exist.HasValue;
	}

	public void ResetExist()
	{
		__pbn__exist = null;
	}

	public void SetAreaId(uint areaId)
	{
		if (!ProtoPoolBase.CheckDefault(areaId))
		{
			this.areaId = areaId;
		}
	}

	public bool ShouldSerializeAreaId()
	{
		return __pbn__areaId.HasValue;
	}

	public void ResetAreaId()
	{
		__pbn__areaId = null;
	}

	public void SetAreaLine(uint areaLine)
	{
		if (!ProtoPoolBase.CheckDefault(areaLine))
		{
			this.areaLine = areaLine;
		}
	}

	public bool ShouldSerializeAreaLine()
	{
		return __pbn__areaLine.HasValue;
	}

	public void ResetAreaLine()
	{
		__pbn__areaLine = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCreatorId();
		ResetMapId();
		ResetExist();
		foreach (WorldMapPlayer player in players)
		{
			if (player != null)
			{
				ProtoFactory.Recycle(player);
			}
		}
		players.Clear();
		foreach (WorldObj obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
		defaultObjs = null;
		delObjs = null;
		ResetAreaId();
		ResetAreaLine();
		if (campaignStart != null)
		{
			ProtoFactory.Recycle(campaignStart);
			campaignStart = null;
		}
		if (mapEle != null)
		{
			ProtoFactory.Recycle(mapEle);
			mapEle = null;
		}
	}
}
