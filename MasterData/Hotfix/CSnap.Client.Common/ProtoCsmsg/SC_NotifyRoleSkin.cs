using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyRoleSkin : IMessage<SC_NotifyRoleSkin>, IMessage, IEquatable<SC_NotifyRoleSkin>, IDeepCloneable<SC_NotifyRoleSkin>
{
	private static readonly MessageParser<SC_NotifyRoleSkin> _parser = new MessageParser<SC_NotifyRoleSkin>(() => new SC_NotifyRoleSkin());

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinFieldNumber = 1;

	private RoleSkin roleSkin_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyRoleSkin> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RoleSkin RoleSkin
	{
		get
		{
			return roleSkin_;
		}
		set
		{
			roleSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyRoleSkin()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyRoleSkin(SC_NotifyRoleSkin other)
		: this()
	{
		roleSkin_ = ((other.roleSkin_ != null) ? other.roleSkin_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyRoleSkin Clone()
	{
		return new SC_NotifyRoleSkin(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyRoleSkin);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyRoleSkin other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoleSkin, other.RoleSkin))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (roleSkin_ != null)
		{
			num ^= RoleSkin.GetHashCode();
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
		if (roleSkin_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(RoleSkin);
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
		if (roleSkin_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoleSkin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyRoleSkin other)
	{
		if (other == null)
		{
			return;
		}
		if (other.roleSkin_ != null)
		{
			if (roleSkin_ == null)
			{
				RoleSkin = new RoleSkin();
			}
			RoleSkin.MergeFrom(other.RoleSkin);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (roleSkin_ == null)
			{
				RoleSkin = new RoleSkin();
			}
			input.ReadMessage(RoleSkin);
		}
	}
}
