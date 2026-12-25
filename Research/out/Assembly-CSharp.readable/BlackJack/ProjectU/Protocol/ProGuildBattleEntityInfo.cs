using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityInfo : IMessage<ProGuildBattleEntityInfo>, IMessage, IEquatable<ProGuildBattleEntityInfo>, IDeepCloneable<ProGuildBattleEntityInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityInfo> _parser = new MessageParser<ProGuildBattleEntityInfo>(() => new ProGuildBattleEntityInfo());

	private UnknownFieldSet _unknownFields;

	public const int StaticInfoFieldNumber = 1;

	private ProGuildBattleEntityStaticInfo StaticInfo_;

	public const int DynamicInfoFieldNumber = 2;

	private ProGuildBattleEntityDynamicInfo DynamicInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(259);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildBattleEntityStaticInfo StaticInfo
	{
		get
		{
			return StaticInfo_;
		}
		set
		{
			StaticInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDynamicInfo DynamicInfo
	{
		get
		{
			return DynamicInfo_;
		}
		set
		{
			DynamicInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityInfo(ProGuildBattleEntityInfo p1)
		: this()
	{
		StaticInfo_ = ((p1.StaticInfo_ != null) ? p1.StaticInfo_.Clone() : null);
		DynamicInfo_ = ((p1.DynamicInfo_ != null) ? p1.DynamicInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityInfo Clone()
	{
		return new ProGuildBattleEntityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(StaticInfo, p1.StaticInfo))
		{
			return false;
		}
		if (!object.Equals(DynamicInfo, p1.DynamicInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StaticInfo_ != null)
		{
			num ^= StaticInfo.GetHashCode();
		}
		if (DynamicInfo_ != null)
		{
			num ^= DynamicInfo.GetHashCode();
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
		if (StaticInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(StaticInfo);
		}
		if (DynamicInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(DynamicInfo);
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
		if (StaticInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StaticInfo);
		}
		if (DynamicInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DynamicInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.StaticInfo_ != null)
		{
			if (StaticInfo_ == null)
			{
				StaticInfo_ = new ProGuildBattleEntityStaticInfo();
			}
			StaticInfo.MergeFrom(p1.StaticInfo);
		}
		if (p1.DynamicInfo_ != null)
		{
			if (DynamicInfo_ == null)
			{
				DynamicInfo_ = new ProGuildBattleEntityDynamicInfo();
			}
			DynamicInfo.MergeFrom(p1.DynamicInfo);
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
			case 10u:
				if (StaticInfo_ == null)
				{
					StaticInfo_ = new ProGuildBattleEntityStaticInfo();
				}
				p1.ReadMessage(StaticInfo_);
				break;
			case 18u:
				if (DynamicInfo_ == null)
				{
					DynamicInfo_ = new ProGuildBattleEntityDynamicInfo();
				}
				p1.ReadMessage(DynamicInfo_);
				break;
			}
		}
	}
}
