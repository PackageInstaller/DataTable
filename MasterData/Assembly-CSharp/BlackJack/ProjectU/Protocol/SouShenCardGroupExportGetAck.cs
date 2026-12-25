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
	public SouShenCardGroupExportGetAck(SouShenCardGroupExportGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ExportKey_ = p1.ExportKey_;
		GroupInfo_ = ((p1.GroupInfo_ != null) ? p1.GroupInfo_.Clone() : null);
		PartValid_ = p1.PartValid_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportGetAck Clone()
	{
		return new SouShenCardGroupExportGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCardGroupExportGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupExportGetAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ExportKey != p1.ExportKey)
		{
			return false;
		}
		if (!object.Equals(GroupInfo, p1.GroupInfo))
		{
			return false;
		}
		if (PartValid != p1.PartValid)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ExportKey.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(ExportKey);
		}
		if (GroupInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(GroupInfo);
		}
		if (PartValid)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(PartValid);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SouShenCardGroupExportGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.ExportKey.Length != 0)
		{
			ExportKey = p1.ExportKey;
		}
		if (p1.GroupInfo_ != null)
		{
			if (GroupInfo_ == null)
			{
				GroupInfo_ = new ProSouShenCardGroupExportInfo();
			}
			GroupInfo.MergeFrom(p1.GroupInfo);
		}
		if (p1.PartValid)
		{
			PartValid = p1.PartValid;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				ExportKey = p1.ReadString();
				break;
			case 26u:
				if (GroupInfo_ == null)
				{
					GroupInfo_ = new ProSouShenCardGroupExportInfo();
				}
				p1.ReadMessage(GroupInfo_);
				break;
			case 32u:
				PartValid = p1.ReadBool();
				break;
			}
		}
	}
}
