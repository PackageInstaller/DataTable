using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HFHEDHDPEHI : IMessage<HFHEDHDPEHI>, IMessage, IEquatable<HFHEDHDPEHI>, IDeepCloneable<HFHEDHDPEHI>, IBufferMessage
{
	private static readonly MessageParser<HFHEDHDPEHI> MMNJJHHIGGP = new MessageParser<HFHEDHDPEHI>(() => new HFHEDHDPEHI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int MGPHCNJELIL = 2;

	private uint AAIDIAJBNDO;

	public const int BCCPBBBCIAE = 3;

	private uint KJPKPAFDBIH;

	public const int LGOJLECCMPJ = 4;

	private uint INCOHHFLCLH;

	public const int PBHEIAHKNJD = 5;

	private static readonly FieldCodec<uint> EAHLFKDCPIH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> GNLIAMDGJOG = new RepeatedField<uint>();

	public const int OJLPLIGJFLO = 6;

	private uint BCIBFOFBMHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFHEDHDPEHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint PMCIPGIMHCF
	{
		get
		{
			return AAIDIAJBNDO;
		}
		set
		{
			AAIDIAJBNDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ANEFJONIDMM
	{
		get
		{
			return KJPKPAFDBIH;
		}
		set
		{
			KJPKPAFDBIH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JPEMOBGHGEJ
	{
		get
		{
			return INCOHHFLCLH;
		}
		set
		{
			INCOHHFLCLH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LPKNPCOLKDJ => GNLIAMDGJOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MIFKHKCMCME
	{
		get
		{
			return BCIBFOFBMHH;
		}
		set
		{
			BCIBFOFBMHH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFHEDHDPEHI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (PMCIPGIMHCF != 0)
		{
			num ^= PMCIPGIMHCF.GetHashCode();
		}
		if (ANEFJONIDMM != 0)
		{
			num ^= ANEFJONIDMM.GetHashCode();
		}
		if (JPEMOBGHGEJ != 0)
		{
			num ^= JPEMOBGHGEJ.GetHashCode();
		}
		num ^= GNLIAMDGJOG.GetHashCode();
		if (MIFKHKCMCME != 0)
		{
			num ^= MIFKHKCMCME.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void MergeFrom(HFHEDHDPEHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.PMCIPGIMHCF != 0)
			{
				PMCIPGIMHCF = FAGMGGJEEDO.PMCIPGIMHCF;
			}
			if (FAGMGGJEEDO.ANEFJONIDMM != 0)
			{
				ANEFJONIDMM = FAGMGGJEEDO.ANEFJONIDMM;
			}
			if (FAGMGGJEEDO.JPEMOBGHGEJ != 0)
			{
				JPEMOBGHGEJ = FAGMGGJEEDO.JPEMOBGHGEJ;
			}
			GNLIAMDGJOG.Add(FAGMGGJEEDO.GNLIAMDGJOG);
			if (FAGMGGJEEDO.MIFKHKCMCME != 0)
			{
				MIFKHKCMCME = FAGMGGJEEDO.MIFKHKCMCME;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				PMCIPGIMHCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ANEFJONIDMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JPEMOBGHGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				GNLIAMDGJOG.AddEntriesFrom(ref NJLELAOLJLP, EAHLFKDCPIH);
				break;
			case 48u:
				MIFKHKCMCME = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFHEDHDPEHI(HFHEDHDPEHI FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		AAIDIAJBNDO = FAGMGGJEEDO.AAIDIAJBNDO;
		KJPKPAFDBIH = FAGMGGJEEDO.KJPKPAFDBIH;
		INCOHHFLCLH = FAGMGGJEEDO.INCOHHFLCLH;
		GNLIAMDGJOG = FAGMGGJEEDO.GNLIAMDGJOG.Clone();
		BCIBFOFBMHH = FAGMGGJEEDO.BCIBFOFBMHH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFHEDHDPEHI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (PMCIPGIMHCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PMCIPGIMHCF);
		}
		if (ANEFJONIDMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ANEFJONIDMM);
		}
		if (JPEMOBGHGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JPEMOBGHGEJ);
		}
		GNLIAMDGJOG.WriteTo(ref PIDKCNDGKEF, EAHLFKDCPIH);
		if (MIFKHKCMCME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MIFKHKCMCME);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFHEDHDPEHI Clone()
	{
		return new HFHEDHDPEHI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (PMCIPGIMHCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMCIPGIMHCF);
		}
		if (ANEFJONIDMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANEFJONIDMM);
		}
		if (JPEMOBGHGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPEMOBGHGEJ);
		}
		num += GNLIAMDGJOG.CalculateSize(EAHLFKDCPIH);
		if (MIFKHKCMCME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIFKHKCMCME);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HFHEDHDPEHI FAGMGGJEEDO)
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
		if (PMCIPGIMHCF != FAGMGGJEEDO.PMCIPGIMHCF)
		{
			return false;
		}
		if (ANEFJONIDMM != FAGMGGJEEDO.ANEFJONIDMM)
		{
			return false;
		}
		if (JPEMOBGHGEJ != FAGMGGJEEDO.JPEMOBGHGEJ)
		{
			return false;
		}
		if (!GNLIAMDGJOG.Equals(FAGMGGJEEDO.GNLIAMDGJOG))
		{
			return false;
		}
		if (MIFKHKCMCME != FAGMGGJEEDO.MIFKHKCMCME)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
