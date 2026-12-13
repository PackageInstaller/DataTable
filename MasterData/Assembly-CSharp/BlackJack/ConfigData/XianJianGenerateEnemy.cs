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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(237);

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
	public XianJianGenerateEnemy(XianJianGenerateEnemy _1)
		: this()
	{
		EnemyID_ = _1.EnemyID_;
		Second_ = _1.Second_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XianJianGenerateEnemy Clone()
	{
		return new XianJianGenerateEnemy(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XianJianGenerateEnemy);
	}

	[DebuggerNonUserCode]
	public bool Equals(XianJianGenerateEnemy _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EnemyID != _1.EnemyID)
		{
			return false;
		}
		if (Second != _1.Second)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EnemyID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EnemyID);
		}
		if (Second != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Second);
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
	public void MergeFrom(XianJianGenerateEnemy _1)
	{
		if (_1 != null)
		{
			if (_1.EnemyID != 0)
			{
				EnemyID = _1.EnemyID;
			}
			if (_1.Second != 0)
			{
				Second = _1.Second;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				EnemyID = _1.ReadInt32();
				break;
			case 16u:
				Second = _1.ReadInt32();
				break;
			}
		}
	}
}
