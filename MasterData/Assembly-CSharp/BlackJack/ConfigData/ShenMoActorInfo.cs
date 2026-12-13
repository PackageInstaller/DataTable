using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ShenMoActorInfo : IMessage<ShenMoActorInfo>, IMessage, IEquatable<ShenMoActorInfo>, IDeepCloneable<ShenMoActorInfo>
{
	private static readonly MessageParser<ShenMoActorInfo> _parser = new MessageParser<ShenMoActorInfo>(() => new ShenMoActorInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActorIdFieldNumber = 1;

	private int ActorId_;

	public const int AnimationFieldNumber = 2;

	private string Animation_ = "";

	public const int PosNameFieldNumber = 3;

	private string PosName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ShenMoActorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(187);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Animation
	{
		get
		{
			return Animation_;
		}
		set
		{
			Animation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PosName
	{
		get
		{
			return PosName_;
		}
		set
		{
			PosName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ShenMoActorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ShenMoActorInfo(ShenMoActorInfo _1)
		: this()
	{
		ActorId_ = _1.ActorId_;
		Animation_ = _1.Animation_;
		PosName_ = _1.PosName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShenMoActorInfo Clone()
	{
		return new ShenMoActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ShenMoActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShenMoActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (Animation != _1.Animation)
		{
			return false;
		}
		if (PosName != _1.PosName)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (Animation.Length != 0)
		{
			num ^= Animation.GetHashCode();
		}
		if (PosName.Length != 0)
		{
			num ^= PosName.GetHashCode();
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
		if (ActorId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActorId);
		}
		if (Animation.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Animation);
		}
		if (PosName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(PosName);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (Animation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Animation);
		}
		if (PosName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PosName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ShenMoActorInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ActorId != 0)
			{
				ActorId = _1.ActorId;
			}
			if (_1.Animation.Length != 0)
			{
				Animation = _1.Animation;
			}
			if (_1.PosName.Length != 0)
			{
				PosName = _1.PosName;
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
				ActorId = _1.ReadInt32();
				break;
			case 18u:
				Animation = string.Intern(_1.ReadString());
				break;
			case 26u:
				PosName = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
