using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CIPNJNHFNCC : IMessage<CIPNJNHFNCC>, IMessage, IEquatable<CIPNJNHFNCC>, IDeepCloneable<CIPNJNHFNCC>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class AALEKPINFDK
	{
		public enum MLFOOCIKFAD
		{
			[OriginalName("Coin")]
			Coin,
			[OriginalName("ExpBook")]
			ExpBook,
			[OriginalName("DropPackage")]
			DropPackage,
			[OriginalName("Exp")]
			Exp,
			[OriginalName("WeaponExp")]
			WeaponExp,
			[OriginalName("ExtraCoin")]
			ExtraCoin,
			[OriginalName("ExtraExpBook")]
			ExtraExpBook,
			[OriginalName("ExtraDropPackage")]
			ExtraDropPackage,
			[OriginalName("ExtralUpAct")]
			ExtralUpAct,
			[OriginalName("LobbyStaminaTransfer")]
			LobbyStaminaTransfer
		}

		public sealed class DFDIKPNIIPF : IMessage<DFDIKPNIIPF>, IMessage, IEquatable<DFDIKPNIIPF>, IDeepCloneable<DFDIKPNIIPF>, IBufferMessage
		{
			private static readonly MessageParser<DFDIKPNIIPF> MMNJJHHIGGP = new MessageParser<DFDIKPNIIPF>(() => new DFDIKPNIIPF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IOILAPBPLLB = 1;

			private MLFOOCIKFAD KMGPGPMLHCL;

			public const int ABPGPKGPBIC = 2;

			private static readonly FieldCodec<PGCEMCDNEJI> JAHFJNKMDPH = FieldCodec.ForMessage(18u, PGCEMCDNEJI.IDHIIDONIOL);

			private readonly RepeatedField<PGCEMCDNEJI> ADLOPNMPGNH = new RepeatedField<PGCEMCDNEJI>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DFDIKPNIIPF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => CIPNJNHFNCC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MLFOOCIKFAD PGCIBMAGMCI
			{
				get
				{
					return KMGPGPMLHCL;
				}
				set
				{
					KMGPGPMLHCL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<PGCEMCDNEJI> HKHNLAKKMGC => ADLOPNMPGNH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (PGCIBMAGMCI != MLFOOCIKFAD.Coin)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)PGCIBMAGMCI);
				}
				num += ADLOPNMPGNH.CalculateSize(JAHFJNKMDPH);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DFDIKPNIIPF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.PGCIBMAGMCI != MLFOOCIKFAD.Coin)
					{
						PGCIBMAGMCI = FAGMGGJEEDO.PGCIBMAGMCI;
					}
					ADLOPNMPGNH.Add(FAGMGGJEEDO.ADLOPNMPGNH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DFDIKPNIIPF(DFDIKPNIIPF FAGMGGJEEDO)
				: this()
			{
				KMGPGPMLHCL = FAGMGGJEEDO.KMGPGPMLHCL;
				ADLOPNMPGNH = FAGMGGJEEDO.ADLOPNMPGNH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DFDIKPNIIPF()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DFDIKPNIIPF Clone()
			{
				return new DFDIKPNIIPF(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (PGCIBMAGMCI != MLFOOCIKFAD.Coin)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)PGCIBMAGMCI);
				}
				ADLOPNMPGNH.WriteTo(ref PIDKCNDGKEF, JAHFJNKMDPH);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 8u:
						PGCIBMAGMCI = (MLFOOCIKFAD)NJLELAOLJLP.ReadEnum();
						break;
					case 18u:
						ADLOPNMPGNH.AddEntriesFrom(ref NJLELAOLJLP, JAHFJNKMDPH);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DFDIKPNIIPF);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (PGCIBMAGMCI != MLFOOCIKFAD.Coin)
				{
					num ^= PGCIBMAGMCI.GetHashCode();
				}
				num ^= ADLOPNMPGNH.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DFDIKPNIIPF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (PGCIBMAGMCI != FAGMGGJEEDO.PGCIBMAGMCI)
				{
					return false;
				}
				if (!ADLOPNMPGNH.Equals(FAGMGGJEEDO.ADLOPNMPGNH))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<CIPNJNHFNCC> MMNJJHHIGGP = new MessageParser<CIPNJNHFNCC>(() => new CIPNJNHFNCC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MLDMDMFPGHH = 7;

	private static readonly FieldCodec<AALEKPINFDK.DFDIKPNIIPF> JHLCBNMNIMH = FieldCodec.ForMessage(58u, AALEKPINFDK.DFDIKPNIIPF.IDHIIDONIOL);

	private readonly RepeatedField<AALEKPINFDK.DFDIKPNIIPF> AGCJNEKPAOH = new RepeatedField<AALEKPINFDK.DFDIKPNIIPF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CIPNJNHFNCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(44);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<AALEKPINFDK.DFDIKPNIIPF> DGBHBMJONMJ => AGCJNEKPAOH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 58)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				AGCJNEKPAOH.AddEntriesFrom(ref NJLELAOLJLP, JHLCBNMNIMH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIPNJNHFNCC Clone()
	{
		return new CIPNJNHFNCC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AGCJNEKPAOH.WriteTo(ref PIDKCNDGKEF, JHLCBNMNIMH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CIPNJNHFNCC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CIPNJNHFNCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AGCJNEKPAOH.Equals(FAGMGGJEEDO.AGCJNEKPAOH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CIPNJNHFNCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AGCJNEKPAOH.Add(FAGMGGJEEDO.AGCJNEKPAOH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIPNJNHFNCC(CIPNJNHFNCC FAGMGGJEEDO)
		: this()
	{
		AGCJNEKPAOH = FAGMGGJEEDO.AGCJNEKPAOH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIPNJNHFNCC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += AGCJNEKPAOH.CalculateSize(JHLCBNMNIMH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AGCJNEKPAOH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
