using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectOrganRepelInfo : IMessage<ConfigDataSelfBuildSectOrganRepelInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectOrganRepelInfo>, IDeepCloneable<ConfigDataSelfBuildSectOrganRepelInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectOrganRepelInfo> _parser = new MessageParser<ConfigDataSelfBuildSectOrganRepelInfo>(() => new ConfigDataSelfBuildSectOrganRepelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RepelInfosFieldNumber = 3;

	private static readonly FieldCodec<SBSectOrganRepelInfo> _repeated_RepelInfos_codec = FieldCodec.ForMessage(26u, SBSectOrganRepelInfo.Parser);

	private RepeatedField<SBSectOrganRepelInfo> RepelInfos_ = CommonFields.DefaultSBSectOrganRepelInfos;

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectOrganRepelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectOrganRepelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<SBSectOrganRepelInfo> RepelInfos => RepelInfos_;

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
	public ConfigDataSelfBuildSectOrganRepelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganRepelInfo(ConfigDataSelfBuildSectOrganRepelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RepelInfos_ = p1.RepelInfos_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectOrganRepelInfo Clone()
	{
		return new ConfigDataSelfBuildSectOrganRepelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectOrganRepelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectOrganRepelInfo p1)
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
		if (!RepelInfos_.Equals(p1.RepelInfos_))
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
		num ^= RepelInfos_.GetHashCode();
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
		RepelInfos_.WriteTo(p1, _repeated_RepelInfos_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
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
		num += RepelInfos_.CalculateSize(_repeated_RepelInfos_codec);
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
	public void MergeFrom(ConfigDataSelfBuildSectOrganRepelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (RepelInfos_ == CommonFields.DefaultSBSectOrganRepelInfos)
		{
			RepelInfos_ = CommonFields.TempSBSectOrganRepelInfos;
			RepelInfos_.Add(p1.RepelInfos_);
			if (RepelInfos_.Count != 0)
			{
				CommonFields.TempSBSectOrganRepelInfos = new RepeatedField<SBSectOrganRepelInfo>();
			}
			else
			{
				RepelInfos_ = CommonFields.DefaultSBSectOrganRepelInfos;
			}
		}
		else
		{
			RepelInfos_.Add(p1.RepelInfos_);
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
			case 26u:
				if (RepelInfos_ == CommonFields.DefaultSBSectOrganRepelInfos)
				{
					RepelInfos_ = CommonFields.TempSBSectOrganRepelInfos;
					RepelInfos_.AddEntriesFrom(p1, _repeated_RepelInfos_codec);
					if (RepelInfos_.Count != 0)
					{
						CommonFields.TempSBSectOrganRepelInfos = new RepeatedField<SBSectOrganRepelInfo>();
					}
					else
					{
						RepelInfos_ = CommonFields.DefaultSBSectOrganRepelInfos;
					}
				}
				else
				{
					RepelInfos_.AddEntriesFrom(p1, _repeated_RepelInfos_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
