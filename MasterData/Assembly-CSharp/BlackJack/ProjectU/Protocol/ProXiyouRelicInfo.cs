using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouRelicInfo : IMessage<ProXiyouRelicInfo>, IMessage, IEquatable<ProXiyouRelicInfo>, IDeepCloneable<ProXiyouRelicInfo>
{
	private static readonly MessageParser<ProXiyouRelicInfo> _parser = new MessageParser<ProXiyouRelicInfo>(() => new ProXiyouRelicInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int InsIdFieldNumber = 2;

	private ulong InsId_;

	public const int ParamsIntFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ParamsInt_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ParamsInt_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouRelicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(373);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong InsId
	{
		get
		{
			return InsId_;
		}
		set
		{
			InsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ParamsInt => ParamsInt_;

	[DebuggerNonUserCode]
	public ProXiyouRelicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouRelicInfo(ProXiyouRelicInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		InsId_ = _1.InsId_;
		ParamsInt_ = _1.ParamsInt_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouRelicInfo Clone()
	{
		return new ProXiyouRelicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouRelicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouRelicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (InsId != _1.InsId)
		{
			return false;
		}
		if (!ParamsInt_.Equals(_1.ParamsInt_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (InsId != 0L)
		{
			num ^= InsId.GetHashCode();
		}
		num ^= ParamsInt_.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (InsId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InsId);
		}
		ParamsInt_.WriteTo(_1, _repeated_ParamsInt_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (InsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InsId);
		}
		num += ParamsInt_.CalculateSize(_repeated_ParamsInt_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouRelicInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.InsId != 0L)
			{
				InsId = _1.InsId;
			}
			ParamsInt_.Add(_1.ParamsInt_);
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				InsId = _1.ReadUInt64();
				break;
			case 24u:
			case 26u:
				ParamsInt_.AddEntriesFrom(_1, _repeated_ParamsInt_codec);
				break;
			}
		}
	}
}
