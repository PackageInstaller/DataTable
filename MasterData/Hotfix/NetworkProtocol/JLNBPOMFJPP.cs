using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JLNBPOMFJPP : IMessage<JLNBPOMFJPP>, IMessage, IEquatable<JLNBPOMFJPP>, IDeepCloneable<JLNBPOMFJPP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JLNBPOMFJPP> MMNJJHHIGGP = new MessageParser<JLNBPOMFJPP>(() => new JLNBPOMFJPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JMJCEJBAPHL = 1;

	private static readonly FieldCodec<NNDHHPBNKDM> GCDKHANHIEP = FieldCodec.ForMessage(10u, NNDHHPBNKDM.IDHIIDONIOL);

	private readonly RepeatedField<NNDHHPBNKDM> EGACOGBAOFP = new RepeatedField<NNDHHPBNKDM>();

	public const int IOGJLBNLGKA = 2;

	private NNDHHPBNKDM PPJMCAPBHHJ;

	public const int CBMEEOBDKHF = 3;

	private uint MPMBAHDBPEG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JLNBPOMFJPP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(47);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NNDHHPBNKDM> CADEJJNJJIP => EGACOGBAOFP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NNDHHPBNKDM CLFGPLADPCI
	{
		get
		{
			return PPJMCAPBHHJ;
		}
		set
		{
			PPJMCAPBHHJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FGNBMOKEJJL
	{
		get
		{
			return MPMBAHDBPEG;
		}
		set
		{
			MPMBAHDBPEG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLNBPOMFJPP(JLNBPOMFJPP FAGMGGJEEDO)
		: this()
	{
		EGACOGBAOFP = FAGMGGJEEDO.EGACOGBAOFP.Clone();
		PPJMCAPBHHJ = ((FAGMGGJEEDO.PPJMCAPBHHJ != null) ? FAGMGGJEEDO.PPJMCAPBHHJ.Clone() : null);
		MPMBAHDBPEG = FAGMGGJEEDO.MPMBAHDBPEG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLNBPOMFJPP);
	}

	public uint KGGCAEPMFHB()
	{
		return 21947u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLNBPOMFJPP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += EGACOGBAOFP.CalculateSize(GCDKHANHIEP);
		if (PPJMCAPBHHJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CLFGPLADPCI);
		}
		if (FGNBMOKEJJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGNBMOKEJJL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JLNBPOMFJPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		EGACOGBAOFP.Add(FAGMGGJEEDO.EGACOGBAOFP);
		if (FAGMGGJEEDO.PPJMCAPBHHJ != null)
		{
			if (PPJMCAPBHHJ == null)
			{
				CLFGPLADPCI = new NNDHHPBNKDM();
			}
			CLFGPLADPCI.MergeFrom(FAGMGGJEEDO.CLFGPLADPCI);
		}
		if (FAGMGGJEEDO.FGNBMOKEJJL != 0)
		{
			FGNBMOKEJJL = FAGMGGJEEDO.FGNBMOKEJJL;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EGACOGBAOFP.WriteTo(ref PIDKCNDGKEF, GCDKHANHIEP);
		if (PPJMCAPBHHJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CLFGPLADPCI);
		}
		if (FGNBMOKEJJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FGNBMOKEJJL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EGACOGBAOFP.GetHashCode();
		if (PPJMCAPBHHJ != null)
		{
			num ^= CLFGPLADPCI.GetHashCode();
		}
		if (FGNBMOKEJJL != 0)
		{
			num ^= FGNBMOKEJJL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLNBPOMFJPP Clone()
	{
		return new JLNBPOMFJPP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JLNBPOMFJPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EGACOGBAOFP.Equals(FAGMGGJEEDO.EGACOGBAOFP))
		{
			return false;
		}
		if (!object.Equals(CLFGPLADPCI, FAGMGGJEEDO.CLFGPLADPCI))
		{
			return false;
		}
		if (FGNBMOKEJJL != FAGMGGJEEDO.FGNBMOKEJJL)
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
			case 10u:
				EGACOGBAOFP.AddEntriesFrom(ref NJLELAOLJLP, GCDKHANHIEP);
				break;
			case 18u:
				if (PPJMCAPBHHJ == null)
				{
					CLFGPLADPCI = new NNDHHPBNKDM();
				}
				NJLELAOLJLP.ReadMessage(CLFGPLADPCI);
				break;
			case 24u:
				FGNBMOKEJJL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
