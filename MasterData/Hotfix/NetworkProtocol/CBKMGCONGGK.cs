using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CBKMGCONGGK : IMessage<CBKMGCONGGK>, IMessage, IEquatable<CBKMGCONGGK>, IDeepCloneable<CBKMGCONGGK>, IBufferMessage
{
	private static readonly MessageParser<CBKMGCONGGK> MMNJJHHIGGP = new MessageParser<CBKMGCONGGK>(() => new CBKMGCONGGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int CFGHCIIPFNJ = 2;

	private uint LHDAJFJDNGB;

	public const int COEEICPBIID = 3;

	private static readonly FieldCodec<uint> ENPAJNOHFAI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LMNBEJEBEOE = new RepeatedField<uint>();

	public const int JJNNHNPLHLA = 4;

	private long ANKGGAPGFMG;

	public const int IMKHJDLJJOA = 5;

	private int AMHDGPMMEFH;

	public const int FCGAMPBBNOL = 6;

	private int DLJDEEMDEBK;

	public const int IKDHKDNCBFL = 7;

	private int BBADEFHPBOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CBKMGCONGGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FDGBMNHFJAL
	{
		get
		{
			return LHDAJFJDNGB;
		}
		set
		{
			LHDAJFJDNGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PPGIAPCPFCP => LMNBEJEBEOE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLGAMPAGFCE
	{
		get
		{
			return ANKGGAPGFMG;
		}
		set
		{
			ANKGGAPGFMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ECPHDCOPOIK
	{
		get
		{
			return DLJDEEMDEBK;
		}
		set
		{
			DLJDEEMDEBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BAFGCBANOIH
	{
		get
		{
			return BBADEFHPBOG;
		}
		set
		{
			BBADEFHPBOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (FDGBMNHFJAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGBMNHFJAL);
		}
		num += LMNBEJEBEOE.CalculateSize(ENPAJNOHFAI);
		if (OLGAMPAGFCE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLGAMPAGFCE);
		}
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (ECPHDCOPOIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ECPHDCOPOIK);
		}
		if (BAFGCBANOIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BAFGCBANOIH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CBKMGCONGGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.FDGBMNHFJAL != 0)
			{
				FDGBMNHFJAL = FAGMGGJEEDO.FDGBMNHFJAL;
			}
			LMNBEJEBEOE.Add(FAGMGGJEEDO.LMNBEJEBEOE);
			if (FAGMGGJEEDO.OLGAMPAGFCE != 0L)
			{
				OLGAMPAGFCE = FAGMGGJEEDO.OLGAMPAGFCE;
			}
			if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
			{
				HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
			}
			if (FAGMGGJEEDO.ECPHDCOPOIK != 0)
			{
				ECPHDCOPOIK = FAGMGGJEEDO.ECPHDCOPOIK;
			}
			if (FAGMGGJEEDO.BAFGCBANOIH != 0)
			{
				BAFGCBANOIH = FAGMGGJEEDO.BAFGCBANOIH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBKMGCONGGK Clone()
	{
		return new CBKMGCONGGK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBKMGCONGGK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBKMGCONGGK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (FDGBMNHFJAL != 0)
		{
			num ^= FDGBMNHFJAL.GetHashCode();
		}
		num ^= LMNBEJEBEOE.GetHashCode();
		if (OLGAMPAGFCE != 0L)
		{
			num ^= OLGAMPAGFCE.GetHashCode();
		}
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (ECPHDCOPOIK != 0)
		{
			num ^= ECPHDCOPOIK.GetHashCode();
		}
		if (BAFGCBANOIH != 0)
		{
			num ^= BAFGCBANOIH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				FDGBMNHFJAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				LMNBEJEBEOE.AddEntriesFrom(ref NJLELAOLJLP, ENPAJNOHFAI);
				break;
			case 32u:
				OLGAMPAGFCE = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				ECPHDCOPOIK = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				BAFGCBANOIH = NJLELAOLJLP.ReadInt32();
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (FDGBMNHFJAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FDGBMNHFJAL);
		}
		LMNBEJEBEOE.WriteTo(ref PIDKCNDGKEF, ENPAJNOHFAI);
		if (OLGAMPAGFCE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLGAMPAGFCE);
		}
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (ECPHDCOPOIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(ECPHDCOPOIK);
		}
		if (BAFGCBANOIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(BAFGCBANOIH);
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
	public CBKMGCONGGK(CBKMGCONGGK FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		LHDAJFJDNGB = FAGMGGJEEDO.LHDAJFJDNGB;
		LMNBEJEBEOE = FAGMGGJEEDO.LMNBEJEBEOE.Clone();
		ANKGGAPGFMG = FAGMGGJEEDO.ANKGGAPGFMG;
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		DLJDEEMDEBK = FAGMGGJEEDO.DLJDEEMDEBK;
		BBADEFHPBOG = FAGMGGJEEDO.BBADEFHPBOG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CBKMGCONGGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (FDGBMNHFJAL != FAGMGGJEEDO.FDGBMNHFJAL)
		{
			return false;
		}
		if (!LMNBEJEBEOE.Equals(FAGMGGJEEDO.LMNBEJEBEOE))
		{
			return false;
		}
		if (OLGAMPAGFCE != FAGMGGJEEDO.OLGAMPAGFCE)
		{
			return false;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (ECPHDCOPOIK != FAGMGGJEEDO.ECPHDCOPOIK)
		{
			return false;
		}
		if (BAFGCBANOIH != FAGMGGJEEDO.BAFGCBANOIH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
