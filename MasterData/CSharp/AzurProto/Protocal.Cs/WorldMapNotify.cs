using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__cmd;

	private uint? __pbn__creatorId;

	private uint? __pbn__mapId;

	private uint? __pbn__notifyId;

	private uint? __pbn__playerId;

	private uint? __pbn__zoneId;

	private uint? __pbn__clientTransData;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	[ProtoMember(1, Name = "cmd")]
	public uint cmd
	{
		get
		{
			return __pbn__cmd.GetValueOrDefault();
		}
		set
		{
			__pbn__cmd = value;
		}
	}

	[ProtoMember(2, Name = "creator_id")]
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

	[ProtoMember(3, Name = "map_id")]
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

	[ProtoMember(4, Name = "notify_id")]
	public uint notifyId
	{
		get
		{
			return __pbn__notifyId.GetValueOrDefault();
		}
		set
		{
			__pbn__notifyId = value;
		}
	}

	[ProtoMember(5, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(6, Name = "map_info")]
	public WorldMap mapInfo { get; set; }

	[ProtoMember(9, Name = "chats")]
	public List<WorldMapChat> chats { get; } = new List<WorldMapChat>();

	[ProtoMember(10, Name = "zone_id")]
	public uint zoneId
	{
		get
		{
			return __pbn__zoneId.GetValueOrDefault();
		}
		set
		{
			__pbn__zoneId = value;
		}
	}

	[ProtoMember(11, Name = "client_trans_data")]
	public uint clientTransData
	{
		get
		{
			return __pbn__clientTransData.GetValueOrDefault();
		}
		set
		{
			__pbn__clientTransData = value;
		}
	}

	[ProtoMember(13, Name = "area_id")]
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

	[ProtoMember(14, Name = "area_line")]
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

	[ProtoMember(15, Name = "extra_data")]
	public WorldMapExtra extraData { get; set; }

	[ProtoMember(16, Name = "boss_refresh_infos")]
	public List<BossRefreshInfo> bossRefreshInfos { get; } = new List<BossRefreshInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCmd(uint cmd)
	{
		if (!ProtoPoolBase.CheckDefault(cmd))
		{
			this.cmd = cmd;
		}
	}

	public bool ShouldSerializeCmd()
	{
		return __pbn__cmd.HasValue;
	}

	public void ResetCmd()
	{
		__pbn__cmd = null;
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

	public void SetNotifyId(uint notifyId)
	{
		if (!ProtoPoolBase.CheckDefault(notifyId))
		{
			this.notifyId = notifyId;
		}
	}

	public bool ShouldSerializeNotifyId()
	{
		return __pbn__notifyId.HasValue;
	}

	public void ResetNotifyId()
	{
		__pbn__notifyId = null;
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetZoneId(uint zoneId)
	{
		if (!ProtoPoolBase.CheckDefault(zoneId))
		{
			this.zoneId = zoneId;
		}
	}

	public bool ShouldSerializeZoneId()
	{
		return __pbn__zoneId.HasValue;
	}

	public void ResetZoneId()
	{
		__pbn__zoneId = null;
	}

	public void SetClientTransData(uint clientTransData)
	{
		if (!ProtoPoolBase.CheckDefault(clientTransData))
		{
			this.clientTransData = clientTransData;
		}
	}

	public bool ShouldSerializeClientTransData()
	{
		return __pbn__clientTransData.HasValue;
	}

	public void ResetClientTransData()
	{
		__pbn__clientTransData = null;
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
		ResetCmd();
		ResetCreatorId();
		ResetMapId();
		ResetNotifyId();
		ResetPlayerId();
		if (mapInfo != null)
		{
			ProtoFactory.Recycle(mapInfo);
			mapInfo = null;
		}
		foreach (WorldMapChat chat in chats)
		{
			if (chat != null)
			{
				ProtoFactory.Recycle(chat);
			}
		}
		chats.Clear();
		ResetZoneId();
		ResetClientTransData();
		ResetAreaId();
		ResetAreaLine();
		if (extraData != null)
		{
			ProtoFactory.Recycle(extraData);
			extraData = null;
		}
		foreach (BossRefreshInfo bossRefreshInfo in bossRefreshInfos)
		{
			if (bossRefreshInfo != null)
			{
				ProtoFactory.Recycle(bossRefreshInfo);
			}
		}
		bossRefreshInfos.Clear();
	}
}
