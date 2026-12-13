using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPrayerInfo : IMessage<ProPrayerInfo>, IMessage, IEquatable<ProPrayerInfo>, IDeepCloneable<ProPrayerInfo>
{
	private static readonly MessageParser<ProPrayerInfo> _parser = new MessageParser<ProPrayerInfo>(() => new ProPrayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IsPrayerBoxRewardedFieldNumber = 1;

	private bool IsPrayerBoxRewarded_;

	public const int AllAcceptPrayerMissionIdsFieldNumber = 2;

	private static readonly FieldCodec<ProAcceptPrayerMapField> _repeated_AllAcceptPrayerMissionIds_codec = FieldCodec.ForMessage(18u, ProAcceptPrayerMapField.Parser);

	private readonly RepeatedField<ProAcceptPrayerMapField> AllAcceptPrayerMissionIds_ = new RepeatedField<ProAcceptPrayerMapField>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPrayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(158);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsPrayerBoxRewarded
	{
		get
		{
			return IsPrayerBoxRewarded_;
		}
		set
		{
			IsPrayerBoxRewarded_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProAcceptPrayerMapField> AllAcceptPrayerMissionIds => AllAcceptPrayerMissionIds_;

	[DebuggerNonUserCode]
	public ProPrayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPrayerInfo(ProPrayerInfo _1)
		: this()
	{
		IsPrayerBoxRewarded_ = _1.IsPrayerBoxRewarded_;
		AllAcceptPrayerMissionIds_ = _1.AllAcceptPrayerMissionIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPrayerInfo Clone()
	{
		return new ProPrayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPrayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPrayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsPrayerBoxRewarded != _1.IsPrayerBoxRewarded)
		{
			return false;
		}
		if (!AllAcceptPrayerMissionIds_.Equals(_1.AllAcceptPrayerMissionIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsPrayerBoxRewarded)
		{
			num ^= IsPrayerBoxRewarded.GetHashCode();
		}
		num ^= AllAcceptPrayerMissionIds_.GetHashCode();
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
		if (IsPrayerBoxRewarded)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsPrayerBoxRewarded);
		}
		AllAcceptPrayerMissionIds_.WriteTo(_1, _repeated_AllAcceptPrayerMissionIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IsPrayerBoxRewarded)
		{
			num += 2;
		}
		num += AllAcceptPrayerMissionIds_.CalculateSize(_repeated_AllAcceptPrayerMissionIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPrayerInfo _1)
	{
		if (_1 != null)
		{
			if (_1.IsPrayerBoxRewarded)
			{
				IsPrayerBoxRewarded = _1.IsPrayerBoxRewarded;
			}
			AllAcceptPrayerMissionIds_.Add(_1.AllAcceptPrayerMissionIds_);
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
				IsPrayerBoxRewarded = _1.ReadBool();
				break;
			case 18u:
				AllAcceptPrayerMissionIds_.AddEntriesFrom(_1, _repeated_AllAcceptPrayerMissionIds_codec);
				break;
			}
		}
	}
}
