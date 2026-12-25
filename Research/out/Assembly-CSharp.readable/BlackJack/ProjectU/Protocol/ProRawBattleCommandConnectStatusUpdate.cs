using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandConnectStatusUpdate : IMessage<ProRawBattleCommandConnectStatusUpdate>, IMessage, IEquatable<ProRawBattleCommandConnectStatusUpdate>, IDeepCloneable<ProRawBattleCommandConnectStatusUpdate>
{
	private static readonly MessageParser<ProRawBattleCommandConnectStatusUpdate> _parser = new MessageParser<ProRawBattleCommandConnectStatusUpdate>(() => new ProRawBattleCommandConnectStatusUpdate());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int IsConnectedFieldNumber = 2;

	private bool IsConnected_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandConnectStatusUpdate> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsConnected
	{
		get
		{
			return IsConnected_;
		}
		set
		{
			IsConnected_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandConnectStatusUpdate()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandConnectStatusUpdate(ProRawBattleCommandConnectStatusUpdate p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		IsConnected_ = p1.IsConnected_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandConnectStatusUpdate Clone()
	{
		return new ProRawBattleCommandConnectStatusUpdate(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandConnectStatusUpdate);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandConnectStatusUpdate p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (IsConnected != p1.IsConnected)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (IsConnected)
		{
			num ^= IsConnected.GetHashCode();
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
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (IsConnected)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsConnected);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (IsConnected)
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
	public void MergeFrom(ProRawBattleCommandConnectStatusUpdate p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.IsConnected)
			{
				IsConnected = p1.IsConnected;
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
				ControllerId = p1.ReadInt32();
				break;
			case 16u:
				IsConnected = p1.ReadBool();
				break;
			}
		}
	}
}
