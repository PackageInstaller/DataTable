using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DCPFHLFMHNH : IMessage<DCPFHLFMHNH>, IMessage, IEquatable<DCPFHLFMHNH>, IDeepCloneable<DCPFHLFMHNH>, IBufferMessage
{
	private static readonly MessageParser<DCPFHLFMHNH> MMNJJHHIGGP = new MessageParser<DCPFHLFMHNH>(() => new DCPFHLFMHNH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int FLEDJNPFMOG = 2;

	private uint FCIODIIEKGJ;

	public const int NBMPHHFOHIN = 3;

	private uint ALMHLGMODGI;

	public const int KLAOKACMMFK = 4;

	private long FCOFHIKBPGD;

	public const int IJLMKOPLJEG = 5;

	private uint FLKOADDAECH;

	public const int NNJKPJKPNOC = 6;

	private static readonly FieldCodec<FADGOELMKNG> FGILFNKNHIP = FieldCodec.ForMessage(50u, FADGOELMKNG.IDHIIDONIOL);

	private readonly RepeatedField<FADGOELMKNG> EIDJDBKMGAN = new RepeatedField<FADGOELMKNG>();

	public const int IDNLAFJOFNE = 7;

	private static readonly FieldCodec<uint> IFNHKDJMEAJ = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> KEMDLFAEMDO = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DCPFHLFMHNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PENDNGNNJIG
	{
		get
		{
			return FCIODIIEKGJ;
		}
		set
		{
			FCIODIIEKGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJPFEANHMPM
	{
		get
		{
			return ALMHLGMODGI;
		}
		set
		{
			ALMHLGMODGI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LHHNLIMKJJO
	{
		get
		{
			return FCOFHIKBPGD;
		}
		set
		{
			FCOFHIKBPGD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJIMGKGBCKN
	{
		get
		{
			return FLKOADDAECH;
		}
		set
		{
			FLKOADDAECH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FADGOELMKNG> OCAHJKLPGKK => EIDJDBKMGAN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JKBICMBJBNH => KEMDLFAEMDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DCPFHLFMHNH Clone()
	{
		return new DCPFHLFMHNH(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				PENDNGNNJIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HJPFEANHMPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LHHNLIMKJJO = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				MJIMGKGBCKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				EIDJDBKMGAN.AddEntriesFrom(ref NJLELAOLJLP, FGILFNKNHIP);
				break;
			case 56u:
			case 58u:
				KEMDLFAEMDO.AddEntriesFrom(ref NJLELAOLJLP, IFNHKDJMEAJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (PENDNGNNJIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PENDNGNNJIG);
		}
		if (HJPFEANHMPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJPFEANHMPM);
		}
		if (LHHNLIMKJJO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LHHNLIMKJJO);
		}
		if (MJIMGKGBCKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJIMGKGBCKN);
		}
		num += EIDJDBKMGAN.CalculateSize(FGILFNKNHIP);
		num += KEMDLFAEMDO.CalculateSize(IFNHKDJMEAJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DCPFHLFMHNH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCPFHLFMHNH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (PENDNGNNJIG != 0)
		{
			num ^= PENDNGNNJIG.GetHashCode();
		}
		if (HJPFEANHMPM != 0)
		{
			num ^= HJPFEANHMPM.GetHashCode();
		}
		if (LHHNLIMKJJO != 0L)
		{
			num ^= LHHNLIMKJJO.GetHashCode();
		}
		if (MJIMGKGBCKN != 0)
		{
			num ^= MJIMGKGBCKN.GetHashCode();
		}
		num ^= EIDJDBKMGAN.GetHashCode();
		num ^= KEMDLFAEMDO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (PENDNGNNJIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PENDNGNNJIG);
		}
		if (HJPFEANHMPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HJPFEANHMPM);
		}
		if (LHHNLIMKJJO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(LHHNLIMKJJO);
		}
		if (MJIMGKGBCKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MJIMGKGBCKN);
		}
		EIDJDBKMGAN.WriteTo(ref PIDKCNDGKEF, FGILFNKNHIP);
		KEMDLFAEMDO.WriteTo(ref PIDKCNDGKEF, IFNHKDJMEAJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DCPFHLFMHNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.PENDNGNNJIG != 0)
			{
				PENDNGNNJIG = FAGMGGJEEDO.PENDNGNNJIG;
			}
			if (FAGMGGJEEDO.HJPFEANHMPM != 0)
			{
				HJPFEANHMPM = FAGMGGJEEDO.HJPFEANHMPM;
			}
			if (FAGMGGJEEDO.LHHNLIMKJJO != 0L)
			{
				LHHNLIMKJJO = FAGMGGJEEDO.LHHNLIMKJJO;
			}
			if (FAGMGGJEEDO.MJIMGKGBCKN != 0)
			{
				MJIMGKGBCKN = FAGMGGJEEDO.MJIMGKGBCKN;
			}
			EIDJDBKMGAN.Add(FAGMGGJEEDO.EIDJDBKMGAN);
			KEMDLFAEMDO.Add(FAGMGGJEEDO.KEMDLFAEMDO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DCPFHLFMHNH FAGMGGJEEDO)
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
		if (PENDNGNNJIG != FAGMGGJEEDO.PENDNGNNJIG)
		{
			return false;
		}
		if (HJPFEANHMPM != FAGMGGJEEDO.HJPFEANHMPM)
		{
			return false;
		}
		if (LHHNLIMKJJO != FAGMGGJEEDO.LHHNLIMKJJO)
		{
			return false;
		}
		if (MJIMGKGBCKN != FAGMGGJEEDO.MJIMGKGBCKN)
		{
			return false;
		}
		if (!EIDJDBKMGAN.Equals(FAGMGGJEEDO.EIDJDBKMGAN))
		{
			return false;
		}
		if (!KEMDLFAEMDO.Equals(FAGMGGJEEDO.KEMDLFAEMDO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public DCPFHLFMHNH(DCPFHLFMHNH FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		FCIODIIEKGJ = FAGMGGJEEDO.FCIODIIEKGJ;
		ALMHLGMODGI = FAGMGGJEEDO.ALMHLGMODGI;
		FCOFHIKBPGD = FAGMGGJEEDO.FCOFHIKBPGD;
		FLKOADDAECH = FAGMGGJEEDO.FLKOADDAECH;
		EIDJDBKMGAN = FAGMGGJEEDO.EIDJDBKMGAN.Clone();
		KEMDLFAEMDO = FAGMGGJEEDO.KEMDLFAEMDO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
