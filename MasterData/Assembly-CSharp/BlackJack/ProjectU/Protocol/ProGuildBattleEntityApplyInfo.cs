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
	public ProGuildBattleEntityApplyInfo(ProGuildBattleEntityApplyInfo _1)
		: this()
	{
		Version_ = _1.Version_;
		IsApply_ = _1.IsApply_;
		IsAutoApply_ = _1.IsAutoApply_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityApplyInfo Clone()
	{
		return new ProGuildBattleEntityApplyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntityApplyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityApplyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (IsApply != _1.IsApply)
		{
			return false;
		}
		if (IsAutoApply != _1.IsAutoApply)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (IsApply)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsApply);
		}
		if (IsAutoApply)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsAutoApply);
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
	public void MergeFrom(ProGuildBattleEntityApplyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.IsApply)
			{
				IsApply = _1.IsApply;
			}
			if (_1.IsAutoApply)
			{
				IsAutoApply = _1.IsAutoApply;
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
				Version = _1.ReadInt32();
				break;
			case 16u:
				IsApply = _1.ReadBool();
				break;
			case 24u:
				IsAutoApply = _1.ReadBool();
				break;
			}
		}
	}
}
