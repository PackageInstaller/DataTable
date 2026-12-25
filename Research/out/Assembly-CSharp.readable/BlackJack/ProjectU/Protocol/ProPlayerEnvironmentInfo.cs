using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerEnvironmentInfo : IMessage<ProPlayerEnvironmentInfo>, IMessage, IEquatable<ProPlayerEnvironmentInfo>, IDeepCloneable<ProPlayerEnvironmentInfo>
{
	[Serializable]
	[DebuggerNonUserCode]
	public static class Types
	{
		[Serializable]
		public sealed class ProBuffInfo : IMessage<ProBuffInfo>, IMessage, IEquatable<ProBuffInfo>, IDeepCloneable<ProBuffInfo>
		{
			private static readonly MessageParser<ProBuffInfo> _parser = new MessageParser<ProBuffInfo>(() => new ProBuffInfo());

			private UnknownFieldSet _unknownFields;

			public const int BuffIdFieldNumber = 1;

			private int BuffId_;

			public const int BufSrcTypeFieldNumber = 2;

			private int BufSrcType_;

			[DebuggerNonUserCode]
			public static MessageParser<ProBuffInfo> Parser => _parser;

			[DebuggerNonUserCode]
			public static MessageDescriptor Descriptor => ProPlayerEnvironmentInfo.Descriptor.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			public int BuffId
			{
				get
				{
					return BuffId_;
				}
				set
				{
					BuffId_ = value;
				}
			}

			[DebuggerNonUserCode]
			public int BufSrcType
			{
				get
				{
					return BufSrcType_;
				}
				set
				{
					BufSrcType_ = value;
				}
			}

			[DebuggerNonUserCode]
			public ProBuffInfo()
			{
			}

			[DebuggerNonUserCode]
			public ProBuffInfo(ProBuffInfo p1)
				: this()
			{
				BuffId_ = p1.BuffId_;
				BufSrcType_ = p1.BufSrcType_;
				_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
			}

			[DebuggerNonUserCode]
			public ProBuffInfo Clone()
			{
				return new ProBuffInfo(this);
			}

			[DebuggerNonUserCode]
			public override bool Equals(object p1)
			{
				return Equals(p1 as ProBuffInfo);
			}

			[DebuggerNonUserCode]
			public bool Equals(ProBuffInfo p1)
			{
				if (p1 == null)
				{
					return false;
				}
				if (p1 == this)
				{
					return true;
				}
				if (BuffId != p1.BuffId)
				{
					return false;
				}
				if (BufSrcType != p1.BufSrcType)
				{
					return false;
				}
				return object.Equals(_unknownFields, p1._unknownFields);
			}

			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BuffId != 0)
				{
					num ^= BuffId.GetHashCode();
				}
				if (BufSrcType != 0)
				{
					num ^= BufSrcType.GetHashCode();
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
				if (BuffId != 0)
				{
					p1.WriteRawTag(8);
					p1.WriteInt32(BuffId);
				}
				if (BufSrcType != 0)
				{
					p1.WriteRawTag(16);
					p1.WriteInt32(BufSrcType);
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
				if (BuffId != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BuffId);
				}
				if (BufSrcType != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BufSrcType);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public void MergeFrom(ProBuffInfo p1)
			{
				if (p1 != null)
				{
					if (p1.BuffId != 0)
					{
						BuffId = p1.BuffId;
					}
					if (p1.BufSrcType != 0)
					{
						BufSrcType = p1.BufSrcType;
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
						BuffId = p1.ReadInt32();
						break;
					case 16u:
						BufSrcType = p1.ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<ProPlayerEnvironmentInfo> _parser = new MessageParser<ProPlayerEnvironmentInfo>(() => new ProPlayerEnvironmentInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlayerCtxKeyFieldNumber = 1;

	private string PlayerCtxKey_ = "";

	public const int EnvBuffsFieldNumber = 2;

	private static readonly FieldCodec<Types.ProBuffInfo> _repeated_EnvBuffs_codec = FieldCodec.ForMessage(18u, Types.ProBuffInfo.Parser);

	private readonly RepeatedField<Types.ProBuffInfo> EnvBuffs_ = new RepeatedField<Types.ProBuffInfo>();

	public const int HXSkinsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_HXSkins_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> HXSkins_ = new RepeatedField<int>();

	public const int ExtParamsFieldNumber = 4;

	private static readonly MapField<int, int>.Codec _map_ExtParams_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> ExtParams_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerEnvironmentInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string PlayerCtxKey
	{
		get
		{
			return PlayerCtxKey_;
		}
		set
		{
			PlayerCtxKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Types.ProBuffInfo> EnvBuffs => EnvBuffs_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HXSkins => HXSkins_;

	[DebuggerNonUserCode]
	public MapField<int, int> ExtParams => ExtParams_;

	[DebuggerNonUserCode]
	public ProPlayerEnvironmentInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerEnvironmentInfo(ProPlayerEnvironmentInfo p1)
		: this()
	{
		PlayerCtxKey_ = p1.PlayerCtxKey_;
		EnvBuffs_ = p1.EnvBuffs_.Clone();
		HXSkins_ = p1.HXSkins_.Clone();
		ExtParams_ = p1.ExtParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerEnvironmentInfo Clone()
	{
		return new ProPlayerEnvironmentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerEnvironmentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerEnvironmentInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PlayerCtxKey != p1.PlayerCtxKey)
		{
			return false;
		}
		if (!EnvBuffs_.Equals(p1.EnvBuffs_))
		{
			return false;
		}
		if (!HXSkins_.Equals(p1.HXSkins_))
		{
			return false;
		}
		if (!ExtParams.Equals(p1.ExtParams))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerCtxKey.Length != 0)
		{
			num ^= PlayerCtxKey.GetHashCode();
		}
		num ^= EnvBuffs_.GetHashCode();
		num ^= HXSkins_.GetHashCode();
		num ^= ExtParams.GetHashCode();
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
		if (PlayerCtxKey.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(PlayerCtxKey);
		}
		EnvBuffs_.WriteTo(p1, _repeated_EnvBuffs_codec);
		HXSkins_.WriteTo(p1, _repeated_HXSkins_codec);
		ExtParams_.WriteTo(p1, _map_ExtParams_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PlayerCtxKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerCtxKey);
		}
		num += EnvBuffs_.CalculateSize(_repeated_EnvBuffs_codec);
		num += HXSkins_.CalculateSize(_repeated_HXSkins_codec);
		num += ExtParams_.CalculateSize(_map_ExtParams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerEnvironmentInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PlayerCtxKey.Length != 0)
			{
				PlayerCtxKey = p1.PlayerCtxKey;
			}
			EnvBuffs_.Add(p1.EnvBuffs_);
			HXSkins_.Add(p1.HXSkins_);
			ExtParams_.Add(p1.ExtParams_);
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
			case 10u:
				PlayerCtxKey = p1.ReadString();
				break;
			case 18u:
				EnvBuffs_.AddEntriesFrom(p1, _repeated_EnvBuffs_codec);
				break;
			case 24u:
			case 26u:
				HXSkins_.AddEntriesFrom(p1, _repeated_HXSkins_codec);
				break;
			case 34u:
				ExtParams_.AddEntriesFrom(p1, _map_ExtParams_codec);
				break;
			}
		}
	}
}
