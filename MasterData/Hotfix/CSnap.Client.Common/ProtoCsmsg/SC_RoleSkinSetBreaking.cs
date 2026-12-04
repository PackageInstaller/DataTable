using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_RoleSkinSetBreaking : IMessage<SC_RoleSkinSetBreaking>, IMessage, IEquatable<SC_RoleSkinSetBreaking>, IDeepCloneable<SC_RoleSkinSetBreaking>
{
	private static readonly MessageParser<SC_RoleSkinSetBreaking> _parser = new MessageParser<SC_RoleSkinSetBreaking>(() => new SC_RoleSkinSetBreaking());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int SkinIdFieldNumber = 2;

	private int skinId_;

	public const int IsBreakingFieldNumber = 3;

	private bool isBreaking_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_RoleSkinSetBreaking> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBreaking
	{
		get
		{
			return isBreaking_;
		}
		set
		{
			isBreaking_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_RoleSkinSetBreaking()
	{
	}

	[DebuggerNonUserCode]
	public SC_RoleSkinSetBreaking(SC_RoleSkinSetBreaking other)
		: this()
	{
		errorCode_ = other.errorCode_;
		skinId_ = other.skinId_;
		isBreaking_ = other.isBreaking_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_RoleSkinSetBreaking Clone()
	{
		return new SC_RoleSkinSetBreaking(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_RoleSkinSetBreaking);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_RoleSkinSetBreaking other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (IsBreaking != other.IsBreaking)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (IsBreaking)
		{
			num ^= IsBreaking.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (SkinId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(SkinId);
		}
		if (IsBreaking)
		{
			output.WriteRawTag(24);
			output.WriteBool(IsBreaking);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (IsBreaking)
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
	public void MergeFrom(SC_RoleSkinSetBreaking other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.SkinId != 0)
			{
				SkinId = other.SkinId;
			}
			if (other.IsBreaking)
			{
				IsBreaking = other.IsBreaking;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				SkinId = input.ReadInt32();
				break;
			case 24u:
				IsBreaking = input.ReadBool();
				break;
			}
		}
	}
}
