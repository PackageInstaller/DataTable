using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EightDiagramBattleStartReq : IMessage<EightDiagramBattleStartReq>, IMessage, IEquatable<EightDiagramBattleStartReq>, IDeepCloneable<EightDiagramBattleStartReq>
{
	private static readonly MessageParser<EightDiagramBattleStartReq> _parser = new MessageParser<EightDiagramBattleStartReq>(() => new EightDiagramBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int IsHardFieldNumber = 2;

	private bool IsHard_;

	[DebuggerNonUserCode]
	public static MessageParser<EightDiagramBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EightDiagramReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHard
	{
		get
		{
			return IsHard_;
		}
		set
		{
			IsHard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EightDiagramBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public EightDiagramBattleStartReq(EightDiagramBattleStartReq p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		IsHard_ = p1.IsHard_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EightDiagramBattleStartReq Clone()
	{
		return new EightDiagramBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EightDiagramBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EightDiagramBattleStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (IsHard != p1.IsHard)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (IsHard)
		{
			num ^= IsHard.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (IsHard)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsHard);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsHard)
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
	public void MergeFrom(EightDiagramBattleStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.IsHard)
			{
				IsHard = p1.IsHard;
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				IsHard = p1.ReadBool();
				break;
			}
		}
	}
}
