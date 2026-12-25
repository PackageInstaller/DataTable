using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWinCondAndDesc : IMessage<ConfigDataWinCondAndDesc>, IMessage, IEquatable<ConfigDataWinCondAndDesc>, IDeepCloneable<ConfigDataWinCondAndDesc>
{
	public List<ConfigDataWinCondAndGroupInfo> WinCondGroups = new List<ConfigDataWinCondAndGroupInfo>();

	private static readonly MessageParser<ConfigDataWinCondAndDesc> _parser = new MessageParser<ConfigDataWinCondAndDesc>(() => new ConfigDataWinCondAndDesc());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WinCondGroupIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_WinCondGroupIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> WinCondGroupIds_ = CommonFields.DefaultInts;

	public const int WinDescStrKeyFieldNumber = 4;

	private string WinDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWinCondAndDesc> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWinCondAndDescReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> WinCondGroupIds => WinCondGroupIds_;

	[DebuggerNonUserCode]
	public string WinDescStrKey
	{
		get
		{
			return WinDescStrKey_;
		}
		set
		{
			WinDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string WinDesc => ConfigDataUtils._0024Shb(WinDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataWinCondAndDesc()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWinCondAndDesc(ConfigDataWinCondAndDesc p1)
		: this()
	{
		ID_ = p1.ID_;
		WinCondGroupIds_ = p1.WinCondGroupIds_.Clone();
		WinDescStrKey_ = p1.WinDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWinCondAndDesc Clone()
	{
		return new ConfigDataWinCondAndDesc(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWinCondAndDesc);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWinCondAndDesc p1)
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
		if (!WinCondGroupIds_.Equals(p1.WinCondGroupIds_))
		{
			return false;
		}
		if (WinDescStrKey != p1.WinDescStrKey)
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
		num ^= WinCondGroupIds_.GetHashCode();
		if (WinDescStrKey.Length != 0)
		{
			num ^= WinDescStrKey.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		WinCondGroupIds_.WriteTo(p1, _repeated_WinCondGroupIds_codec);
		if (WinDescStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(WinDescStrKey);
		}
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
		num += WinCondGroupIds_.CalculateSize(_repeated_WinCondGroupIds_codec);
		if (WinDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWinCondAndDesc p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (WinCondGroupIds_ == CommonFields.DefaultInts)
		{
			WinCondGroupIds_ = CommonFields.TempInts;
			WinCondGroupIds_.Add(p1.WinCondGroupIds_);
			if (WinCondGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WinCondGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WinCondGroupIds_.Add(p1.WinCondGroupIds_);
		}
		if (p1.WinDescStrKey.Length != 0)
		{
			WinDescStrKey = p1.WinDescStrKey;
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
				if (WinCondGroupIds_ == CommonFields.DefaultInts)
				{
					WinCondGroupIds_ = CommonFields.TempInts;
					WinCondGroupIds_.AddEntriesFrom(p1, _repeated_WinCondGroupIds_codec);
					if (WinCondGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WinCondGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WinCondGroupIds_.AddEntriesFrom(p1, _repeated_WinCondGroupIds_codec);
				}
				break;
			case 34u:
				WinDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
