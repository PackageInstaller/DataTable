using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterFetterInfo : IMessage<ProCharacterFetterInfo>, IMessage, IEquatable<ProCharacterFetterInfo>, IDeepCloneable<ProCharacterFetterInfo>
{
	private static readonly MessageParser<ProCharacterFetterInfo> _parser = new MessageParser<ProCharacterFetterInfo>(() => new ProCharacterFetterInfo());

	private UnknownFieldSet _unknownFields;

	public const int FetterGroupIdFieldNumber = 1;

	private int FetterGroupId_;

	public const int StarIndexFieldNumber = 2;

	private int StarIndex_;

	public const int StargazingIndexFieldNumber = 3;

	private int StargazingIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterFetterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FetterGroupId
	{
		get
		{
			return FetterGroupId_;
		}
		set
		{
			FetterGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarIndex
	{
		get
		{
			return StarIndex_;
		}
		set
		{
			StarIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StargazingIndex
	{
		get
		{
			return StargazingIndex_;
		}
		set
		{
			StargazingIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterFetterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterFetterInfo(ProCharacterFetterInfo p1)
		: this()
	{
		FetterGroupId_ = p1.FetterGroupId_;
		StarIndex_ = p1.StarIndex_;
		StargazingIndex_ = p1.StargazingIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterFetterInfo Clone()
	{
		return new ProCharacterFetterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterFetterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterFetterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FetterGroupId != p1.FetterGroupId)
		{
			return false;
		}
		if (StarIndex != p1.StarIndex)
		{
			return false;
		}
		if (StargazingIndex != p1.StargazingIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FetterGroupId != 0)
		{
			num ^= FetterGroupId.GetHashCode();
		}
		if (StarIndex != 0)
		{
			num ^= StarIndex.GetHashCode();
		}
		if (StargazingIndex != 0)
		{
			num ^= StargazingIndex.GetHashCode();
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
		if (FetterGroupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(FetterGroupId);
		}
		if (StarIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StarIndex);
		}
		if (StargazingIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StargazingIndex);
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
		if (FetterGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FetterGroupId);
		}
		if (StarIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarIndex);
		}
		if (StargazingIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StargazingIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterFetterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.FetterGroupId != 0)
			{
				FetterGroupId = p1.FetterGroupId;
			}
			if (p1.StarIndex != 0)
			{
				StarIndex = p1.StarIndex;
			}
			if (p1.StargazingIndex != 0)
			{
				StargazingIndex = p1.StargazingIndex;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				FetterGroupId = p1.ReadInt32();
				break;
			case 16u:
				StarIndex = p1.ReadInt32();
				break;
			case 24u:
				StargazingIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
