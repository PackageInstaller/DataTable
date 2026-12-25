using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruTowerResetSubLevelFormationReq : IMessage<JiuruTowerResetSubLevelFormationReq>, IMessage, IEquatable<JiuruTowerResetSubLevelFormationReq>, IDeepCloneable<JiuruTowerResetSubLevelFormationReq>
{
	private static readonly MessageParser<JiuruTowerResetSubLevelFormationReq> _parser = new MessageParser<JiuruTowerResetSubLevelFormationReq>(() => new JiuruTowerResetSubLevelFormationReq());

	private UnknownFieldSet _unknownFields;

	public const int SubLevelIdFieldNumber = 1;

	private int SubLevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuruTowerResetSubLevelFormationReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuruTowerReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public JiuruTowerResetSubLevelFormationReq()
	{
	}

	[DebuggerNonUserCode]
	public JiuruTowerResetSubLevelFormationReq(JiuruTowerResetSubLevelFormationReq p1)
		: this()
	{
		SubLevelId_ = p1.SubLevelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerResetSubLevelFormationReq Clone()
	{
		return new JiuruTowerResetSubLevelFormationReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuruTowerResetSubLevelFormationReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerResetSubLevelFormationReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (SubLevelId != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(JiuruTowerResetSubLevelFormationReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				SubLevelId = p1.ReadInt32();
			}
		}
	}
}
