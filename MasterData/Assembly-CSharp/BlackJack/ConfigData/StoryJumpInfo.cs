using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class StoryJumpInfo : IMessage<StoryJumpInfo>, IMessage, IEquatable<StoryJumpInfo>, IDeepCloneable<StoryJumpInfo>
{
	private static readonly MessageParser<StoryJumpInfo> _parser = new MessageParser<StoryJumpInfo>(() => new StoryJumpInfo());

	private UnknownFieldSet _unknownFields;

	public const int GameFuncTypeFieldNumber = 1;

	private GameFunctionType GameFuncType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int P2FieldNumber = 3;

	private int P2_;

	public const int P3FieldNumber = 4;

	private int P3_;

	[DebuggerNonUserCode]
	public static MessageParser<StoryJumpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(206);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public GameFunctionType GameFuncType
	{
		get
		{
			return GameFuncType_;
		}
		set
		{
			GameFuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P3
	{
		get
		{
			return P3_;
		}
		set
		{
			P3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StoryJumpInfo()
	{
	}

	[DebuggerNonUserCode]
	public StoryJumpInfo(StoryJumpInfo _1)
		: this()
	{
		GameFuncType_ = _1.GameFuncType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StoryJumpInfo Clone()
	{
		return new StoryJumpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as StoryJumpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(StoryJumpInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameFuncType != _1.GameFuncType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (P3 != _1.P3)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameFuncType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFuncType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (P3 != 0)
		{
			num ^= P3.GetHashCode();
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
		if (GameFuncType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)GameFuncType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(P2);
		}
		if (P3 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(P3);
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
		if (GameFuncType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFuncType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (P3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P3);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StoryJumpInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				GameFuncType = _1.GameFuncType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
			}
			if (_1.P3 != 0)
			{
				P3 = _1.P3;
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
				GameFuncType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 16u:
				P1 = _1.ReadInt32();
				break;
			case 24u:
				P2 = _1.ReadInt32();
				break;
			case 32u:
				P3 = _1.ReadInt32();
				break;
			}
		}
	}
}
