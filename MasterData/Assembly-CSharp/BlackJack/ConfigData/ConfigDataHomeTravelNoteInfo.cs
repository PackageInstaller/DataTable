using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelNoteInfo : IMessage<ConfigDataHomeTravelNoteInfo>, IMessage, IEquatable<ConfigDataHomeTravelNoteInfo>, IDeepCloneable<ConfigDataHomeTravelNoteInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelNoteInfo> _parser = new MessageParser<ConfigDataHomeTravelNoteInfo>(() => new ConfigDataHomeTravelNoteInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AchievementsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Achievements_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Achievements_ = CommonFields.DefaultInts;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int BookImgFieldNumber = 5;

	private string BookImg_ = "";

	public const int DescImgFieldNumber = 6;

	private string DescImg_ = "";

	public const int NameLocFieldNumber = 7;

	private string NameLoc_ = "";

	public const int DescTitleLocFieldNumber = 8;

	private string DescTitleLoc_ = "";

	public const int DescContentLocFieldNumber = 9;

	private string DescContentLoc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelNoteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelNoteInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Achievements => Achievements_;

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BookImg
	{
		get
		{
			return BookImg_;
		}
		set
		{
			BookImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DescImg
	{
		get
		{
			return DescImg_;
		}
		set
		{
			DescImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameLoc
	{
		get
		{
			return NameLoc_;
		}
		set
		{
			NameLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameLoc);

	[DebuggerNonUserCode]
	public string DescTitleLoc
	{
		get
		{
			return DescTitleLoc_;
		}
		set
		{
			DescTitleLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DescTitle => ConfigDataUtils._0024kGb(DescTitleLoc);

	[DebuggerNonUserCode]
	public string DescContentLoc
	{
		get
		{
			return DescContentLoc_;
		}
		set
		{
			DescContentLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string DescContent => ConfigDataUtils._0024kGb(DescContentLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelNoteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelNoteInfo(ConfigDataHomeTravelNoteInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Achievements_ = _1.Achievements_.Clone();
		Reward_ = _1.Reward_;
		BookImg_ = _1.BookImg_;
		DescImg_ = _1.DescImg_;
		NameLoc_ = _1.NameLoc_;
		DescTitleLoc_ = _1.DescTitleLoc_;
		DescContentLoc_ = _1.DescContentLoc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelNoteInfo Clone()
	{
		return new ConfigDataHomeTravelNoteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelNoteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelNoteInfo _1)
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
		if (!Achievements_.Equals(_1.Achievements_))
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (BookImg != _1.BookImg)
		{
			return false;
		}
		if (DescImg != _1.DescImg)
		{
			return false;
		}
		if (NameLoc != _1.NameLoc)
		{
			return false;
		}
		if (DescTitleLoc != _1.DescTitleLoc)
		{
			return false;
		}
		if (DescContentLoc != _1.DescContentLoc)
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
		num ^= Achievements_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (BookImg.Length != 0)
		{
			num ^= BookImg.GetHashCode();
		}
		if (DescImg.Length != 0)
		{
			num ^= DescImg.GetHashCode();
		}
		if (NameLoc.Length != 0)
		{
			num ^= NameLoc.GetHashCode();
		}
		if (DescTitleLoc.Length != 0)
		{
			num ^= DescTitleLoc.GetHashCode();
		}
		if (DescContentLoc.Length != 0)
		{
			num ^= DescContentLoc.GetHashCode();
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
		Achievements_.WriteTo(_1, _repeated_Achievements_codec);
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
		}
		if (BookImg.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(BookImg);
		}
		if (DescImg.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescImg);
		}
		if (NameLoc.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameLoc);
		}
		if (DescTitleLoc.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescTitleLoc);
		}
		if (DescContentLoc.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(DescContentLoc);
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
		num += Achievements_.CalculateSize(_repeated_Achievements_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (BookImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BookImg);
		}
		if (DescImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescImg);
		}
		if (NameLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameLoc);
		}
		if (DescTitleLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescTitleLoc);
		}
		if (DescContentLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescContentLoc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelNoteInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Achievements_ == CommonFields.DefaultInts)
		{
			Achievements_ = CommonFields.TempInts;
			Achievements_.Add(_1.Achievements_);
			if (Achievements_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Achievements_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Achievements_.Add(_1.Achievements_);
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.BookImg.Length != 0)
		{
			BookImg = _1.BookImg;
		}
		if (_1.DescImg.Length != 0)
		{
			DescImg = _1.DescImg;
		}
		if (_1.NameLoc.Length != 0)
		{
			NameLoc = _1.NameLoc;
		}
		if (_1.DescTitleLoc.Length != 0)
		{
			DescTitleLoc = _1.DescTitleLoc;
		}
		if (_1.DescContentLoc.Length != 0)
		{
			DescContentLoc = _1.DescContentLoc;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 24u:
			case 26u:
				if (Achievements_ == CommonFields.DefaultInts)
				{
					Achievements_ = CommonFields.TempInts;
					Achievements_.AddEntriesFrom(_1, _repeated_Achievements_codec);
					if (Achievements_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Achievements_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Achievements_.AddEntriesFrom(_1, _repeated_Achievements_codec);
				}
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			case 42u:
				BookImg = string.Intern(_1.ReadString());
				break;
			case 50u:
				DescImg = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameLoc = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescTitleLoc = string.Intern(_1.ReadString());
				break;
			case 74u:
				DescContentLoc = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
