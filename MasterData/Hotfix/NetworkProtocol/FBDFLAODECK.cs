using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBDFLAODECK : IMessage<FBDFLAODECK>, IMessage, IEquatable<FBDFLAODECK>, IDeepCloneable<FBDFLAODECK>, IBufferMessage
{
	private static readonly MessageParser<FBDFLAODECK> MMNJJHHIGGP = new MessageParser<FBDFLAODECK>(() => new FBDFLAODECK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int EMHGEIMLNOD = 2;

	private uint IINCPHMGKLC;

	public const int MILGDNHCGIJ = 3;

	private long IIKMMKAMPLC;

	public const int DNIBJNIFPLD = 4;

	private uint KKAPLGKNOLN;

	public const int IDFNEMCONDF = 5;

	private static readonly FieldCodec<uint> MCJPMCLGFND = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> GFMOPEENBKH = new RepeatedField<uint>();

	public const int CHBHCOOGLMP = 6;

	private bool KOJOABMKBDP;

	public const int NPACOEIKLFC = 7;

	private uint DFNMEIDLJGB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FBDFLAODECK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPNMKGPNDEO
	{
		get
		{
			return IINCPHMGKLC;
		}
		set
		{
			IINCPHMGKLC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long EBNONNBFFJN
	{
		get
		{
			return IIKMMKAMPLC;
		}
		set
		{
			IIKMMKAMPLC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BHJFHKNNFHO
	{
		get
		{
			return KKAPLGKNOLN;
		}
		set
		{
			KKAPLGKNOLN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LIBNEPPPMGL => GFMOPEENBKH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool MIHOMJODFHP
	{
		get
		{
			return KOJOABMKBDP;
		}
		set
		{
			KOJOABMKBDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FJDFPOBBIID
	{
		get
		{
			return DFNMEIDLJGB;
		}
		set
		{
			DFNMEIDLJGB = value;
		}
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
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (KPNMKGPNDEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPNMKGPNDEO);
		}
		if (EBNONNBFFJN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EBNONNBFFJN);
		}
		if (BHJFHKNNFHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHJFHKNNFHO);
		}
		num += GFMOPEENBKH.CalculateSize(MCJPMCLGFND);
		if (MIHOMJODFHP)
		{
			num += 2;
		}
		if (FJDFPOBBIID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJDFPOBBIID);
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
		return Equals(FAGMGGJEEDO as FBDFLAODECK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBDFLAODECK Clone()
	{
		return new FBDFLAODECK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FBDFLAODECK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (KPNMKGPNDEO != FAGMGGJEEDO.KPNMKGPNDEO)
		{
			return false;
		}
		if (EBNONNBFFJN != FAGMGGJEEDO.EBNONNBFFJN)
		{
			return false;
		}
		if (BHJFHKNNFHO != FAGMGGJEEDO.BHJFHKNNFHO)
		{
			return false;
		}
		if (!GFMOPEENBKH.Equals(FAGMGGJEEDO.GFMOPEENBKH))
		{
			return false;
		}
		if (MIHOMJODFHP != FAGMGGJEEDO.MIHOMJODFHP)
		{
			return false;
		}
		if (FJDFPOBBIID != FAGMGGJEEDO.FJDFPOBBIID)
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
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (KPNMKGPNDEO != 0)
		{
			num ^= KPNMKGPNDEO.GetHashCode();
		}
		if (EBNONNBFFJN != 0L)
		{
			num ^= EBNONNBFFJN.GetHashCode();
		}
		if (BHJFHKNNFHO != 0)
		{
			num ^= BHJFHKNNFHO.GetHashCode();
		}
		num ^= GFMOPEENBKH.GetHashCode();
		if (MIHOMJODFHP)
		{
			num ^= MIHOMJODFHP.GetHashCode();
		}
		if (FJDFPOBBIID != 0)
		{
			num ^= FJDFPOBBIID.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (KPNMKGPNDEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KPNMKGPNDEO);
		}
		if (EBNONNBFFJN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(EBNONNBFFJN);
		}
		if (BHJFHKNNFHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BHJFHKNNFHO);
		}
		GFMOPEENBKH.WriteTo(ref PIDKCNDGKEF, MCJPMCLGFND);
		if (MIHOMJODFHP)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(MIHOMJODFHP);
		}
		if (FJDFPOBBIID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FJDFPOBBIID);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public FBDFLAODECK(FBDFLAODECK FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		IINCPHMGKLC = FAGMGGJEEDO.IINCPHMGKLC;
		IIKMMKAMPLC = FAGMGGJEEDO.IIKMMKAMPLC;
		KKAPLGKNOLN = FAGMGGJEEDO.KKAPLGKNOLN;
		GFMOPEENBKH = FAGMGGJEEDO.GFMOPEENBKH.Clone();
		KOJOABMKBDP = FAGMGGJEEDO.KOJOABMKBDP;
		DFNMEIDLJGB = FAGMGGJEEDO.DFNMEIDLJGB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBDFLAODECK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FBDFLAODECK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.KPNMKGPNDEO != 0)
			{
				KPNMKGPNDEO = FAGMGGJEEDO.KPNMKGPNDEO;
			}
			if (FAGMGGJEEDO.EBNONNBFFJN != 0L)
			{
				EBNONNBFFJN = FAGMGGJEEDO.EBNONNBFFJN;
			}
			if (FAGMGGJEEDO.BHJFHKNNFHO != 0)
			{
				BHJFHKNNFHO = FAGMGGJEEDO.BHJFHKNNFHO;
			}
			GFMOPEENBKH.Add(FAGMGGJEEDO.GFMOPEENBKH);
			if (FAGMGGJEEDO.MIHOMJODFHP)
			{
				MIHOMJODFHP = FAGMGGJEEDO.MIHOMJODFHP;
			}
			if (FAGMGGJEEDO.FJDFPOBBIID != 0)
			{
				FJDFPOBBIID = FAGMGGJEEDO.FJDFPOBBIID;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				KPNMKGPNDEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EBNONNBFFJN = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				BHJFHKNNFHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				GFMOPEENBKH.AddEntriesFrom(ref NJLELAOLJLP, MCJPMCLGFND);
				break;
			case 48u:
				MIHOMJODFHP = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				FJDFPOBBIID = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
