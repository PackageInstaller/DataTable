using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateLevelInfo : IMessage<ConfigDataTearlessGateLevelInfo>, IMessage, IEquatable<ConfigDataTearlessGateLevelInfo>, IDeepCloneable<ConfigDataTearlessGateLevelInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateLevelInfo> _parser = new MessageParser<ConfigDataTearlessGateLevelInfo>(() => new ConfigDataTearlessGateLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PerfectExplorationEventIdFieldNumber = 3;

	private int PerfectExplorationEventId_;

	public const int BgFieldNumber = 4;

	private string Bg_ = "";

	public const int GridMaterialFieldNumber = 5;

	private static readonly FieldCodec<GridMatInfo> _repeated_GridMaterial_codec = FieldCodec.ForMessage(42u, GridMatInfo.Parser);

	private RepeatedField<GridMatInfo> GridMaterial_ = CommonFields.DefaultGridMatInfos;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PerfectExplorationEventId
	{
		get
		{
			return PerfectExplorationEventId_;
		}
		set
		{
			PerfectExplorationEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Bg
	{
		get
		{
			return Bg_;
		}
		set
		{
			Bg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GridMatInfo> GridMaterial => GridMaterial_;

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
	public ConfigDataTearlessGateLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelInfo(ConfigDataTearlessGateLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PerfectExplorationEventId_ = _1.PerfectExplorationEventId_;
		Bg_ = _1.Bg_;
		GridMaterial_ = _1.GridMaterial_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelInfo Clone()
	{
		return new ConfigDataTearlessGateLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateLevelInfo _1)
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
		if (PerfectExplorationEventId != _1.PerfectExplorationEventId)
		{
			return false;
		}
		if (Bg != _1.Bg)
		{
			return false;
		}
		if (!GridMaterial_.Equals(_1.GridMaterial_))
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
		if (PerfectExplorationEventId != 0)
		{
			num ^= PerfectExplorationEventId.GetHashCode();
		}
		if (Bg.Length != 0)
		{
			num ^= Bg.GetHashCode();
		}
		num ^= GridMaterial_.GetHashCode();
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
		if (PerfectExplorationEventId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PerfectExplorationEventId);
		}
		if (Bg.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Bg);
		}
		GridMaterial_.WriteTo(_1, _repeated_GridMaterial_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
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
		if (PerfectExplorationEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerfectExplorationEventId);
		}
		if (Bg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Bg);
		}
		num += GridMaterial_.CalculateSize(_repeated_GridMaterial_codec);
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
	public void MergeFrom(ConfigDataTearlessGateLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PerfectExplorationEventId != 0)
		{
			PerfectExplorationEventId = _1.PerfectExplorationEventId;
		}
		if (_1.Bg.Length != 0)
		{
			Bg = _1.Bg;
		}
		if (GridMaterial_ == CommonFields.DefaultGridMatInfos)
		{
			GridMaterial_ = CommonFields.TempGridMatInfos;
			GridMaterial_.Add(_1.GridMaterial_);
			if (GridMaterial_.Count != 0)
			{
				CommonFields.TempGridMatInfos = new RepeatedField<GridMatInfo>();
			}
			else
			{
				GridMaterial_ = CommonFields.DefaultGridMatInfos;
			}
		}
		else
		{
			GridMaterial_.Add(_1.GridMaterial_);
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
				PerfectExplorationEventId = _1.ReadInt32();
				break;
			case 34u:
				Bg = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (GridMaterial_ == CommonFields.DefaultGridMatInfos)
				{
					GridMaterial_ = CommonFields.TempGridMatInfos;
					GridMaterial_.AddEntriesFrom(_1, _repeated_GridMaterial_codec);
					if (GridMaterial_.Count != 0)
					{
						CommonFields.TempGridMatInfos = new RepeatedField<GridMatInfo>();
					}
					else
					{
						GridMaterial_ = CommonFields.DefaultGridMatInfos;
					}
				}
				else
				{
					GridMaterial_.AddEntriesFrom(_1, _repeated_GridMaterial_codec);
				}
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
