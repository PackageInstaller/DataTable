using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEightDiagramAssistInfo : IMessage<ConfigDataEightDiagramAssistInfo>, IMessage, IEquatable<ConfigDataEightDiagramAssistInfo>, IDeepCloneable<ConfigDataEightDiagramAssistInfo>
{
	private static readonly MessageParser<ConfigDataEightDiagramAssistInfo> _parser = new MessageParser<ConfigDataEightDiagramAssistInfo>(() => new ConfigDataEightDiagramAssistInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalBufListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_NormalBufList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> NormalBufList_ = CommonFields.DefaultInts;

	public const int HardBufListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_HardBufList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> HardBufList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEightDiagramAssistInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEightDiagramAssistInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> NormalBufList => NormalBufList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HardBufList => HardBufList_;

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramAssistInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramAssistInfo(ConfigDataEightDiagramAssistInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NormalBufList_ = p1.NormalBufList_.Clone();
		HardBufList_ = p1.HardBufList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramAssistInfo Clone()
	{
		return new ConfigDataEightDiagramAssistInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataEightDiagramAssistInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEightDiagramAssistInfo p1)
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
		if (!NormalBufList_.Equals(p1.NormalBufList_))
		{
			return false;
		}
		if (!HardBufList_.Equals(p1.HardBufList_))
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
		num ^= NormalBufList_.GetHashCode();
		num ^= HardBufList_.GetHashCode();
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
		NormalBufList_.WriteTo(p1, _repeated_NormalBufList_codec);
		HardBufList_.WriteTo(p1, _repeated_HardBufList_codec);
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
		num += NormalBufList_.CalculateSize(_repeated_NormalBufList_codec);
		num += HardBufList_.CalculateSize(_repeated_HardBufList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEightDiagramAssistInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (NormalBufList_ == CommonFields.DefaultInts)
		{
			NormalBufList_ = CommonFields.TempInts;
			NormalBufList_.Add(p1.NormalBufList_);
			if (NormalBufList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NormalBufList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NormalBufList_.Add(p1.NormalBufList_);
		}
		if (HardBufList_ == CommonFields.DefaultInts)
		{
			HardBufList_ = CommonFields.TempInts;
			HardBufList_.Add(p1.HardBufList_);
			if (HardBufList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HardBufList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HardBufList_.Add(p1.HardBufList_);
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
				if (NormalBufList_ == CommonFields.DefaultInts)
				{
					NormalBufList_ = CommonFields.TempInts;
					NormalBufList_.AddEntriesFrom(p1, _repeated_NormalBufList_codec);
					if (NormalBufList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NormalBufList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NormalBufList_.AddEntriesFrom(p1, _repeated_NormalBufList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (HardBufList_ == CommonFields.DefaultInts)
				{
					HardBufList_ = CommonFields.TempInts;
					HardBufList_.AddEntriesFrom(p1, _repeated_HardBufList_codec);
					if (HardBufList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HardBufList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HardBufList_.AddEntriesFrom(p1, _repeated_HardBufList_codec);
				}
				break;
			}
		}
	}
}
