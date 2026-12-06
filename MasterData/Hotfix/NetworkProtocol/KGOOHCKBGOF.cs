using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KGOOHCKBGOF : IMessage<KGOOHCKBGOF>, IMessage, IEquatable<KGOOHCKBGOF>, IDeepCloneable<KGOOHCKBGOF>, IBufferMessage, DJNHOCIIBMF
{
	public enum MPFCKFBEOBG
	{
		None,
		Items
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class LLMOOIHBFAH
	{
		public sealed class FCKICODPBCI : IMessage<FCKICODPBCI>, IMessage, IEquatable<FCKICODPBCI>, IDeepCloneable<FCKICODPBCI>, IBufferMessage
		{
			private static readonly MessageParser<FCKICODPBCI> MMNJJHHIGGP = new MessageParser<FCKICODPBCI>(() => new FCKICODPBCI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MGAHJJFAACL = 3;

			private static readonly MapField<uint, int>.Codec PEACOKGJPPJ = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 26u);

			private readonly MapField<uint, int> IMBJECEMFPI = new MapField<uint, int>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FCKICODPBCI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KGOOHCKBGOF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, int> GPKNPHMNDLE => IMBJECEMFPI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FCKICODPBCI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FCKICODPBCI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!GPKNPHMNDLE.Equals(FAGMGGJEEDO.GPKNPHMNDLE))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += IMBJECEMFPI.CalculateSize(PEACOKGJPPJ);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 26)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, PEACOKGJPPJ);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FCKICODPBCI()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= GPKNPHMNDLE.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FCKICODPBCI Clone()
			{
				return new FCKICODPBCI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FCKICODPBCI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
			public FCKICODPBCI(FCKICODPBCI FAGMGGJEEDO)
				: this()
			{
				IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, PEACOKGJPPJ);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<KGOOHCKBGOF> MMNJJHHIGGP = new MessageParser<KGOOHCKBGOF>(() => new KGOOHCKBGOF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGNPGPHKLIE = 1;

	private object CKPCIEKGHCE;

	private MPFCKFBEOBG FEABDFPJIAC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KGOOHCKBGOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GmReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LLMOOIHBFAH.FCKICODPBCI OLDCFFCHHMK
	{
		get
		{
			if (FEABDFPJIAC != MPFCKFBEOBG.Items)
			{
				return null;
			}
			return (LLMOOIHBFAH.FCKICODPBCI)CKPCIEKGHCE;
		}
		set
		{
			CKPCIEKGHCE = value;
			FEABDFPJIAC = ((value != null) ? MPFCKFBEOBG.Items : MPFCKFBEOBG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPFCKFBEOBG LBJKOIOJLIC => FEABDFPJIAC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10056u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KGOOHCKBGOF()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KGOOHCKBGOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(OLDCFFCHHMK, FAGMGGJEEDO.OLDCFFCHHMK))
		{
			return false;
		}
		if (LBJKOIOJLIC != FAGMGGJEEDO.LBJKOIOJLIC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				continue;
			}
			LLMOOIHBFAH.FCKICODPBCI fCKICODPBCI = new LLMOOIHBFAH.FCKICODPBCI();
			if (FEABDFPJIAC == MPFCKFBEOBG.Items)
			{
				fCKICODPBCI.MergeFrom(OLDCFFCHHMK);
			}
			NJLELAOLJLP.ReadMessage(fCKICODPBCI);
			OLDCFFCHHMK = fCKICODPBCI;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KGOOHCKBGOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		MPFCKFBEOBG mPFCKFBEOBG = FAGMGGJEEDO.LBJKOIOJLIC;
		if (mPFCKFBEOBG == MPFCKFBEOBG.Items)
		{
			if (OLDCFFCHHMK == null)
			{
				OLDCFFCHHMK = new LLMOOIHBFAH.FCKICODPBCI();
			}
			OLDCFFCHHMK.MergeFrom(FAGMGGJEEDO.OLDCFFCHHMK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FEABDFPJIAC == MPFCKFBEOBG.Items)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OLDCFFCHHMK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGOOHCKBGOF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void LNELKOIFOHA()
	{
		FEABDFPJIAC = MPFCKFBEOBG.None;
		CKPCIEKGHCE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KGOOHCKBGOF Clone()
	{
		return new KGOOHCKBGOF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FEABDFPJIAC == MPFCKFBEOBG.Items)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(OLDCFFCHHMK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KGOOHCKBGOF(KGOOHCKBGOF FAGMGGJEEDO)
		: this()
	{
		MPFCKFBEOBG mPFCKFBEOBG = FAGMGGJEEDO.LBJKOIOJLIC;
		if (mPFCKFBEOBG == MPFCKFBEOBG.Items)
		{
			OLDCFFCHHMK = FAGMGGJEEDO.OLDCFFCHHMK.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FEABDFPJIAC == MPFCKFBEOBG.Items)
		{
			num ^= OLDCFFCHHMK.GetHashCode();
		}
		num ^= (int)FEABDFPJIAC;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
