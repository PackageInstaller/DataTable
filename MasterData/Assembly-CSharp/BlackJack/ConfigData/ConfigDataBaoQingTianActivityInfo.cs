using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBaoQingTianActivityInfo : IMessage<ConfigDataBaoQingTianActivityInfo>, IMessage, IEquatable<ConfigDataBaoQingTianActivityInfo>, IDeepCloneable<ConfigDataBaoQingTianActivityInfo>
{
	private static readonly MessageParser<ConfigDataBaoQingTianActivityInfo> _parser = new MessageParser<ConfigDataBaoQingTianActivityInfo>(() => new ConfigDataBaoQingTianActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CaseListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CaseList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CaseList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBaoQingTianActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBaoQingTianActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CaseList => CaseList_;

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianActivityInfo(ConfigDataBaoQingTianActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CaseList_ = _1.CaseList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianActivityInfo Clone()
	{
		return new ConfigDataBaoQingTianActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBaoQingTianActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBaoQingTianActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!CaseList_.Equals(_1.CaseList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= CaseList_.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		CaseList_.WriteTo(_1, _repeated_CaseList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += CaseList_.CalculateSize(_repeated_CaseList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBaoQingTianActivityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CaseList_ == CommonFields.DefaultInts)
		{
			CaseList_ = CommonFields.TempInts;
			CaseList_.Add(_1.CaseList_);
			if (CaseList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CaseList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CaseList_.Add(_1.CaseList_);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (CaseList_ == CommonFields.DefaultInts)
				{
					CaseList_ = CommonFields.TempInts;
					CaseList_.AddEntriesFrom(_1, _repeated_CaseList_codec);
					if (CaseList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CaseList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CaseList_.AddEntriesFrom(_1, _repeated_CaseList_codec);
				}
				break;
			}
		}
	}
}
