using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardGroupExportAck : IMessage<SouShenCardGroupExportAck>, IMessage, IEquatable<SouShenCardGroupExportAck>, IDeepCloneable<SouShenCardGroupExportAck>
{
	private static readonly MessageParser<SouShenCardGroupExportAck> _parser = new MessageParser<SouShenCardGroupExportAck>(() => new SouShenCardGroupExportAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GroupIdFieldNumber = 2;

	private int GroupId_;

	public const int ExportKeyFieldNumber = 3;

	private string ExportKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardGroupExportAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(28);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ExportKey
	{
		get
		{
			return ExportKey_;
		}
		set
		{
			ExportKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportAck(SouShenCardGroupExportAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GroupId_ = _1.GroupId_;
		ExportKey_ = _1.ExportKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportAck Clone()
	{
		return new SouShenCardGroupExportAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCardGroupExportAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupExportAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (ExportKey != _1.ExportKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (ExportKey.Length != 0)
		{
			num ^= ExportKey.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GroupId);
		}
		if (ExportKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ExportKey);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (ExportKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ExportKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardGroupExportAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.ExportKey.Length != 0)
			{
				ExportKey = _1.ExportKey;
			}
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				GroupId = _1.ReadInt32();
				break;
			case 26u:
				ExportKey = _1.ReadString();
				break;
			}
		}
	}
}
