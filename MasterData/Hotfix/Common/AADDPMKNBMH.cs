using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AADDPMKNBMH : IMessage<AADDPMKNBMH>, IMessage, IEquatable<AADDPMKNBMH>, IDeepCloneable<AADDPMKNBMH>
{
	[DebuggerNonUserCode]
	public static class HJGJMDOFGPJ
	{
		public sealed class CNODCGILNNF : IMessage<CNODCGILNNF>, IMessage, IEquatable<CNODCGILNNF>, IDeepCloneable<CNODCGILNNF>
		{
			private static readonly MessageParser<CNODCGILNNF> MMNJJHHIGGP = new MessageParser<CNODCGILNNF>(() => new CNODCGILNNF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KKFKLFAPICH = 1;

			private int GGDCHCHGDFA;

			public const int KDPPDOMBEBA = 2;

			private static readonly FieldCodec<int> DCNDJONELPJ = FieldCodec.ForInt32(18u);

			private readonly RepeatedField<int> KFIAJHHHHBB = new RepeatedField<int>();

			public const int FIKHMHHKBPA = 3;

			private static readonly FieldCodec<int> GNJJNKICLGL = FieldCodec.ForInt32(26u);

			private readonly RepeatedField<int> KNBNEMGHDMG = new RepeatedField<int>();

			[DebuggerNonUserCode]
			public static MessageParser<CNODCGILNNF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => AADDPMKNBMH.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			public int FJMJLKPMFAB
			{
				get
				{
					return GGDCHCHGDFA;
				}
				set
				{
					GGDCHCHGDFA = value;
				}
			}

			[DebuggerNonUserCode]
			public RepeatedField<int> IJOCNENPPPB => KFIAJHHHHBB;

			[DebuggerNonUserCode]
			public RepeatedField<int> ONGKFPAEGIF => KNBNEMGHDMG;

			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			public void MergeFrom(CNODCGILNNF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.FJMJLKPMFAB != 0)
					{
						FJMJLKPMFAB = FAGMGGJEEDO.FJMJLKPMFAB;
					}
					KFIAJHHHHBB.Add(FAGMGGJEEDO.KFIAJHHHHBB);
					KNBNEMGHDMG.Add(FAGMGGJEEDO.KNBNEMGHDMG);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				if (FJMJLKPMFAB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(FJMJLKPMFAB);
				}
				KFIAJHHHHBB.WriteTo(PIDKCNDGKEF, DCNDJONELPJ);
				KNBNEMGHDMG.WriteTo(PIDKCNDGKEF, GNJJNKICLGL);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (FJMJLKPMFAB != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FJMJLKPMFAB);
				}
				num += KFIAJHHHHBB.CalculateSize(DCNDJONELPJ);
				num += KNBNEMGHDMG.CalculateSize(GNJJNKICLGL);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public CNODCGILNNF()
			{
			}

			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CNODCGILNNF);
			}

			[DebuggerNonUserCode]
			public CNODCGILNNF(CNODCGILNNF FAGMGGJEEDO)
				: this()
			{
				GGDCHCHGDFA = FAGMGGJEEDO.GGDCHCHGDFA;
				KFIAJHHHHBB = FAGMGGJEEDO.KFIAJHHHHBB.Clone();
				KNBNEMGHDMG = FAGMGGJEEDO.KNBNEMGHDMG.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (FJMJLKPMFAB != 0)
				{
					num ^= FJMJLKPMFAB.GetHashCode();
				}
				num ^= KFIAJHHHHBB.GetHashCode();
				num ^= KNBNEMGHDMG.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			public bool Equals(CNODCGILNNF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (FJMJLKPMFAB != FAGMGGJEEDO.FJMJLKPMFAB)
				{
					return false;
				}
				if (!KFIAJHHHHBB.Equals(FAGMGGJEEDO.KFIAJHHHHBB))
				{
					return false;
				}
				if (!KNBNEMGHDMG.Equals(FAGMGGJEEDO.KNBNEMGHDMG))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			public CNODCGILNNF Clone()
			{
				return new CNODCGILNNF(this);
			}

			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
						break;
					case 8u:
						FJMJLKPMFAB = NJLELAOLJLP.ReadInt32();
						break;
					case 16u:
					case 18u:
						KFIAJHHHHBB.AddEntriesFrom(NJLELAOLJLP, DCNDJONELPJ);
						break;
					case 24u:
					case 26u:
						KNBNEMGHDMG.AddEntriesFrom(NJLELAOLJLP, GNJJNKICLGL);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<AADDPMKNBMH> MMNJJHHIGGP = new MessageParser<AADDPMKNBMH>(() =>
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	});

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KJKOOKFGKIE = 1;

	private static readonly FieldCodec<HJGJMDOFGPJ.CNODCGILNNF> CKJLMKCAAEK = FieldCodec.ForMessage(10u, HJGJMDOFGPJ.CNODCGILNNF.IDHIIDONIOL);

	private readonly RepeatedField<HJGJMDOFGPJ.CNODCGILNNF> IHCIBJOAGCB = new RepeatedField<HJGJMDOFGPJ.CNODCGILNNF>();

	[DebuggerNonUserCode]
	public static MessageParser<AADDPMKNBMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NPEAODMHLML.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HJGJMDOFGPJ.CNODCGILNNF> JKIEPKBNEEO => IHCIBJOAGCB;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
			}
			else
			{
				IHCIBJOAGCB.AddEntriesFrom(NJLELAOLJLP, CKJLMKCAAEK);
			}
		}
	}

	[DebuggerNonUserCode]
	public AADDPMKNBMH Clone()
	{
		return new AADDPMKNBMH(this);
	}

	[DebuggerNonUserCode]
	public AADDPMKNBMH(AADDPMKNBMH FAGMGGJEEDO)
		: this()
	{
		IHCIBJOAGCB = FAGMGGJEEDO.IHCIBJOAGCB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AADDPMKNBMH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		IHCIBJOAGCB.WriteTo(PIDKCNDGKEF, CKJLMKCAAEK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IHCIBJOAGCB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AADDPMKNBMH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IHCIBJOAGCB.CalculateSize(CKJLMKCAAEK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AADDPMKNBMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IHCIBJOAGCB.Equals(FAGMGGJEEDO.IHCIBJOAGCB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AADDPMKNBMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IHCIBJOAGCB.Add(FAGMGGJEEDO.IHCIBJOAGCB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
