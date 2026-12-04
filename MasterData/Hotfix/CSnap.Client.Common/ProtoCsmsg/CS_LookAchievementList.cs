using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_LookAchievementList : IMessage<CS_LookAchievementList>, IMessage, IEquatable<CS_LookAchievementList>, IDeepCloneable<CS_LookAchievementList>
{
	private static readonly MessageParser<CS_LookAchievementList> _parser = new MessageParser<CS_LookAchievementList>(() => new CS_LookAchievementList());

	private UnknownFieldSet _unknownFields;

	public const int SystemIdFieldNumber = 1;

	private int systemId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_LookAchievementList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SystemId
	{
		get
		{
			return systemId_;
		}
		set
		{
			systemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_LookAchievementList()
	{
	}

	[DebuggerNonUserCode]
	public CS_LookAchievementList(CS_LookAchievementList other)
		: this()
	{
		systemId_ = other.systemId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_LookAchievementList Clone()
	{
		return new CS_LookAchievementList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_LookAchievementList);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_LookAchievementList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SystemId != other.SystemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SystemId != 0)
		{
			num ^= SystemId.GetHashCode();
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
		if (SystemId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SystemId);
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
		if (SystemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SystemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_LookAchievementList other)
	{
		if (other != null)
		{
			if (other.SystemId != 0)
			{
				SystemId = other.SystemId;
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
				SystemId = input.ReadInt32();
			}
		}
	}
}
