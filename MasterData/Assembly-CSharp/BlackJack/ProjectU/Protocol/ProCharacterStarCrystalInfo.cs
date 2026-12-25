using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterStarCrystalInfo : IMessage<ProCharacterStarCrystalInfo>, IMessage, IEquatable<ProCharacterStarCrystalInfo>, IDeepCloneable<ProCharacterStarCrystalInfo>
{
	private static readonly MessageParser<ProCharacterStarCrystalInfo> _parser = new MessageParser<ProCharacterStarCrystalInfo>(() => new ProCharacterStarCrystalInfo());

	private UnknownFieldSet _unknownFields;

	public const int StarCrystalSlotFieldNumber = 1;

	private static readonly FieldCodec<ProDictionary> _repeated_StarCrystalSlot_codec = FieldCodec.ForMessage(10u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> StarCrystalSlot_ = new RepeatedField<ProDictionary>();

	public const int StarCrystalSlotRandomResultFieldNumber = 2;

	private static readonly FieldCodec<ProDictionary> _repeated_StarCrystalSlotRandomResult_codec = FieldCodec.ForMessage(18u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> StarCrystalSlotRandomResult_ = new RepeatedField<ProDictionary>();

	public const int StarCrystalSparkleStepFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_StarCrystalSparkleStep_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> StarCrystalSparkleStep_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterStarCrystalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(221);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> StarCrystalSlot => StarCrystalSlot_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> StarCrystalSlotRandomResult => StarCrystalSlotRandomResult_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> StarCrystalSparkleStep => StarCrystalSparkleStep_;

	[DebuggerNonUserCode]
	public ProCharacterStarCrystalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterStarCrystalInfo(ProCharacterStarCrystalInfo p1)
		: this()
	{
		StarCrystalSlot_ = p1.StarCrystalSlot_.Clone();
		StarCrystalSlotRandomResult_ = p1.StarCrystalSlotRandomResult_.Clone();
		StarCrystalSparkleStep_ = p1.StarCrystalSparkleStep_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterStarCrystalInfo Clone()
	{
		return new ProCharacterStarCrystalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterStarCrystalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterStarCrystalInfo p1)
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
		if (!StarCrystalSlotRandomResult_.Equals(p1.StarCrystalSlotRandomResult_))
		{
			return false;
		}
		if (!StarCrystalSparkleStep_.Equals(p1.StarCrystalSparkleStep_))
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
		num ^= StarCrystalSlotRandomResult_.GetHashCode();
		num ^= StarCrystalSparkleStep_.GetHashCode();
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
		StarCrystalSlotRandomResult_.WriteTo(p1, _repeated_StarCrystalSlotRandomResult_codec);
		StarCrystalSparkleStep_.WriteTo(p1, _repeated_StarCrystalSparkleStep_codec);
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
		num += StarCrystalSlotRandomResult_.CalculateSize(_repeated_StarCrystalSlotRandomResult_codec);
		num += StarCrystalSparkleStep_.CalculateSize(_repeated_StarCrystalSparkleStep_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterStarCrystalInfo p1)
	{
		if (p1 != null)
		{
			StarCrystalSlot_.Add(p1.StarCrystalSlot_);
			StarCrystalSlotRandomResult_.Add(p1.StarCrystalSlotRandomResult_);
			StarCrystalSparkleStep_.Add(p1.StarCrystalSparkleStep_);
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
			case 10u:
				StarCrystalSlot_.AddEntriesFrom(p1, _repeated_StarCrystalSlot_codec);
				break;
			case 18u:
				StarCrystalSlotRandomResult_.AddEntriesFrom(p1, _repeated_StarCrystalSlotRandomResult_codec);
				break;
			case 26u:
				StarCrystalSparkleStep_.AddEntriesFrom(p1, _repeated_StarCrystalSparkleStep_codec);
				break;
			}
		}
	}
}
