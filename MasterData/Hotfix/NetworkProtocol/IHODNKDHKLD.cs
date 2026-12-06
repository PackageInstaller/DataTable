using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IHODNKDHKLD : IMessage<IHODNKDHKLD>, IMessage, IEquatable<IHODNKDHKLD>, IDeepCloneable<IHODNKDHKLD>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class DAPBKKLPCFI
	{
		public sealed class HOIMLJAPFNP : IMessage<HOIMLJAPFNP>, IMessage, IEquatable<HOIMLJAPFNP>, IDeepCloneable<HOIMLJAPFNP>, IBufferMessage
		{
			private static readonly MessageParser<HOIMLJAPFNP> MMNJJHHIGGP = new MessageParser<HOIMLJAPFNP>(() => new HOIMLJAPFNP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CFLEHIOMHBP = 1;

			private static readonly FieldCodec<uint> BEBKJPADDMB = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> LCHJDJJBNME = new RepeatedField<uint>();

			public const int CHAHPAIDOAG = 2;

			private uint LPPDNEFBFHA;

			public const int ECBLFNFFJBE = 3;

			private uint HKCANJHGLOP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HOIMLJAPFNP> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => IHODNKDHKLD.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> MBKDIPHKEFF => LCHJDJJBNME;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BFPDEPBEOAK
			{
				get
				{
					return LPPDNEFBFHA;
				}
				set
				{
					LPPDNEFBFHA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GALJAKJEFMM
			{
				get
				{
					return HKCANJHGLOP;
				}
				set
				{
					HKCANJHGLOP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HOIMLJAPFNP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					LCHJDJJBNME.Add(FAGMGGJEEDO.LCHJDJJBNME);
					if (FAGMGGJEEDO.BFPDEPBEOAK != 0)
					{
						BFPDEPBEOAK = FAGMGGJEEDO.BFPDEPBEOAK;
					}
					if (FAGMGGJEEDO.GALJAKJEFMM != 0)
					{
						GALJAKJEFMM = FAGMGGJEEDO.GALJAKJEFMM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOIMLJAPFNP Clone()
			{
				return new HOIMLJAPFNP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(HOIMLJAPFNP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!LCHJDJJBNME.Equals(FAGMGGJEEDO.LCHJDJJBNME))
				{
					return false;
				}
				if (BFPDEPBEOAK != FAGMGGJEEDO.BFPDEPBEOAK)
				{
					return false;
				}
				if (GALJAKJEFMM != FAGMGGJEEDO.GALJAKJEFMM)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOIMLJAPFNP()
			{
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
					case 10u:
						LCHJDJJBNME.AddEntriesFrom(ref NJLELAOLJLP, BEBKJPADDMB);
						break;
					case 16u:
						BFPDEPBEOAK = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						GALJAKJEFMM = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += LCHJDJJBNME.CalculateSize(BEBKJPADDMB);
				if (BFPDEPBEOAK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BFPDEPBEOAK);
				}
				if (GALJAKJEFMM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GALJAKJEFMM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				LCHJDJJBNME.WriteTo(ref PIDKCNDGKEF, BEBKJPADDMB);
				if (BFPDEPBEOAK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BFPDEPBEOAK);
				}
				if (GALJAKJEFMM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(GALJAKJEFMM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HOIMLJAPFNP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HOIMLJAPFNP(HOIMLJAPFNP FAGMGGJEEDO)
				: this()
			{
				LCHJDJJBNME = FAGMGGJEEDO.LCHJDJJBNME.Clone();
				LPPDNEFBFHA = FAGMGGJEEDO.LPPDNEFBFHA;
				HKCANJHGLOP = FAGMGGJEEDO.HKCANJHGLOP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= LCHJDJJBNME.GetHashCode();
				if (BFPDEPBEOAK != 0)
				{
					num ^= BFPDEPBEOAK.GetHashCode();
				}
				if (GALJAKJEFMM != 0)
				{
					num ^= GALJAKJEFMM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<IHODNKDHKLD> MMNJJHHIGGP = new MessageParser<IHODNKDHKLD>(() => new IHODNKDHKLD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNNHCMKOKLM = 1;

	private bool FMEBOCHPAEJ;

	public const int IJHNJBKHGAC = 2;

	private DAPBKKLPCFI.HOIMLJAPFNP DLFGOCEJLPO;

	public const int DCOEKKCCIAH = 3;

	private long ONJPPEBAPAO;

	public const int KCKOLOOFNMG = 4;

	private uint GNLIBPHDEMI;

	public const int EIHPNCMIEMO = 5;

	private bool MIPJBMNLJAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IHODNKDHKLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(58);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DFFGJGECAGO
	{
		get
		{
			return FMEBOCHPAEJ;
		}
		set
		{
			FMEBOCHPAEJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAPBKKLPCFI.HOIMLJAPFNP OLFKAJOBCHO
	{
		get
		{
			return DLFGOCEJLPO;
		}
		set
		{
			DLFGOCEJLPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long DFDGIMFCJAO
	{
		get
		{
			return ONJPPEBAPAO;
		}
		set
		{
			ONJPPEBAPAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KJLEDNFPDCP
	{
		get
		{
			return GNLIBPHDEMI;
		}
		set
		{
			GNLIBPHDEMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KPHPBIHGPOJ
	{
		get
		{
			return MIPJBMNLJAB;
		}
		set
		{
			MIPJBMNLJAB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHODNKDHKLD Clone()
	{
		return new IHODNKDHKLD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IHODNKDHKLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DFFGJGECAGO)
		{
			DFFGJGECAGO = FAGMGGJEEDO.DFFGJGECAGO;
		}
		if (FAGMGGJEEDO.DLFGOCEJLPO != null)
		{
			if (DLFGOCEJLPO == null)
			{
				OLFKAJOBCHO = new DAPBKKLPCFI.HOIMLJAPFNP();
			}
			OLFKAJOBCHO.MergeFrom(FAGMGGJEEDO.OLFKAJOBCHO);
		}
		if (FAGMGGJEEDO.DFDGIMFCJAO != 0L)
		{
			DFDGIMFCJAO = FAGMGGJEEDO.DFDGIMFCJAO;
		}
		if (FAGMGGJEEDO.KJLEDNFPDCP != 0)
		{
			KJLEDNFPDCP = FAGMGGJEEDO.KJLEDNFPDCP;
		}
		if (FAGMGGJEEDO.KPHPBIHGPOJ)
		{
			KPHPBIHGPOJ = FAGMGGJEEDO.KPHPBIHGPOJ;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DFFGJGECAGO)
		{
			num += 2;
		}
		if (DLFGOCEJLPO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OLFKAJOBCHO);
		}
		if (DFDGIMFCJAO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DFDGIMFCJAO);
		}
		if (KJLEDNFPDCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJLEDNFPDCP);
		}
		if (KPHPBIHGPOJ)
		{
			num += 2;
		}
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DFFGJGECAGO)
		{
			num ^= DFFGJGECAGO.GetHashCode();
		}
		if (DLFGOCEJLPO != null)
		{
			num ^= OLFKAJOBCHO.GetHashCode();
		}
		if (DFDGIMFCJAO != 0L)
		{
			num ^= DFDGIMFCJAO.GetHashCode();
		}
		if (KJLEDNFPDCP != 0)
		{
			num ^= KJLEDNFPDCP.GetHashCode();
		}
		if (KPHPBIHGPOJ)
		{
			num ^= KPHPBIHGPOJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IHODNKDHKLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DFFGJGECAGO != FAGMGGJEEDO.DFFGJGECAGO)
		{
			return false;
		}
		if (!object.Equals(OLFKAJOBCHO, FAGMGGJEEDO.OLFKAJOBCHO))
		{
			return false;
		}
		if (DFDGIMFCJAO != FAGMGGJEEDO.DFDGIMFCJAO)
		{
			return false;
		}
		if (KJLEDNFPDCP != FAGMGGJEEDO.KJLEDNFPDCP)
		{
			return false;
		}
		if (KPHPBIHGPOJ != FAGMGGJEEDO.KPHPBIHGPOJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHODNKDHKLD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DFFGJGECAGO)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(DFFGJGECAGO);
		}
		if (DLFGOCEJLPO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OLFKAJOBCHO);
		}
		if (DFDGIMFCJAO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(DFDGIMFCJAO);
		}
		if (KJLEDNFPDCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KJLEDNFPDCP);
		}
		if (KPHPBIHGPOJ)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(KPHPBIHGPOJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				DFFGJGECAGO = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				if (DLFGOCEJLPO == null)
				{
					OLFKAJOBCHO = new DAPBKKLPCFI.HOIMLJAPFNP();
				}
				NJLELAOLJLP.ReadMessage(OLFKAJOBCHO);
				break;
			case 24u:
				DFDGIMFCJAO = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				KJLEDNFPDCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KPHPBIHGPOJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHODNKDHKLD(IHODNKDHKLD FAGMGGJEEDO)
		: this()
	{
		FMEBOCHPAEJ = FAGMGGJEEDO.FMEBOCHPAEJ;
		DLFGOCEJLPO = ((FAGMGGJEEDO.DLFGOCEJLPO != null) ? FAGMGGJEEDO.DLFGOCEJLPO.Clone() : null);
		ONJPPEBAPAO = FAGMGGJEEDO.ONJPPEBAPAO;
		GNLIBPHDEMI = FAGMGGJEEDO.GNLIBPHDEMI;
		MIPJBMNLJAB = FAGMGGJEEDO.MIPJBMNLJAB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHODNKDHKLD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
