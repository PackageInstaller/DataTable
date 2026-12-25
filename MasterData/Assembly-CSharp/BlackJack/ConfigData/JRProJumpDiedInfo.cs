using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class JRProJumpDiedInfo : IMessage<JRProJumpDiedInfo>, IMessage, IEquatable<JRProJumpDiedInfo>, IDeepCloneable<JRProJumpDiedInfo>
{
	private static readonly MessageParser<JRProJumpDiedInfo> _parser = new MessageParser<JRProJumpDiedInfo>(() => new JRProJumpDiedInfo());

	private UnknownFieldSet _unknownFields;

	public const int DiedNumFieldNumber = 1;

	private int DiedNum_;

	public const int LevelIncMaxFieldNumber = 2;

	private int LevelIncMax_;

	[DebuggerNonUserCode]
	public static MessageParser<JRProJumpDiedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(130);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DiedNum
	{
		get
		{
			return DiedNum_;
		}
		set
		{
			DiedNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelIncMax
	{
		get
		{
			return LevelIncMax_;
		}
		set
		{
			LevelIncMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JRProJumpDiedInfo()
	{
	}

	[DebuggerNonUserCode]
	public JRProJumpDiedInfo(JRProJumpDiedInfo p1)
		: this()
	{
		DiedNum_ = p1.DiedNum_;
		LevelIncMax_ = p1.LevelIncMax_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JRProJumpDiedInfo Clone()
	{
		return new JRProJumpDiedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JRProJumpDiedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(JRProJumpDiedInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DiedNum != p1.DiedNum)
		{
			return false;
		}
		if (LevelIncMax != p1.LevelIncMax)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DiedNum != 0)
		{
			num ^= DiedNum.GetHashCode();
		}
		if (LevelIncMax != 0)
		{
			num ^= LevelIncMax.GetHashCode();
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
		if (DiedNum != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DiedNum);
		}
		if (LevelIncMax != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelIncMax);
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
		if (DiedNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiedNum);
		}
		if (LevelIncMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelIncMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JRProJumpDiedInfo p1)
	{
		if (p1 != null)
		{
			if (p1.DiedNum != 0)
			{
				DiedNum = p1.DiedNum;
			}
			if (p1.LevelIncMax != 0)
			{
				LevelIncMax = p1.LevelIncMax;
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
				DiedNum = p1.ReadInt32();
				break;
			case 16u:
				LevelIncMax = p1.ReadInt32();
				break;
			}
		}
	}
}
