using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_RoleSkinSetBreaking : IMessage<CS_RoleSkinSetBreaking>, IMessage, IEquatable<CS_RoleSkinSetBreaking>, IDeepCloneable<CS_RoleSkinSetBreaking>
{
	private static readonly MessageParser<CS_RoleSkinSetBreaking> _parser = new MessageParser<CS_RoleSkinSetBreaking>(() => new CS_RoleSkinSetBreaking());

	private UnknownFieldSet _unknownFields;

	public const int SkinIdFieldNumber = 1;

	private int skinId_;

	public const int IsBreakingFieldNumber = 2;

	private bool isBreaking_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_RoleSkinSetBreaking> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CS_RoleSkinSetBreaking()
	{
	}

	[DebuggerNonUserCode]
	public CS_RoleSkinSetBreaking(CS_RoleSkinSetBreaking other)
		: this()
	{
		skinId_ = other.skinId_;
		isBreaking_ = other.isBreaking_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_RoleSkinSetBreaking Clone()
	{
		return new CS_RoleSkinSetBreaking(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_RoleSkinSetBreaking);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_RoleSkinSetBreaking other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (SkinId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SkinId);
		}
		if (IsBreaking)
		{
			output.WriteRawTag(16);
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
	public void MergeFrom(CS_RoleSkinSetBreaking other)
	{
		if (other != null)
		{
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
				SkinId = input.ReadInt32();
				break;
			case 16u:
				IsBreaking = input.ReadBool();
				break;
			}
		}
	}
}
