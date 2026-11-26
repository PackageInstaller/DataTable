using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ApplyEnterTeamNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private string __pbn__name;

	private uint? __pbn__level;

	private uint? __pbn__prefixTitle;

	private uint? __pbn__suffixTitle;

	private uint? __pbn__icon;

	[ProtoMember(2, Name = "player_id")]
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

	[ProtoMember(3, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(4, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(5, Name = "prefix_title")]
	public uint prefixTitle
	{
		get
		{
			return __pbn__prefixTitle.GetValueOrDefault();
		}
		set
		{
			__pbn__prefixTitle = value;
		}
	}

	[ProtoMember(6, Name = "suffix_title")]
	public uint suffixTitle
	{
		get
		{
			return __pbn__suffixTitle.GetValueOrDefault();
		}
		set
		{
			__pbn__suffixTitle = value;
		}
	}

	[ProtoMember(7, Name = "icon")]
	public uint icon
	{
		get
		{
			return __pbn__icon.GetValueOrDefault();
		}
		set
		{
			__pbn__icon = value;
		}
	}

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

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetPrefixTitle(uint prefixTitle)
	{
		if (!ProtoPoolBase.CheckDefault(prefixTitle))
		{
			this.prefixTitle = prefixTitle;
		}
	}

	public bool ShouldSerializePrefixTitle()
	{
		return __pbn__prefixTitle.HasValue;
	}

	public void ResetPrefixTitle()
	{
		__pbn__prefixTitle = null;
	}

	public void SetSuffixTitle(uint suffixTitle)
	{
		if (!ProtoPoolBase.CheckDefault(suffixTitle))
		{
			this.suffixTitle = suffixTitle;
		}
	}

	public bool ShouldSerializeSuffixTitle()
	{
		return __pbn__suffixTitle.HasValue;
	}

	public void ResetSuffixTitle()
	{
		__pbn__suffixTitle = null;
	}

	public void SetIcon(uint icon)
	{
		if (!ProtoPoolBase.CheckDefault(icon))
		{
			this.icon = icon;
		}
	}

	public bool ShouldSerializeIcon()
	{
		return __pbn__icon.HasValue;
	}

	public void ResetIcon()
	{
		__pbn__icon = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetName();
		ResetLevel();
		ResetPrefixTitle();
		ResetSuffixTitle();
		ResetIcon();
	}
}
