using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateFaBaoFacultyInfo : IMessage<ConfigDataTearlessGateFaBaoFacultyInfo>, IMessage, IEquatable<ConfigDataTearlessGateFaBaoFacultyInfo>, IDeepCloneable<ConfigDataTearlessGateFaBaoFacultyInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateFaBaoFacultyInfo> _parser = new MessageParser<ConfigDataTearlessGateFaBaoFacultyInfo>(() => new ConfigDataTearlessGateFaBaoFacultyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MissionIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MissionIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MissionIds_ = CommonFields.DefaultInts;

	public const int EnergyCostFieldNumber = 4;

	private int EnergyCost_;

	public const int SpineFieldNumber = 5;

	private string Spine_ = "";

	public const int ActorSignFieldNumber = 6;

	private ActorSign ActorSign_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateFaBaoFacultyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateFaBaoFacultyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MissionIds => MissionIds_;

	[DebuggerNonUserCode]
	public int EnergyCost
	{
		get
		{
			return EnergyCost_;
		}
		set
		{
			EnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Spine
	{
		get
		{
			return Spine_;
		}
		set
		{
			Spine_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ActorSign ActorSign
	{
		get
		{
			return ActorSign_;
		}
		set
		{
			ActorSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFaBaoFacultyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFaBaoFacultyInfo(ConfigDataTearlessGateFaBaoFacultyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MissionIds_ = p1.MissionIds_.Clone();
		EnergyCost_ = p1.EnergyCost_;
		Spine_ = p1.Spine_;
		ActorSign_ = p1.ActorSign_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateFaBaoFacultyInfo Clone()
	{
		return new ConfigDataTearlessGateFaBaoFacultyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateFaBaoFacultyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateFaBaoFacultyInfo p1)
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
		if (!MissionIds_.Equals(p1.MissionIds_))
		{
			return false;
		}
		if (EnergyCost != p1.EnergyCost)
		{
			return false;
		}
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (ActorSign != p1.ActorSign)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		num ^= MissionIds_.GetHashCode();
		if (EnergyCost != 0)
		{
			num ^= EnergyCost.GetHashCode();
		}
		if (Spine.Length != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActorSign.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		MissionIds_.WriteTo(p1, _repeated_MissionIds_codec);
		if (EnergyCost != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EnergyCost);
		}
		if (Spine.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Spine);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)ActorSign);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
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
		num += MissionIds_.CalculateSize(_repeated_MissionIds_codec);
		if (EnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCost);
		}
		if (Spine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Spine);
		}
		if (ActorSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActorSign);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateFaBaoFacultyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (MissionIds_ == CommonFields.DefaultInts)
		{
			MissionIds_ = CommonFields.TempInts;
			MissionIds_.Add(p1.MissionIds_);
			if (MissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionIds_.Add(p1.MissionIds_);
		}
		if (p1.EnergyCost != 0)
		{
			EnergyCost = p1.EnergyCost;
		}
		if (p1.Spine.Length != 0)
		{
			Spine = p1.Spine;
		}
		if (p1.ActorSign != ActorSign.ActorSign_Unknow)
		{
			ActorSign = p1.ActorSign;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				if (MissionIds_ == CommonFields.DefaultInts)
				{
					MissionIds_ = CommonFields.TempInts;
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
					if (MissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
				}
				break;
			case 32u:
				EnergyCost = p1.ReadInt32();
				break;
			case 42u:
				Spine = string.Intern(p1.ReadString());
				break;
			case 48u:
				ActorSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
