using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class FCHILGKKKHP : IMessage<FCHILGKKKHP>, IMessage, IEquatable<FCHILGKKKHP>, IDeepCloneable<FCHILGKKKHP>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class AHLOPALHHME
	{
		public sealed class NEEAGIBONLG : IMessage<NEEAGIBONLG>, IMessage, IEquatable<NEEAGIBONLG>, IDeepCloneable<NEEAGIBONLG>, IBufferMessage
		{
			private static readonly MessageParser<NEEAGIBONLG> MMNJJHHIGGP = new MessageParser<NEEAGIBONLG>(() => new NEEAGIBONLG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LFMJNEKMGDI = 1;

			private static readonly FieldCodec<uint> DNEFMOPDOCB = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> KBHAPIKHGKH = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NEEAGIBONLG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FCHILGKKKHP.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> OPLIDCCNAGN => KBHAPIKHGKH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= KBHAPIKHGKH.GetHashCode();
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
			public int CalculateSize()
			{
				int num = 0;
				num += KBHAPIKHGKH.CalculateSize(DNEFMOPDOCB);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NEEAGIBONLG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KBHAPIKHGKH.Add(FAGMGGJEEDO.KBHAPIKHGKH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NEEAGIBONLG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				KBHAPIKHGKH.WriteTo(ref PIDKCNDGKEF, DNEFMOPDOCB);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NEEAGIBONLG Clone()
			{
				return new NEEAGIBONLG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NEEAGIBONLG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!KBHAPIKHGKH.Equals(FAGMGGJEEDO.KBHAPIKHGKH))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEEAGIBONLG()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						KBHAPIKHGKH.AddEntriesFrom(ref NJLELAOLJLP, DNEFMOPDOCB);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NEEAGIBONLG(NEEAGIBONLG FAGMGGJEEDO)
				: this()
			{
				KBHAPIKHGKH = FAGMGGJEEDO.KBHAPIKHGKH.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<FCHILGKKKHP> MMNJJHHIGGP = new MessageParser<FCHILGKKKHP>(() => new FCHILGKKKHP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ILAOPHKIGHF = 1;

	private uint BNIKBKNGJNJ;

	public const int DPBADMPNNDN = 2;

	private static readonly MapField<uint, uint>.Codec HMMJGFNCNFO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> DMHNLIGDCOL = new MapField<uint, uint>();

	public const int JNDEMNDCNBM = 3;

	private static readonly FieldCodec<uint> CJIJGFCJMGI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GKOKCEHAFDO = new RepeatedField<uint>();

	public const int ALBLOAKGMAJ = 4;

	private static readonly FieldCodec<uint> JJDCLAHIEFI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GDLAINEBOOM = new RepeatedField<uint>();

	public const int JFLDBILHIJC = 5;

	private static readonly FieldCodec<uint> BJFCGCBLEPM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> HOGKLDIBEMB = new RepeatedField<uint>();

	public const int MJLCDAEADMD = 6;

	private uint OKKGMDFAENL;

	public const int DOFLAIIDNPH = 7;

	private uint EMHDJOAKACI;

	public const int PIKLLNBFDKC = 8;

	private static readonly MapField<uint, AHLOPALHHME.NEEAGIBONLG>.Codec GPIBCBJJAFO = new MapField<uint, AHLOPALHHME.NEEAGIBONLG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AHLOPALHHME.NEEAGIBONLG.IDHIIDONIOL), 66u);

	private readonly MapField<uint, AHLOPALHHME.NEEAGIBONLG> LGHBBHEDJDI = new MapField<uint, AHLOPALHHME.NEEAGIBONLG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FCHILGKKKHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMKJECNDEND
	{
		get
		{
			return BNIKBKNGJNJ;
		}
		set
		{
			BNIKBKNGJNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GPENOCLDAFF => DMHNLIGDCOL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public RepeatedField<uint> DPAOOMGBNGD => GKOKCEHAFDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AHECBGOILFI => GDLAINEBOOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NDHDOOMPOGJ => HOGKLDIBEMB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OPLJIBBDCDE
	{
		get
		{
			return OKKGMDFAENL;
		}
		set
		{
			OKKGMDFAENL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MFBBLNDDNGC
	{
		get
		{
			return EMHDJOAKACI;
		}
		set
		{
			EMHDJOAKACI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, AHLOPALHHME.NEEAGIBONLG> GKEJEBKHJFN => LGHBBHEDJDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCHILGKKKHP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMKJECNDEND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PMKJECNDEND);
		}
		DMHNLIGDCOL.WriteTo(ref PIDKCNDGKEF, HMMJGFNCNFO);
		GKOKCEHAFDO.WriteTo(ref PIDKCNDGKEF, CJIJGFCJMGI);
		GDLAINEBOOM.WriteTo(ref PIDKCNDGKEF, JJDCLAHIEFI);
		HOGKLDIBEMB.WriteTo(ref PIDKCNDGKEF, BJFCGCBLEPM);
		if (OPLJIBBDCDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MFBBLNDDNGC);
		}
		LGHBBHEDJDI.WriteTo(ref PIDKCNDGKEF, GPIBCBJJAFO);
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
				PMKJECNDEND = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				DMHNLIGDCOL.AddEntriesFrom(ref NJLELAOLJLP, HMMJGFNCNFO);
				break;
			case 24u:
			case 26u:
				GKOKCEHAFDO.AddEntriesFrom(ref NJLELAOLJLP, CJIJGFCJMGI);
				break;
			case 32u:
			case 34u:
				GDLAINEBOOM.AddEntriesFrom(ref NJLELAOLJLP, JJDCLAHIEFI);
				break;
			case 40u:
			case 42u:
				HOGKLDIBEMB.AddEntriesFrom(ref NJLELAOLJLP, BJFCGCBLEPM);
				break;
			case 48u:
				OPLJIBBDCDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MFBBLNDDNGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				LGHBBHEDJDI.AddEntriesFrom(ref NJLELAOLJLP, GPIBCBJJAFO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FCHILGKKKHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PMKJECNDEND != 0)
			{
				PMKJECNDEND = FAGMGGJEEDO.PMKJECNDEND;
			}
			DMHNLIGDCOL.Add(FAGMGGJEEDO.DMHNLIGDCOL);
			GKOKCEHAFDO.Add(FAGMGGJEEDO.GKOKCEHAFDO);
			GDLAINEBOOM.Add(FAGMGGJEEDO.GDLAINEBOOM);
			HOGKLDIBEMB.Add(FAGMGGJEEDO.HOGKLDIBEMB);
			if (FAGMGGJEEDO.OPLJIBBDCDE != 0)
			{
				OPLJIBBDCDE = FAGMGGJEEDO.OPLJIBBDCDE;
			}
			if (FAGMGGJEEDO.MFBBLNDDNGC != 0)
			{
				MFBBLNDDNGC = FAGMGGJEEDO.MFBBLNDDNGC;
			}
			LGHBBHEDJDI.Add(FAGMGGJEEDO.LGHBBHEDJDI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FCHILGKKKHP(FCHILGKKKHP FAGMGGJEEDO)
		: this()
	{
		BNIKBKNGJNJ = FAGMGGJEEDO.BNIKBKNGJNJ;
		DMHNLIGDCOL = FAGMGGJEEDO.DMHNLIGDCOL.Clone();
		GKOKCEHAFDO = FAGMGGJEEDO.GKOKCEHAFDO.Clone();
		GDLAINEBOOM = FAGMGGJEEDO.GDLAINEBOOM.Clone();
		HOGKLDIBEMB = FAGMGGJEEDO.HOGKLDIBEMB.Clone();
		OKKGMDFAENL = FAGMGGJEEDO.OKKGMDFAENL;
		EMHDJOAKACI = FAGMGGJEEDO.EMHDJOAKACI;
		LGHBBHEDJDI = FAGMGGJEEDO.LGHBBHEDJDI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCHILGKKKHP Clone()
	{
		return new FCHILGKKKHP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMKJECNDEND != 0)
		{
			num ^= PMKJECNDEND.GetHashCode();
		}
		num ^= GPENOCLDAFF.GetHashCode();
		num ^= GKOKCEHAFDO.GetHashCode();
		num ^= GDLAINEBOOM.GetHashCode();
		num ^= HOGKLDIBEMB.GetHashCode();
		if (OPLJIBBDCDE != 0)
		{
			num ^= OPLJIBBDCDE.GetHashCode();
		}
		if (MFBBLNDDNGC != 0)
		{
			num ^= MFBBLNDDNGC.GetHashCode();
		}
		num ^= GKEJEBKHJFN.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		if (PMKJECNDEND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKJECNDEND);
		}
		num += DMHNLIGDCOL.CalculateSize(HMMJGFNCNFO);
		num += GKOKCEHAFDO.CalculateSize(CJIJGFCJMGI);
		num += GDLAINEBOOM.CalculateSize(JJDCLAHIEFI);
		num += HOGKLDIBEMB.CalculateSize(BJFCGCBLEPM);
		if (OPLJIBBDCDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPLJIBBDCDE);
		}
		if (MFBBLNDDNGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBBLNDDNGC);
		}
		num += LGHBBHEDJDI.CalculateSize(GPIBCBJJAFO);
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
		return Equals(FAGMGGJEEDO as FCHILGKKKHP);
	}

	public uint KGGCAEPMFHB()
	{
		return 29400u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FCHILGKKKHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMKJECNDEND != FAGMGGJEEDO.PMKJECNDEND)
		{
			return false;
		}
		if (!GPENOCLDAFF.Equals(FAGMGGJEEDO.GPENOCLDAFF))
		{
			return false;
		}
		if (!GKOKCEHAFDO.Equals(FAGMGGJEEDO.GKOKCEHAFDO))
		{
			return false;
		}
		if (!GDLAINEBOOM.Equals(FAGMGGJEEDO.GDLAINEBOOM))
		{
			return false;
		}
		if (!HOGKLDIBEMB.Equals(FAGMGGJEEDO.HOGKLDIBEMB))
		{
			return false;
		}
		if (OPLJIBBDCDE != FAGMGGJEEDO.OPLJIBBDCDE)
		{
			return false;
		}
		if (MFBBLNDDNGC != FAGMGGJEEDO.MFBBLNDDNGC)
		{
			return false;
		}
		if (!GKEJEBKHJFN.Equals(FAGMGGJEEDO.GKEJEBKHJFN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
