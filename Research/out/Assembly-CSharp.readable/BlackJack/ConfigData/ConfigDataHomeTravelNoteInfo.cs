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

	public string Name => ConfigDataUtils._0024Shb(NameLoc);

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

	public string DescTitle => ConfigDataUtils._0024Shb(DescTitleLoc);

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

	public string DescContent => ConfigDataUtils._0024Shb(DescContentLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelNoteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelNoteInfo(ConfigDataHomeTravelNoteInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Achievements_ = p1.Achievements_.Clone();
		Reward_ = p1.Reward_;
		BookImg_ = p1.BookImg_;
		DescImg_ = p1.DescImg_;
		NameLoc_ = p1.NameLoc_;
		DescTitleLoc_ = p1.DescTitleLoc_;
		DescContentLoc_ = p1.DescContentLoc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelNoteInfo Clone()
	{
		return new ConfigDataHomeTravelNoteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelNoteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelNoteInfo p1)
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
		if (!Achievements_.Equals(p1.Achievements_))
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (BookImg != p1.BookImg)
		{
			return false;
		}
		if (DescImg != p1.DescImg)
		{
			return false;
		}
		if (NameLoc != p1.NameLoc)
		{
			return false;
		}
		if (DescTitleLoc != p1.DescTitleLoc)
		{
			return false;
		}
		if (DescContentLoc != p1.DescContentLoc)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		Achievements_.WriteTo(p1, _repeated_Achievements_codec);
		if (Reward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Reward);
		}
		if (BookImg.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(BookImg);
		}
		if (DescImg.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescImg);
		}
		if (NameLoc.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameLoc);
		}
		if (DescTitleLoc.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescTitleLoc);
		}
		if (DescContentLoc.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(DescContentLoc);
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
	public void MergeFrom(ConfigDataHomeTravelNoteInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Achievements_ == CommonFields.DefaultInts)
		{
			Achievements_ = CommonFields.TempInts;
			Achievements_.Add(p1.Achievements_);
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
			Achievements_.Add(p1.Achievements_);
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.BookImg.Length != 0)
		{
			BookImg = p1.BookImg;
		}
		if (p1.DescImg.Length != 0)
		{
			DescImg = p1.DescImg;
		}
		if (p1.NameLoc.Length != 0)
		{
			NameLoc = p1.NameLoc;
		}
		if (p1.DescTitleLoc.Length != 0)
		{
			DescTitleLoc = p1.DescTitleLoc;
		}
		if (p1.DescContentLoc.Length != 0)
		{
			DescContentLoc = p1.DescContentLoc;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 24u:
			case 26u:
				if (Achievements_ == CommonFields.DefaultInts)
				{
					Achievements_ = CommonFields.TempInts;
					Achievements_.AddEntriesFrom(p1, _repeated_Achievements_codec);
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
					Achievements_.AddEntriesFrom(p1, _repeated_Achievements_codec);
				}
				break;
			case 32u:
				Reward = p1.ReadInt32();
				break;
			case 42u:
				BookImg = string.Intern(p1.ReadString());
				break;
			case 50u:
				DescImg = string.Intern(p1.ReadString());
				break;
			case 58u:
				NameLoc = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescTitleLoc = string.Intern(p1.ReadString());
				break;
			case 74u:
				DescContentLoc = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
