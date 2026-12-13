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

	public string Name => ConfigDataUtils._0024MGb(NameLocKey);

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

	public string DetailCompose => ConfigDataUtils._0024MGb(DetailComposeLoc);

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

	public string DetailSinger => ConfigDataUtils._0024MGb(DetailSingerLoc);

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

	public string DetailHero => ConfigDataUtils._0024MGb(DetailHeroLoc);

	[DebuggerNonUserCode]
	public ConfigDataBgmSongInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBgmSongInfo(ConfigDataBgmSongInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MusicRes_ = _1.MusicRes_;
		IsFree_ = _1.IsFree_;
		NameLocKey_ = _1.NameLocKey_;
		DetailComposeLoc_ = _1.DetailComposeLoc_;
		DetailSingerLoc_ = _1.DetailSingerLoc_;
		DetailHeroLoc_ = _1.DetailHeroLoc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBgmSongInfo Clone()
	{
		return new ConfigDataBgmSongInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBgmSongInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBgmSongInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (MusicRes != _1.MusicRes)
		{
			return false;
		}
		if (IsFree != _1.IsFree)
		{
			return false;
		}
		if (NameLocKey != _1.NameLocKey)
		{
			return false;
		}
		if (DetailComposeLoc != _1.DetailComposeLoc)
		{
			return false;
		}
		if (DetailSingerLoc != _1.DetailSingerLoc)
		{
			return false;
		}
		if (DetailHeroLoc != _1.DetailHeroLoc)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (MusicRes.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(MusicRes);
		}
		if (IsFree)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsFree);
		}
		if (NameLocKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameLocKey);
		}
		if (DetailComposeLoc.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DetailComposeLoc);
		}
		if (DetailSingerLoc.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DetailSingerLoc);
		}
		if (DetailHeroLoc.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DetailHeroLoc);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ConfigDataBgmSongInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MusicRes.Length != 0)
			{
				MusicRes = _1.MusicRes;
			}
			if (_1.IsFree)
			{
				IsFree = _1.IsFree;
			}
			if (_1.NameLocKey.Length != 0)
			{
				NameLocKey = _1.NameLocKey;
			}
			if (_1.DetailComposeLoc.Length != 0)
			{
				DetailComposeLoc = _1.DetailComposeLoc;
			}
			if (_1.DetailSingerLoc.Length != 0)
			{
				DetailSingerLoc = _1.DetailSingerLoc;
			}
			if (_1.DetailHeroLoc.Length != 0)
			{
				DetailHeroLoc = _1.DetailHeroLoc;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				MusicRes = string.Intern(_1.ReadString());
				break;
			case 32u:
				IsFree = _1.ReadBool();
				break;
			case 42u:
				NameLocKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				DetailComposeLoc = string.Intern(_1.ReadString());
				break;
			case 58u:
				DetailSingerLoc = string.Intern(_1.ReadString());
				break;
			case 66u:
				DetailHeroLoc = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
