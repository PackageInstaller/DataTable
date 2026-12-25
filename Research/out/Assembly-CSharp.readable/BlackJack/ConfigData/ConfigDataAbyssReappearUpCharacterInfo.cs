using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbyssReappearUpCharacterInfo : IMessage<ConfigDataAbyssReappearUpCharacterInfo>, IMessage, IEquatable<ConfigDataAbyssReappearUpCharacterInfo>, IDeepCloneable<ConfigDataAbyssReappearUpCharacterInfo>
{
	private static readonly MessageParser<ConfigDataAbyssReappearUpCharacterInfo> _parser = new MessageParser<ConfigDataAbyssReappearUpCharacterInfo>(() => new ConfigDataAbyssReappearUpCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int BufIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> BufIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbyssReappearUpCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbyssReappearUpCharacterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearUpCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearUpCharacterInfo(ConfigDataAbyssReappearUpCharacterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		BufIds_ = p1.BufIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbyssReappearUpCharacterInfo Clone()
	{
		return new ConfigDataAbyssReappearUpCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbyssReappearUpCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbyssReappearUpCharacterInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!BufIds_.Equals(p1.BufIds_))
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		num ^= BufIds_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		BufIds_.WriteTo(p1, _repeated_BufIds_codec);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbyssReappearUpCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(p1.BufIds_);
			if (BufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds_.Add(p1.BufIds_);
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
					if (BufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
				}
				break;
			}
		}
	}
}
