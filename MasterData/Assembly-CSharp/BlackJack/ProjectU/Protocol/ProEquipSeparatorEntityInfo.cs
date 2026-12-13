using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProEquipSeparatorEntityInfo : IMessage<ProEquipSeparatorEntityInfo>, IMessage, IEquatable<ProEquipSeparatorEntityInfo>, IDeepCloneable<ProEquipSeparatorEntityInfo>
{
	private static readonly MessageParser<ProEquipSeparatorEntityInfo> _parser = new MessageParser<ProEquipSeparatorEntityInfo>(() => new ProEquipSeparatorEntityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ESTypeFieldNumber = 1;

	private int ESType_;

	public const int AllCharactersFieldNumber = 2;

	private static readonly FieldCodec<ProEquipSeparatorCharacterInfo> _repeated_AllCharacters_codec = FieldCodec.ForMessage(18u, ProEquipSeparatorCharacterInfo.Parser);

	private readonly RepeatedField<ProEquipSeparatorCharacterInfo> AllCharacters_ = new RepeatedField<ProEquipSeparatorCharacterInfo>();

	public const int NewCharacterIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_NewCharacterIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> NewCharacterIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProEquipSeparatorEntityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProEquipSeparatorCharacterInfo> AllCharacters => AllCharacters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NewCharacterIds => NewCharacterIds_;

	[DebuggerNonUserCode]
	public ProEquipSeparatorEntityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProEquipSeparatorEntityInfo(ProEquipSeparatorEntityInfo _1)
		: this()
	{
		ESType_ = _1.ESType_;
		AllCharacters_ = _1.AllCharacters_.Clone();
		NewCharacterIds_ = _1.NewCharacterIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProEquipSeparatorEntityInfo Clone()
	{
		return new ProEquipSeparatorEntityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProEquipSeparatorEntityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProEquipSeparatorEntityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ESType != _1.ESType)
		{
			return false;
		}
		if (!AllCharacters_.Equals(_1.AllCharacters_))
		{
			return false;
		}
		if (!NewCharacterIds_.Equals(_1.NewCharacterIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ESType != 0)
		{
			num ^= ESType.GetHashCode();
		}
		num ^= AllCharacters_.GetHashCode();
		num ^= NewCharacterIds_.GetHashCode();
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
		if (ESType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ESType);
		}
		AllCharacters_.WriteTo(_1, _repeated_AllCharacters_codec);
		NewCharacterIds_.WriteTo(_1, _repeated_NewCharacterIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ESType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ESType);
		}
		num += AllCharacters_.CalculateSize(_repeated_AllCharacters_codec);
		num += NewCharacterIds_.CalculateSize(_repeated_NewCharacterIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProEquipSeparatorEntityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ESType != 0)
			{
				ESType = _1.ESType;
			}
			AllCharacters_.Add(_1.AllCharacters_);
			NewCharacterIds_.Add(_1.NewCharacterIds_);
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
				ESType = _1.ReadInt32();
				break;
			case 18u:
				AllCharacters_.AddEntriesFrom(_1, _repeated_AllCharacters_codec);
				break;
			case 24u:
			case 26u:
				NewCharacterIds_.AddEntriesFrom(_1, _repeated_NewCharacterIds_codec);
				break;
			}
		}
	}
}
