using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFestiveShiTang : IMessage<ConfigDataFestiveShiTang>, IMessage, IEquatable<ConfigDataFestiveShiTang>, IDeepCloneable<ConfigDataFestiveShiTang>
{
	private static readonly MessageParser<ConfigDataFestiveShiTang> _parser = new MessageParser<ConfigDataFestiveShiTang>(() => new ConfigDataFestiveShiTang());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActorListFieldNumber = 3;

	private static readonly FieldCodec<ShenMoActorInfo> _repeated_ActorList_codec = FieldCodec.ForMessage(26u, ShenMoActorInfo.Parser);

	private RepeatedField<ShenMoActorInfo> ActorList_ = CommonFields.DefaultShenMoActorInfos;

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	public const int PageContentStrKeyFieldNumber = 5;

	private string PageContentStrKey_ = "";

	public const int PageBottomStrKeyFieldNumber = 6;

	private string PageBottomStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFestiveShiTang> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFestiveShiTangReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ShenMoActorInfo> ActorList => ActorList_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string PageContentStrKey
	{
		get
		{
			return PageContentStrKey_;
		}
		set
		{
			PageContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PageContent => ConfigDataUtils._0024Shb(PageContentStrKey);

	[DebuggerNonUserCode]
	public string PageBottomStrKey
	{
		get
		{
			return PageBottomStrKey_;
		}
		set
		{
			PageBottomStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PageBottom => ConfigDataUtils._0024Shb(PageBottomStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFestiveShiTang()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveShiTang(ConfigDataFestiveShiTang p1)
		: this()
	{
		ID_ = p1.ID_;
		ActorList_ = p1.ActorList_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		PageContentStrKey_ = p1.PageContentStrKey_;
		PageBottomStrKey_ = p1.PageBottomStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveShiTang Clone()
	{
		return new ConfigDataFestiveShiTang(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFestiveShiTang);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveShiTang p1)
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
		if (!ActorList_.Equals(p1.ActorList_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (PageContentStrKey != p1.PageContentStrKey)
		{
			return false;
		}
		if (PageBottomStrKey != p1.PageBottomStrKey)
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
		num ^= ActorList_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (PageContentStrKey.Length != 0)
		{
			num ^= PageContentStrKey.GetHashCode();
		}
		if (PageBottomStrKey.Length != 0)
		{
			num ^= PageBottomStrKey.GetHashCode();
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
		ActorList_.WriteTo(p1, _repeated_ActorList_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(NameStrKey);
		}
		if (PageContentStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(PageContentStrKey);
		}
		if (PageBottomStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(PageBottomStrKey);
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
		num += ActorList_.CalculateSize(_repeated_ActorList_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (PageContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PageContentStrKey);
		}
		if (PageBottomStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PageBottomStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFestiveShiTang p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ActorList_ == CommonFields.DefaultShenMoActorInfos)
		{
			ActorList_ = CommonFields.TempShenMoActorInfos;
			ActorList_.Add(p1.ActorList_);
			if (ActorList_.Count != 0)
			{
				CommonFields.TempShenMoActorInfos = new RepeatedField<ShenMoActorInfo>();
			}
			else
			{
				ActorList_ = CommonFields.DefaultShenMoActorInfos;
			}
		}
		else
		{
			ActorList_.Add(p1.ActorList_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.PageContentStrKey.Length != 0)
		{
			PageContentStrKey = p1.PageContentStrKey;
		}
		if (p1.PageBottomStrKey.Length != 0)
		{
			PageBottomStrKey = p1.PageBottomStrKey;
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
			case 26u:
				if (ActorList_ == CommonFields.DefaultShenMoActorInfos)
				{
					ActorList_ = CommonFields.TempShenMoActorInfos;
					ActorList_.AddEntriesFrom(p1, _repeated_ActorList_codec);
					if (ActorList_.Count != 0)
					{
						CommonFields.TempShenMoActorInfos = new RepeatedField<ShenMoActorInfo>();
					}
					else
					{
						ActorList_ = CommonFields.DefaultShenMoActorInfos;
					}
				}
				else
				{
					ActorList_.AddEntriesFrom(p1, _repeated_ActorList_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				PageContentStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				PageBottomStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
