using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouCrystalItemInfo : IMessage<ProSBSectHuanShouCrystalItemInfo>, IMessage, IEquatable<ProSBSectHuanShouCrystalItemInfo>, IDeepCloneable<ProSBSectHuanShouCrystalItemInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouCrystalItemInfo> _parser = new MessageParser<ProSBSectHuanShouCrystalItemInfo>(() => new ProSBSectHuanShouCrystalItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private long InstanceId_;

	public const int InstanceInfoFieldNumber = 2;

	private ProSBSectHuanShouCrystalInfo InstanceInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouCrystalItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalInfo InstanceInfo
	{
		get
		{
			return InstanceInfo_;
		}
		set
		{
			InstanceInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalItemInfo(ProSBSectHuanShouCrystalItemInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		InstanceInfo_ = ((_1.InstanceInfo_ != null) ? _1.InstanceInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalItemInfo Clone()
	{
		return new ProSBSectHuanShouCrystalItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectHuanShouCrystalItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouCrystalItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(InstanceInfo, _1.InstanceInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (InstanceInfo_ != null)
		{
			num ^= InstanceInfo.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(InstanceId);
		}
		if (InstanceInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(InstanceInfo);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstanceId);
		}
		if (InstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InstanceInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouCrystalItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.InstanceInfo_ != null)
		{
			if (InstanceInfo_ == null)
			{
				InstanceInfo_ = new ProSBSectHuanShouCrystalInfo();
			}
			InstanceInfo.MergeFrom(_1.InstanceInfo);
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
			case 8u:
				InstanceId = _1.ReadInt64();
				break;
			case 18u:
				if (InstanceInfo_ == null)
				{
					InstanceInfo_ = new ProSBSectHuanShouCrystalInfo();
				}
				_1.ReadMessage(InstanceInfo_);
				break;
			}
		}
	}
}
