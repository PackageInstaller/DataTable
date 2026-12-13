using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardGroupExportGetAck : IMessage<SouShenCardGroupExportGetAck>, IMessage, IEquatable<SouShenCardGroupExportGetAck>, IDeepCloneable<SouShenCardGroupExportGetAck>
{
	private static readonly MessageParser<SouShenCardGroupExportGetAck> _parser = new MessageParser<SouShenCardGroupExportGetAck>(() => new SouShenCardGroupExportGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ExportKeyFieldNumber = 2;

	private string ExportKey_ = "";

	public const int GroupInfoFieldNumber = 3;

	private ProSouShenCardGroupExportInfo GroupInfo_;

	public const int PartValidFieldNumber = 4;

	private bool PartValid_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardGroupExportGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(30);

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
	public ProSouShenCardGroupExportInfo GroupInfo
	{
		get
		{
			return GroupInfo_;
		}
		set
		{
			GroupInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PartValid
	{
		get
		{
			return PartValid_;
		}
		set
		{
			PartValid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportGetAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportGetAck(SouShenCardGroupExportGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ExportKey_ = _1.ExportKey_;
		GroupInfo_ = ((_1.GroupInfo_ != null) ? _1.GroupInfo_.Clone() : null);
		PartValid_ = _1.PartValid_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportGetAck Clone()
	{
		return new SouShenCardGroupExportGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCardGroupExportGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupExportGetAck _1)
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
		if (ExportKey != _1.ExportKey)
		{
			return false;
		}
		if (!object.Equals(GroupInfo, _1.GroupInfo))
		{
			return false;
		}
		if (PartValid != _1.PartValid)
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
		if (ExportKey.Length != 0)
		{
			num ^= ExportKey.GetHashCode();
		}
		if (GroupInfo_ != null)
		{
			num ^= GroupInfo.GetHashCode();
		}
		if (PartValid)
		{
			num ^= PartValid.GetHashCode();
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
		if (ExportKey.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(ExportKey);
		}
		if (GroupInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(GroupInfo);
		}
		if (PartValid)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(PartValid);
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
		if (ExportKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ExportKey);
		}
		if (GroupInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GroupInfo);
		}
		if (PartValid)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardGroupExportGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.ExportKey.Length != 0)
		{
			ExportKey = _1.ExportKey;
		}
		if (_1.GroupInfo_ != null)
		{
			if (GroupInfo_ == null)
			{
				GroupInfo_ = new ProSouShenCardGroupExportInfo();
			}
			GroupInfo.MergeFrom(_1.GroupInfo);
		}
		if (_1.PartValid)
		{
			PartValid = _1.PartValid;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 18u:
				ExportKey = _1.ReadString();
				break;
			case 26u:
				if (GroupInfo_ == null)
				{
					GroupInfo_ = new ProSouShenCardGroupExportInfo();
				}
				_1.ReadMessage(GroupInfo_);
				break;
			case 32u:
				PartValid = _1.ReadBool();
				break;
			}
		}
	}
}
