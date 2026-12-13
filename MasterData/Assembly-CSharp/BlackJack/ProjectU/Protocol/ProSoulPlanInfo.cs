using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSoulPlanInfo : IMessage<ProSoulPlanInfo>, IMessage, IEquatable<ProSoulPlanInfo>, IDeepCloneable<ProSoulPlanInfo>
{
	private static readonly MessageParser<ProSoulPlanInfo> _parser = new MessageParser<ProSoulPlanInfo>(() => new ProSoulPlanInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private int InstanceId_;

	public const int NameFieldNumber = 2;

	private string Name_ = "";

	public const int SoulInstanceIdsFieldNumber = 3;

	private static readonly FieldCodec<long> _repeated_SoulInstanceIds_codec = FieldCodec.ForInt64(26u);

	private readonly RepeatedField<long> SoulInstanceIds_ = new RepeatedField<long>();

	public const int IsTopFieldNumber = 4;

	private bool IsTop_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSoulPlanInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(203);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulInstanceIds => SoulInstanceIds_;

	[DebuggerNonUserCode]
	public bool IsTop
	{
		get
		{
			return IsTop_;
		}
		set
		{
			IsTop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSoulPlanInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSoulPlanInfo(ProSoulPlanInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		Name_ = _1.Name_;
		SoulInstanceIds_ = _1.SoulInstanceIds_.Clone();
		IsTop_ = _1.IsTop_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSoulPlanInfo Clone()
	{
		return new ProSoulPlanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSoulPlanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSoulPlanInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (!SoulInstanceIds_.Equals(_1.SoulInstanceIds_))
		{
			return false;
		}
		if (IsTop != _1.IsTop)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= SoulInstanceIds_.GetHashCode();
		if (IsTop)
		{
			num ^= IsTop.GetHashCode();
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
		if (InstanceId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(InstanceId);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Name);
		}
		SoulInstanceIds_.WriteTo(_1, _repeated_SoulInstanceIds_codec);
		if (IsTop)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsTop);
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
		if (InstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += SoulInstanceIds_.CalculateSize(_repeated_SoulInstanceIds_codec);
		if (IsTop)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSoulPlanInfo _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			SoulInstanceIds_.Add(_1.SoulInstanceIds_);
			if (_1.IsTop)
			{
				IsTop = _1.IsTop;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				InstanceId = _1.ReadInt32();
				break;
			case 18u:
				Name = _1.ReadString();
				break;
			case 24u:
			case 26u:
				SoulInstanceIds_.AddEntriesFrom(_1, _repeated_SoulInstanceIds_codec);
				break;
			case 32u:
				IsTop = _1.ReadBool();
				break;
			}
		}
	}
}
