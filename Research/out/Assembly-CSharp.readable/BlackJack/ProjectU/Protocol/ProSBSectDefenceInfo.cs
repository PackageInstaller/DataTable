using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectDefenceInfo : IMessage<ProSBSectDefenceInfo>, IMessage, IEquatable<ProSBSectDefenceInfo>, IDeepCloneable<ProSBSectDefenceInfo>
{
	private static readonly MessageParser<ProSBSectDefenceInfo> _parser = new MessageParser<ProSBSectDefenceInfo>(() => new ProSBSectDefenceInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlayerInfoFieldNumber = 1;

	private ProSBSectDefencePlayerInfo PlayerInfo_;

	public const int CityDefenceInfosFieldNumber = 2;

	private static readonly FieldCodec<ProSBSectCityDefenceInfo> _repeated_CityDefenceInfos_codec = FieldCodec.ForMessage(18u, ProSBSectCityDefenceInfo.Parser);

	private readonly RepeatedField<ProSBSectCityDefenceInfo> CityDefenceInfos_ = new RepeatedField<ProSBSectCityDefenceInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectDefenceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(342);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProSBSectDefencePlayerInfo PlayerInfo
	{
		get
		{
			return PlayerInfo_;
		}
		set
		{
			PlayerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectCityDefenceInfo> CityDefenceInfos => CityDefenceInfos_;

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo(ProSBSectDefenceInfo p1)
		: this()
	{
		PlayerInfo_ = ((p1.PlayerInfo_ != null) ? p1.PlayerInfo_.Clone() : null);
		CityDefenceInfos_ = p1.CityDefenceInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo Clone()
	{
		return new ProSBSectDefenceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectDefenceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefenceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(PlayerInfo, p1.PlayerInfo))
		{
			return false;
		}
		if (!CityDefenceInfos_.Equals(p1.CityDefenceInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerInfo_ != null)
		{
			num ^= PlayerInfo.GetHashCode();
		}
		num ^= CityDefenceInfos_.GetHashCode();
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
		if (PlayerInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(PlayerInfo);
		}
		CityDefenceInfos_.WriteTo(p1, _repeated_CityDefenceInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PlayerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PlayerInfo);
		}
		num += CityDefenceInfos_.CalculateSize(_repeated_CityDefenceInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectDefenceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.PlayerInfo_ != null)
		{
			if (PlayerInfo_ == null)
			{
				PlayerInfo_ = new ProSBSectDefencePlayerInfo();
			}
			PlayerInfo.MergeFrom(p1.PlayerInfo);
		}
		CityDefenceInfos_.Add(p1.CityDefenceInfos_);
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
				if (PlayerInfo_ == null)
				{
					PlayerInfo_ = new ProSBSectDefencePlayerInfo();
				}
				p1.ReadMessage(PlayerInfo_);
				break;
			case 18u:
				CityDefenceInfos_.AddEntriesFrom(p1, _repeated_CityDefenceInfos_codec);
				break;
			}
		}
	}
}
