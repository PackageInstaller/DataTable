using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardGroupExportGetReq : IMessage<SouShenCardGroupExportGetReq>, IMessage, IEquatable<SouShenCardGroupExportGetReq>, IDeepCloneable<SouShenCardGroupExportGetReq>
{
	private static readonly MessageParser<SouShenCardGroupExportGetReq> _parser = new MessageParser<SouShenCardGroupExportGetReq>(() => new SouShenCardGroupExportGetReq());

	private UnknownFieldSet _unknownFields;

	public const int ExportKeyFieldNumber = 1;

	private string ExportKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardGroupExportGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SouShenCardGroupExportGetReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportGetReq(SouShenCardGroupExportGetReq _1)
		: this()
	{
		ExportKey_ = _1.ExportKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupExportGetReq Clone()
	{
		return new SouShenCardGroupExportGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCardGroupExportGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupExportGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (ExportKey.Length != 0)
		{
			_1.WriteRawTag(10);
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
	public void MergeFrom(SouShenCardGroupExportGetReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ExportKey = _1.ReadString();
			}
		}
	}
}
