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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMountainChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainChapterInfo(ConfigDataMountainChapterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Next_ = _1.Next_;
		Reward_ = _1.Reward_;
		Nodes_ = _1.Nodes_.Clone();
		BGM_ = _1.BGM_;
		Preview_ = _1.Preview_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainChapterInfo Clone()
	{
		return new ConfigDataMountainChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMountainChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainChapterInfo _1)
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
		if (Next != _1.Next)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (!Nodes_.Equals(_1.Nodes_))
		{
			return false;
		}
		if (BGM != _1.BGM)
		{
			return false;
		}
		if (Preview != _1.Preview)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Next != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Next);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
		}
		Nodes_.WriteTo(_1, _repeated_Nodes_codec);
		if (BGM.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(BGM);
		}
		if (Preview != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Preview);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataMountainChapterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Next != 0)
		{
			Next = _1.Next;
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (Nodes_ == CommonFields.DefaultConfigMountainNodeInfos)
		{
			Nodes_ = CommonFields.TempConfigMountainNodeInfos;
			Nodes_.Add(_1.Nodes_);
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
			Nodes_.Add(_1.Nodes_);
		}
		if (_1.BGM.Length != 0)
		{
			BGM = _1.BGM;
		}
		if (_1.Preview != 0)
		{
			Preview = _1.Preview;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				Next = _1.ReadInt32();
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			case 42u:
				if (Nodes_ == CommonFields.DefaultConfigMountainNodeInfos)
				{
					Nodes_ = CommonFields.TempConfigMountainNodeInfos;
					Nodes_.AddEntriesFrom(_1, _repeated_Nodes_codec);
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
					Nodes_.AddEntriesFrom(_1, _repeated_Nodes_codec);
				}
				break;
			case 50u:
				BGM = string.Intern(_1.ReadString());
				break;
			case 56u:
				Preview = _1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
