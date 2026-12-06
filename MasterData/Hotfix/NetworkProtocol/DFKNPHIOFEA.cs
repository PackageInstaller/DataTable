using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DFKNPHIOFEA : IMessage<DFKNPHIOFEA>, IMessage, IEquatable<DFKNPHIOFEA>, IDeepCloneable<DFKNPHIOFEA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DFKNPHIOFEA> MMNJJHHIGGP = new MessageParser<DFKNPHIOFEA>(() => new DFKNPHIOFEA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int COFKAKMLFGO = 1;

	private uint PBJMDGGFMAC;

	public const int OGCACODIJDP = 2;

	private BPHOHFFAMAH KCMMCIAIJLP;

	public const int IEFJDFIPEJE = 3;

	private static readonly FieldCodec<BPHOHFFAMAH> CAMAIAFEJCJ = FieldCodec.ForMessage(26u, BPHOHFFAMAH.IDHIIDONIOL);

	private readonly RepeatedField<BPHOHFFAMAH> MIPHPFNMFPF = new RepeatedField<BPHOHFFAMAH>();

	public const int FGPCBNNPHIA = 4;

	private uint JHALNLGCLGJ;

	public const int CIOKIEPMAJH = 5;

	private uint JAAHJDNCLKI;

	public const int MBKDANLEPDK = 6;

	private GJDLNEPIBDK GCMIOPOCHGH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFKNPHIOFEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(49);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPHOHFFAMAH CBCONHANHBF
	{
		get
		{
			return KCMMCIAIJLP;
		}
		set
		{
			KCMMCIAIJLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BPHOHFFAMAH> LBPOADKAFHA => MIPHPFNMFPF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPGNGBOPEAB
	{
		get
		{
			return JHALNLGCLGJ;
		}
		set
		{
			JHALNLGCLGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MGOOPEMIPCH
	{
		get
		{
			return JAAHJDNCLKI;
		}
		set
		{
			JAAHJDNCLKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJDLNEPIBDK NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21968u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DFKNPHIOFEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PPKCPCNMHNA != FAGMGGJEEDO.PPKCPCNMHNA)
		{
			return false;
		}
		if (!object.Equals(CBCONHANHBF, FAGMGGJEEDO.CBCONHANHBF))
		{
			return false;
		}
		if (!MIPHPFNMFPF.Equals(FAGMGGJEEDO.MIPHPFNMFPF))
		{
			return false;
		}
		if (KPGNGBOPEAB != FAGMGGJEEDO.KPGNGBOPEAB)
		{
			return false;
		}
		if (MGOOPEMIPCH != FAGMGGJEEDO.MGOOPEMIPCH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFKNPHIOFEA(DFKNPHIOFEA FAGMGGJEEDO)
		: this()
	{
		PBJMDGGFMAC = FAGMGGJEEDO.PBJMDGGFMAC;
		KCMMCIAIJLP = ((FAGMGGJEEDO.KCMMCIAIJLP != null) ? FAGMGGJEEDO.KCMMCIAIJLP.Clone() : null);
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		JHALNLGCLGJ = FAGMGGJEEDO.JHALNLGCLGJ;
		JAAHJDNCLKI = FAGMGGJEEDO.JAAHJDNCLKI;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				PPKCPCNMHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (KCMMCIAIJLP == null)
				{
					CBCONHANHBF = new BPHOHFFAMAH();
				}
				NJLELAOLJLP.ReadMessage(CBCONHANHBF);
				break;
			case 26u:
				MIPHPFNMFPF.AddEntriesFrom(ref NJLELAOLJLP, CAMAIAFEJCJ);
				break;
			case 32u:
				KPGNGBOPEAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MGOOPEMIPCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NLCEOGLCJCH = (GJDLNEPIBDK)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PPKCPCNMHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPKCPCNMHNA);
		}
		if (KCMMCIAIJLP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CBCONHANHBF);
		}
		MIPHPFNMFPF.WriteTo(ref PIDKCNDGKEF, CAMAIAFEJCJ);
		if (KPGNGBOPEAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KPGNGBOPEAB);
		}
		if (MGOOPEMIPCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MGOOPEMIPCH);
		}
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFKNPHIOFEA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPKCPCNMHNA != 0)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		if (KCMMCIAIJLP != null)
		{
			num ^= CBCONHANHBF.GetHashCode();
		}
		num ^= MIPHPFNMFPF.GetHashCode();
		if (KPGNGBOPEAB != 0)
		{
			num ^= KPGNGBOPEAB.GetHashCode();
		}
		if (MGOOPEMIPCH != 0)
		{
			num ^= MGOOPEMIPCH.GetHashCode();
		}
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DFKNPHIOFEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PPKCPCNMHNA != 0)
		{
			PPKCPCNMHNA = FAGMGGJEEDO.PPKCPCNMHNA;
		}
		if (FAGMGGJEEDO.KCMMCIAIJLP != null)
		{
			if (KCMMCIAIJLP == null)
			{
				CBCONHANHBF = new BPHOHFFAMAH();
			}
			CBCONHANHBF.MergeFrom(FAGMGGJEEDO.CBCONHANHBF);
		}
		MIPHPFNMFPF.Add(FAGMGGJEEDO.MIPHPFNMFPF);
		if (FAGMGGJEEDO.KPGNGBOPEAB != 0)
		{
			KPGNGBOPEAB = FAGMGGJEEDO.KPGNGBOPEAB;
		}
		if (FAGMGGJEEDO.MGOOPEMIPCH != 0)
		{
			MGOOPEMIPCH = FAGMGGJEEDO.MGOOPEMIPCH;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PPKCPCNMHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKCPCNMHNA);
		}
		if (KCMMCIAIJLP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBCONHANHBF);
		}
		num += MIPHPFNMFPF.CalculateSize(CAMAIAFEJCJ);
		if (KPGNGBOPEAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPGNGBOPEAB);
		}
		if (MGOOPEMIPCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGOOPEMIPCH);
		}
		if (NLCEOGLCJCH != GJDLNEPIBDK.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFKNPHIOFEA Clone()
	{
		return new DFKNPHIOFEA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFKNPHIOFEA()
	{
	}
}
