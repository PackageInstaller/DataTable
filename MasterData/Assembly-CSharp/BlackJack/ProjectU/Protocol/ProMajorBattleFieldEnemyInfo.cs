using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMajorBattleFieldEnemyInfo : IMessage<ProMajorBattleFieldEnemyInfo>, IMessage, IEquatable<ProMajorBattleFieldEnemyInfo>, IDeepCloneable<ProMajorBattleFieldEnemyInfo>
{
	private static readonly MessageParser<ProMajorBattleFieldEnemyInfo> _parser = new MessageParser<ProMajorBattleFieldEnemyInfo>(() => new ProMajorBattleFieldEnemyInfo());

	private UnknownFieldSet _unknownFields;

	public const int EnemyIdFieldNumber = 1;

	private int EnemyId_;

	public const int GridIdFieldNumber = 2;

	private int GridId_;

	public const int IsDefeatedFieldNumber = 3;

	private bool IsDefeated_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMajorBattleFieldEnemyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EnemyId
	{
		get
		{
			return EnemyId_;
		}
		set
		{
			EnemyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridId
	{
		get
		{
			return GridId_;
		}
		set
		{
			GridId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsDefeated
	{
		get
		{
			return IsDefeated_;
		}
		set
		{
			IsDefeated_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldEnemyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldEnemyInfo(ProMajorBattleFieldEnemyInfo p1)
		: this()
	{
		EnemyId_ = p1.EnemyId_;
		GridId_ = p1.GridId_;
		IsDefeated_ = p1.IsDefeated_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldEnemyInfo Clone()
	{
		return new ProMajorBattleFieldEnemyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMajorBattleFieldEnemyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMajorBattleFieldEnemyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EnemyId != p1.EnemyId)
		{
			return false;
		}
		if (GridId != p1.GridId)
		{
			return false;
		}
		if (IsDefeated != p1.IsDefeated)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EnemyId != 0)
		{
			num ^= EnemyId.GetHashCode();
		}
		if (GridId != 0)
		{
			num ^= GridId.GetHashCode();
		}
		if (IsDefeated)
		{
			num ^= IsDefeated.GetHashCode();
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
		if (EnemyId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EnemyId);
		}
		if (GridId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GridId);
		}
		if (IsDefeated)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsDefeated);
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
		if (EnemyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnemyId);
		}
		if (GridId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridId);
		}
		if (IsDefeated)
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
	public void MergeFrom(ProMajorBattleFieldEnemyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EnemyId != 0)
			{
				EnemyId = p1.EnemyId;
			}
			if (p1.GridId != 0)
			{
				GridId = p1.GridId;
			}
			if (p1.IsDefeated)
			{
				IsDefeated = p1.IsDefeated;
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
				EnemyId = p1.ReadInt32();
				break;
			case 16u:
				GridId = p1.ReadInt32();
				break;
			case 24u:
				IsDefeated = p1.ReadBool();
				break;
			}
		}
	}
}
