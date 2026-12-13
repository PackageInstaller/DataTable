using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProYunShanEventBattleResult : IMessage<ProYunShanEventBattleResult>, IMessage, IEquatable<ProYunShanEventBattleResult>, IDeepCloneable<ProYunShanEventBattleResult>
{
	private static readonly MessageParser<ProYunShanEventBattleResult> _parser = new MessageParser<ProYunShanEventBattleResult>(() => new ProYunShanEventBattleResult());

	private UnknownFieldSet _unknownFields;

	public const int IsWinFieldNumber = 1;

	private bool IsWin_;

	[DebuggerNonUserCode]
	public static MessageParser<ProYunShanEventBattleResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(9);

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
	public ProYunShanEventBattleResult()
	{
	}

	[DebuggerNonUserCode]
	public ProYunShanEventBattleResult(ProYunShanEventBattleResult _1)
		: this()
	{
		IsWin_ = _1.IsWin_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanEventBattleResult Clone()
	{
		return new ProYunShanEventBattleResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProYunShanEventBattleResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanEventBattleResult _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProYunShanEventBattleResult _1)
	{
		if (_1 != null)
		{
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				IsWin = _1.ReadBool();
			}
		}
	}
}
