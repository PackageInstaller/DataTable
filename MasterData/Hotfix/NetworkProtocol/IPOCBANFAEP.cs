using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IPOCBANFAEP : IMessage<IPOCBANFAEP>, IMessage, IEquatable<IPOCBANFAEP>, IDeepCloneable<IPOCBANFAEP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IPOCBANFAEP> MMNJJHHIGGP = new MessageParser<IPOCBANFAEP>(() => new IPOCBANFAEP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int JMJCEJBAPHL = 2;

	private static readonly FieldCodec<FDILLEHIEAH> GCDKHANHIEP = FieldCodec.ForMessage(18u, FDILLEHIEAH.IDHIIDONIOL);

	private readonly RepeatedField<FDILLEHIEAH> EGACOGBAOFP = new RepeatedField<FDILLEHIEAH>();

	public const int IOGJLBNLGKA = 3;

	private FDILLEHIEAH PPJMCAPBHHJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IPOCBANFAEP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FDILLEHIEAH> CADEJJNJJIP => EGACOGBAOFP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDILLEHIEAH CLFGPLADPCI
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		EGACOGBAOFP.WriteTo(ref PIDKCNDGKEF, GCDKHANHIEP);
		if (PPJMCAPBHHJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CLFGPLADPCI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IPOCBANFAEP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IPOCBANFAEP FAGMGGJEEDO)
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
		if (!EGACOGBAOFP.Equals(FAGMGGJEEDO.EGACOGBAOFP))
		{
			return false;
		}
		if (!object.Equals(CLFGPLADPCI, FAGMGGJEEDO.CLFGPLADPCI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPOCBANFAEP);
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
			case 18u:
				EGACOGBAOFP.AddEntriesFrom(ref NJLELAOLJLP, GCDKHANHIEP);
				break;
			case 26u:
				if (PPJMCAPBHHJ == null)
				{
					CLFGPLADPCI = new FDILLEHIEAH();
				}
				NJLELAOLJLP.ReadMessage(CLFGPLADPCI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IPOCBANFAEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
		{
			LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
		}
		EGACOGBAOFP.Add(FAGMGGJEEDO.EGACOGBAOFP);
		if (FAGMGGJEEDO.PPJMCAPBHHJ != null)
		{
			if (PPJMCAPBHHJ == null)
			{
				CLFGPLADPCI = new FDILLEHIEAH();
			}
			CLFGPLADPCI.MergeFrom(FAGMGGJEEDO.CLFGPLADPCI);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPOCBANFAEP Clone()
	{
		return new IPOCBANFAEP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21997u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPOCBANFAEP(IPOCBANFAEP FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		EGACOGBAOFP = FAGMGGJEEDO.EGACOGBAOFP.Clone();
		PPJMCAPBHHJ = ((FAGMGGJEEDO.PPJMCAPBHHJ != null) ? FAGMGGJEEDO.PPJMCAPBHHJ.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		num ^= EGACOGBAOFP.GetHashCode();
		if (PPJMCAPBHHJ != null)
		{
			num ^= CLFGPLADPCI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		num += EGACOGBAOFP.CalculateSize(GCDKHANHIEP);
		if (PPJMCAPBHHJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CLFGPLADPCI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
