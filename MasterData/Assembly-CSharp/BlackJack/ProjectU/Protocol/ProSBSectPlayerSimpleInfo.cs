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
	public ProSBSectPlayerSimpleInfo(ProSBSectPlayerSimpleInfo _1)
		: this()
	{
		SimpeInfo_ = ((_1.SimpeInfo_ != null) ? _1.SimpeInfo_.Clone() : null);
		PlaqueStyleId_ = _1.PlaqueStyleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectPlayerSimpleInfo Clone()
	{
		return new ProSBSectPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectPlayerSimpleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpeInfo, _1.SimpeInfo))
		{
			return false;
		}
		if (PlaqueStyleId != _1.PlaqueStyleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SimpeInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SimpeInfo);
		}
		if (PlaqueStyleId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PlaqueStyleId);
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
	public void MergeFrom(ProSBSectPlayerSimpleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SimpeInfo_ != null)
		{
			if (SimpeInfo_ == null)
			{
				SimpeInfo_ = new ProPlayerSimplestInfo();
			}
			SimpeInfo.MergeFrom(_1.SimpeInfo);
		}
		if (_1.PlaqueStyleId != 0)
		{
			PlaqueStyleId = _1.PlaqueStyleId;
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
				if (SimpeInfo_ == null)
				{
					SimpeInfo_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(SimpeInfo_);
				break;
			case 16u:
				PlaqueStyleId = _1.ReadInt32();
				break;
			}
		}
	}
}
