using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GainExportLevelReward : IMessage<CS_GainExportLevelReward>, IMessage, IEquatable<CS_GainExportLevelReward>, IDeepCloneable<CS_GainExportLevelReward>
{
	private static readonly MessageParser<CS_GainExportLevelReward> _parser = new MessageParser<CS_GainExportLevelReward>(() => new CS_GainExportLevelReward());

	private UnknownFieldSet _unknownFields;

	public const int ExportLevelFieldNumber = 1;

	private int exportLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GainExportLevelReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleInfinitePoiReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ExportLevel
	{
		get
		{
			return exportLevel_;
		}
		set
		{
			exportLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_GainExportLevelReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_GainExportLevelReward(CS_GainExportLevelReward other)
		: this()
	{
		exportLevel_ = other.exportLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GainExportLevelReward Clone()
	{
		return new CS_GainExportLevelReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GainExportLevelReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GainExportLevelReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ExportLevel != other.ExportLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ExportLevel != 0)
		{
			num ^= ExportLevel.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ExportLevel != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ExportLevel);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ExportLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExportLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GainExportLevelReward other)
	{
		if (other != null)
		{
			if (other.ExportLevel != 0)
			{
				ExportLevel = other.ExportLevel;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				ExportLevel = input.ReadInt32();
			}
		}
	}
}
