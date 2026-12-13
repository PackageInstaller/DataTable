using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectSaveCityDefenceInfoReq : IMessage<SBSectSaveCityDefenceInfoReq>, IMessage, IEquatable<SBSectSaveCityDefenceInfoReq>, IDeepCloneable<SBSectSaveCityDefenceInfoReq>
{
	private static readonly MessageParser<SBSectSaveCityDefenceInfoReq> _parser = new MessageParser<SBSectSaveCityDefenceInfoReq>(() => new SBSectSaveCityDefenceInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int CitySimpleInfoFieldNumber = 1;

	private ProSBSectCityDefenceSimpleInfo CitySimpleInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectSaveCityDefenceInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(58);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SBSectSaveCityDefenceInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectSaveCityDefenceInfoReq(SBSectSaveCityDefenceInfoReq _1)
		: this()
	{
		CitySimpleInfo_ = ((_1.CitySimpleInfo_ != null) ? _1.CitySimpleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectSaveCityDefenceInfoReq Clone()
	{
		return new SBSectSaveCityDefenceInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectSaveCityDefenceInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectSaveCityDefenceInfoReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(CitySimpleInfo, _1.CitySimpleInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CitySimpleInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(CitySimpleInfo);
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
	public void MergeFrom(SBSectSaveCityDefenceInfoReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CitySimpleInfo_ != null)
		{
			if (CitySimpleInfo_ == null)
			{
				CitySimpleInfo_ = new ProSBSectCityDefenceSimpleInfo();
			}
			CitySimpleInfo.MergeFrom(_1.CitySimpleInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (CitySimpleInfo_ == null)
			{
				CitySimpleInfo_ = new ProSBSectCityDefenceSimpleInfo();
			}
			_1.ReadMessage(CitySimpleInfo_);
		}
	}
}
