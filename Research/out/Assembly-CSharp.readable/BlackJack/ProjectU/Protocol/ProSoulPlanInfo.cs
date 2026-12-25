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
	public ProSoulPlanInfo(ProSoulPlanInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		Name_ = p1.Name_;
		SoulInstanceIds_ = p1.SoulInstanceIds_.Clone();
		IsTop_ = p1.IsTop_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSoulPlanInfo Clone()
	{
		return new ProSoulPlanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSoulPlanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSoulPlanInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (!SoulInstanceIds_.Equals(p1.SoulInstanceIds_))
		{
			return false;
		}
		if (IsTop != p1.IsTop)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(InstanceId);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Name);
		}
		SoulInstanceIds_.WriteTo(p1, _repeated_SoulInstanceIds_codec);
		if (IsTop)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsTop);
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
	public void MergeFrom(ProSoulPlanInfo p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			SoulInstanceIds_.Add(p1.SoulInstanceIds_);
			if (p1.IsTop)
			{
				IsTop = p1.IsTop;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				InstanceId = p1.ReadInt32();
				break;
			case 18u:
				Name = p1.ReadString();
				break;
			case 24u:
			case 26u:
				SoulInstanceIds_.AddEntriesFrom(p1, _repeated_SoulInstanceIds_codec);
				break;
			case 32u:
				IsTop = p1.ReadBool();
				break;
			}
		}
	}
}
