using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecordSBSectExtraInfo : IMessage<ProBattleRecordSBSectExtraInfo>, IMessage, IEquatable<ProBattleRecordSBSectExtraInfo>, IDeepCloneable<ProBattleRecordSBSectExtraInfo>
{
	private static readonly MessageParser<ProBattleRecordSBSectExtraInfo> _parser = new MessageParser<ProBattleRecordSBSectExtraInfo>(() => new ProBattleRecordSBSectExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int DefenceOrgansFieldNumber = 1;

	private static readonly FieldCodec<ProSBSectDefenceOrganInfo> _repeated_DefenceOrgans_codec = FieldCodec.ForMessage(10u, ProSBSectDefenceOrganInfo.Parser);

	private readonly RepeatedField<ProSBSectDefenceOrganInfo> DefenceOrgans_ = new RepeatedField<ProSBSectDefenceOrganInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecordSBSectExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectDefenceOrganInfo> DefenceOrgans => DefenceOrgans_;

	[DebuggerNonUserCode]
	public ProBattleRecordSBSectExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecordSBSectExtraInfo(ProBattleRecordSBSectExtraInfo p1)
		: this()
	{
		DefenceOrgans_ = p1.DefenceOrgans_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordSBSectExtraInfo Clone()
	{
		return new ProBattleRecordSBSectExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleRecordSBSectExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordSBSectExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!DefenceOrgans_.Equals(p1.DefenceOrgans_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DefenceOrgans_.GetHashCode();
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
		DefenceOrgans_.WriteTo(p1, _repeated_DefenceOrgans_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += DefenceOrgans_.CalculateSize(_repeated_DefenceOrgans_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecordSBSectExtraInfo p1)
	{
		if (p1 != null)
		{
			DefenceOrgans_.Add(p1.DefenceOrgans_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				DefenceOrgans_.AddEntriesFrom(p1, _repeated_DefenceOrgans_codec);
			}
		}
	}
}
