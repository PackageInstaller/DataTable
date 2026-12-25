using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouBossBattleInfo : IMessage<ProXiyouBossBattleInfo>, IMessage, IEquatable<ProXiyouBossBattleInfo>, IDeepCloneable<ProXiyouBossBattleInfo>
{
	private static readonly MessageParser<ProXiyouBossBattleInfo> _parser = new MessageParser<ProXiyouBossBattleInfo>(() => new ProXiyouBossBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int DamageMaxFieldNumber = 2;

	private int DamageMax_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouBossBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DamageMax
	{
		get
		{
			return DamageMax_;
		}
		set
		{
			DamageMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouBossBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouBossBattleInfo(ProXiyouBossBattleInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		DamageMax_ = p1.DamageMax_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouBossBattleInfo Clone()
	{
		return new ProXiyouBossBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouBossBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouBossBattleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (DamageMax != p1.DamageMax)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (DamageMax != 0)
		{
			num ^= DamageMax.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (DamageMax != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DamageMax);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (DamageMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouBossBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.DamageMax != 0)
			{
				DamageMax = p1.DamageMax;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				DamageMax = p1.ReadInt32();
				break;
			}
		}
	}
}
