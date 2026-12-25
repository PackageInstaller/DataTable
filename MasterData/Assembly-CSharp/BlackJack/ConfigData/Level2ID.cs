using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class Level2ID : IMessage<Level2ID>, IMessage, IEquatable<Level2ID>, IDeepCloneable<Level2ID>
{
	private static readonly MessageParser<Level2ID> _parser = new MessageParser<Level2ID>(() => new Level2ID());

	private UnknownFieldSet _unknownFields;

	public const int PlayerStartLevelFieldNumber = 1;

	private int PlayerStartLevel_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<Level2ID> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(135);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PlayerStartLevel
	{
		get
		{
			return PlayerStartLevel_;
		}
		set
		{
			PlayerStartLevel_ = value;
		}
	}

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
	public Level2ID()
	{
	}

	[DebuggerNonUserCode]
	public Level2ID(Level2ID p1)
		: this()
	{
		PlayerStartLevel_ = p1.PlayerStartLevel_;
		LevelId_ = p1.LevelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public Level2ID Clone()
	{
		return new Level2ID(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as Level2ID);
	}

	[DebuggerNonUserCode]
	public bool Equals(Level2ID p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PlayerStartLevel != p1.PlayerStartLevel)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerStartLevel != 0)
		{
			num ^= PlayerStartLevel.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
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
		if (PlayerStartLevel != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PlayerStartLevel);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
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
		if (PlayerStartLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerStartLevel);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Level2ID p1)
	{
		if (p1 != null)
		{
			if (p1.PlayerStartLevel != 0)
			{
				PlayerStartLevel = p1.PlayerStartLevel;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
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
				PlayerStartLevel = p1.ReadInt32();
				break;
			case 16u:
				LevelId = p1.ReadInt32();
				break;
			}
		}
	}
}
