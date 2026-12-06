using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PEGMCKGFJHN : IMessage<PEGMCKGFJHN>, IMessage, IEquatable<PEGMCKGFJHN>, IDeepCloneable<PEGMCKGFJHN>, IBufferMessage
{
	private static readonly MessageParser<PEGMCKGFJHN> MMNJJHHIGGP = new MessageParser<PEGMCKGFJHN>(() => new PEGMCKGFJHN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGKACFFOMEG = 1;

	private uint INNCKILGHPN;

	public const int HDGEJIKBAFB = 2;

	private uint BOHEOLMNBFB;

	public const int DBFDPJMFONN = 3;

	private LFDNCDBCDAB FLFLKJJNAEH;

	public const int CFCKFKEIHOK = 4;

	private static readonly FieldCodec<uint> PGGOPPFGELH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> DBCIAABINIP = new RepeatedField<uint>();

	public const int BANLADMLDAP = 5;

	private static readonly FieldCodec<BMGAHDAOKGN> BBEEEGMGOND = FieldCodec.ForMessage(42u, BMGAHDAOKGN.IDHIIDONIOL);

	private readonly RepeatedField<BMGAHDAOKGN> KLOFMIDCCFA = new RepeatedField<BMGAHDAOKGN>();

	public const int NMKFFPANJED = 6;

	private uint PGGFODNCOAD;

	public const int DNAJBHJNFIA = 7;

	private bool IGJALAEDKEE;

	public const int GGKFBHKANLA = 8;

	private uint ANIGEPFCIAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PEGMCKGFJHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MHJJDFIJHEK
	{
		get
		{
			return BOHEOLMNBFB;
		}
		set
		{
			BOHEOLMNBFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB FIBJGOPMPBK
	{
		get
		{
			return FLFLKJJNAEH;
		}
		set
		{
			FLFLKJJNAEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EJDJJAOGPIC => DBCIAABINIP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BMGAHDAOKGN> HBIMIOOGKMF => KLOFMIDCCFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JNOOCBHKNPD
	{
		get
		{
			return PGGFODNCOAD;
		}
		set
		{
			PGGFODNCOAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BDFCKFKNCJN
	{
		get
		{
			return IGJALAEDKEE;
		}
		set
		{
			IGJALAEDKEE = value;
		}
	}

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
	public PEGMCKGFJHN(PEGMCKGFJHN FAGMGGJEEDO)
		: this()
	{
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		BOHEOLMNBFB = FAGMGGJEEDO.BOHEOLMNBFB;
		FLFLKJJNAEH = ((FAGMGGJEEDO.FLFLKJJNAEH != null) ? FAGMGGJEEDO.FLFLKJJNAEH.Clone() : null);
		DBCIAABINIP = FAGMGGJEEDO.DBCIAABINIP.Clone();
		KLOFMIDCCFA = FAGMGGJEEDO.KLOFMIDCCFA.Clone();
		PGGFODNCOAD = FAGMGGJEEDO.PGGFODNCOAD;
		IGJALAEDKEE = FAGMGGJEEDO.IGJALAEDKEE;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEGMCKGFJHN);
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
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MHJJDFIJHEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (FLFLKJJNAEH == null)
				{
					FIBJGOPMPBK = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(FIBJGOPMPBK);
				break;
			case 32u:
			case 34u:
				DBCIAABINIP.AddEntriesFrom(ref NJLELAOLJLP, PGGOPPFGELH);
				break;
			case 42u:
				KLOFMIDCCFA.AddEntriesFrom(ref NJLELAOLJLP, BBEEEGMGOND);
				break;
			case 48u:
				JNOOCBHKNPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BDFCKFKNCJN = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEGMCKGFJHN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PEGMCKGFJHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (MHJJDFIJHEK != FAGMGGJEEDO.MHJJDFIJHEK)
		{
			return false;
		}
		if (!object.Equals(FIBJGOPMPBK, FAGMGGJEEDO.FIBJGOPMPBK))
		{
			return false;
		}
		if (!DBCIAABINIP.Equals(FAGMGGJEEDO.DBCIAABINIP))
		{
			return false;
		}
		if (!KLOFMIDCCFA.Equals(FAGMGGJEEDO.KLOFMIDCCFA))
		{
			return false;
		}
		if (JNOOCBHKNPD != FAGMGGJEEDO.JNOOCBHKNPD)
		{
			return false;
		}
		if (BDFCKFKNCJN != FAGMGGJEEDO.BDFCKFKNCJN)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (MHJJDFIJHEK != 0)
		{
			num ^= MHJJDFIJHEK.GetHashCode();
		}
		if (FLFLKJJNAEH != null)
		{
			num ^= FIBJGOPMPBK.GetHashCode();
		}
		num ^= DBCIAABINIP.GetHashCode();
		num ^= KLOFMIDCCFA.GetHashCode();
		if (JNOOCBHKNPD != 0)
		{
			num ^= JNOOCBHKNPD.GetHashCode();
		}
		if (BDFCKFKNCJN)
		{
			num ^= BDFCKFKNCJN.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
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
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (MHJJDFIJHEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHJJDFIJHEK);
		}
		if (FLFLKJJNAEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FIBJGOPMPBK);
		}
		num += DBCIAABINIP.CalculateSize(PGGOPPFGELH);
		num += KLOFMIDCCFA.CalculateSize(BBEEEGMGOND);
		if (JNOOCBHKNPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNOOCBHKNPD);
		}
		if (BDFCKFKNCJN)
		{
			num += 2;
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEGMCKGFJHN Clone()
	{
		return new PEGMCKGFJHN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (MHJJDFIJHEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MHJJDFIJHEK);
		}
		if (FLFLKJJNAEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FIBJGOPMPBK);
		}
		DBCIAABINIP.WriteTo(ref PIDKCNDGKEF, PGGOPPFGELH);
		KLOFMIDCCFA.WriteTo(ref PIDKCNDGKEF, BBEEEGMGOND);
		if (JNOOCBHKNPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JNOOCBHKNPD);
		}
		if (BDFCKFKNCJN)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(BDFCKFKNCJN);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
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
	public void MergeFrom(PEGMCKGFJHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
		{
			BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
		}
		if (FAGMGGJEEDO.MHJJDFIJHEK != 0)
		{
			MHJJDFIJHEK = FAGMGGJEEDO.MHJJDFIJHEK;
		}
		if (FAGMGGJEEDO.FLFLKJJNAEH != null)
		{
			if (FLFLKJJNAEH == null)
			{
				FIBJGOPMPBK = new LFDNCDBCDAB();
			}
			FIBJGOPMPBK.MergeFrom(FAGMGGJEEDO.FIBJGOPMPBK);
		}
		DBCIAABINIP.Add(FAGMGGJEEDO.DBCIAABINIP);
		KLOFMIDCCFA.Add(FAGMGGJEEDO.KLOFMIDCCFA);
		if (FAGMGGJEEDO.JNOOCBHKNPD != 0)
		{
			JNOOCBHKNPD = FAGMGGJEEDO.JNOOCBHKNPD;
		}
		if (FAGMGGJEEDO.BDFCKFKNCJN)
		{
			BDFCKFKNCJN = FAGMGGJEEDO.BDFCKFKNCJN;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
