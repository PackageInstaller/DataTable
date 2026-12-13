using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class Prerequest : IMessage<Prerequest>, IMessage, IEquatable<Prerequest>, IDeepCloneable<Prerequest>
{
	private static readonly MessageParser<Prerequest> _parser = new MessageParser<Prerequest>(() => new Prerequest());

	private UnknownFieldSet _unknownFields;

	public const int TalentIDFieldNumber = 1;

	private int TalentID_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	[DebuggerNonUserCode]
	public static MessageParser<Prerequest> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(166);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TalentID
	{
		get
		{
			return TalentID_;
		}
		set
		{
			TalentID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Prerequest()
	{
	}

	[DebuggerNonUserCode]
	public Prerequest(Prerequest _1)
		: this()
	{
		TalentID_ = _1.TalentID_;
		Level_ = _1.Level_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public Prerequest Clone()
	{
		return new Prerequest(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as Prerequest);
	}

	[DebuggerNonUserCode]
	public bool Equals(Prerequest _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TalentID != _1.TalentID)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TalentID != 0)
		{
			num ^= TalentID.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (TalentID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TalentID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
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
		if (TalentID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentID);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Prerequest _1)
	{
		if (_1 != null)
		{
			if (_1.TalentID != 0)
			{
				TalentID = _1.TalentID;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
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
				TalentID = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			}
		}
	}
}
