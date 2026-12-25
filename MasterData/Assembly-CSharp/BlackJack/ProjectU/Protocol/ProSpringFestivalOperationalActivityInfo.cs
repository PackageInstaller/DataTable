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
	public ProSpringFestivalOperationalActivityInfo(ProSpringFestivalOperationalActivityInfo p1)
		: this()
	{
		DecorateHouse_ = ((p1.DecorateHouse_ != null) ? p1.DecorateHouse_.Clone() : null);
		PrayerInfo_ = ((p1.PrayerInfo_ != null) ? p1.PrayerInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSpringFestivalOperationalActivityInfo Clone()
	{
		return new ProSpringFestivalOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSpringFestivalOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSpringFestivalOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(DecorateHouse, p1.DecorateHouse))
		{
			return false;
		}
		if (!object.Equals(PrayerInfo, p1.PrayerInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (DecorateHouse_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(DecorateHouse);
		}
		if (PrayerInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(PrayerInfo);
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
	public void MergeFrom(ProSpringFestivalOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.DecorateHouse_ != null)
		{
			if (DecorateHouse_ == null)
			{
				DecorateHouse_ = new ProDecorateHouseInfo();
			}
			DecorateHouse.MergeFrom(p1.DecorateHouse);
		}
		if (p1.PrayerInfo_ != null)
		{
			if (PrayerInfo_ == null)
			{
				PrayerInfo_ = new ProPrayerInfo();
			}
			PrayerInfo.MergeFrom(p1.PrayerInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (DecorateHouse_ == null)
				{
					DecorateHouse_ = new ProDecorateHouseInfo();
				}
				p1.ReadMessage(DecorateHouse_);
				break;
			case 18u:
				if (PrayerInfo_ == null)
				{
					PrayerInfo_ = new ProPrayerInfo();
				}
				p1.ReadMessage(PrayerInfo_);
				break;
			}
		}
	}
}
