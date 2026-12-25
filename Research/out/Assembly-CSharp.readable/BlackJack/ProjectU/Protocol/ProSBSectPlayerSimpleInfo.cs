using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectPlayerSimpleInfo : IMessage<ProSBSectPlayerSimpleInfo>, IMessage, IEquatable<ProSBSectPlayerSimpleInfo>, IDeepCloneable<ProSBSectPlayerSimpleInfo>
{
	private static readonly MessageParser<ProSBSectPlayerSimpleInfo> _parser = new MessageParser<ProSBSectPlayerSimpleInfo>(() => new ProSBSectPlayerSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SimpeInfoFieldNumber = 1;

	private ProPlayerSimplestInfo SimpeInfo_;

	public const int PlaqueStyleIdFieldNumber = 2;

	private int PlaqueStyleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectPlayerSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(350);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo SimpeInfo
	{
		get
		{
			return SimpeInfo_;
		}
		set
		{
			SimpeInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlaqueStyleId
	{
		get
		{
			return PlaqueStyleId_;
		}
		set
		{
			PlaqueStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectPlayerSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectPlayerSimpleInfo(ProSBSectPlayerSimpleInfo p1)
		: this()
	{
		SimpeInfo_ = ((p1.SimpeInfo_ != null) ? p1.SimpeInfo_.Clone() : null);
		PlaqueStyleId_ = p1.PlaqueStyleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectPlayerSimpleInfo Clone()
	{
		return new ProSBSectPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectPlayerSimpleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpeInfo, p1.SimpeInfo))
		{
			return false;
		}
		if (PlaqueStyleId != p1.PlaqueStyleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SimpeInfo_ != null)
		{
			num ^= SimpeInfo.GetHashCode();
		}
		if (PlaqueStyleId != 0)
		{
			num ^= PlaqueStyleId.GetHashCode();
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
		if (SimpeInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SimpeInfo);
		}
		if (PlaqueStyleId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PlaqueStyleId);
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
		if (SimpeInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SimpeInfo);
		}
		if (PlaqueStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlaqueStyleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectPlayerSimpleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SimpeInfo_ != null)
		{
			if (SimpeInfo_ == null)
			{
				SimpeInfo_ = new ProPlayerSimplestInfo();
			}
			SimpeInfo.MergeFrom(p1.SimpeInfo);
		}
		if (p1.PlaqueStyleId != 0)
		{
			PlaqueStyleId = p1.PlaqueStyleId;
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
				if (SimpeInfo_ == null)
				{
					SimpeInfo_ = new ProPlayerSimplestInfo();
				}
				p1.ReadMessage(SimpeInfo_);
				break;
			case 16u:
				PlaqueStyleId = p1.ReadInt32();
				break;
			}
		}
	}
}
