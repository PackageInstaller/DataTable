using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandUpdatePrepareTeam : IMessage<ProRawBattleCommandUpdatePrepareTeam>, IMessage, IEquatable<ProRawBattleCommandUpdatePrepareTeam>, IDeepCloneable<ProRawBattleCommandUpdatePrepareTeam>
{
	private static readonly MessageParser<ProRawBattleCommandUpdatePrepareTeam> _parser = new MessageParser<ProRawBattleCommandUpdatePrepareTeam>(() => new ProRawBattleCommandUpdatePrepareTeam());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int BoxCharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_BoxCharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> BoxCharIds_ = new RepeatedField<int>();

	public const int ExecuteTimeFieldNumber = 3;

	private long ExecuteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandUpdatePrepareTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(30);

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
	public RepeatedField<int> BoxCharIds => BoxCharIds_;

	[DebuggerNonUserCode]
	public long ExecuteTime
	{
		get
		{
			return ExecuteTime_;
		}
		set
		{
			ExecuteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandUpdatePrepareTeam()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandUpdatePrepareTeam(ProRawBattleCommandUpdatePrepareTeam p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		BoxCharIds_ = p1.BoxCharIds_.Clone();
		ExecuteTime_ = p1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandUpdatePrepareTeam Clone()
	{
		return new ProRawBattleCommandUpdatePrepareTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandUpdatePrepareTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandUpdatePrepareTeam p1)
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
		if (!BoxCharIds_.Equals(p1.BoxCharIds_))
		{
			return false;
		}
		if (ExecuteTime != p1.ExecuteTime)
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
		num ^= BoxCharIds_.GetHashCode();
		if (ExecuteTime != 0L)
		{
			num ^= ExecuteTime.GetHashCode();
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
		BoxCharIds_.WriteTo(p1, _repeated_BoxCharIds_codec);
		if (ExecuteTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(ExecuteTime);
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
		num += BoxCharIds_.CalculateSize(_repeated_BoxCharIds_codec);
		if (ExecuteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExecuteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandUpdatePrepareTeam p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			BoxCharIds_.Add(p1.BoxCharIds_);
			if (p1.ExecuteTime != 0L)
			{
				ExecuteTime = p1.ExecuteTime;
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
			case 18u:
				BoxCharIds_.AddEntriesFrom(p1, _repeated_BoxCharIds_codec);
				break;
			case 24u:
				ExecuteTime = p1.ReadInt64();
				break;
			}
		}
	}
}
