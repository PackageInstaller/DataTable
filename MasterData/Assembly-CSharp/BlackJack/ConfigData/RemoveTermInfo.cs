using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class RemoveTermInfo : IMessage<RemoveTermInfo>, IMessage, IEquatable<RemoveTermInfo>, IDeepCloneable<RemoveTermInfo>
{
	private static readonly MessageParser<RemoveTermInfo> _parser = new MessageParser<RemoveTermInfo>(() => new RemoveTermInfo());

	private UnknownFieldSet _unknownFields;

	public const int TermGroupFieldNumber = 1;

	private SBSectHuanShouCrystalTermGroupType TermGroup_;

	public const int CountFieldNumber = 2;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<RemoveTermInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(173);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public SBSectHuanShouCrystalTermGroupType TermGroup
	{
		get
		{
			return TermGroup_;
		}
		set
		{
			TermGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RemoveTermInfo()
	{
	}

	[DebuggerNonUserCode]
	public RemoveTermInfo(RemoveTermInfo _1)
		: this()
	{
		TermGroup_ = _1.TermGroup_;
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RemoveTermInfo Clone()
	{
		return new RemoveTermInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RemoveTermInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(RemoveTermInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TermGroup != _1.TermGroup)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			num ^= TermGroup.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)TermGroup);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Count);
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
		if (TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TermGroup);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RemoveTermInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TermGroup != SBSectHuanShouCrystalTermGroupType.SBSectHuanShouCrystalTermGroupType_Basic)
			{
				TermGroup = _1.TermGroup;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				TermGroup_ = (SBSectHuanShouCrystalTermGroupType)_1.ReadEnum();
				break;
			case 16u:
				Count = _1.ReadInt32();
				break;
			}
		}
	}
}
