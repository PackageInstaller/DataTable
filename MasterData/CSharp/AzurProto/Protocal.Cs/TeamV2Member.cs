using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2Member : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private bool? __pbn__online;

	private bool? __pbn__play;

	private int? __pbn__site;

	[ProtoMember(1, Name = "player_id")]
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

	[ProtoMember(2, Name = "online")]
	public bool online
	{
		get
		{
			return __pbn__online == true;
		}
		set
		{
			__pbn__online = value;
		}
	}

	[ProtoMember(3, Name = "play")]
	public bool play
	{
		get
		{
			return __pbn__play == true;
		}
		set
		{
			__pbn__play = value;
		}
	}

	[ProtoMember(5, Name = "site")]
	public int site
	{
		get
		{
			return __pbn__site.GetValueOrDefault();
		}
		set
		{
			__pbn__site = value;
		}
	}

	[ProtoMember(6, Name = "data")]
	public TeamV2MemberData data { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetOnline(bool online)
	{
		if (!ProtoPoolBase.CheckDefault(online))
		{
			this.online = online;
		}
	}

	public bool ShouldSerializeOnline()
	{
		return __pbn__online.HasValue;
	}

	public void ResetOnline()
	{
		__pbn__online = null;
	}

	public void SetPlay(bool play)
	{
		if (!ProtoPoolBase.CheckDefault(play))
		{
			this.play = play;
		}
	}

	public bool ShouldSerializePlay()
	{
		return __pbn__play.HasValue;
	}

	public void ResetPlay()
	{
		__pbn__play = null;
	}

	public void SetSite(int site)
	{
		if (!ProtoPoolBase.CheckDefault(site))
		{
			this.site = site;
		}
	}

	public bool ShouldSerializeSite()
	{
		return __pbn__site.HasValue;
	}

	public void ResetSite()
	{
		__pbn__site = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetOnline();
		ResetPlay();
		ResetSite();
		if (data != null)
		{
			ProtoFactory.Recycle(data);
			data = null;
		}
	}
}
