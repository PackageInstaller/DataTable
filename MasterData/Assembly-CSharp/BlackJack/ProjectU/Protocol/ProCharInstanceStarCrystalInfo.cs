using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharInstanceStarCrystalInfo : IMessage<ProCharInstanceStarCrystalInfo>, IMessage, IEquatable<ProCharInstanceStarCrystalInfo>, IDeepCloneable<ProCharInstanceStarCrystalInfo>
{
	private static readonly MessageParser<ProCharInstanceStarCrystalInfo> _parser = new MessageParser<ProCharInstanceStarCrystalInfo>(() => new ProCharInstanceStarCrystalInfo());

	private UnknownFieldSet _unknownFields;

	public const int StarCrystalSlotFieldNumber = 1;

	private static readonly FieldCodec<ProDictionary> _repeated_StarCrystalSlot_codec = FieldCodec.ForMessage(10u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> StarCrystalSlot_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCharInstanceStarCrystalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(222);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> StarCrystalSlot => StarCrystalSlot_;

	[DebuggerNonUserCode]
	public ProCharInstanceStarCrystalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharInstanceStarCrystalInfo(ProCharInstanceStarCrystalInfo p1)
		: this()
	{
		StarCrystalSlot_ = p1.StarCrystalSlot_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharInstanceStarCrystalInfo Clone()
	{
		return new ProCharInstanceStarCrystalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharInstanceStarCrystalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharInstanceStarCrystalInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!StarCrystalSlot_.Equals(p1.StarCrystalSlot_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= StarCrystalSlot_.GetHashCode();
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
		StarCrystalSlot_.WriteTo(p1, _repeated_StarCrystalSlot_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += StarCrystalSlot_.CalculateSize(_repeated_StarCrystalSlot_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharInstanceStarCrystalInfo p1)
	{
		if (p1 != null)
		{
			StarCrystalSlot_.Add(p1.StarCrystalSlot_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				StarCrystalSlot_.AddEntriesFrom(p1, _repeated_StarCrystalSlot_codec);
			}
		}
	}
}
