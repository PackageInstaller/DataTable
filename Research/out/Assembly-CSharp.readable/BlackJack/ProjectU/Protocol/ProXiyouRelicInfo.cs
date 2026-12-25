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
	public ProXiyouRelicInfo(ProXiyouRelicInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		InsId_ = p1.InsId_;
		ParamsInt_ = p1.ParamsInt_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouRelicInfo Clone()
	{
		return new ProXiyouRelicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouRelicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouRelicInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (InsId != p1.InsId)
		{
			return false;
		}
		if (!ParamsInt_.Equals(p1.ParamsInt_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (InsId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(InsId);
		}
		ParamsInt_.WriteTo(p1, _repeated_ParamsInt_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProXiyouRelicInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.InsId != 0L)
			{
				InsId = p1.InsId;
			}
			ParamsInt_.Add(p1.ParamsInt_);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				InsId = p1.ReadUInt64();
				break;
			case 24u:
			case 26u:
				ParamsInt_.AddEntriesFrom(p1, _repeated_ParamsInt_codec);
				break;
			}
		}
	}
}
