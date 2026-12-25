using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateAssistGroupInfo : IMessage<ConfigDataTearlessGateAssistGroupInfo>, IMessage, IEquatable<ConfigDataTearlessGateAssistGroupInfo>, IDeepCloneable<ConfigDataTearlessGateAssistGroupInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateAssistGroupInfo> _parser = new MessageParser<ConfigDataTearlessGateAssistGroupInfo>(() => new ConfigDataTearlessGateAssistGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AssistsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Assists_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Assists_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateAssistGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateAssistGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Assists => Assists_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateAssistGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateAssistGroupInfo(ConfigDataTearlessGateAssistGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Assists_ = p1.Assists_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateAssistGroupInfo Clone()
	{
		return new ConfigDataTearlessGateAssistGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateAssistGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateAssistGroupInfo p1)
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
		if (!Assists_.Equals(p1.Assists_))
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
		num ^= Assists_.GetHashCode();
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
		Assists_.WriteTo(p1, _repeated_Assists_codec);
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
		num += Assists_.CalculateSize(_repeated_Assists_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateAssistGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Assists_ == CommonFields.DefaultInts)
		{
			Assists_ = CommonFields.TempInts;
			Assists_.Add(p1.Assists_);
			if (Assists_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Assists_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Assists_.Add(p1.Assists_);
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
				if (Assists_ == CommonFields.DefaultInts)
				{
					Assists_ = CommonFields.TempInts;
					Assists_.AddEntriesFrom(p1, _repeated_Assists_codec);
					if (Assists_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Assists_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Assists_.AddEntriesFrom(p1, _repeated_Assists_codec);
				}
				break;
			}
		}
	}
}
