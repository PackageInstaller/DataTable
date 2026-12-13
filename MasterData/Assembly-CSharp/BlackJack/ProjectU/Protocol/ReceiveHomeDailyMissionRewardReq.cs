using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ReceiveHomeDailyMissionRewardReq : IMessage<ReceiveHomeDailyMissionRewardReq>, IMessage, IEquatable<ReceiveHomeDailyMissionRewardReq>, IDeepCloneable<ReceiveHomeDailyMissionRewardReq>
{
	private static readonly MessageParser<ReceiveHomeDailyMissionRewardReq> _parser = new MessageParser<ReceiveHomeDailyMissionRewardReq>(() => new ReceiveHomeDailyMissionRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int CharacterFieldNumber = 1;

	private int Character_;

	[DebuggerNonUserCode]
	public static MessageParser<ReceiveHomeDailyMissionRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(60);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Character
	{
		get
		{
			return Character_;
		}
		set
		{
			Character_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReceiveHomeDailyMissionRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public ReceiveHomeDailyMissionRewardReq(ReceiveHomeDailyMissionRewardReq _1)
		: this()
	{
		Character_ = _1.Character_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReceiveHomeDailyMissionRewardReq Clone()
	{
		return new ReceiveHomeDailyMissionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ReceiveHomeDailyMissionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReceiveHomeDailyMissionRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Character != _1.Character)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Character != 0)
		{
			num ^= Character.GetHashCode();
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
		if (Character != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Character);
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
		if (Character != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Character);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ReceiveHomeDailyMissionRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.Character != 0)
			{
				Character = _1.Character;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Character = _1.ReadInt32();
			}
		}
	}
}
