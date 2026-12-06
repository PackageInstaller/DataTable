using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoObject;

public sealed class JPEOIEGJDKG : IMessage<JPEOIEGJDKG>, IMessage, IEquatable<JPEOIEGJDKG>, IDeepCloneable<JPEOIEGJDKG>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class BEJPFKKHNAL
	{
		public enum MKBJBAKHEHL
		{
			[OriginalName("Prepared")]
			Prepared,
			[OriginalName("Running")]
			Running,
			[OriginalName("Exit")]
			Exit
		}

		public sealed class PDICABIACHC : IMessage<PDICABIACHC>, IMessage, IEquatable<PDICABIACHC>, IDeepCloneable<PDICABIACHC>, IBufferMessage
		{
			private static readonly MessageParser<PDICABIACHC> MMNJJHHIGGP = new MessageParser<PDICABIACHC>(() => new PDICABIACHC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DOBONPOHPKE = 1;

			private Timestamp OLGEKMIJDJJ;

			public const int EFJJNJPJHCO = 2;

			private Timestamp PDEGAKHLFJK;

			public const int PMAAPNJJNGE = 3;

			private Timestamp OBDNOOOCDFE;

			public const int AGNEJFBGMNM = 4;

			private uint GOLHNJKLLFO;

			public const int EECIALGOKOC = 5;

			private uint EHEBAEJNODK;

			public const int PABJFONJNHO = 6;

			private uint BMOIEKDBJOE;

			public const int EIEDAKCLMMO = 7;

			private uint PGEABDAOPNL;

			public const int OBPMCCKLKJL = 8;

			private uint DOLPHBGJPAD;

			public const int FPBLKKMCFLP = 9;

			private uint COPBNHKDGFB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<PDICABIACHC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JPEOIEGJDKG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Timestamp OLFFCCHBKAN
			{
				get
				{
					return OLGEKMIJDJJ;
				}
				set
				{
					OLGEKMIJDJJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Timestamp CJPHGLAOCEM
			{
				get
				{
					return PDEGAKHLFJK;
				}
				set
				{
					PDEGAKHLFJK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Timestamp JOGLHHDALBE
			{
				get
				{
					return OBDNOOOCDFE;
				}
				set
				{
					OBDNOOOCDFE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OJAMJHDEFBP
			{
				get
				{
					return GOLHNJKLLFO;
				}
				set
				{
					GOLHNJKLLFO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HGDHIJIIABJ
			{
				get
				{
					return EHEBAEJNODK;
				}
				set
				{
					EHEBAEJNODK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JOFCKBLIILM
			{
				get
				{
					return BMOIEKDBJOE;
				}
				set
				{
					BMOIEKDBJOE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LDPAJIIKICI
			{
				get
				{
					return PGEABDAOPNL;
				}
				set
				{
					PGEABDAOPNL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FMHLCKHAIOG
			{
				get
				{
					return DOLPHBGJPAD;
				}
				set
				{
					DOLPHBGJPAD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OBDEOKONJLF
			{
				get
				{
					return COPBNHKDGFB;
				}
				set
				{
					COPBNHKDGFB = value;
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
					case 10u:
						if (OLGEKMIJDJJ == null)
						{
							OLFFCCHBKAN = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(OLFFCCHBKAN);
						break;
					case 18u:
						if (PDEGAKHLFJK == null)
						{
							CJPHGLAOCEM = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(CJPHGLAOCEM);
						break;
					case 26u:
						if (OBDNOOOCDFE == null)
						{
							JOGLHHDALBE = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(JOGLHHDALBE);
						break;
					case 32u:
						OJAMJHDEFBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						HGDHIJIIABJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						JOFCKBLIILM = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						LDPAJIIKICI = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						FMHLCKHAIOG = NJLELAOLJLP.ReadUInt32();
						break;
					case 72u:
						OBDEOKONJLF = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PDICABIACHC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.OLGEKMIJDJJ != null)
				{
					if (OLGEKMIJDJJ == null)
					{
						OLFFCCHBKAN = new Timestamp();
					}
					OLFFCCHBKAN.MergeFrom(FAGMGGJEEDO.OLFFCCHBKAN);
				}
				if (FAGMGGJEEDO.PDEGAKHLFJK != null)
				{
					if (PDEGAKHLFJK == null)
					{
						CJPHGLAOCEM = new Timestamp();
					}
					CJPHGLAOCEM.MergeFrom(FAGMGGJEEDO.CJPHGLAOCEM);
				}
				if (FAGMGGJEEDO.OBDNOOOCDFE != null)
				{
					if (OBDNOOOCDFE == null)
					{
						JOGLHHDALBE = new Timestamp();
					}
					JOGLHHDALBE.MergeFrom(FAGMGGJEEDO.JOGLHHDALBE);
				}
				if (FAGMGGJEEDO.OJAMJHDEFBP != 0)
				{
					OJAMJHDEFBP = FAGMGGJEEDO.OJAMJHDEFBP;
				}
				if (FAGMGGJEEDO.HGDHIJIIABJ != 0)
				{
					HGDHIJIIABJ = FAGMGGJEEDO.HGDHIJIIABJ;
				}
				if (FAGMGGJEEDO.JOFCKBLIILM != 0)
				{
					JOFCKBLIILM = FAGMGGJEEDO.JOFCKBLIILM;
				}
				if (FAGMGGJEEDO.LDPAJIIKICI != 0)
				{
					LDPAJIIKICI = FAGMGGJEEDO.LDPAJIIKICI;
				}
				if (FAGMGGJEEDO.FMHLCKHAIOG != 0)
				{
					FMHLCKHAIOG = FAGMGGJEEDO.FMHLCKHAIOG;
				}
				if (FAGMGGJEEDO.OBDEOKONJLF != 0)
				{
					OBDEOKONJLF = FAGMGGJEEDO.OBDEOKONJLF;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PDICABIACHC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(OLFFCCHBKAN, FAGMGGJEEDO.OLFFCCHBKAN))
				{
					return false;
				}
				if (!object.Equals(CJPHGLAOCEM, FAGMGGJEEDO.CJPHGLAOCEM))
				{
					return false;
				}
				if (!object.Equals(JOGLHHDALBE, FAGMGGJEEDO.JOGLHHDALBE))
				{
					return false;
				}
				if (OJAMJHDEFBP != FAGMGGJEEDO.OJAMJHDEFBP)
				{
					return false;
				}
				if (HGDHIJIIABJ != FAGMGGJEEDO.HGDHIJIIABJ)
				{
					return false;
				}
				if (JOFCKBLIILM != FAGMGGJEEDO.JOFCKBLIILM)
				{
					return false;
				}
				if (LDPAJIIKICI != FAGMGGJEEDO.LDPAJIIKICI)
				{
					return false;
				}
				if (FMHLCKHAIOG != FAGMGGJEEDO.FMHLCKHAIOG)
				{
					return false;
				}
				if (OBDEOKONJLF != FAGMGGJEEDO.OBDEOKONJLF)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OLGEKMIJDJJ != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(OLFFCCHBKAN);
				}
				if (PDEGAKHLFJK != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(CJPHGLAOCEM);
				}
				if (OBDNOOOCDFE != null)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(JOGLHHDALBE);
				}
				if (OJAMJHDEFBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(OJAMJHDEFBP);
				}
				if (HGDHIJIIABJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(HGDHIJIIABJ);
				}
				if (JOFCKBLIILM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(JOFCKBLIILM);
				}
				if (LDPAJIIKICI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(LDPAJIIKICI);
				}
				if (FMHLCKHAIOG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteUInt32(FMHLCKHAIOG);
				}
				if (OBDEOKONJLF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteUInt32(OBDEOKONJLF);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (OLGEKMIJDJJ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(OLFFCCHBKAN);
				}
				if (PDEGAKHLFJK != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CJPHGLAOCEM);
				}
				if (OBDNOOOCDFE != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JOGLHHDALBE);
				}
				if (OJAMJHDEFBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OJAMJHDEFBP);
				}
				if (HGDHIJIIABJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HGDHIJIIABJ);
				}
				if (JOFCKBLIILM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JOFCKBLIILM);
				}
				if (LDPAJIIKICI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LDPAJIIKICI);
				}
				if (FMHLCKHAIOG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FMHLCKHAIOG);
				}
				if (OBDEOKONJLF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OBDEOKONJLF);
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
				return Equals(FAGMGGJEEDO as PDICABIACHC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PDICABIACHC(PDICABIACHC FAGMGGJEEDO)
				: this()
			{
				OLGEKMIJDJJ = ((FAGMGGJEEDO.OLGEKMIJDJJ != null) ? FAGMGGJEEDO.OLGEKMIJDJJ.Clone() : null);
				PDEGAKHLFJK = ((FAGMGGJEEDO.PDEGAKHLFJK != null) ? FAGMGGJEEDO.PDEGAKHLFJK.Clone() : null);
				OBDNOOOCDFE = ((FAGMGGJEEDO.OBDNOOOCDFE != null) ? FAGMGGJEEDO.OBDNOOOCDFE.Clone() : null);
				GOLHNJKLLFO = FAGMGGJEEDO.GOLHNJKLLFO;
				EHEBAEJNODK = FAGMGGJEEDO.EHEBAEJNODK;
				BMOIEKDBJOE = FAGMGGJEEDO.BMOIEKDBJOE;
				PGEABDAOPNL = FAGMGGJEEDO.PGEABDAOPNL;
				DOLPHBGJPAD = FAGMGGJEEDO.DOLPHBGJPAD;
				COPBNHKDGFB = FAGMGGJEEDO.COPBNHKDGFB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PDICABIACHC()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (OLGEKMIJDJJ != null)
				{
					num ^= OLFFCCHBKAN.GetHashCode();
				}
				if (PDEGAKHLFJK != null)
				{
					num ^= CJPHGLAOCEM.GetHashCode();
				}
				if (OBDNOOOCDFE != null)
				{
					num ^= JOGLHHDALBE.GetHashCode();
				}
				if (OJAMJHDEFBP != 0)
				{
					num ^= OJAMJHDEFBP.GetHashCode();
				}
				if (HGDHIJIIABJ != 0)
				{
					num ^= HGDHIJIIABJ.GetHashCode();
				}
				if (JOFCKBLIILM != 0)
				{
					num ^= JOFCKBLIILM.GetHashCode();
				}
				if (LDPAJIIKICI != 0)
				{
					num ^= LDPAJIIKICI.GetHashCode();
				}
				if (FMHLCKHAIOG != 0)
				{
					num ^= FMHLCKHAIOG.GetHashCode();
				}
				if (OBDEOKONJLF != 0)
				{
					num ^= OBDEOKONJLF.GetHashCode();
				}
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PDICABIACHC Clone()
			{
				return new PDICABIACHC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<JPEOIEGJDKG> MMNJJHHIGGP = new MessageParser<JPEOIEGJDKG>(() => new JPEOIEGJDKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int GKFNBJHDPND = 4;

	private static readonly MapField<ulong, ulong>.Codec JACHNEFJKFG = new MapField<ulong, ulong>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt64(16u, 0uL), 34u);

	private readonly MapField<ulong, ulong> HEMOLFIGICN = new MapField<ulong, ulong>();

	public const int PNOFBLHLOIM = 5;

	private BEJPFKKHNAL.MKBJBAKHEHL ENGLNJNNAOJ;

	public const int GLCLPBLMHKP = 6;

	private bool GDNPGEOHJCA;

	public const int LOPHDPGKELC = 10;

	private BEJPFKKHNAL.PDICABIACHC NEOAFFKAGNG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JPEOIEGJDKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, ulong> FBEGMPLKAAB => HEMOLFIGICN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BEJPFKKHNAL.MKBJBAKHEHL OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BFCMIMFEEPG
	{
		get
		{
			return GDNPGEOHJCA;
		}
		set
		{
			GDNPGEOHJCA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEJPFKKHNAL.PDICABIACHC GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		HEMOLFIGICN.WriteTo(ref PIDKCNDGKEF, JACHNEFJKFG);
		if (OFCHBADIANN != BEJPFKKHNAL.MKBJBAKHEHL.Prepared)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (BFCMIMFEEPG)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(BFCMIMFEEPG);
		}
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JPEOIEGJDKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!FBEGMPLKAAB.Equals(FAGMGGJEEDO.FBEGMPLKAAB))
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (BFCMIMFEEPG != FAGMGGJEEDO.BFCMIMFEEPG)
		{
			return false;
		}
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				HEMOLFIGICN.AddEntriesFrom(ref NJLELAOLJLP, JACHNEFJKFG);
				break;
			case 40u:
				OFCHBADIANN = (BEJPFKKHNAL.MKBJBAKHEHL)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				BFCMIMFEEPG = NJLELAOLJLP.ReadBool();
				break;
			case 82u:
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new BEJPFKKHNAL.PDICABIACHC();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			}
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
	public JPEOIEGJDKG Clone()
	{
		return new JPEOIEGJDKG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= FBEGMPLKAAB.GetHashCode();
		if (OFCHBADIANN != BEJPFKKHNAL.MKBJBAKHEHL.Prepared)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (BFCMIMFEEPG)
		{
			num ^= BFCMIMFEEPG.GetHashCode();
		}
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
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
		return Equals(FAGMGGJEEDO as JPEOIEGJDKG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPEOIEGJDKG(JPEOIEGJDKG FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		HEMOLFIGICN = FAGMGGJEEDO.HEMOLFIGICN.Clone();
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		GDNPGEOHJCA = FAGMGGJEEDO.GDNPGEOHJCA;
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPEOIEGJDKG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JPEOIEGJDKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		HEMOLFIGICN.Add(FAGMGGJEEDO.HEMOLFIGICN);
		if (FAGMGGJEEDO.OFCHBADIANN != BEJPFKKHNAL.MKBJBAKHEHL.Prepared)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		if (FAGMGGJEEDO.BFCMIMFEEPG)
		{
			BFCMIMFEEPG = FAGMGGJEEDO.BFCMIMFEEPG;
		}
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new BEJPFKKHNAL.PDICABIACHC();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += HEMOLFIGICN.CalculateSize(JACHNEFJKFG);
		if (OFCHBADIANN != BEJPFKKHNAL.MKBJBAKHEHL.Prepared)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (BFCMIMFEEPG)
		{
			num += 2;
		}
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
