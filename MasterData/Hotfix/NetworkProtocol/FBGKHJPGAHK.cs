using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FBGKHJPGAHK : IMessage<FBGKHJPGAHK>, IMessage, IEquatable<FBGKHJPGAHK>, IDeepCloneable<FBGKHJPGAHK>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class HJCMLNHGGEO
	{
		public sealed class MBLDIGIEIBO : IMessage<MBLDIGIEIBO>, IMessage, IEquatable<MBLDIGIEIBO>, IDeepCloneable<MBLDIGIEIBO>, IBufferMessage
		{
			private static readonly MessageParser<MBLDIGIEIBO> MMNJJHHIGGP = new MessageParser<MBLDIGIEIBO>(() => new MBLDIGIEIBO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GGOECJMOCLC = 1;

			private string BIEBIKNGKIC = "";

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MBLDIGIEIBO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FBGKHJPGAHK.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public string MOLMKCBPIAH
			{
				get
				{
					return BIEBIKNGKIC;
				}
				set
				{
					BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(MBLDIGIEIBO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
					{
						MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						MOLMKCBPIAH = NJLELAOLJLP.ReadString();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(MBLDIGIEIBO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (MOLMKCBPIAH.Length != 0)
				{
					num ^= MOLMKCBPIAH.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MBLDIGIEIBO);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBLDIGIEIBO()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBLDIGIEIBO(MBLDIGIEIBO FAGMGGJEEDO)
				: this()
			{
				BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (MOLMKCBPIAH.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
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
				if (MOLMKCBPIAH.Length != 0)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBLDIGIEIBO Clone()
			{
				return new MBLDIGIEIBO(this);
			}
		}
	}

	private static readonly MessageParser<FBGKHJPGAHK> MMNJJHHIGGP = new MessageParser<FBGKHJPGAHK>(() => new FBGKHJPGAHK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MDEICFNKHCG = 1;

	private static readonly MapField<uint, HJCMLNHGGEO.MBLDIGIEIBO>.Codec NDBEHKOLHDO = new MapField<uint, HJCMLNHGGEO.MBLDIGIEIBO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HJCMLNHGGEO.MBLDIGIEIBO.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HJCMLNHGGEO.MBLDIGIEIBO> EILHJAMMFBF = new MapField<uint, HJCMLNHGGEO.MBLDIGIEIBO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FBGKHJPGAHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HJCMLNHGGEO.MBLDIGIEIBO> PKKMIJGHMLA => EILHJAMMFBF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBGKHJPGAHK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += EILHJAMMFBF.CalculateSize(NDBEHKOLHDO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PKKMIJGHMLA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBGKHJPGAHK Clone()
	{
		return new FBGKHJPGAHK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FBGKHJPGAHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PKKMIJGHMLA.Equals(FAGMGGJEEDO.PKKMIJGHMLA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EILHJAMMFBF.WriteTo(ref PIDKCNDGKEF, NDBEHKOLHDO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBGKHJPGAHK(FBGKHJPGAHK FAGMGGJEEDO)
		: this()
	{
		EILHJAMMFBF = FAGMGGJEEDO.EILHJAMMFBF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FBGKHJPGAHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EILHJAMMFBF.Add(FAGMGGJEEDO.EILHJAMMFBF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29403u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				EILHJAMMFBF.AddEntriesFrom(ref NJLELAOLJLP, NDBEHKOLHDO);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBGKHJPGAHK);
	}
}
