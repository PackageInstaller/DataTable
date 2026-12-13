using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class JumpInfo : IMessage<JumpInfo>, IMessage, IEquatable<JumpInfo>, IDeepCloneable<JumpInfo>
{
	private static readonly MessageParser<JumpInfo> _parser = new MessageParser<JumpInfo>(() => new JumpInfo());

	private UnknownFieldSet _unknownFields;

	public const int IntegrationActivityJumpTypeFieldNumber = 1;

	private IntegrationActivityJumpType IntegrationActivityJumpType_;

	public const int JumpIdFieldNumber = 2;

	private int JumpId_;

	public const int ParamFieldNumber = 3;

	private int Param_;

	[DebuggerNonUserCode]
	public static MessageParser<JumpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(132);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public IntegrationActivityJumpType IntegrationActivityJumpType
	{
		get
		{
			return IntegrationActivityJumpType_;
		}
		set
		{
			IntegrationActivityJumpType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JumpId
	{
		get
		{
			return JumpId_;
		}
		set
		{
			JumpId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param
	{
		get
		{
			return Param_;
		}
		set
		{
			Param_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JumpInfo()
	{
	}

	[DebuggerNonUserCode]
	public JumpInfo(JumpInfo _1)
		: this()
	{
		IntegrationActivityJumpType_ = _1.IntegrationActivityJumpType_;
		JumpId_ = _1.JumpId_;
		Param_ = _1.Param_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JumpInfo Clone()
	{
		return new JumpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JumpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(JumpInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IntegrationActivityJumpType != _1.IntegrationActivityJumpType)
		{
			return false;
		}
		if (JumpId != _1.JumpId)
		{
			return false;
		}
		if (Param != _1.Param)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IntegrationActivityJumpType != IntegrationActivityJumpType.IntegrationActivityJumpType_None)
		{
			num ^= IntegrationActivityJumpType.GetHashCode();
		}
		if (JumpId != 0)
		{
			num ^= JumpId.GetHashCode();
		}
		if (Param != 0)
		{
			num ^= Param.GetHashCode();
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
		if (IntegrationActivityJumpType != IntegrationActivityJumpType.IntegrationActivityJumpType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)IntegrationActivityJumpType);
		}
		if (JumpId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(JumpId);
		}
		if (Param != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Param);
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
		if (IntegrationActivityJumpType != IntegrationActivityJumpType.IntegrationActivityJumpType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IntegrationActivityJumpType);
		}
		if (JumpId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JumpId);
		}
		if (Param != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JumpInfo _1)
	{
		if (_1 != null)
		{
			if (_1.IntegrationActivityJumpType != IntegrationActivityJumpType.IntegrationActivityJumpType_None)
			{
				IntegrationActivityJumpType = _1.IntegrationActivityJumpType;
			}
			if (_1.JumpId != 0)
			{
				JumpId = _1.JumpId;
			}
			if (_1.Param != 0)
			{
				Param = _1.Param;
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
				IntegrationActivityJumpType_ = (IntegrationActivityJumpType)_1.ReadEnum();
				break;
			case 16u:
				JumpId = _1.ReadInt32();
				break;
			case 24u:
				Param = _1.ReadInt32();
				break;
			}
		}
	}
}
