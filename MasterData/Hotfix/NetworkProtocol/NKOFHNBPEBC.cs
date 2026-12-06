using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class NKOFHNBPEBC : IMessage<NKOFHNBPEBC>, IMessage, IEquatable<NKOFHNBPEBC>, IDeepCloneable<NKOFHNBPEBC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NKOFHNBPEBC> MMNJJHHIGGP = new MessageParser<NKOFHNBPEBC>(() => new NKOFHNBPEBC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int PGDICCPJIMO = 2;

	private uint LEEGEFDPOFE;

	public const int GANJKIFJGNL = 3;

	private uint HMDNPLIMFDN;

	public const int OGCACODIJDP = 4;

	private AGCKKPCOPKB KCMMCIAIJLP;

	public const int IEFJDFIPEJE = 5;

	private static readonly FieldCodec<AGCKKPCOPKB> CAMAIAFEJCJ = FieldCodec.ForMessage(42u, AGCKKPCOPKB.IDHIIDONIOL);

	private readonly RepeatedField<AGCKKPCOPKB> MIPHPFNMFPF = new RepeatedField<AGCKKPCOPKB>();

	public const int FGPCBNNPHIA = 6;

	private uint JHALNLGCLGJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NKOFHNBPEBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SandboxReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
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
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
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
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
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
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NKOFHNBPEBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKOFHNBPEBC(NKOFHNBPEBC FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		KCMMCIAIJLP = ((FAGMGGJEEDO.KCMMCIAIJLP != null) ? FAGMGGJEEDO.KCMMCIAIJLP.Clone() : null);
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		JHALNLGCLGJ = FAGMGGJEEDO.JHALNLGCLGJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKOFHNBPEBC Clone()
	{
		return new NKOFHNBPEBC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NKOFHNBPEBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
		{
			BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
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
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKOFHNBPEBC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NKOFHNBPEBC()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 21427u;
	}
}
