using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBgmSongInfo : IMessage<ConfigDataBgmSongInfo>, IMessage, IEquatable<ConfigDataBgmSongInfo>, IDeepCloneable<ConfigDataBgmSongInfo>
{
	private static readonly MessageParser<ConfigDataBgmSongInfo> _parser = new MessageParser<ConfigDataBgmSongInfo>(() => new ConfigDataBgmSongInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MusicResFieldNumber = 3;

	private string MusicRes_ = "";

	public const int IsFreeFieldNumber = 4;

	private bool IsFree_;

	public const int NameLocKeyFieldNumber = 5;

	private string NameLocKey_ = "";

	public const int DetailComposeLocFieldNumber = 6;

	private string DetailComposeLoc_ = "";

	public const int DetailSingerLocFieldNumber = 7;

	private string DetailSingerLoc_ = "";

	public const int DetailHeroLocFieldNumber = 8;

	private string DetailHeroLoc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBgmSongInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBgmSongInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MusicRes
	{
		get
		{
			return MusicRes_;
		}
		set
		{
			MusicRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsFree
	{
		get
		{
			return IsFree_;
		}
		set
		{
			IsFree_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameLocKey
	{
		get
		{
			return NameLocKey_;
		}
		set
		{
			NameLocKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameLocKey);

	[DebuggerNonUserCode]
	public string DetailComposeLoc
	{
		get
		{
			return DetailComposeLoc_;
		}
		set
		{
			DetailComposeLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DetailCompose => ConfigDataUtils._0024Shb(DetailComposeLoc);

	[DebuggerNonUserCode]
	public string DetailSingerLoc
	{
		get
		{
			return DetailSingerLoc_;
		}
		set
		{
			DetailSingerLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DetailSinger => ConfigDataUtils._0024Shb(DetailSingerLoc);

	[DebuggerNonUserCode]
	public string DetailHeroLoc
	{
		get
		{
			return DetailHeroLoc_;
		}
		set
		{
			DetailHeroLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DetailHero => ConfigDataUtils._0024Shb(DetailHeroLoc);

	[DebuggerNonUserCode]
	public ConfigDataBgmSongInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBgmSongInfo(ConfigDataBgmSongInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MusicRes_ = p1.MusicRes_;
		IsFree_ = p1.IsFree_;
		NameLocKey_ = p1.NameLocKey_;
		DetailComposeLoc_ = p1.DetailComposeLoc_;
		DetailSingerLoc_ = p1.DetailSingerLoc_;
		DetailHeroLoc_ = p1.DetailHeroLoc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBgmSongInfo Clone()
	{
		return new ConfigDataBgmSongInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBgmSongInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBgmSongInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (MusicRes != p1.MusicRes)
		{
			return false;
		}
		if (IsFree != p1.IsFree)
		{
			return false;
		}
		if (NameLocKey != p1.NameLocKey)
		{
			return false;
		}
		if (DetailComposeLoc != p1.DetailComposeLoc)
		{
			return false;
		}
		if (DetailSingerLoc != p1.DetailSingerLoc)
		{
			return false;
		}
		if (DetailHeroLoc != p1.DetailHeroLoc)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (MusicRes.Length != 0)
		{
			num ^= MusicRes.GetHashCode();
		}
		if (IsFree)
		{
			num ^= IsFree.GetHashCode();
		}
		if (NameLocKey.Length != 0)
		{
			num ^= NameLocKey.GetHashCode();
		}
		if (DetailComposeLoc.Length != 0)
		{
			num ^= DetailComposeLoc.GetHashCode();
		}
		if (DetailSingerLoc.Length != 0)
		{
			num ^= DetailSingerLoc.GetHashCode();
		}
		if (DetailHeroLoc.Length != 0)
		{
			num ^= DetailHeroLoc.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MusicRes.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(MusicRes);
		}
		if (IsFree)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsFree);
		}
		if (NameLocKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameLocKey);
		}
		if (DetailComposeLoc.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DetailComposeLoc);
		}
		if (DetailSingerLoc.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DetailSingerLoc);
		}
		if (DetailHeroLoc.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DetailHeroLoc);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (MusicRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MusicRes);
		}
		if (IsFree)
		{
			num += 2;
		}
		if (NameLocKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameLocKey);
		}
		if (DetailComposeLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DetailComposeLoc);
		}
		if (DetailSingerLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DetailSingerLoc);
		}
		if (DetailHeroLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DetailHeroLoc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBgmSongInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MusicRes.Length != 0)
			{
				MusicRes = p1.MusicRes;
			}
			if (p1.IsFree)
			{
				IsFree = p1.IsFree;
			}
			if (p1.NameLocKey.Length != 0)
			{
				NameLocKey = p1.NameLocKey;
			}
			if (p1.DetailComposeLoc.Length != 0)
			{
				DetailComposeLoc = p1.DetailComposeLoc;
			}
			if (p1.DetailSingerLoc.Length != 0)
			{
				DetailSingerLoc = p1.DetailSingerLoc;
			}
			if (p1.DetailHeroLoc.Length != 0)
			{
				DetailHeroLoc = p1.DetailHeroLoc;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				MusicRes = string.Intern(p1.ReadString());
				break;
			case 32u:
				IsFree = p1.ReadBool();
				break;
			case 42u:
				NameLocKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				DetailComposeLoc = string.Intern(p1.ReadString());
				break;
			case 58u:
				DetailSingerLoc = string.Intern(p1.ReadString());
				break;
			case 66u:
				DetailHeroLoc = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
