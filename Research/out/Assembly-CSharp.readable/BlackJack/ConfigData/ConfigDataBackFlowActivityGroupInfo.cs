using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackFlowActivityGroupInfo : IMessage<ConfigDataBackFlowActivityGroupInfo>, IMessage, IEquatable<ConfigDataBackFlowActivityGroupInfo>, IDeepCloneable<ConfigDataBackFlowActivityGroupInfo>
{
	private static readonly MessageParser<ConfigDataBackFlowActivityGroupInfo> _parser = new MessageParser<ConfigDataBackFlowActivityGroupInfo>(() => new ConfigDataBackFlowActivityGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BackFlowActivityIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BackFlowActivityIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BackFlowActivityIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackFlowActivityGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackFlowActivityGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BackFlowActivityIds => BackFlowActivityIds_;

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivityGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivityGroupInfo(ConfigDataBackFlowActivityGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BackFlowActivityIds_ = p1.BackFlowActivityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivityGroupInfo Clone()
	{
		return new ConfigDataBackFlowActivityGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBackFlowActivityGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowActivityGroupInfo p1)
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
		if (!BackFlowActivityIds_.Equals(p1.BackFlowActivityIds_))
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
		num ^= BackFlowActivityIds_.GetHashCode();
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
		BackFlowActivityIds_.WriteTo(p1, _repeated_BackFlowActivityIds_codec);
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
		num += BackFlowActivityIds_.CalculateSize(_repeated_BackFlowActivityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackFlowActivityGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BackFlowActivityIds_ == CommonFields.DefaultInts)
		{
			BackFlowActivityIds_ = CommonFields.TempInts;
			BackFlowActivityIds_.Add(p1.BackFlowActivityIds_);
			if (BackFlowActivityIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BackFlowActivityIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BackFlowActivityIds_.Add(p1.BackFlowActivityIds_);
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
				if (BackFlowActivityIds_ == CommonFields.DefaultInts)
				{
					BackFlowActivityIds_ = CommonFields.TempInts;
					BackFlowActivityIds_.AddEntriesFrom(p1, _repeated_BackFlowActivityIds_codec);
					if (BackFlowActivityIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BackFlowActivityIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BackFlowActivityIds_.AddEntriesFrom(p1, _repeated_BackFlowActivityIds_codec);
				}
				break;
			}
		}
	}
}
