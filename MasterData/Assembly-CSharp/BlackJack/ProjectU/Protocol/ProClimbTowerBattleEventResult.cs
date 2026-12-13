using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerBattleEventResult : IMessage<ProClimbTowerBattleEventResult>, IMessage, IEquatable<ProClimbTowerBattleEventResult>, IDeepCloneable<ProClimbTowerBattleEventResult>
{
	private static readonly MessageParser<ProClimbTowerBattleEventResult> _parser = new MessageParser<ProClimbTowerBattleEventResult>(() => new ProClimbTowerBattleEventResult());

	private UnknownFieldSet _unknownFields;

	public const int IsWinFieldNumber = 1;

	private bool IsWin_;

	public const int CompletedRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerBattleEventResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedRewards => CompletedRewards_;

	[DebuggerNonUserCode]
	public ProClimbTowerBattleEventResult()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerBattleEventResult(ProClimbTowerBattleEventResult _1)
		: this()
	{
		IsWin_ = _1.IsWin_;
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerBattleEventResult Clone()
	{
		return new ProClimbTowerBattleEventResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerBattleEventResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerBattleEventResult _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (!CompletedRewards_.Equals(_1.CompletedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= CompletedRewards_.GetHashCode();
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
		if (IsWin)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsWin);
		}
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IsWin)
		{
			num += 2;
		}
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerBattleEventResult _1)
	{
		if (_1 != null)
		{
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			CompletedRewards_.Add(_1.CompletedRewards_);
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
				IsWin = _1.ReadBool();
				break;
			case 34u:
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
				break;
			}
		}
	}
}
