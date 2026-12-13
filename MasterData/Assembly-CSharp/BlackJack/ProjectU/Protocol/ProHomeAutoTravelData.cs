using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeAutoTravelData : IMessage<ProHomeAutoTravelData>, IMessage, IEquatable<ProHomeAutoTravelData>, IDeepCloneable<ProHomeAutoTravelData>
{
	private static readonly MessageParser<ProHomeAutoTravelData> _parser = new MessageParser<ProHomeAutoTravelData>(() => new ProHomeAutoTravelData());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	public const int CharacterIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CharacterIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CharacterIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeAutoTravelData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(293);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharacterIds => CharacterIds_;

	[DebuggerNonUserCode]
	public ProHomeAutoTravelData()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeAutoTravelData(ProHomeAutoTravelData _1)
		: this()
	{
		CityId_ = _1.CityId_;
		CharacterIds_ = _1.CharacterIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeAutoTravelData Clone()
	{
		return new ProHomeAutoTravelData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeAutoTravelData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeAutoTravelData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (!CharacterIds_.Equals(_1.CharacterIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		num ^= CharacterIds_.GetHashCode();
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
		if (CityId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CityId);
		}
		CharacterIds_.WriteTo(_1, _repeated_CharacterIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		num += CharacterIds_.CalculateSize(_repeated_CharacterIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeAutoTravelData _1)
	{
		if (_1 != null)
		{
			if (_1.CityId != 0)
			{
				CityId = _1.CityId;
			}
			CharacterIds_.Add(_1.CharacterIds_);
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
				CityId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CharacterIds_.AddEntriesFrom(_1, _repeated_CharacterIds_codec);
				break;
			}
		}
	}
}
