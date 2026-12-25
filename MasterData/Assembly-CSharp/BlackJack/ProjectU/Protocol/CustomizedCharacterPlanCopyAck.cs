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
	public CustomizedCharacterPlanCopyAck(CustomizedCharacterPlanCopyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PVPCharLists_ = p1.PVPCharLists_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterPlanCopyAck Clone()
	{
		return new CustomizedCharacterPlanCopyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CustomizedCharacterPlanCopyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharacterPlanCopyAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!PVPCharLists_.Equals(p1.PVPCharLists_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		PVPCharLists_.WriteTo(p1, _repeated_PVPCharLists_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(CustomizedCharacterPlanCopyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			PVPCharLists_.Add(p1.PVPCharLists_);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				PVPCharLists_.AddEntriesFrom(p1, _repeated_PVPCharLists_codec);
				break;
			}
		}
	}
}
