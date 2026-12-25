using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectSaveCityDefenceInfoAck : IMessage<SBSectSaveCityDefenceInfoAck>, IMessage, IEquatable<SBSectSaveCityDefenceInfoAck>, IDeepCloneable<SBSectSaveCityDefenceInfoAck>
{
	private static readonly MessageParser<SBSectSaveCityDefenceInfoAck> _parser = new MessageParser<SBSectSaveCityDefenceInfoAck>(() => new SBSectSaveCityDefenceInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CitySimpleInfoFieldNumber = 2;

	private ProSBSectCityDefenceSimpleInfo CitySimpleInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectSaveCityDefenceInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(59);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectCityDefenceSimpleInfo CitySimpleInfo
	{
		get
		{
			return CitySimpleInfo_;
		}
		set
		{
			CitySimpleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectSaveCityDefenceInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectSaveCityDefenceInfoAck(SBSectSaveCityDefenceInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CitySimpleInfo_ = ((p1.CitySimpleInfo_ != null) ? p1.CitySimpleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectSaveCityDefenceInfoAck Clone()
	{
		return new SBSectSaveCityDefenceInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectSaveCityDefenceInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectSaveCityDefenceInfoAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!object.Equals(CitySimpleInfo, p1.CitySimpleInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (CitySimpleInfo_ != null)
		{
			num ^= CitySimpleInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CitySimpleInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(CitySimpleInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (CitySimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CitySimpleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectSaveCityDefenceInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CitySimpleInfo_ != null)
		{
			if (CitySimpleInfo_ == null)
			{
				CitySimpleInfo_ = new ProSBSectCityDefenceSimpleInfo();
			}
			CitySimpleInfo.MergeFrom(p1.CitySimpleInfo);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				if (CitySimpleInfo_ == null)
				{
					CitySimpleInfo_ = new ProSBSectCityDefenceSimpleInfo();
				}
				p1.ReadMessage(CitySimpleInfo_);
				break;
			}
		}
	}
}
