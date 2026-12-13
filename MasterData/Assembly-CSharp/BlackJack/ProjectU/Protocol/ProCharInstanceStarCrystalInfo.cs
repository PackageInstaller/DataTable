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
	public ProCharInstanceStarCrystalInfo(ProCharInstanceStarCrystalInfo _1)
		: this()
	{
		StarCrystalSlot_ = _1.StarCrystalSlot_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharInstanceStarCrystalInfo Clone()
	{
		return new ProCharInstanceStarCrystalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharInstanceStarCrystalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharInstanceStarCrystalInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!StarCrystalSlot_.Equals(_1.StarCrystalSlot_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		StarCrystalSlot_.WriteTo(_1, _repeated_StarCrystalSlot_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProCharInstanceStarCrystalInfo _1)
	{
		if (_1 != null)
		{
			StarCrystalSlot_.Add(_1.StarCrystalSlot_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				StarCrystalSlot_.AddEntriesFrom(_1, _repeated_StarCrystalSlot_codec);
			}
		}
	}
}
