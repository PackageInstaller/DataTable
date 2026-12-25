using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityApplyInfo : IMessage<ProGuildBattleEntityApplyInfo>, IMessage, IEquatable<ProGuildBattleEntityApplyInfo>, IDeepCloneable<ProGuildBattleEntityApplyInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityApplyInfo> _parser = new MessageParser<ProGuildBattleEntityApplyInfo>(() => new ProGuildBattleEntityApplyInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int IsApplyFieldNumber = 2;

	private bool IsApply_;

	public const int IsAutoApplyFieldNumber = 3;

	private bool IsAutoApply_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityApplyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(245);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsApply
	{
		get
		{
			return IsApply_;
		}
		set
		{
			IsApply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAutoApply
	{
		get
		{
			return IsAutoApply_;
		}
		set
		{
			IsAutoApply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityApplyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityApplyInfo(ProGuildBattleEntityApplyInfo p1)
		: this()
	{
		Version_ = p1.Version_;
		IsApply_ = p1.IsApply_;
		IsAutoApply_ = p1.IsAutoApply_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityApplyInfo Clone()
	{
		return new ProGuildBattleEntityApplyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityApplyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityApplyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (IsApply != p1.IsApply)
		{
			return false;
		}
		if (IsAutoApply != p1.IsAutoApply)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (IsApply)
		{
			num ^= IsApply.GetHashCode();
		}
		if (IsAutoApply)
		{
			num ^= IsAutoApply.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (IsApply)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsApply);
		}
		if (IsAutoApply)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsAutoApply);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (IsApply)
		{
			num += 2;
		}
		if (IsAutoApply)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityApplyInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.IsApply)
			{
				IsApply = p1.IsApply;
			}
			if (p1.IsAutoApply)
			{
				IsAutoApply = p1.IsAutoApply;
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
				Version = p1.ReadInt32();
				break;
			case 16u:
				IsApply = p1.ReadBool();
				break;
			case 24u:
				IsAutoApply = p1.ReadBool();
				break;
			}
		}
	}
}
