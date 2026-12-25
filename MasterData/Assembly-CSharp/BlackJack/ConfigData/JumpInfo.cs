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
	public JumpInfo(JumpInfo p1)
		: this()
	{
		IntegrationActivityJumpType_ = p1.IntegrationActivityJumpType_;
		JumpId_ = p1.JumpId_;
		Param_ = p1.Param_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JumpInfo Clone()
	{
		return new JumpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JumpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(JumpInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IntegrationActivityJumpType != p1.IntegrationActivityJumpType)
		{
			return false;
		}
		if (JumpId != p1.JumpId)
		{
			return false;
		}
		if (Param != p1.Param)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (IntegrationActivityJumpType != IntegrationActivityJumpType.IntegrationActivityJumpType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)IntegrationActivityJumpType);
		}
		if (JumpId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(JumpId);
		}
		if (Param != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Param);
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
	public void MergeFrom(JumpInfo p1)
	{
		if (p1 != null)
		{
			if (p1.IntegrationActivityJumpType != IntegrationActivityJumpType.IntegrationActivityJumpType_None)
			{
				IntegrationActivityJumpType = p1.IntegrationActivityJumpType;
			}
			if (p1.JumpId != 0)
			{
				JumpId = p1.JumpId;
			}
			if (p1.Param != 0)
			{
				Param = p1.Param;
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
				IntegrationActivityJumpType_ = (IntegrationActivityJumpType)p1.ReadEnum();
				break;
			case 16u:
				JumpId = p1.ReadInt32();
				break;
			case 24u:
				Param = p1.ReadInt32();
				break;
			}
		}
	}
}
