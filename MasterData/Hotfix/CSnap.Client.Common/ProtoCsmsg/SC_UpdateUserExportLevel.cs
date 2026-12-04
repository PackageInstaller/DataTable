using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UpdateUserExportLevel : IMessage<SC_UpdateUserExportLevel>, IMessage, IEquatable<SC_UpdateUserExportLevel>, IDeepCloneable<SC_UpdateUserExportLevel>
{
	private static readonly MessageParser<SC_UpdateUserExportLevel> _parser = new MessageParser<SC_UpdateUserExportLevel>(() => new SC_UpdateUserExportLevel());

	private UnknownFieldSet _unknownFields;

	public const int ExportExpFieldNumber = 1;

	private int exportExp_;

	public const int ExportLevelFieldNumber = 2;

	private int exportLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateUserExportLevel> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleInfinitePoiReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ExportExp
	{
		get
		{
			return exportExp_;
		}
		set
		{
			exportExp_ = value;
		}
	}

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
	public SC_UpdateUserExportLevel()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserExportLevel(SC_UpdateUserExportLevel other)
		: this()
	{
		exportExp_ = other.exportExp_;
		exportLevel_ = other.exportLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserExportLevel Clone()
	{
		return new SC_UpdateUserExportLevel(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateUserExportLevel);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateUserExportLevel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ExportExp != other.ExportExp)
		{
			return false;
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
		if (ExportExp != 0)
		{
			num ^= ExportExp.GetHashCode();
		}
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
		if (ExportExp != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ExportExp);
		}
		if (ExportLevel != 0)
		{
			output.WriteRawTag(16);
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
		if (ExportExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExportExp);
		}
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
	public void MergeFrom(SC_UpdateUserExportLevel other)
	{
		if (other != null)
		{
			if (other.ExportExp != 0)
			{
				ExportExp = other.ExportExp;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ExportExp = input.ReadInt32();
				break;
			case 16u:
				ExportLevel = input.ReadInt32();
				break;
			}
		}
	}
}
