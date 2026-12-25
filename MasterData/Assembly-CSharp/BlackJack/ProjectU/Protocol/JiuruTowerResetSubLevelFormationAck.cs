using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruTowerResetSubLevelFormationAck : IMessage<JiuruTowerResetSubLevelFormationAck>, IMessage, IEquatable<JiuruTowerResetSubLevelFormationAck>, IDeepCloneable<JiuruTowerResetSubLevelFormationAck>
{
	private static readonly MessageParser<JiuruTowerResetSubLevelFormationAck> _parser = new MessageParser<JiuruTowerResetSubLevelFormationAck>(() => new JiuruTowerResetSubLevelFormationAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SubLevelIdFieldNumber = 2;

	private int SubLevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuruTowerResetSubLevelFormationAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuruTowerReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int SubLevelId
	{
		get
		{
			return SubLevelId_;
		}
		set
		{
			SubLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuruTowerResetSubLevelFormationAck()
	{
	}

	[DebuggerNonUserCode]
	public JiuruTowerResetSubLevelFormationAck(JiuruTowerResetSubLevelFormationAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SubLevelId_ = p1.SubLevelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerResetSubLevelFormationAck Clone()
	{
		return new JiuruTowerResetSubLevelFormationAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuruTowerResetSubLevelFormationAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerResetSubLevelFormationAck p1)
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
		if (SubLevelId != p1.SubLevelId)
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
		if (SubLevelId != 0)
		{
			num ^= SubLevelId.GetHashCode();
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
		if (SubLevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SubLevelId);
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
		if (SubLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruTowerResetSubLevelFormationAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SubLevelId != 0)
			{
				SubLevelId = p1.SubLevelId;
			}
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				SubLevelId = p1.ReadInt32();
				break;
			}
		}
	}
}
