using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityAttackInfo : IMessage<ProGuildBattleEntityAttackInfo>, IMessage, IEquatable<ProGuildBattleEntityAttackInfo>, IDeepCloneable<ProGuildBattleEntityAttackInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityAttackInfo> _parser = new MessageParser<ProGuildBattleEntityAttackInfo>(() => new ProGuildBattleEntityAttackInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int AttackIndexInfoFieldNumber = 2;

	private ProGuildBattleAttackIndexInfo AttackIndexInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityAttackInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(253);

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
	public ProGuildBattleAttackIndexInfo AttackIndexInfo
	{
		get
		{
			return AttackIndexInfo_;
		}
		set
		{
			AttackIndexInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInfo(ProGuildBattleEntityAttackInfo _1)
		: this()
	{
		Version_ = _1.Version_;
		AttackIndexInfo_ = ((_1.AttackIndexInfo_ != null) ? _1.AttackIndexInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInfo Clone()
	{
		return new ProGuildBattleEntityAttackInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntityAttackInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityAttackInfo _1)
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
		if (!object.Equals(AttackIndexInfo, _1.AttackIndexInfo))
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
		if (AttackIndexInfo_ != null)
		{
			num ^= AttackIndexInfo.GetHashCode();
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
		if (AttackIndexInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(AttackIndexInfo);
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
		if (AttackIndexInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackIndexInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityAttackInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.AttackIndexInfo_ != null)
		{
			if (AttackIndexInfo_ == null)
			{
				AttackIndexInfo_ = new ProGuildBattleAttackIndexInfo();
			}
			AttackIndexInfo.MergeFrom(_1.AttackIndexInfo);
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
				Version = _1.ReadInt32();
				break;
			case 18u:
				if (AttackIndexInfo_ == null)
				{
					AttackIndexInfo_ = new ProGuildBattleAttackIndexInfo();
				}
				_1.ReadMessage(AttackIndexInfo_);
				break;
			}
		}
	}
}
