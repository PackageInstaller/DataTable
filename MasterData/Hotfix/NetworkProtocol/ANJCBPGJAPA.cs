using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ANJCBPGJAPA : IMessage<ANJCBPGJAPA>, IMessage, IEquatable<ANJCBPGJAPA>, IDeepCloneable<ANJCBPGJAPA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ANJCBPGJAPA> MMNJJHHIGGP = new MessageParser<ANJCBPGJAPA>(() => new ANJCBPGJAPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int FMIPIAKOMCA = 3;

	private uint OOBKPKAPKBJ;

	public const int OGCACODIJDP = 4;

	private AGCKKPCOPKB KCMMCIAIJLP;

	public const int IEFJDFIPEJE = 5;

	private static readonly FieldCodec<AGCKKPCOPKB> CAMAIAFEJCJ = FieldCodec.ForMessage(42u, AGCKKPCOPKB.IDHIIDONIOL);

	private readonly RepeatedField<AGCKKPCOPKB> MIPHPFNMFPF = new RepeatedField<AGCKKPCOPKB>();

	public const int FGPCBNNPHIA = 6;

	private uint JHALNLGCLGJ;

	public const int GKJFHEMLJOI = 7;

	private uint IAIBKIHKDID;

	public const int NKNMHLACOHC = 8;

	private uint AACEGJBIMID;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ANJCBPGJAPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(127);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JHAPEDOJHAM
	{
		get
		{
			return OOBKPKAPKBJ;
		}
		set
		{
			OOBKPKAPKBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGCKKPCOPKB CBCONHANHBF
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<AGCKKPCOPKB> LBPOADKAFHA => MIPHPFNMFPF;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BADNHLIGBMF
	{
		get
		{
			return IAIBKIHKDID;
		}
		set
		{
			IAIBKIHKDID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JNMBCMFDCOD
	{
		get
		{
			return AACEGJBIMID;
		}
		set
		{
			AACEGJBIMID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (JHAPEDOJHAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JHAPEDOJHAM);
		}
		if (KCMMCIAIJLP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CBCONHANHBF);
		}
		MIPHPFNMFPF.WriteTo(ref PIDKCNDGKEF, CAMAIAFEJCJ);
		if (KPGNGBOPEAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KPGNGBOPEAB);
		}
		if (BADNHLIGBMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BADNHLIGBMF);
		}
		if (JNMBCMFDCOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JNMBCMFDCOD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ANJCBPGJAPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (JHAPEDOJHAM != FAGMGGJEEDO.JHAPEDOJHAM)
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
		if (BADNHLIGBMF != FAGMGGJEEDO.BADNHLIGBMF)
		{
			return false;
		}
		if (JNMBCMFDCOD != FAGMGGJEEDO.JNMBCMFDCOD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ANJCBPGJAPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
		{
			LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.JHAPEDOJHAM != 0)
		{
			JHAPEDOJHAM = FAGMGGJEEDO.JHAPEDOJHAM;
		}
		if (FAGMGGJEEDO.KCMMCIAIJLP != null)
		{
			if (KCMMCIAIJLP == null)
			{
				CBCONHANHBF = new AGCKKPCOPKB();
			}
			CBCONHANHBF.MergeFrom(FAGMGGJEEDO.CBCONHANHBF);
		}
		MIPHPFNMFPF.Add(FAGMGGJEEDO.MIPHPFNMFPF);
		if (FAGMGGJEEDO.KPGNGBOPEAB != 0)
		{
			KPGNGBOPEAB = FAGMGGJEEDO.KPGNGBOPEAB;
		}
		if (FAGMGGJEEDO.BADNHLIGBMF != 0)
		{
			BADNHLIGBMF = FAGMGGJEEDO.BADNHLIGBMF;
		}
		if (FAGMGGJEEDO.JNMBCMFDCOD != 0)
		{
			JNMBCMFDCOD = FAGMGGJEEDO.JNMBCMFDCOD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANJCBPGJAPA(ANJCBPGJAPA FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		OOBKPKAPKBJ = FAGMGGJEEDO.OOBKPKAPKBJ;
		KCMMCIAIJLP = ((FAGMGGJEEDO.KCMMCIAIJLP != null) ? FAGMGGJEEDO.KCMMCIAIJLP.Clone() : null);
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		JHALNLGCLGJ = FAGMGGJEEDO.JHALNLGCLGJ;
		IAIBKIHKDID = FAGMGGJEEDO.IAIBKIHKDID;
		AACEGJBIMID = FAGMGGJEEDO.AACEGJBIMID;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 12599u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JHAPEDOJHAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (KCMMCIAIJLP == null)
				{
					CBCONHANHBF = new AGCKKPCOPKB();
				}
				NJLELAOLJLP.ReadMessage(CBCONHANHBF);
				break;
			case 42u:
				MIPHPFNMFPF.AddEntriesFrom(ref NJLELAOLJLP, CAMAIAFEJCJ);
				break;
			case 48u:
				KPGNGBOPEAB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BADNHLIGBMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JNMBCMFDCOD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANJCBPGJAPA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (JHAPEDOJHAM != 0)
		{
			num ^= JHAPEDOJHAM.GetHashCode();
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
		if (BADNHLIGBMF != 0)
		{
			num ^= BADNHLIGBMF.GetHashCode();
		}
		if (JNMBCMFDCOD != 0)
		{
			num ^= JNMBCMFDCOD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (JHAPEDOJHAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHAPEDOJHAM);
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
		if (BADNHLIGBMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BADNHLIGBMF);
		}
		if (JNMBCMFDCOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNMBCMFDCOD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANJCBPGJAPA Clone()
	{
		return new ANJCBPGJAPA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANJCBPGJAPA);
	}
}
