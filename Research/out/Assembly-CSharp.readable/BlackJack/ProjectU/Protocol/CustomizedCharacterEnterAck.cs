using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharacterEnterAck : IMessage<CustomizedCharacterEnterAck>, IMessage, IEquatable<CustomizedCharacterEnterAck>, IDeepCloneable<CustomizedCharacterEnterAck>
{
	private static readonly MessageParser<CustomizedCharacterEnterAck> _parser = new MessageParser<CustomizedCharacterEnterAck>(() => new CustomizedCharacterEnterAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FirstEnterFieldNumber = 2;

	private bool FirstEnter_;

	public const int PVPCharListsFieldNumber = 3;

	private static readonly FieldCodec<ProCustomizedCharacterInfo> _repeated_PVPCharLists_codec = FieldCodec.ForMessage(26u, ProCustomizedCharacterInfo.Parser);

	private readonly RepeatedField<ProCustomizedCharacterInfo> PVPCharLists_ = new RepeatedField<ProCustomizedCharacterInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharacterEnterAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(3);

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
	public bool FirstEnter
	{
		get
		{
			return FirstEnter_;
		}
		set
		{
			FirstEnter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCustomizedCharacterInfo> PVPCharLists => PVPCharLists_;

	[DebuggerNonUserCode]
	public CustomizedCharacterEnterAck()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterEnterAck(CustomizedCharacterEnterAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FirstEnter_ = p1.FirstEnter_;
		PVPCharLists_ = p1.PVPCharLists_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterEnterAck Clone()
	{
		return new CustomizedCharacterEnterAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CustomizedCharacterEnterAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharacterEnterAck p1)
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
		if (FirstEnter != p1.FirstEnter)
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
		if (FirstEnter)
		{
			num ^= FirstEnter.GetHashCode();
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
		if (FirstEnter)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(FirstEnter);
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
		if (FirstEnter)
		{
			num += 2;
		}
		num += PVPCharLists_.CalculateSize(_repeated_PVPCharLists_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharacterEnterAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.FirstEnter)
			{
				FirstEnter = p1.FirstEnter;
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
			case 16u:
				FirstEnter = p1.ReadBool();
				break;
			case 26u:
				PVPCharLists_.AddEntriesFrom(p1, _repeated_PVPCharLists_codec);
				break;
			}
		}
	}
}
