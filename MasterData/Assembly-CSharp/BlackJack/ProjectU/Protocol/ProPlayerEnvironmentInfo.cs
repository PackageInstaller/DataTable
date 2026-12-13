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
			public ProBuffInfo(ProBuffInfo _1)
				: this()
			{
				BuffId_ = _1.BuffId_;
				BufSrcType_ = _1.BufSrcType_;
				_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
			}

			[DebuggerNonUserCode]
			public ProBuffInfo Clone()
			{
				return new ProBuffInfo(this);
			}

			[DebuggerNonUserCode]
			public override bool Equals(object _1)
			{
				return Equals(_1 as ProBuffInfo);
			}

			[DebuggerNonUserCode]
			public bool Equals(ProBuffInfo _1)
			{
				if (_1 == null)
				{
					return false;
				}
				if (_1 == this)
				{
					return true;
				}
				if (BuffId != _1.BuffId)
				{
					return false;
				}
				if (BufSrcType != _1.BufSrcType)
				{
					return false;
				}
				return object.Equals(_unknownFields, _1._unknownFields);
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
			public void WriteTo(CodedOutputStream _1)
			{
				if (BuffId != 0)
				{
					_1.WriteRawTag(8);
					_1.WriteInt32(BuffId);
				}
				if (BufSrcType != 0)
				{
					_1.WriteRawTag(16);
					_1.WriteInt32(BufSrcType);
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
			public void MergeFrom(ProBuffInfo _1)
			{
				if (_1 != null)
				{
					if (_1.BuffId != 0)
					{
						BuffId = _1.BuffId;
					}
					if (_1.BufSrcType != 0)
					{
						BufSrcType = _1.BufSrcType;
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
						BuffId = _1.ReadInt32();
						break;
					case 16u:
						BufSrcType = _1.ReadInt32();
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
	public ProPlayerEnvironmentInfo(ProPlayerEnvironmentInfo _1)
		: this()
	{
		PlayerCtxKey_ = _1.PlayerCtxKey_;
		EnvBuffs_ = _1.EnvBuffs_.Clone();
		HXSkins_ = _1.HXSkins_.Clone();
		ExtParams_ = _1.ExtParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerEnvironmentInfo Clone()
	{
		return new ProPlayerEnvironmentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerEnvironmentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerEnvironmentInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PlayerCtxKey != _1.PlayerCtxKey)
		{
			return false;
		}
		if (!EnvBuffs_.Equals(_1.EnvBuffs_))
		{
			return false;
		}
		if (!HXSkins_.Equals(_1.HXSkins_))
		{
			return false;
		}
		if (!ExtParams.Equals(_1.ExtParams))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PlayerCtxKey.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(PlayerCtxKey);
		}
		EnvBuffs_.WriteTo(_1, _repeated_EnvBuffs_codec);
		HXSkins_.WriteTo(_1, _repeated_HXSkins_codec);
		ExtParams_.WriteTo(_1, _map_ExtParams_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProPlayerEnvironmentInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PlayerCtxKey.Length != 0)
			{
				PlayerCtxKey = _1.PlayerCtxKey;
			}
			EnvBuffs_.Add(_1.EnvBuffs_);
			HXSkins_.Add(_1.HXSkins_);
			ExtParams_.Add(_1.ExtParams_);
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
			case 10u:
				PlayerCtxKey = _1.ReadString();
				break;
			case 18u:
				EnvBuffs_.AddEntriesFrom(_1, _repeated_EnvBuffs_codec);
				break;
			case 24u:
			case 26u:
				HXSkins_.AddEntriesFrom(_1, _repeated_HXSkins_codec);
				break;
			case 34u:
				ExtParams_.AddEntriesFrom(_1, _map_ExtParams_codec);
				break;
			}
		}
	}
}
