using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ALAJILICDIK : IMessage<ALAJILICDIK>, IMessage, IEquatable<ALAJILICDIK>, IDeepCloneable<ALAJILICDIK>, IBufferMessage
{
	private static readonly MessageParser<ALAJILICDIK> MMNJJHHIGGP = new MessageParser<ALAJILICDIK>(() => new ALAJILICDIK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DFPOHCEMPHL = 1;

	private AACKFODDAAE IKKOELLJELJ;

	public const int DEFDLEIEMFO = 2;

	private static readonly MapField<ulong, bool>.Codec MHCBGHHEIOG = new MapField<ulong, bool>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<ulong, bool> GLJLDDDNDMJ = new MapField<ulong, bool>();

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int IDDNPEIEHDO = 4;

	private uint CMKHAPCDGJO;

	public const int OHMLEDNOPFB = 5;

	private uint HECBMNNLOJA;

	public const int JOBODJOAEJP = 6;

	private uint PFPBCOIHEPC;

	public const int BAGLGKCNGLN = 7;

	private uint MECHFJGILEK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ALAJILICDIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AACKFODDAAE PPENAMBEDPK
	{
		get
		{
			return IKKOELLJELJ;
		}
		set
		{
			IKKOELLJELJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, bool> MFOOFDCCHFI => GLJLDDDNDMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JAKBEEPLLGA
	{
		get
		{
			return CMKHAPCDGJO;
		}
		set
		{
			CMKHAPCDGJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PPALCHNDHPI
	{
		get
		{
			return HECBMNNLOJA;
		}
		set
		{
			HECBMNNLOJA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OHDDPAMPMGJ
	{
		get
		{
			return PFPBCOIHEPC;
		}
		set
		{
			PFPBCOIHEPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KDOMCNMAGBK
	{
		get
		{
			return MECHFJGILEK;
		}
		set
		{
			MECHFJGILEK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALAJILICDIK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IKKOELLJELJ != null)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		num ^= MFOOFDCCHFI.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (JAKBEEPLLGA != 0)
		{
			num ^= JAKBEEPLLGA.GetHashCode();
		}
		if (PPALCHNDHPI != 0)
		{
			num ^= PPALCHNDHPI.GetHashCode();
		}
		if (OHDDPAMPMGJ != 0)
		{
			num ^= OHDDPAMPMGJ.GetHashCode();
		}
		if (KDOMCNMAGBK != 0)
		{
			num ^= KDOMCNMAGBK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ALAJILICDIK(ALAJILICDIK FAGMGGJEEDO)
		: this()
	{
		IKKOELLJELJ = ((FAGMGGJEEDO.IKKOELLJELJ != null) ? FAGMGGJEEDO.IKKOELLJELJ.Clone() : null);
		GLJLDDDNDMJ = FAGMGGJEEDO.GLJLDDDNDMJ.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		CMKHAPCDGJO = FAGMGGJEEDO.CMKHAPCDGJO;
		HECBMNNLOJA = FAGMGGJEEDO.HECBMNNLOJA;
		PFPBCOIHEPC = FAGMGGJEEDO.PFPBCOIHEPC;
		MECHFJGILEK = FAGMGGJEEDO.MECHFJGILEK;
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IKKOELLJELJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PPENAMBEDPK);
		}
		GLJLDDDNDMJ.WriteTo(ref PIDKCNDGKEF, MHCBGHHEIOG);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (JAKBEEPLLGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JAKBEEPLLGA);
		}
		if (PPALCHNDHPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PPALCHNDHPI);
		}
		if (OHDDPAMPMGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OHDDPAMPMGJ);
		}
		if (KDOMCNMAGBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KDOMCNMAGBK);
		}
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
			case 10u:
				if (IKKOELLJELJ == null)
				{
					PPENAMBEDPK = new AACKFODDAAE();
				}
				NJLELAOLJLP.ReadMessage(PPENAMBEDPK);
				break;
			case 18u:
				GLJLDDDNDMJ.AddEntriesFrom(ref NJLELAOLJLP, MHCBGHHEIOG);
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JAKBEEPLLGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PPALCHNDHPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OHDDPAMPMGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KDOMCNMAGBK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALAJILICDIK Clone()
	{
		return new ALAJILICDIK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IKKOELLJELJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PPENAMBEDPK);
		}
		num += GLJLDDDNDMJ.CalculateSize(MHCBGHHEIOG);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (JAKBEEPLLGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAKBEEPLLGA);
		}
		if (PPALCHNDHPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPALCHNDHPI);
		}
		if (OHDDPAMPMGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHDDPAMPMGJ);
		}
		if (KDOMCNMAGBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDOMCNMAGBK);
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
	public bool Equals(ALAJILICDIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PPENAMBEDPK, FAGMGGJEEDO.PPENAMBEDPK))
		{
			return false;
		}
		if (!MFOOFDCCHFI.Equals(FAGMGGJEEDO.MFOOFDCCHFI))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (JAKBEEPLLGA != FAGMGGJEEDO.JAKBEEPLLGA)
		{
			return false;
		}
		if (PPALCHNDHPI != FAGMGGJEEDO.PPALCHNDHPI)
		{
			return false;
		}
		if (OHDDPAMPMGJ != FAGMGGJEEDO.OHDDPAMPMGJ)
		{
			return false;
		}
		if (KDOMCNMAGBK != FAGMGGJEEDO.KDOMCNMAGBK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ALAJILICDIK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ALAJILICDIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IKKOELLJELJ != null)
		{
			if (IKKOELLJELJ == null)
			{
				PPENAMBEDPK = new AACKFODDAAE();
			}
			PPENAMBEDPK.MergeFrom(FAGMGGJEEDO.PPENAMBEDPK);
		}
		GLJLDDDNDMJ.Add(FAGMGGJEEDO.GLJLDDDNDMJ);
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.JAKBEEPLLGA != 0)
		{
			JAKBEEPLLGA = FAGMGGJEEDO.JAKBEEPLLGA;
		}
		if (FAGMGGJEEDO.PPALCHNDHPI != 0)
		{
			PPALCHNDHPI = FAGMGGJEEDO.PPALCHNDHPI;
		}
		if (FAGMGGJEEDO.OHDDPAMPMGJ != 0)
		{
			OHDDPAMPMGJ = FAGMGGJEEDO.OHDDPAMPMGJ;
		}
		if (FAGMGGJEEDO.KDOMCNMAGBK != 0)
		{
			KDOMCNMAGBK = FAGMGGJEEDO.KDOMCNMAGBK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
