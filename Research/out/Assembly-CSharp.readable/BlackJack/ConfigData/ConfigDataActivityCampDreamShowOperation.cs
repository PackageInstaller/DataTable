using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivityCampDreamShowOperation : IMessage<ConfigDataActivityCampDreamShowOperation>, IMessage, IEquatable<ConfigDataActivityCampDreamShowOperation>, IDeepCloneable<ConfigDataActivityCampDreamShowOperation>
{
	private static readonly MessageParser<ConfigDataActivityCampDreamShowOperation> _parser = new MessageParser<ConfigDataActivityCampDreamShowOperation>(() => new ConfigDataActivityCampDreamShowOperation());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OperationIDsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_OperationIDs_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> OperationIDs_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivityCampDreamShowOperation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivityCampDreamShowOperationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> OperationIDs => OperationIDs_;

	[DebuggerNonUserCode]
	public ConfigDataActivityCampDreamShowOperation()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCampDreamShowOperation(ConfigDataActivityCampDreamShowOperation p1)
		: this()
	{
		ID_ = p1.ID_;
		OperationIDs_ = p1.OperationIDs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityCampDreamShowOperation Clone()
	{
		return new ConfigDataActivityCampDreamShowOperation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActivityCampDreamShowOperation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivityCampDreamShowOperation p1)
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
		if (!OperationIDs_.Equals(p1.OperationIDs_))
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
		num ^= OperationIDs_.GetHashCode();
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
		OperationIDs_.WriteTo(p1, _repeated_OperationIDs_codec);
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
		num += OperationIDs_.CalculateSize(_repeated_OperationIDs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActivityCampDreamShowOperation p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (OperationIDs_ == CommonFields.DefaultInts)
		{
			OperationIDs_ = CommonFields.TempInts;
			OperationIDs_.Add(p1.OperationIDs_);
			if (OperationIDs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OperationIDs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OperationIDs_.Add(p1.OperationIDs_);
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
				if (OperationIDs_ == CommonFields.DefaultInts)
				{
					OperationIDs_ = CommonFields.TempInts;
					OperationIDs_.AddEntriesFrom(p1, _repeated_OperationIDs_codec);
					if (OperationIDs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OperationIDs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OperationIDs_.AddEntriesFrom(p1, _repeated_OperationIDs_codec);
				}
				break;
			}
		}
	}
}
