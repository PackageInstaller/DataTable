using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerDetailedStatsSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mvpPlayerId;

	[ProtoMember(1, Name = "info")]
	public List<PlayerDetailedStatsInfo> infoes { get; } = new List<PlayerDetailedStatsInfo>();

	[ProtoMember(2, Name = "mvp_player_id")]
	public uint mvpPlayerId
	{
		get
		{
			return __pbn__mvpPlayerId.GetValueOrDefault();
		}
		set
		{
			__pbn__mvpPlayerId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMvpPlayerId(uint mvpPlayerId)
	{
		if (!ProtoPoolBase.CheckDefault(mvpPlayerId))
		{
			this.mvpPlayerId = mvpPlayerId;
		}
	}

	public bool ShouldSerializeMvpPlayerId()
	{
		return __pbn__mvpPlayerId.HasValue;
	}

	public void ResetMvpPlayerId()
	{
		__pbn__mvpPlayerId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlayerDetailedStatsInfo info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
		ResetMvpPlayerId();
	}
}
