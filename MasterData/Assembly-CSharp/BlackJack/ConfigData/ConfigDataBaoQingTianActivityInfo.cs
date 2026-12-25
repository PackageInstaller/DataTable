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
	public ConfigDataBaoQingTianActivityInfo(ConfigDataBaoQingTianActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CaseList_ = p1.CaseList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianActivityInfo Clone()
	{
		return new ConfigDataBaoQingTianActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBaoQingTianActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBaoQingTianActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!CaseList_.Equals(p1.CaseList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		CaseList_.WriteTo(p1, _repeated_CaseList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ConfigDataBaoQingTianActivityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CaseList_ == CommonFields.DefaultInts)
		{
			CaseList_ = CommonFields.TempInts;
			CaseList_.Add(p1.CaseList_);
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
			CaseList_.Add(p1.CaseList_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (CaseList_ == CommonFields.DefaultInts)
				{
					CaseList_ = CommonFields.TempInts;
					CaseList_.AddEntriesFrom(p1, _repeated_CaseList_codec);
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
					CaseList_.AddEntriesFrom(p1, _repeated_CaseList_codec);
				}
				break;
			}
		}
	}
}
