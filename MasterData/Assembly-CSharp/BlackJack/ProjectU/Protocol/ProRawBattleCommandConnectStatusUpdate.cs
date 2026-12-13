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
	public ProRawBattleCommandConnectStatusUpdate(ProRawBattleCommandConnectStatusUpdate _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		IsConnected_ = _1.IsConnected_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandConnectStatusUpdate Clone()
	{
		return new ProRawBattleCommandConnectStatusUpdate(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandConnectStatusUpdate);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandConnectStatusUpdate _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (IsConnected != _1.IsConnected)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (IsConnected)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsConnected);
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
	public void MergeFrom(ProRawBattleCommandConnectStatusUpdate _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.IsConnected)
			{
				IsConnected = _1.IsConnected;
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
				ControllerId = _1.ReadInt32();
				break;
			case 16u:
				IsConnected = _1.ReadBool();
				break;
			}
		}
	}
}
