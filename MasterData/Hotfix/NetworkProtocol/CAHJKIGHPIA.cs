using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CAHJKIGHPIA : IMessage<CAHJKIGHPIA>, IMessage, IEquatable<CAHJKIGHPIA>, IDeepCloneable<CAHJKIGHPIA>, IBufferMessage
{
	private static readonly MessageParser<CAHJKIGHPIA> MMNJJHHIGGP = new MessageParser<CAHJKIGHPIA>(() => new CAHJKIGHPIA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LNHMMPKHEPH = 1;

	private IFJCENJHPJC FPINAEIEHJP;

	public const int BGGFLFNNOIE = 2;

	private static readonly FieldCodec<GCENHIFKCIF> BAGEIGJMINI = FieldCodec.ForMessage(18u, GCENHIFKCIF.IDHIIDONIOL);

	private readonly RepeatedField<GCENHIFKCIF> PPKGBPOLEIL = new RepeatedField<GCENHIFKCIF>();

	public const int LBGIPOFCJAK = 3;

	private long FLJMENNLMBD;

	public const int BLHBOOEJEHH = 4;

	private int DPJAPMFIFIF;

	public const int DENGCGIOJDD = 5;

	private int LOJMEAIPMOH;

	public const int APKKIKBIFEF = 6;

	private int ECJCPMEMMOI;

	public const int DPCCABAPBOA = 7;

	private int LLNOGFFGMMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CAHJKIGHPIA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EBIDKBFGIDM.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFJCENJHPJC LOAHGILLJIB
	{
		get
		{
			return FPINAEIEHJP;
		}
		set
		{
			FPINAEIEHJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GCENHIFKCIF> HANEACLAPMB => PPKGBPOLEIL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OFIIKKPCNGJ
	{
		get
		{
			return FLJMENNLMBD;
		}
		set
		{
			FLJMENNLMBD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PIHCOFLJBDH
	{
		get
		{
			return DPJAPMFIFIF;
		}
		set
		{
			DPJAPMFIFIF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MOIMKODEHOC
	{
		get
		{
			return LOJMEAIPMOH;
		}
		set
		{
			LOJMEAIPMOH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FAFBKFPMIHC
	{
		get
		{
			return ECJCPMEMMOI;
		}
		set
		{
			ECJCPMEMMOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OKDJILPKGKL
	{
		get
		{
			return LLNOGFFGMMI;
		}
		set
		{
			LLNOGFFGMMI = value;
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
				if (FPINAEIEHJP == null)
				{
					LOAHGILLJIB = new IFJCENJHPJC();
				}
				NJLELAOLJLP.ReadMessage(LOAHGILLJIB);
				break;
			case 18u:
				PPKGBPOLEIL.AddEntriesFrom(ref NJLELAOLJLP, BAGEIGJMINI);
				break;
			case 24u:
				OFIIKKPCNGJ = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				PIHCOFLJBDH = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				MOIMKODEHOC = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				FAFBKFPMIHC = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				OKDJILPKGKL = NJLELAOLJLP.ReadInt32();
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
		if (FPINAEIEHJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LOAHGILLJIB);
		}
		PPKGBPOLEIL.WriteTo(ref PIDKCNDGKEF, BAGEIGJMINI);
		if (OFIIKKPCNGJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(OFIIKKPCNGJ);
		}
		if (PIHCOFLJBDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(PIHCOFLJBDH);
		}
		if (MOIMKODEHOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(MOIMKODEHOC);
		}
		if (FAFBKFPMIHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(FAFBKFPMIHC);
		}
		if (OKDJILPKGKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(OKDJILPKGKL);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (FPINAEIEHJP != null)
		{
			num ^= LOAHGILLJIB.GetHashCode();
		}
		num ^= PPKGBPOLEIL.GetHashCode();
		if (OFIIKKPCNGJ != 0L)
		{
			num ^= OFIIKKPCNGJ.GetHashCode();
		}
		if (PIHCOFLJBDH != 0)
		{
			num ^= PIHCOFLJBDH.GetHashCode();
		}
		if (MOIMKODEHOC != 0)
		{
			num ^= MOIMKODEHOC.GetHashCode();
		}
		if (FAFBKFPMIHC != 0)
		{
			num ^= FAFBKFPMIHC.GetHashCode();
		}
		if (OKDJILPKGKL != 0)
		{
			num ^= OKDJILPKGKL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAHJKIGHPIA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAHJKIGHPIA Clone()
	{
		return new CAHJKIGHPIA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FPINAEIEHJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LOAHGILLJIB);
		}
		num += PPKGBPOLEIL.CalculateSize(BAGEIGJMINI);
		if (OFIIKKPCNGJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OFIIKKPCNGJ);
		}
		if (PIHCOFLJBDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PIHCOFLJBDH);
		}
		if (MOIMKODEHOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MOIMKODEHOC);
		}
		if (FAFBKFPMIHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FAFBKFPMIHC);
		}
		if (OKDJILPKGKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OKDJILPKGKL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CAHJKIGHPIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FPINAEIEHJP != null)
		{
			if (FPINAEIEHJP == null)
			{
				LOAHGILLJIB = new IFJCENJHPJC();
			}
			LOAHGILLJIB.MergeFrom(FAGMGGJEEDO.LOAHGILLJIB);
		}
		PPKGBPOLEIL.Add(FAGMGGJEEDO.PPKGBPOLEIL);
		if (FAGMGGJEEDO.OFIIKKPCNGJ != 0L)
		{
			OFIIKKPCNGJ = FAGMGGJEEDO.OFIIKKPCNGJ;
		}
		if (FAGMGGJEEDO.PIHCOFLJBDH != 0)
		{
			PIHCOFLJBDH = FAGMGGJEEDO.PIHCOFLJBDH;
		}
		if (FAGMGGJEEDO.MOIMKODEHOC != 0)
		{
			MOIMKODEHOC = FAGMGGJEEDO.MOIMKODEHOC;
		}
		if (FAGMGGJEEDO.FAFBKFPMIHC != 0)
		{
			FAFBKFPMIHC = FAGMGGJEEDO.FAFBKFPMIHC;
		}
		if (FAGMGGJEEDO.OKDJILPKGKL != 0)
		{
			OKDJILPKGKL = FAGMGGJEEDO.OKDJILPKGKL;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAHJKIGHPIA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAHJKIGHPIA(CAHJKIGHPIA FAGMGGJEEDO)
		: this()
	{
		FPINAEIEHJP = ((FAGMGGJEEDO.FPINAEIEHJP != null) ? FAGMGGJEEDO.FPINAEIEHJP.Clone() : null);
		PPKGBPOLEIL = FAGMGGJEEDO.PPKGBPOLEIL.Clone();
		FLJMENNLMBD = FAGMGGJEEDO.FLJMENNLMBD;
		DPJAPMFIFIF = FAGMGGJEEDO.DPJAPMFIFIF;
		LOJMEAIPMOH = FAGMGGJEEDO.LOJMEAIPMOH;
		ECJCPMEMMOI = FAGMGGJEEDO.ECJCPMEMMOI;
		LLNOGFFGMMI = FAGMGGJEEDO.LLNOGFFGMMI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CAHJKIGHPIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LOAHGILLJIB, FAGMGGJEEDO.LOAHGILLJIB))
		{
			return false;
		}
		if (!PPKGBPOLEIL.Equals(FAGMGGJEEDO.PPKGBPOLEIL))
		{
			return false;
		}
		if (OFIIKKPCNGJ != FAGMGGJEEDO.OFIIKKPCNGJ)
		{
			return false;
		}
		if (PIHCOFLJBDH != FAGMGGJEEDO.PIHCOFLJBDH)
		{
			return false;
		}
		if (MOIMKODEHOC != FAGMGGJEEDO.MOIMKODEHOC)
		{
			return false;
		}
		if (FAFBKFPMIHC != FAGMGGJEEDO.FAFBKFPMIHC)
		{
			return false;
		}
		if (OKDJILPKGKL != FAGMGGJEEDO.OKDJILPKGKL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
