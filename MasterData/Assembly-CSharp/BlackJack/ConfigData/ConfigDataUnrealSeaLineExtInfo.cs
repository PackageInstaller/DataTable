using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaLineExtInfo : IMessage<ConfigDataUnrealSeaLineExtInfo>, IMessage, IEquatable<ConfigDataUnrealSeaLineExtInfo>, IDeepCloneable<ConfigDataUnrealSeaLineExtInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaLineExtInfo> _parser = new MessageParser<ConfigDataUnrealSeaLineExtInfo>(() => new ConfigDataUnrealSeaLineExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LineSectionsFieldNumber = 3;

	private static readonly FieldCodec<LineSectionInfo> _repeated_LineSections_codec = FieldCodec.ForMessage(26u, LineSectionInfo.Parser);

	private RepeatedField<LineSectionInfo> LineSections_ = CommonFields.DefaultLineSectionInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaLineExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaLineExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<LineSectionInfo> LineSections => LineSections_;

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLineExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLineExtInfo(ConfigDataUnrealSeaLineExtInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LineSections_ = p1.LineSections_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaLineExtInfo Clone()
	{
		return new ConfigDataUnrealSeaLineExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaLineExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaLineExtInfo p1)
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
		if (!LineSections_.Equals(p1.LineSections_))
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
		num ^= LineSections_.GetHashCode();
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
		LineSections_.WriteTo(p1, _repeated_LineSections_codec);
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
		num += LineSections_.CalculateSize(_repeated_LineSections_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaLineExtInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LineSections_ == CommonFields.DefaultLineSectionInfos)
		{
			LineSections_ = CommonFields.TempLineSectionInfos;
			LineSections_.Add(p1.LineSections_);
			if (LineSections_.Count != 0)
			{
				CommonFields.TempLineSectionInfos = new RepeatedField<LineSectionInfo>();
			}
			else
			{
				LineSections_ = CommonFields.DefaultLineSectionInfos;
			}
		}
		else
		{
			LineSections_.Add(p1.LineSections_);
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
				if (LineSections_ == CommonFields.DefaultLineSectionInfos)
				{
					LineSections_ = CommonFields.TempLineSectionInfos;
					LineSections_.AddEntriesFrom(p1, _repeated_LineSections_codec);
					if (LineSections_.Count != 0)
					{
						CommonFields.TempLineSectionInfos = new RepeatedField<LineSectionInfo>();
					}
					else
					{
						LineSections_ = CommonFields.DefaultLineSectionInfos;
					}
				}
				else
				{
					LineSections_.AddEntriesFrom(p1, _repeated_LineSections_codec);
				}
				break;
			}
		}
	}
}
