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
	public ReceiveHomeDailyMissionRewardReq(ReceiveHomeDailyMissionRewardReq p1)
		: this()
	{
		Character_ = p1.Character_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReceiveHomeDailyMissionRewardReq Clone()
	{
		return new ReceiveHomeDailyMissionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ReceiveHomeDailyMissionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReceiveHomeDailyMissionRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Character != p1.Character)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Character != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Character);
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
	public void MergeFrom(ReceiveHomeDailyMissionRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.Character != 0)
			{
				Character = p1.Character;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Character = p1.ReadInt32();
			}
		}
	}
}
