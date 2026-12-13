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
	public ProCharacterStarCrystalInfo(ProCharacterStarCrystalInfo _1)
		: this()
	{
		StarCrystalSlot_ = _1.StarCrystalSlot_.Clone();
		StarCrystalSlotRandomResult_ = _1.StarCrystalSlotRandomResult_.Clone();
		StarCrystalSparkleStep_ = _1.StarCrystalSparkleStep_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterStarCrystalInfo Clone()
	{
		return new ProCharacterStarCrystalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterStarCrystalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterStarCrystalInfo _1)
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
		if (!StarCrystalSlotRandomResult_.Equals(_1.StarCrystalSlotRandomResult_))
		{
			return false;
		}
		if (!StarCrystalSparkleStep_.Equals(_1.StarCrystalSparkleStep_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		StarCrystalSlot_.WriteTo(_1, _repeated_StarCrystalSlot_codec);
		StarCrystalSlotRandomResult_.WriteTo(_1, _repeated_StarCrystalSlotRandomResult_codec);
		StarCrystalSparkleStep_.WriteTo(_1, _repeated_StarCrystalSparkleStep_codec);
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
		num += StarCrystalSlotRandomResult_.CalculateSize(_repeated_StarCrystalSlotRandomResult_codec);
		num += StarCrystalSparkleStep_.CalculateSize(_repeated_StarCrystalSparkleStep_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterStarCrystalInfo _1)
	{
		if (_1 != null)
		{
			StarCrystalSlot_.Add(_1.StarCrystalSlot_);
			StarCrystalSlotRandomResult_.Add(_1.StarCrystalSlotRandomResult_);
			StarCrystalSparkleStep_.Add(_1.StarCrystalSparkleStep_);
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
			case 10u:
				StarCrystalSlot_.AddEntriesFrom(_1, _repeated_StarCrystalSlot_codec);
				break;
			case 18u:
				StarCrystalSlotRandomResult_.AddEntriesFrom(_1, _repeated_StarCrystalSlotRandomResult_codec);
				break;
			case 26u:
				StarCrystalSparkleStep_.AddEntriesFrom(_1, _repeated_StarCrystalSparkleStep_codec);
				break;
			}
		}
	}
}
