using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainChapterInfo : IMessage<ConfigDataMountainChapterInfo>, IMessage, IEquatable<ConfigDataMountainChapterInfo>, IDeepCloneable<ConfigDataMountainChapterInfo>
{
	private static readonly MessageParser<ConfigDataMountainChapterInfo> _parser = new MessageParser<ConfigDataMountainChapterInfo>(() => new ConfigDataMountainChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NextFieldNumber = 3;

	private int Next_;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int NodesFieldNumber = 5;

	private static readonly FieldCodec<ConfigMountainNodeInfo> _repeated_Nodes_codec = FieldCodec.ForMessage(42u, ConfigMountainNodeInfo.Parser);

	private RepeatedField<ConfigMountainNodeInfo> Nodes_ = CommonFields.DefaultConfigMountainNodeInfos;

	public const int BGMFieldNumber = 6;

	private string BGM_ = "";

	public const int PreviewFieldNumber = 7;

	private int Preview_;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainChapterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Next
	{
		get
		{
			return Next_;
		}
		set
		{
			Next_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConfigMountainNodeInfo> Nodes => Nodes_;

	[DebuggerNonUserCode]
	public string BGM
	{
		get
		{
			return BGM_;
		}
		set
		{
			BGM_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Preview
	{
		get
		{
			return Preview_;
		}
		set
		{
			Preview_ = value;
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
	public ConfigDataMountainChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainChapterInfo(ConfigDataMountainChapterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Next_ = p1.Next_;
		Reward_ = p1.Reward_;
		Nodes_ = p1.Nodes_.Clone();
		BGM_ = p1.BGM_;
		Preview_ = p1.Preview_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainChapterInfo Clone()
	{
		return new ConfigDataMountainChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainChapterInfo p1)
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
		if (Next != p1.Next)
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (!Nodes_.Equals(p1.Nodes_))
		{
			return false;
		}
		if (BGM != p1.BGM)
		{
			return false;
		}
		if (Preview != p1.Preview)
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
		if (Next != 0)
		{
			num ^= Next.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		num ^= Nodes_.GetHashCode();
		if (BGM.Length != 0)
		{
			num ^= BGM.GetHashCode();
		}
		if (Preview != 0)
		{
			num ^= Preview.GetHashCode();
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
		if (Next != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Next);
		}
		if (Reward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Reward);
		}
		Nodes_.WriteTo(p1, _repeated_Nodes_codec);
		if (BGM.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(BGM);
		}
		if (Preview != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Preview);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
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
		if (Next != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Next);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		num += Nodes_.CalculateSize(_repeated_Nodes_codec);
		if (BGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGM);
		}
		if (Preview != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Preview);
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
	public void MergeFrom(ConfigDataMountainChapterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Next != 0)
		{
			Next = p1.Next;
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (Nodes_ == CommonFields.DefaultConfigMountainNodeInfos)
		{
			Nodes_ = CommonFields.TempConfigMountainNodeInfos;
			Nodes_.Add(p1.Nodes_);
			if (Nodes_.Count != 0)
			{
				CommonFields.TempConfigMountainNodeInfos = new RepeatedField<ConfigMountainNodeInfo>();
			}
			else
			{
				Nodes_ = CommonFields.DefaultConfigMountainNodeInfos;
			}
		}
		else
		{
			Nodes_.Add(p1.Nodes_);
		}
		if (p1.BGM.Length != 0)
		{
			BGM = p1.BGM;
		}
		if (p1.Preview != 0)
		{
			Preview = p1.Preview;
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
				Next = p1.ReadInt32();
				break;
			case 32u:
				Reward = p1.ReadInt32();
				break;
			case 42u:
				if (Nodes_ == CommonFields.DefaultConfigMountainNodeInfos)
				{
					Nodes_ = CommonFields.TempConfigMountainNodeInfos;
					Nodes_.AddEntriesFrom(p1, _repeated_Nodes_codec);
					if (Nodes_.Count != 0)
					{
						CommonFields.TempConfigMountainNodeInfos = new RepeatedField<ConfigMountainNodeInfo>();
					}
					else
					{
						Nodes_ = CommonFields.DefaultConfigMountainNodeInfos;
					}
				}
				else
				{
					Nodes_.AddEntriesFrom(p1, _repeated_Nodes_codec);
				}
				break;
			case 50u:
				BGM = string.Intern(p1.ReadString());
				break;
			case 56u:
				Preview = p1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
