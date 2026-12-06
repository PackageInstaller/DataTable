using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NAPJPAELJFL : IMessage<NAPJPAELJFL>, IMessage, IEquatable<NAPJPAELJFL>, IDeepCloneable<NAPJPAELJFL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NAPJPAELJFL> MMNJJHHIGGP = new MessageParser<NAPJPAELJFL>(() => new NAPJPAELJFL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DLGLBLBPFNP = 1;

	private uint HLOHLCDGMDN;

	public const int OLFJFEPIEDJ = 2;

	private static readonly FieldCodec<uint> KMHKJILKGAG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> ACJEFEGGNED = new RepeatedField<uint>();

	public const int HCOHDKJEGLB = 3;

	private uint KDMHOCADNGI;

	public const int DMENMMKBHEJ = 4;

	private uint GHPAGGNHGME;

	public const int EBPKCGOHPKD = 5;

	private uint ADIGBNCLOPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NAPJPAELJFL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AIHNOHMJAKL => ACJEFEGGNED;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HHPLEHHLHJN
	{
		get
		{
			return KDMHOCADNGI;
		}
		set
		{
			KDMHOCADNGI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GOLIPCFPFGL
	{
		get
		{
			return GHPAGGNHGME;
		}
		set
		{
			GHPAGGNHGME = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 23119u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAPJPAELJFL(NAPJPAELJFL FAGMGGJEEDO)
		: this()
	{
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI;
		GHPAGGNHGME = FAGMGGJEEDO.GHPAGGNHGME;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAPJPAELJFL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAPJPAELJFL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAPJPAELJFL Clone()
	{
		return new NAPJPAELJFL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		num ^= ACJEFEGGNED.GetHashCode();
		if (HHPLEHHLHJN != 0)
		{
			num ^= HHPLEHHLHJN.GetHashCode();
		}
		if (GOLIPCFPFGL != 0)
		{
			num ^= GOLIPCFPFGL.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NAPJPAELJFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (HHPLEHHLHJN != FAGMGGJEEDO.HHPLEHHLHJN)
		{
			return false;
		}
		if (GOLIPCFPFGL != FAGMGGJEEDO.GOLIPCFPFGL)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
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
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 24u:
				HHPLEHHLHJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GOLIPCFPFGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		if (HHPLEHHLHJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HHPLEHHLHJN);
		}
		if (GOLIPCFPFGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GOLIPCFPFGL);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NAPJPAELJFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
			if (FAGMGGJEEDO.HHPLEHHLHJN != 0)
			{
				HHPLEHHLHJN = FAGMGGJEEDO.HHPLEHHLHJN;
			}
			if (FAGMGGJEEDO.GOLIPCFPFGL != 0)
			{
				GOLIPCFPFGL = FAGMGGJEEDO.GOLIPCFPFGL;
			}
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		if (HHPLEHHLHJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHPLEHHLHJN);
		}
		if (GOLIPCFPFGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOLIPCFPFGL);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
