using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EOABJIMPKEG : IMessage<EOABJIMPKEG>, IMessage, IEquatable<EOABJIMPKEG>, IDeepCloneable<EOABJIMPKEG>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class BLBLHDMDEPF
	{
		public enum FPBKGKIEMIH
		{
			[OriginalName("atk")]
			Atk,
			[OriginalName("def")]
			Def,
			[OriginalName("max")]
			Max
		}
	}

	private static readonly MessageParser<EOABJIMPKEG> MMNJJHHIGGP = new MessageParser<EOABJIMPKEG>(() => new EOABJIMPKEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JBEJHFCMLMN = 1;

	private long MJCDHJFGGIO;

	public const int GANJKIFJGNL = 2;

	private uint HMDNPLIMFDN;

	public const int GDDHAGFDNEG = 3;

	private uint IJFHMODNJJJ;

	public const int IBDLBNOGBND = 4;

	private bool DONDDEFHALO;

	public const int AGMJABOKMPD = 5;

	private uint HPOOBBILFNL;

	public const int GCEFGGFGCIB = 6;

	private uint KMNKKKGCEKB;

	public const int NOGMGKOLKCG = 7;

	private uint OLKAEFLCCIG;

	public const int IMCEIPHDDJH = 8;

	private KJIOEDKPMIM NNEKLAFEBKO;

	public const int LHJBCCHLLHB = 9;

	private DHJHMENFJOF OABFILPBLDD;

	public const int DDEKHLKKMEG = 10;

	private static readonly FieldCodec<int> HIFPJIBCEKD = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> OBDLMNIIEMI = new RepeatedField<int>();

	public const int ECEFIFLPBCI = 11;

	private static readonly FieldCodec<int> CCADDJKMEBF = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> NBBGACPEEHM = new RepeatedField<int>();

	public const int DADPPKFKEJO = 12;

	private static readonly FieldCodec<int> KMAOFLDALIC = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> ANLBPNABFJH = new RepeatedField<int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EOABJIMPKEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPPNHNIELOA
	{
		get
		{
			return IJFHMODNJJJ;
		}
		set
		{
			IJFHMODNJJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EHGAEJMBNLJ
	{
		get
		{
			return DONDDEFHALO;
		}
		set
		{
			DONDDEFHALO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOLNHJPCGLC
	{
		get
		{
			return HPOOBBILFNL;
		}
		set
		{
			HPOOBBILFNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PAFNLPFLIAP
	{
		get
		{
			return KMNKKKGCEKB;
		}
		set
		{
			KMNKKKGCEKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AHAEDOHAKAD
	{
		get
		{
			return OLKAEFLCCIG;
		}
		set
		{
			OLKAEFLCCIG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJIOEDKPMIM IAJIFMLFDGJ
	{
		get
		{
			return NNEKLAFEBKO;
		}
		set
		{
			NNEKLAFEBKO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHJHMENFJOF BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EKJJAHLKGIJ => OBDLMNIIEMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> LGMMGCDFHGH => NBBGACPEEHM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> KKDCNKKAHJI => ANLBPNABFJH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MEGFONCMLPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (LPPNHNIELOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LPPNHNIELOA);
		}
		if (EHGAEJMBNLJ)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(EHGAEJMBNLJ);
		}
		if (BOLNHJPCGLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BOLNHJPCGLC);
		}
		if (PAFNLPFLIAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PAFNLPFLIAP);
		}
		if (AHAEDOHAKAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AHAEDOHAKAD);
		}
		if (IAJIFMLFDGJ != KJIOEDKPMIM.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)IAJIFMLFDGJ);
		}
		if (BFNMHCFDELN != DHJHMENFJOF.JustCalled)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		OBDLMNIIEMI.WriteTo(ref PIDKCNDGKEF, HIFPJIBCEKD);
		NBBGACPEEHM.WriteTo(ref PIDKCNDGKEF, CCADDJKMEBF);
		ANLBPNABFJH.WriteTo(ref PIDKCNDGKEF, KMAOFLDALIC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOABJIMPKEG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EOABJIMPKEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (LPPNHNIELOA != FAGMGGJEEDO.LPPNHNIELOA)
		{
			return false;
		}
		if (EHGAEJMBNLJ != FAGMGGJEEDO.EHGAEJMBNLJ)
		{
			return false;
		}
		if (BOLNHJPCGLC != FAGMGGJEEDO.BOLNHJPCGLC)
		{
			return false;
		}
		if (PAFNLPFLIAP != FAGMGGJEEDO.PAFNLPFLIAP)
		{
			return false;
		}
		if (AHAEDOHAKAD != FAGMGGJEEDO.AHAEDOHAKAD)
		{
			return false;
		}
		if (IAJIFMLFDGJ != FAGMGGJEEDO.IAJIFMLFDGJ)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!OBDLMNIIEMI.Equals(FAGMGGJEEDO.OBDLMNIIEMI))
		{
			return false;
		}
		if (!NBBGACPEEHM.Equals(FAGMGGJEEDO.NBBGACPEEHM))
		{
			return false;
		}
		if (!ANLBPNABFJH.Equals(FAGMGGJEEDO.ANLBPNABFJH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOABJIMPKEG);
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
				MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LPPNHNIELOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EHGAEJMBNLJ = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				BOLNHJPCGLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PAFNLPFLIAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AHAEDOHAKAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IAJIFMLFDGJ = (KJIOEDKPMIM)NJLELAOLJLP.ReadEnum();
				break;
			case 72u:
				BFNMHCFDELN = (DHJHMENFJOF)NJLELAOLJLP.ReadEnum();
				break;
			case 80u:
			case 82u:
				OBDLMNIIEMI.AddEntriesFrom(ref NJLELAOLJLP, HIFPJIBCEKD);
				break;
			case 88u:
			case 90u:
				NBBGACPEEHM.AddEntriesFrom(ref NJLELAOLJLP, CCADDJKMEBF);
				break;
			case 96u:
			case 98u:
				ANLBPNABFJH.AddEntriesFrom(ref NJLELAOLJLP, KMAOFLDALIC);
				break;
			}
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
	public override int GetHashCode()
	{
		int num = 1;
		if (MEGFONCMLPG != 0L)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (LPPNHNIELOA != 0)
		{
			num ^= LPPNHNIELOA.GetHashCode();
		}
		if (EHGAEJMBNLJ)
		{
			num ^= EHGAEJMBNLJ.GetHashCode();
		}
		if (BOLNHJPCGLC != 0)
		{
			num ^= BOLNHJPCGLC.GetHashCode();
		}
		if (PAFNLPFLIAP != 0)
		{
			num ^= PAFNLPFLIAP.GetHashCode();
		}
		if (AHAEDOHAKAD != 0)
		{
			num ^= AHAEDOHAKAD.GetHashCode();
		}
		if (IAJIFMLFDGJ != KJIOEDKPMIM.Normal)
		{
			num ^= IAJIFMLFDGJ.GetHashCode();
		}
		if (BFNMHCFDELN != DHJHMENFJOF.JustCalled)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		num ^= OBDLMNIIEMI.GetHashCode();
		num ^= NBBGACPEEHM.GetHashCode();
		num ^= ANLBPNABFJH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EOABJIMPKEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
			{
				MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			if (FAGMGGJEEDO.LPPNHNIELOA != 0)
			{
				LPPNHNIELOA = FAGMGGJEEDO.LPPNHNIELOA;
			}
			if (FAGMGGJEEDO.EHGAEJMBNLJ)
			{
				EHGAEJMBNLJ = FAGMGGJEEDO.EHGAEJMBNLJ;
			}
			if (FAGMGGJEEDO.BOLNHJPCGLC != 0)
			{
				BOLNHJPCGLC = FAGMGGJEEDO.BOLNHJPCGLC;
			}
			if (FAGMGGJEEDO.PAFNLPFLIAP != 0)
			{
				PAFNLPFLIAP = FAGMGGJEEDO.PAFNLPFLIAP;
			}
			if (FAGMGGJEEDO.AHAEDOHAKAD != 0)
			{
				AHAEDOHAKAD = FAGMGGJEEDO.AHAEDOHAKAD;
			}
			if (FAGMGGJEEDO.IAJIFMLFDGJ != KJIOEDKPMIM.Normal)
			{
				IAJIFMLFDGJ = FAGMGGJEEDO.IAJIFMLFDGJ;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != DHJHMENFJOF.JustCalled)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			OBDLMNIIEMI.Add(FAGMGGJEEDO.OBDLMNIIEMI);
			NBBGACPEEHM.Add(FAGMGGJEEDO.NBBGACPEEHM);
			ANLBPNABFJH.Add(FAGMGGJEEDO.ANLBPNABFJH);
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
		if (MEGFONCMLPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (LPPNHNIELOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPPNHNIELOA);
		}
		if (EHGAEJMBNLJ)
		{
			num += 2;
		}
		if (BOLNHJPCGLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOLNHJPCGLC);
		}
		if (PAFNLPFLIAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAFNLPFLIAP);
		}
		if (AHAEDOHAKAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHAEDOHAKAD);
		}
		if (IAJIFMLFDGJ != KJIOEDKPMIM.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IAJIFMLFDGJ);
		}
		if (BFNMHCFDELN != DHJHMENFJOF.JustCalled)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		num += OBDLMNIIEMI.CalculateSize(HIFPJIBCEKD);
		num += NBBGACPEEHM.CalculateSize(CCADDJKMEBF);
		num += ANLBPNABFJH.CalculateSize(KMAOFLDALIC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOABJIMPKEG(EOABJIMPKEG FAGMGGJEEDO)
		: this()
	{
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		IJFHMODNJJJ = FAGMGGJEEDO.IJFHMODNJJJ;
		DONDDEFHALO = FAGMGGJEEDO.DONDDEFHALO;
		HPOOBBILFNL = FAGMGGJEEDO.HPOOBBILFNL;
		KMNKKKGCEKB = FAGMGGJEEDO.KMNKKKGCEKB;
		OLKAEFLCCIG = FAGMGGJEEDO.OLKAEFLCCIG;
		NNEKLAFEBKO = FAGMGGJEEDO.NNEKLAFEBKO;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		OBDLMNIIEMI = FAGMGGJEEDO.OBDLMNIIEMI.Clone();
		NBBGACPEEHM = FAGMGGJEEDO.NBBGACPEEHM.Clone();
		ANLBPNABFJH = FAGMGGJEEDO.ANLBPNABFJH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EOABJIMPKEG Clone()
	{
		return new EOABJIMPKEG(this);
	}
}
