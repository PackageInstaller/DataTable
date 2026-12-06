using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LBLBDBAFGHJ : IMessage<LBLBDBAFGHJ>, IMessage, IEquatable<LBLBDBAFGHJ>, IDeepCloneable<LBLBDBAFGHJ>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class MKPBKKAMJMC
	{
		public sealed class LFENKLNAJFE : IMessage<LFENKLNAJFE>, IMessage, IEquatable<LFENKLNAJFE>, IDeepCloneable<LFENKLNAJFE>, IBufferMessage
		{
			public enum MJPONLFPLGM
			{
				None = 0,
				TargetBossBrief = 5
			}

			private static readonly MessageParser<LFENKLNAJFE> MMNJJHHIGGP = new MessageParser<LFENKLNAJFE>(() => new LFENKLNAJFE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OBONOHCNEMN = 5;

			private object NEOAFFKAGNG;

			private MJPONLFPLGM KCKMMBDNHIC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LFENKLNAJFE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LBLBDBAFGHJ.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FGMKCLKNKJH LNDJOOIPIMM
			{
				get
				{
					if (KCKMMBDNHIC != MJPONLFPLGM.TargetBossBrief)
					{
						return null;
					}
					return (FGMKCLKNKJH)NEOAFFKAGNG;
				}
				set
				{
					NEOAFFKAGNG = value;
					KCKMMBDNHIC = ((value != null) ? MJPONLFPLGM.TargetBossBrief : MJPONLFPLGM.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MJPONLFPLGM GMGDNHHGALM => KCKMMBDNHIC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LFENKLNAJFE(LFENKLNAJFE FAGMGGJEEDO)
				: this()
			{
				MJPONLFPLGM mJPONLFPLGM = FAGMGGJEEDO.GMGDNHHGALM;
				if (mJPONLFPLGM == MJPONLFPLGM.TargetBossBrief)
				{
					LNDJOOIPIMM = FAGMGGJEEDO.LNDJOOIPIMM.Clone();
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LFENKLNAJFE()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LFENKLNAJFE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KCKMMBDNHIC == MJPONLFPLGM.TargetBossBrief)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(LNDJOOIPIMM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (KCKMMBDNHIC == MJPONLFPLGM.TargetBossBrief)
				{
					num ^= LNDJOOIPIMM.GetHashCode();
				}
				num ^= (int)KCKMMBDNHIC;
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(LFENKLNAJFE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				MJPONLFPLGM mJPONLFPLGM = FAGMGGJEEDO.GMGDNHHGALM;
				if (mJPONLFPLGM == MJPONLFPLGM.TargetBossBrief)
				{
					if (LNDJOOIPIMM == null)
					{
						LNDJOOIPIMM = new FGMKCLKNKJH();
					}
					LNDJOOIPIMM.MergeFrom(FAGMGGJEEDO.LNDJOOIPIMM);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LFENKLNAJFE Clone()
			{
				return new LFENKLNAJFE(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LFENKLNAJFE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(LNDJOOIPIMM, FAGMGGJEEDO.LNDJOOIPIMM))
				{
					return false;
				}
				if (GMGDNHHGALM != FAGMGGJEEDO.GMGDNHHGALM)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void AGMFHEIEBCA()
			{
				KCKMMBDNHIC = MJPONLFPLGM.None;
				NEOAFFKAGNG = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (KCKMMBDNHIC == MJPONLFPLGM.TargetBossBrief)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LNDJOOIPIMM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 42)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						continue;
					}
					FGMKCLKNKJH fGMKCLKNKJH = new FGMKCLKNKJH();
					if (KCKMMBDNHIC == MJPONLFPLGM.TargetBossBrief)
					{
						fGMKCLKNKJH.MergeFrom(LNDJOOIPIMM);
					}
					NJLELAOLJLP.ReadMessage(fGMKCLKNKJH);
					LNDJOOIPIMM = fGMKCLKNKJH;
				}
			}
		}

		public sealed class FGMKCLKNKJH : IMessage<FGMKCLKNKJH>, IMessage, IEquatable<FGMKCLKNKJH>, IDeepCloneable<FGMKCLKNKJH>, IBufferMessage
		{
			private static readonly MessageParser<FGMKCLKNKJH> MMNJJHHIGGP = new MessageParser<FGMKCLKNKJH>(() => new FGMKCLKNKJH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LAJALFJENKH = 1;

			private uint PIHDDFKBLJN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FGMKCLKNKJH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LBLBDBAFGHJ.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IILPPJKCLIO
			{
				get
				{
					return PIHDDFKBLJN;
				}
				set
				{
					PIHDDFKBLJN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FGMKCLKNKJH Clone()
			{
				return new FGMKCLKNKJH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FGMKCLKNKJH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FGMKCLKNKJH(FGMKCLKNKJH FAGMGGJEEDO)
				: this()
			{
				PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (IILPPJKCLIO != 0)
				{
					num ^= IILPPJKCLIO.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FGMKCLKNKJH()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IILPPJKCLIO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FGMKCLKNKJH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IILPPJKCLIO != 0)
					{
						IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (IILPPJKCLIO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FGMKCLKNKJH);
			}
		}
	}

	private static readonly MessageParser<LBLBDBAFGHJ> MMNJJHHIGGP = new MessageParser<LBLBDBAFGHJ>(() => new LBLBDBAFGHJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOAFOGPNOGC = 1;

	private uint CJEGDLNOLHN;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int EPGIPKKMLJM = 3;

	private MKPBKKAMJMC.LFENKLNAJFE CCINJMKJOIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LBLBDBAFGHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OJMMMKANNMK
	{
		get
		{
			return CJEGDLNOLHN;
		}
		set
		{
			CJEGDLNOLHN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKPBKKAMJMC.LFENKLNAJFE GNGCNEKOANP
	{
		get
		{
			return CCINJMKJOIK;
		}
		set
		{
			CCINJMKJOIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBLBDBAFGHJ Clone()
	{
		return new LBLBDBAFGHJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBLBDBAFGHJ);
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
				OJMMMKANNMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CCINJMKJOIK == null)
				{
					GNGCNEKOANP = new MKPBKKAMJMC.LFENKLNAJFE();
				}
				NJLELAOLJLP.ReadMessage(GNGCNEKOANP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LBLBDBAFGHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OJMMMKANNMK != FAGMGGJEEDO.OJMMMKANNMK)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!object.Equals(GNGCNEKOANP, FAGMGGJEEDO.GNGCNEKOANP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LBLBDBAFGHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OJMMMKANNMK != 0)
		{
			OJMMMKANNMK = FAGMGGJEEDO.OJMMMKANNMK;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CCINJMKJOIK != null)
		{
			if (CCINJMKJOIK == null)
			{
				GNGCNEKOANP = new MKPBKKAMJMC.LFENKLNAJFE();
			}
			GNGCNEKOANP.MergeFrom(FAGMGGJEEDO.GNGCNEKOANP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OJMMMKANNMK != 0)
		{
			num ^= OJMMMKANNMK.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CCINJMKJOIK != null)
		{
			num ^= GNGCNEKOANP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBLBDBAFGHJ()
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
	public LBLBDBAFGHJ(LBLBDBAFGHJ FAGMGGJEEDO)
		: this()
	{
		CJEGDLNOLHN = FAGMGGJEEDO.CJEGDLNOLHN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CCINJMKJOIK = ((FAGMGGJEEDO.CCINJMKJOIK != null) ? FAGMGGJEEDO.CCINJMKJOIK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OJMMMKANNMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJMMMKANNMK);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CCINJMKJOIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNGCNEKOANP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OJMMMKANNMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OJMMMKANNMK);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CCINJMKJOIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GNGCNEKOANP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
