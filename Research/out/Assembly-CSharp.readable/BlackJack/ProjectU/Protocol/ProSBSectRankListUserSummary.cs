using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectRankListUserSummary : IMessage<ProSBSectRankListUserSummary>, IMessage, IEquatable<ProSBSectRankListUserSummary>, IDeepCloneable<ProSBSectRankListUserSummary>
{
	private static readonly MessageParser<ProSBSectRankListUserSummary> _parser = new MessageParser<ProSBSectRankListUserSummary>(() => new ProSBSectRankListUserSummary());

	private UnknownFieldSet _unknownFields;

	public const int UserSummaryFieldNumber = 1;

	private ProUserSummary UserSummary_;

	public const int RankFieldNumber = 2;

	private int Rank_;

	public const int ForceFieldNumber = 3;

	private int Force_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectRankListUserSummary> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary UserSummary
	{
		get
		{
			return UserSummary_;
		}
		set
		{
			UserSummary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Force
	{
		get
		{
			return Force_;
		}
		set
		{
			Force_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectRankListUserSummary()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectRankListUserSummary(ProSBSectRankListUserSummary p1)
		: this()
	{
		UserSummary_ = ((p1.UserSummary_ != null) ? p1.UserSummary_.Clone() : null);
		Rank_ = p1.Rank_;
		Force_ = p1.Force_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectRankListUserSummary Clone()
	{
		return new ProSBSectRankListUserSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectRankListUserSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectRankListUserSummary p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(UserSummary, p1.UserSummary))
		{
			return false;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		if (Force != p1.Force)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserSummary_ != null)
		{
			num ^= UserSummary.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (Force != 0)
		{
			num ^= Force.GetHashCode();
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
		if (UserSummary_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(UserSummary);
		}
		if (Rank != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Rank);
		}
		if (Force != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Force);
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
		if (UserSummary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSummary);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (Force != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Force);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectRankListUserSummary p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.UserSummary_ != null)
		{
			if (UserSummary_ == null)
			{
				UserSummary_ = new ProUserSummary();
			}
			UserSummary.MergeFrom(p1.UserSummary);
		}
		if (p1.Rank != 0)
		{
			Rank = p1.Rank;
		}
		if (p1.Force != 0)
		{
			Force = p1.Force;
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
				if (UserSummary_ == null)
				{
					UserSummary_ = new ProUserSummary();
				}
				p1.ReadMessage(UserSummary_);
				break;
			case 16u:
				Rank = p1.ReadInt32();
				break;
			case 24u:
				Force = p1.ReadInt32();
				break;
			}
		}
	}
}
