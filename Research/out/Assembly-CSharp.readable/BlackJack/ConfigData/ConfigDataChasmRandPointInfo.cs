using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataChasmRandPointInfo : IMessage<ConfigDataChasmRandPointInfo>, IMessage, IEquatable<ConfigDataChasmRandPointInfo>, IDeepCloneable<ConfigDataChasmRandPointInfo>
{
	private static readonly MessageParser<ConfigDataChasmRandPointInfo> _parser = new MessageParser<ConfigDataChasmRandPointInfo>(() => new ConfigDataChasmRandPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PointRatioFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PointRatio_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> PointRatio_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataChasmRandPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataChasmRandPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> PointRatio => PointRatio_;

	[DebuggerNonUserCode]
	public ConfigDataChasmRandPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmRandPointInfo(ConfigDataChasmRandPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PointRatio_ = p1.PointRatio_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmRandPointInfo Clone()
	{
		return new ConfigDataChasmRandPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataChasmRandPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataChasmRandPointInfo p1)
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
		if (!PointRatio_.Equals(p1.PointRatio_))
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
		num ^= PointRatio_.GetHashCode();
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
		PointRatio_.WriteTo(p1, _repeated_PointRatio_codec);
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
		num += PointRatio_.CalculateSize(_repeated_PointRatio_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataChasmRandPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (PointRatio_ == CommonFields.DefaultInts)
		{
			PointRatio_ = CommonFields.TempInts;
			PointRatio_.Add(p1.PointRatio_);
			if (PointRatio_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PointRatio_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PointRatio_.Add(p1.PointRatio_);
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
				if (PointRatio_ == CommonFields.DefaultInts)
				{
					PointRatio_ = CommonFields.TempInts;
					PointRatio_.AddEntriesFrom(p1, _repeated_PointRatio_codec);
					if (PointRatio_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PointRatio_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PointRatio_.AddEntriesFrom(p1, _repeated_PointRatio_codec);
				}
				break;
			}
		}
	}
}
