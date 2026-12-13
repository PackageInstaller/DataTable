using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharacterPlanCopyAck : IMessage<CustomizedCharacterPlanCopyAck>, IMessage, IEquatable<CustomizedCharacterPlanCopyAck>, IDeepCloneable<CustomizedCharacterPlanCopyAck>
{
	private static readonly MessageParser<CustomizedCharacterPlanCopyAck> _parser = new MessageParser<CustomizedCharacterPlanCopyAck>(() => new CustomizedCharacterPlanCopyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PVPCharListsFieldNumber = 2;

	private static readonly FieldCodec<ProCustomizedCharacterInfo> _repeated_PVPCharLists_codec = FieldCodec.ForMessage(18u, ProCustomizedCharacterInfo.Parser);

	private readonly RepeatedField<ProCustomizedCharacterInfo> PVPCharLists_ = new RepeatedField<ProCustomizedCharacterInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharacterPlanCopyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCustomizedCharacterInfo> PVPCharLists => PVPCharLists_;

	[DebuggerNonUserCode]
	public CustomizedCharacterPlanCopyAck()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterPlanCopyAck(CustomizedCharacterPlanCopyAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PVPCharLists_ = _1.PVPCharLists_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterPlanCopyAck Clone()
	{
		return new CustomizedCharacterPlanCopyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CustomizedCharacterPlanCopyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharacterPlanCopyAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!PVPCharLists_.Equals(_1.PVPCharLists_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= PVPCharLists_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		PVPCharLists_.WriteTo(_1, _repeated_PVPCharLists_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += PVPCharLists_.CalculateSize(_repeated_PVPCharLists_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharacterPlanCopyAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			PVPCharLists_.Add(_1.PVPCharLists_);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				PVPCharLists_.AddEntriesFrom(_1, _repeated_PVPCharLists_codec);
				break;
			}
		}
	}
}
