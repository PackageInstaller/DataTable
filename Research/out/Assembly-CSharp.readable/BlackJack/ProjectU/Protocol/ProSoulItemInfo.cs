using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSoulItemInfo : IMessage<ProSoulItemInfo>, IMessage, IEquatable<ProSoulItemInfo>, IDeepCloneable<ProSoulItemInfo>
{
	private static readonly MessageParser<ProSoulItemInfo> _parser = new MessageParser<ProSoulItemInfo>(() => new ProSoulItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private long InstanceId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int AdvancePropertiesFieldNumber = 4;

	private static readonly FieldCodec<ProPropertyInfo> _repeated_AdvanceProperties_codec = FieldCodec.ForMessage(34u, ProPropertyInfo.Parser);

	private readonly RepeatedField<ProPropertyInfo> AdvanceProperties_ = new RepeatedField<ProPropertyInfo>();

	public const int PreDiscardFieldNumber = 5;

	private bool PreDiscard_;

	public const int RedefineLockPropertyIdFieldNumber = 6;

	private int RedefineLockPropertyId_;

	public const int LabelFieldNumber = 7;

	private int Label_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSoulItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(63);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPropertyInfo> AdvanceProperties => AdvanceProperties_;

	[DebuggerNonUserCode]
	public bool PreDiscard
	{
		get
		{
			return PreDiscard_;
		}
		set
		{
			PreDiscard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RedefineLockPropertyId
	{
		get
		{
			return RedefineLockPropertyId_;
		}
		set
		{
			RedefineLockPropertyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Label
	{
		get
		{
			return Label_;
		}
		set
		{
			Label_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSoulItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSoulItemInfo(ProSoulItemInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		Level_ = p1.Level_;
		Exp_ = p1.Exp_;
		AdvanceProperties_ = p1.AdvanceProperties_.Clone();
		PreDiscard_ = p1.PreDiscard_;
		RedefineLockPropertyId_ = p1.RedefineLockPropertyId_;
		Label_ = p1.Label_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSoulItemInfo Clone()
	{
		return new ProSoulItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSoulItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSoulItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (!AdvanceProperties_.Equals(p1.AdvanceProperties_))
		{
			return false;
		}
		if (PreDiscard != p1.PreDiscard)
		{
			return false;
		}
		if (RedefineLockPropertyId != p1.RedefineLockPropertyId)
		{
			return false;
		}
		if (Label != p1.Label)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		num ^= AdvanceProperties_.GetHashCode();
		if (PreDiscard)
		{
			num ^= PreDiscard.GetHashCode();
		}
		if (RedefineLockPropertyId != 0)
		{
			num ^= RedefineLockPropertyId.GetHashCode();
		}
		if (Label != 0)
		{
			num ^= Label.GetHashCode();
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
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(InstanceId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Exp);
		}
		AdvanceProperties_.WriteTo(p1, _repeated_AdvanceProperties_codec);
		if (PreDiscard)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(PreDiscard);
		}
		if (RedefineLockPropertyId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RedefineLockPropertyId);
		}
		if (Label != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Label);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstanceId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		num += AdvanceProperties_.CalculateSize(_repeated_AdvanceProperties_codec);
		if (PreDiscard)
		{
			num += 2;
		}
		if (RedefineLockPropertyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RedefineLockPropertyId);
		}
		if (Label != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Label);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSoulItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			AdvanceProperties_.Add(p1.AdvanceProperties_);
			if (p1.PreDiscard)
			{
				PreDiscard = p1.PreDiscard;
			}
			if (p1.RedefineLockPropertyId != 0)
			{
				RedefineLockPropertyId = p1.RedefineLockPropertyId;
			}
			if (p1.Label != 0)
			{
				Label = p1.Label;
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
				InstanceId = p1.ReadInt64();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				Exp = p1.ReadInt32();
				break;
			case 34u:
				AdvanceProperties_.AddEntriesFrom(p1, _repeated_AdvanceProperties_codec);
				break;
			case 40u:
				PreDiscard = p1.ReadBool();
				break;
			case 48u:
				RedefineLockPropertyId = p1.ReadInt32();
				break;
			case 56u:
				Label = p1.ReadInt32();
				break;
			}
		}
	}
}
