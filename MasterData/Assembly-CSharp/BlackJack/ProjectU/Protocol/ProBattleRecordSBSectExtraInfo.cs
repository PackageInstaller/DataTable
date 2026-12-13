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
	public ProBattleRecordSBSectExtraInfo(ProBattleRecordSBSectExtraInfo _1)
		: this()
	{
		DefenceOrgans_ = _1.DefenceOrgans_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordSBSectExtraInfo Clone()
	{
		return new ProBattleRecordSBSectExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleRecordSBSectExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordSBSectExtraInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!DefenceOrgans_.Equals(_1.DefenceOrgans_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		DefenceOrgans_.WriteTo(_1, _repeated_DefenceOrgans_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProBattleRecordSBSectExtraInfo _1)
	{
		if (_1 != null)
		{
			DefenceOrgans_.Add(_1.DefenceOrgans_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				DefenceOrgans_.AddEntriesFrom(_1, _repeated_DefenceOrgans_codec);
			}
		}
	}
}
