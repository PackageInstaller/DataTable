using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityDefFormationInfo : IMessage<ProGuildBattleEntityDefFormationInfo>, IMessage, IEquatable<ProGuildBattleEntityDefFormationInfo>, IDeepCloneable<ProGuildBattleEntityDefFormationInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityDefFormationInfo> _parser = new MessageParser<ProGuildBattleEntityDefFormationInfo>(() => new ProGuildBattleEntityDefFormationInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int FormationListFieldNumber = 5;

	private static readonly FieldCodec<ProGuildBattleDefFormationSimpleInfo> _repeated_FormationList_codec = FieldCodec.ForMessage(42u, ProGuildBattleDefFormationSimpleInfo.Parser);

	private readonly RepeatedField<ProGuildBattleDefFormationSimpleInfo> FormationList_ = new RepeatedField<ProGuildBattleDefFormationSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityDefFormationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(251);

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
	public RepeatedField<ProGuildBattleDefFormationSimpleInfo> FormationList => FormationList_;

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDefFormationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDefFormationInfo(ProGuildBattleEntityDefFormationInfo p1)
		: this()
	{
		Version_ = p1.Version_;
		FormationList_ = p1.FormationList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDefFormationInfo Clone()
	{
		return new ProGuildBattleEntityDefFormationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityDefFormationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityDefFormationInfo p1)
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
		if (!FormationList_.Equals(p1.FormationList_))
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
		num ^= FormationList_.GetHashCode();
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
		FormationList_.WriteTo(p1, _repeated_FormationList_codec);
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
		num += FormationList_.CalculateSize(_repeated_FormationList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityDefFormationInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			FormationList_.Add(p1.FormationList_);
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
			case 42u:
				FormationList_.AddEntriesFrom(p1, _repeated_FormationList_codec);
				break;
			}
		}
	}
}
