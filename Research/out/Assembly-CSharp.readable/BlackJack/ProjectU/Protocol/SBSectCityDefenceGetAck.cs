using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectCityDefenceGetAck : IMessage<SBSectCityDefenceGetAck>, IMessage, IEquatable<SBSectCityDefenceGetAck>, IDeepCloneable<SBSectCityDefenceGetAck>
{
	private static readonly MessageParser<SBSectCityDefenceGetAck> _parser = new MessageParser<SBSectCityDefenceGetAck>(() => new SBSectCityDefenceGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ExportKeyFieldNumber = 2;

	private string ExportKey_ = "";

	public const int DefenceInfoFieldNumber = 3;

	private ProSBSectDefenceInfo4Export DefenceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectCityDefenceGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(74);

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
	public string ExportKey
	{
		get
		{
			return ExportKey_;
		}
		set
		{
			ExportKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo4Export DefenceInfo
	{
		get
		{
			return DefenceInfo_;
		}
		set
		{
			DefenceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectCityDefenceGetAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectCityDefenceGetAck(SBSectCityDefenceGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ExportKey_ = p1.ExportKey_;
		DefenceInfo_ = ((p1.DefenceInfo_ != null) ? p1.DefenceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectCityDefenceGetAck Clone()
	{
		return new SBSectCityDefenceGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectCityDefenceGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectCityDefenceGetAck p1)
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
		if (ExportKey != p1.ExportKey)
		{
			return false;
		}
		if (!object.Equals(DefenceInfo, p1.DefenceInfo))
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
		if (ExportKey.Length != 0)
		{
			num ^= ExportKey.GetHashCode();
		}
		if (DefenceInfo_ != null)
		{
			num ^= DefenceInfo.GetHashCode();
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
		if (ExportKey.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(ExportKey);
		}
		if (DefenceInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(DefenceInfo);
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
		if (ExportKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ExportKey);
		}
		if (DefenceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenceInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectCityDefenceGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.ExportKey.Length != 0)
		{
			ExportKey = p1.ExportKey;
		}
		if (p1.DefenceInfo_ != null)
		{
			if (DefenceInfo_ == null)
			{
				DefenceInfo_ = new ProSBSectDefenceInfo4Export();
			}
			DefenceInfo.MergeFrom(p1.DefenceInfo);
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
				ExportKey = p1.ReadString();
				break;
			case 26u:
				if (DefenceInfo_ == null)
				{
					DefenceInfo_ = new ProSBSectDefenceInfo4Export();
				}
				p1.ReadMessage(DefenceInfo_);
				break;
			}
		}
	}
}
