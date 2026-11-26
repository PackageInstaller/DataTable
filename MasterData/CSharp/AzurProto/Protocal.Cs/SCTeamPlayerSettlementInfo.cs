using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCTeamPlayerSettlementInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mvpPlayerId;

	private ulong? __pbn__passTime;

	private uint? __pbn__sceneType;

	[ProtoMember(1, Name = "info")]
	public List<TeamPlayerSettlementItemInfo> infoes { get; } = new List<TeamPlayerSettlementItemInfo>();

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

	[ProtoMember(3, Name = "pass_time")]
	public ulong passTime
	{
		get
		{
			return __pbn__passTime.GetValueOrDefault();
		}
		set
		{
			__pbn__passTime = value;
		}
	}

	[ProtoMember(4, Name = "scene_type")]
	public uint sceneType
	{
		get
		{
			return __pbn__sceneType.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneType = value;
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

	public void SetPassTime(ulong passTime)
	{
		if (!ProtoPoolBase.CheckDefault(passTime))
		{
			this.passTime = passTime;
		}
	}

	public bool ShouldSerializePassTime()
	{
		return __pbn__passTime.HasValue;
	}

	public void ResetPassTime()
	{
		__pbn__passTime = null;
	}

	public void SetSceneType(uint sceneType)
	{
		if (!ProtoPoolBase.CheckDefault(sceneType))
		{
			this.sceneType = sceneType;
		}
	}

	public bool ShouldSerializeSceneType()
	{
		return __pbn__sceneType.HasValue;
	}

	public void ResetSceneType()
	{
		__pbn__sceneType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (TeamPlayerSettlementItemInfo info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
		ResetMvpPlayerId();
		ResetPassTime();
		ResetSceneType();
	}
}
