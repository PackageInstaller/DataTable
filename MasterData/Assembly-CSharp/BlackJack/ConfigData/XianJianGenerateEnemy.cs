using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class XianJianGenerateEnemy : IMessage<XianJianGenerateEnemy>, IMessage, IEquatable<XianJianGenerateEnemy>, IDeepCloneable<XianJianGenerateEnemy>
{
	private static readonly MessageParser<XianJianGenerateEnemy> _parser = new MessageParser<XianJianGenerateEnemy>(() => new XianJianGenerateEnemy());

	private UnknownFieldSet _unknownFields;

	public const int EnemyIDFieldNumber = 1;

	private int EnemyID_;

	public const int SecondFieldNumber = 2;

	private int Second_;

	[DebuggerNonUserCode]
	public static MessageParser<XianJianGenerateEnemy> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(242);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EnemyID
	{
		get
		{
			return EnemyID_;
		}
		set
		{
			EnemyID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Second
	{
		get
		{
			return Second_;
		}
		set
		{
			Second_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XianJianGenerateEnemy()
	{
	}

	[DebuggerNonUserCode]
	public XianJianGenerateEnemy(XianJianGenerateEnemy p1)
		: this()
	{
		EnemyID_ = p1.EnemyID_;
		Second_ = p1.Second_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XianJianGenerateEnemy Clone()
	{
		return new XianJianGenerateEnemy(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XianJianGenerateEnemy);
	}

	[DebuggerNonUserCode]
	public bool Equals(XianJianGenerateEnemy p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EnemyID != p1.EnemyID)
		{
			return false;
		}
		if (Second != p1.Second)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EnemyID != 0)
		{
			num ^= EnemyID.GetHashCode();
		}
		if (Second != 0)
		{
			num ^= Second.GetHashCode();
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
		if (EnemyID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EnemyID);
		}
		if (Second != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Second);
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
		if (EnemyID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnemyID);
		}
		if (Second != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Second);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XianJianGenerateEnemy p1)
	{
		if (p1 != null)
		{
			if (p1.EnemyID != 0)
			{
				EnemyID = p1.EnemyID;
			}
			if (p1.Second != 0)
			{
				Second = p1.Second;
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
				EnemyID = p1.ReadInt32();
				break;
			case 16u:
				Second = p1.ReadInt32();
				break;
			}
		}
	}
}
