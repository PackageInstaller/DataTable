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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(190);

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
	public ShenMoActorInfo(ShenMoActorInfo p1)
		: this()
	{
		ActorId_ = p1.ActorId_;
		Animation_ = p1.Animation_;
		PosName_ = p1.PosName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShenMoActorInfo Clone()
	{
		return new ShenMoActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ShenMoActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShenMoActorInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (Animation != p1.Animation)
		{
			return false;
		}
		if (PosName != p1.PosName)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActorId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActorId);
		}
		if (Animation.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Animation);
		}
		if (PosName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(PosName);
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
	public void MergeFrom(ShenMoActorInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ActorId != 0)
			{
				ActorId = p1.ActorId;
			}
			if (p1.Animation.Length != 0)
			{
				Animation = p1.Animation;
			}
			if (p1.PosName.Length != 0)
			{
				PosName = p1.PosName;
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
				ActorId = p1.ReadInt32();
				break;
			case 18u:
				Animation = string.Intern(p1.ReadString());
				break;
			case 26u:
				PosName = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
