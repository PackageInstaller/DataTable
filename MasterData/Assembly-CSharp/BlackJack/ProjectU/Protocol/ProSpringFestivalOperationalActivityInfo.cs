using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSpringFestivalOperationalActivityInfo : IMessage<ProSpringFestivalOperationalActivityInfo>, IMessage, IEquatable<ProSpringFestivalOperationalActivityInfo>, IDeepCloneable<ProSpringFestivalOperationalActivityInfo>
{
	private static readonly MessageParser<ProSpringFestivalOperationalActivityInfo> _parser = new MessageParser<ProSpringFestivalOperationalActivityInfo>(() => new ProSpringFestivalOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int DecorateHouseFieldNumber = 1;

	private ProDecorateHouseInfo DecorateHouse_;

	public const int PrayerInfoFieldNumber = 2;

	private ProPrayerInfo PrayerInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSpringFestivalOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(160);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProDecorateHouseInfo DecorateHouse
	{
		get
		{
			return DecorateHouse_;
		}
		set
		{
			DecorateHouse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPrayerInfo PrayerInfo
	{
		get
		{
			return PrayerInfo_;
		}
		set
		{
			PrayerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSpringFestivalOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSpringFestivalOperationalActivityInfo(ProSpringFestivalOperationalActivityInfo _1)
		: this()
	{
		DecorateHouse_ = ((_1.DecorateHouse_ != null) ? _1.DecorateHouse_.Clone() : null);
		PrayerInfo_ = ((_1.PrayerInfo_ != null) ? _1.PrayerInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSpringFestivalOperationalActivityInfo Clone()
	{
		return new ProSpringFestivalOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSpringFestivalOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSpringFestivalOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(DecorateHouse, _1.DecorateHouse))
		{
			return false;
		}
		if (!object.Equals(PrayerInfo, _1.PrayerInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DecorateHouse_ != null)
		{
			num ^= DecorateHouse.GetHashCode();
		}
		if (PrayerInfo_ != null)
		{
			num ^= PrayerInfo.GetHashCode();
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
		if (DecorateHouse_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(DecorateHouse);
		}
		if (PrayerInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(PrayerInfo);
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
		if (DecorateHouse_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DecorateHouse);
		}
		if (PrayerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PrayerInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSpringFestivalOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.DecorateHouse_ != null)
		{
			if (DecorateHouse_ == null)
			{
				DecorateHouse_ = new ProDecorateHouseInfo();
			}
			DecorateHouse.MergeFrom(_1.DecorateHouse);
		}
		if (_1.PrayerInfo_ != null)
		{
			if (PrayerInfo_ == null)
			{
				PrayerInfo_ = new ProPrayerInfo();
			}
			PrayerInfo.MergeFrom(_1.PrayerInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 10u:
				if (DecorateHouse_ == null)
				{
					DecorateHouse_ = new ProDecorateHouseInfo();
				}
				_1.ReadMessage(DecorateHouse_);
				break;
			case 18u:
				if (PrayerInfo_ == null)
				{
					PrayerInfo_ = new ProPrayerInfo();
				}
				_1.ReadMessage(PrayerInfo_);
				break;
			}
		}
	}
}
