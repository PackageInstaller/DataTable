using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProNoviceSpeedInfo : IMessage<ProNoviceSpeedInfo>, IMessage, IEquatable<ProNoviceSpeedInfo>, IDeepCloneable<ProNoviceSpeedInfo>
{
	private static readonly MessageParser<ProNoviceSpeedInfo> _parser = new MessageParser<ProNoviceSpeedInfo>(() => new ProNoviceSpeedInfo());

	private UnknownFieldSet _unknownFields;

	public const int CurrBuffInfoFieldNumber = 1;

	private ProNoviceSpeedBuffInfo CurrBuffInfo_;

	public const int HistoryBuffIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_HistoryBuffIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> HistoryBuffIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProNoviceSpeedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProNoviceSpeedBuffInfo CurrBuffInfo
	{
		get
		{
			return CurrBuffInfo_;
		}
		set
		{
			CurrBuffInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HistoryBuffIds => HistoryBuffIds_;

	[DebuggerNonUserCode]
	public ProNoviceSpeedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProNoviceSpeedInfo(ProNoviceSpeedInfo _1)
		: this()
	{
		CurrBuffInfo_ = ((_1.CurrBuffInfo_ != null) ? _1.CurrBuffInfo_.Clone() : null);
		HistoryBuffIds_ = _1.HistoryBuffIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProNoviceSpeedInfo Clone()
	{
		return new ProNoviceSpeedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProNoviceSpeedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProNoviceSpeedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(CurrBuffInfo, _1.CurrBuffInfo))
		{
			return false;
		}
		if (!HistoryBuffIds_.Equals(_1.HistoryBuffIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CurrBuffInfo_ != null)
		{
			num ^= CurrBuffInfo.GetHashCode();
		}
		num ^= HistoryBuffIds_.GetHashCode();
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
		if (CurrBuffInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(CurrBuffInfo);
		}
		HistoryBuffIds_.WriteTo(_1, _repeated_HistoryBuffIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CurrBuffInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurrBuffInfo);
		}
		num += HistoryBuffIds_.CalculateSize(_repeated_HistoryBuffIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProNoviceSpeedInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CurrBuffInfo_ != null)
		{
			if (CurrBuffInfo_ == null)
			{
				CurrBuffInfo_ = new ProNoviceSpeedBuffInfo();
			}
			CurrBuffInfo.MergeFrom(_1.CurrBuffInfo);
		}
		HistoryBuffIds_.Add(_1.HistoryBuffIds_);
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
			case 10u:
				if (CurrBuffInfo_ == null)
				{
					CurrBuffInfo_ = new ProNoviceSpeedBuffInfo();
				}
				_1.ReadMessage(CurrBuffInfo_);
				break;
			case 16u:
			case 18u:
				HistoryBuffIds_.AddEntriesFrom(_1, _repeated_HistoryBuffIds_codec);
				break;
			}
		}
	}
}
