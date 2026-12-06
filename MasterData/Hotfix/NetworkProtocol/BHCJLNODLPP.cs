using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BHCJLNODLPP : IMessage<BHCJLNODLPP>, IMessage, IEquatable<BHCJLNODLPP>, IDeepCloneable<BHCJLNODLPP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class JCECCLLDDAJ
	{
		public sealed class AOFILLCLNFN : IMessage<AOFILLCLNFN>, IMessage, IEquatable<AOFILLCLNFN>, IDeepCloneable<AOFILLCLNFN>, IBufferMessage
		{
			private static readonly MessageParser<AOFILLCLNFN> MMNJJHHIGGP = new MessageParser<AOFILLCLNFN>(() => new AOFILLCLNFN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANDFBPHOJHG = 1;

			private uint DNLINKIKJPM;

			public const int NANCGCNIJKG = 2;

			private ulong OPKHLNIPBIA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AOFILLCLNFN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => BHCJLNODLPP.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NMNNDBOGMEL
			{
				get
				{
					return DNLINKIKJPM;
				}
				set
				{
					DNLINKIKJPM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong GOFMEHFBAGD
			{
				get
				{
					return OPKHLNIPBIA;
				}
				set
				{
					OPKHLNIPBIA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AOFILLCLNFN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AOFILLCLNFN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NMNNDBOGMEL != FAGMGGJEEDO.NMNNDBOGMEL)
				{
					return false;
				}
				if (GOFMEHFBAGD != FAGMGGJEEDO.GOFMEHFBAGD)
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
				if (NMNNDBOGMEL != 0)
				{
					num ^= NMNNDBOGMEL.GetHashCode();
				}
				if (GOFMEHFBAGD != 0L)
				{
					num ^= GOFMEHFBAGD.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AOFILLCLNFN(AOFILLCLNFN FAGMGGJEEDO)
				: this()
			{
				DNLINKIKJPM = FAGMGGJEEDO.DNLINKIKJPM;
				OPKHLNIPBIA = FAGMGGJEEDO.OPKHLNIPBIA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AOFILLCLNFN()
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (NMNNDBOGMEL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NMNNDBOGMEL);
				}
				if (GOFMEHFBAGD != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(GOFMEHFBAGD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NMNNDBOGMEL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NMNNDBOGMEL);
				}
				if (GOFMEHFBAGD != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt64(GOFMEHFBAGD);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AOFILLCLNFN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NMNNDBOGMEL != 0)
					{
						NMNNDBOGMEL = FAGMGGJEEDO.NMNNDBOGMEL;
					}
					if (FAGMGGJEEDO.GOFMEHFBAGD != 0L)
					{
						GOFMEHFBAGD = FAGMGGJEEDO.GOFMEHFBAGD;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						NMNNDBOGMEL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						GOFMEHFBAGD = NJLELAOLJLP.ReadUInt64();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AOFILLCLNFN Clone()
			{
				return new AOFILLCLNFN(this);
			}
		}
	}

	private static readonly MessageParser<BHCJLNODLPP> MMNJJHHIGGP = new MessageParser<BHCJLNODLPP>(() => new BHCJLNODLPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KMGGCLLONGH = 1;

	private static readonly FieldCodec<JCECCLLDDAJ.AOFILLCLNFN> MPKLOFLOBGG = FieldCodec.ForMessage(10u, JCECCLLDDAJ.AOFILLCLNFN.IDHIIDONIOL);

	private readonly RepeatedField<JCECCLLDDAJ.AOFILLCLNFN> LNBLJJAIMEN = new RepeatedField<JCECCLLDDAJ.AOFILLCLNFN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BHCJLNODLPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JCECCLLDDAJ.AOFILLCLNFN> DKMLAHOMDLD => LNBLJJAIMEN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LNBLJJAIMEN.CalculateSize(MPKLOFLOBGG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHCJLNODLPP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BHCJLNODLPP Clone()
	{
		return new BHCJLNODLPP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHCJLNODLPP(BHCJLNODLPP FAGMGGJEEDO)
		: this()
	{
		LNBLJJAIMEN = FAGMGGJEEDO.LNBLJJAIMEN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LNBLJJAIMEN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BHCJLNODLPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LNBLJJAIMEN.Equals(FAGMGGJEEDO.LNBLJJAIMEN))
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
				LNBLJJAIMEN.AddEntriesFrom(ref NJLELAOLJLP, MPKLOFLOBGG);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BHCJLNODLPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LNBLJJAIMEN.Add(FAGMGGJEEDO.LNBLJJAIMEN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LNBLJJAIMEN.WriteTo(ref PIDKCNDGKEF, MPKLOFLOBGG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHCJLNODLPP);
	}
}
