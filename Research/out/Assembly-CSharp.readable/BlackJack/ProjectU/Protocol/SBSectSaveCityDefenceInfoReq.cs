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
	public SBSectSaveCityDefenceInfoReq(SBSectSaveCityDefenceInfoReq p1)
		: this()
	{
		CitySimpleInfo_ = ((p1.CitySimpleInfo_ != null) ? p1.CitySimpleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectSaveCityDefenceInfoReq Clone()
	{
		return new SBSectSaveCityDefenceInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectSaveCityDefenceInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectSaveCityDefenceInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (CitySimpleInfo_ != null)
		{
			p1.WriteRawTag(10);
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
	public void MergeFrom(SBSectSaveCityDefenceInfoReq p1)
	{
		if (p1 == null)
		{
			return;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (CitySimpleInfo_ == null)
			{
				CitySimpleInfo_ = new ProSBSectCityDefenceSimpleInfo();
			}
			p1.ReadMessage(CitySimpleInfo_);
		}
	}
}
