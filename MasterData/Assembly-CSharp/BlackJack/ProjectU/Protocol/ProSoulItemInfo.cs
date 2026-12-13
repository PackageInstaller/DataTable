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
	public ProSoulItemInfo(ProSoulItemInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		Level_ = _1.Level_;
		Exp_ = _1.Exp_;
		AdvanceProperties_ = _1.AdvanceProperties_.Clone();
		PreDiscard_ = _1.PreDiscard_;
		RedefineLockPropertyId_ = _1.RedefineLockPropertyId_;
		Label_ = _1.Label_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSoulItemInfo Clone()
	{
		return new ProSoulItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSoulItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSoulItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (!AdvanceProperties_.Equals(_1.AdvanceProperties_))
		{
			return false;
		}
		if (PreDiscard != _1.PreDiscard)
		{
			return false;
		}
		if (RedefineLockPropertyId != _1.RedefineLockPropertyId)
		{
			return false;
		}
		if (Label != _1.Label)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(InstanceId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Exp);
		}
		AdvanceProperties_.WriteTo(_1, _repeated_AdvanceProperties_codec);
		if (PreDiscard)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(PreDiscard);
		}
		if (RedefineLockPropertyId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RedefineLockPropertyId);
		}
		if (Label != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Label);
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
	public void MergeFrom(ProSoulItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			AdvanceProperties_.Add(_1.AdvanceProperties_);
			if (_1.PreDiscard)
			{
				PreDiscard = _1.PreDiscard;
			}
			if (_1.RedefineLockPropertyId != 0)
			{
				RedefineLockPropertyId = _1.RedefineLockPropertyId;
			}
			if (_1.Label != 0)
			{
				Label = _1.Label;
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
				InstanceId = _1.ReadInt64();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				Exp = _1.ReadInt32();
				break;
			case 34u:
				AdvanceProperties_.AddEntriesFrom(_1, _repeated_AdvanceProperties_codec);
				break;
			case 40u:
				PreDiscard = _1.ReadBool();
				break;
			case 48u:
				RedefineLockPropertyId = _1.ReadInt32();
				break;
			case 56u:
				Label = _1.ReadInt32();
				break;
			}
		}
	}
}
