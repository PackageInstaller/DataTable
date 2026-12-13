using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharacterBatchEatExpReq : IMessage<CharacterBatchEatExpReq>, IMessage, IEquatable<CharacterBatchEatExpReq>, IDeepCloneable<CharacterBatchEatExpReq>
{
	private static readonly MessageParser<CharacterBatchEatExpReq> _parser = new MessageParser<CharacterBatchEatExpReq>(() => new CharacterBatchEatExpReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterIdFieldNumber = 1;

	private int CharacterId_;

	public const int ExpMaterialsFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ExpMaterials_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ExpMaterials_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CharacterBatchEatExpReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ExpMaterials => ExpMaterials_;

	[DebuggerNonUserCode]
	public CharacterBatchEatExpReq()
	{
	}

	[DebuggerNonUserCode]
	public CharacterBatchEatExpReq(CharacterBatchEatExpReq _1)
		: this()
	{
		CharacterId_ = _1.CharacterId_;
		ExpMaterials_ = _1.ExpMaterials_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharacterBatchEatExpReq Clone()
	{
		return new CharacterBatchEatExpReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharacterBatchEatExpReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharacterBatchEatExpReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (!ExpMaterials_.Equals(_1.ExpMaterials_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		num ^= ExpMaterials_.GetHashCode();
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharacterId);
		}
		ExpMaterials_.WriteTo(_1, _repeated_ExpMaterials_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		num += ExpMaterials_.CalculateSize(_repeated_ExpMaterials_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharacterBatchEatExpReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			ExpMaterials_.Add(_1.ExpMaterials_);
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
				CharacterId = _1.ReadInt32();
				break;
			case 18u:
				ExpMaterials_.AddEntriesFrom(_1, _repeated_ExpMaterials_codec);
				break;
			}
		}
	}
}
