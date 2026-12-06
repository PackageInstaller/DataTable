using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBDLAEOIKNA : IMessage<OBDLAEOIKNA>, IMessage, IEquatable<OBDLAEOIKNA>, IDeepCloneable<OBDLAEOIKNA>, IBufferMessage
{
	private static readonly MessageParser<OBDLAEOIKNA> MMNJJHHIGGP = new MessageParser<OBDLAEOIKNA>(() => new OBDLAEOIKNA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PMBLPMHJPII = 1;

	private EJKHKBIHDOP KOEIEKEIHFI;

	public const int CIMBECBEKCG = 2;

	private LKLLHFJLLHI JHBFGMCKEMA;

	public const int CNKOBKDCNJN = 3;

	private static readonly MapField<long, ANCOLIDHGEB>.Codec GCEMBEDKHDE = new MapField<long, ANCOLIDHGEB>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, ANCOLIDHGEB.IDHIIDONIOL), 26u);

	private readonly MapField<long, ANCOLIDHGEB> JPBHENFAILP = new MapField<long, ANCOLIDHGEB>();

	public const int FBGGLFDKJKI = 4;

	private uint HLHLJCALOMM;

	public const int CNBKIBEKKCA = 5;

	private static readonly MapField<uint, JKNAJKNCGNN>.Codec MHHBMHMKDIC = new MapField<uint, JKNAJKNCGNN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JKNAJKNCGNN.IDHIIDONIOL), 42u);

	private readonly MapField<uint, JKNAJKNCGNN> LAKHOHGFDJH = new MapField<uint, JKNAJKNCGNN>();

	public const int NHNGNEBBHKI = 6;

	private FDMMKOAFLHI KJLDEMEDAIK;

	public const int EPDGKKLKOGI = 7;

	private bool JBHNGLEBBPG;

	public const int DPCCABAPBOA = 8;

	private int LLNOGFFGMMI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OBDLAEOIKNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EJKHKBIHDOP DOHHHKIDDEJ
	{
		get
		{
			return KOEIEKEIHFI;
		}
		set
		{
			KOEIEKEIHFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKLLHFJLLHI PLMEBHMAGNF
	{
		get
		{
			return JHBFGMCKEMA;
		}
		set
		{
			JHBFGMCKEMA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, ANCOLIDHGEB> CJFIBLPMPJH => JPBHENFAILP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HABPJCKEHLO
	{
		get
		{
			return HLHLJCALOMM;
		}
		set
		{
			HLHLJCALOMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JKNAJKNCGNN> EGPGAHEBPAC => LAKHOHGFDJH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDMMKOAFLHI ICDAEEJBBPI
	{
		get
		{
			return KJLDEMEDAIK;
		}
		set
		{
			KJLDEMEDAIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LGOLGBBMJHD
	{
		get
		{
			return JBHNGLEBBPG;
		}
		set
		{
			JBHNGLEBBPG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public OBDLAEOIKNA(OBDLAEOIKNA FAGMGGJEEDO)
		: this()
	{
		KOEIEKEIHFI = ((FAGMGGJEEDO.KOEIEKEIHFI != null) ? FAGMGGJEEDO.KOEIEKEIHFI.Clone() : null);
		JHBFGMCKEMA = ((FAGMGGJEEDO.JHBFGMCKEMA != null) ? FAGMGGJEEDO.JHBFGMCKEMA.Clone() : null);
		JPBHENFAILP = FAGMGGJEEDO.JPBHENFAILP.Clone();
		HLHLJCALOMM = FAGMGGJEEDO.HLHLJCALOMM;
		LAKHOHGFDJH = FAGMGGJEEDO.LAKHOHGFDJH.Clone();
		KJLDEMEDAIK = ((FAGMGGJEEDO.KJLDEMEDAIK != null) ? FAGMGGJEEDO.KJLDEMEDAIK.Clone() : null);
		JBHNGLEBBPG = FAGMGGJEEDO.JBHNGLEBBPG;
		LLNOGFFGMMI = FAGMGGJEEDO.LLNOGFFGMMI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KOEIEKEIHFI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOHHHKIDDEJ);
		}
		if (JHBFGMCKEMA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PLMEBHMAGNF);
		}
		num += JPBHENFAILP.CalculateSize(GCEMBEDKHDE);
		if (HABPJCKEHLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HABPJCKEHLO);
		}
		num += LAKHOHGFDJH.CalculateSize(MHHBMHMKDIC);
		if (KJLDEMEDAIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICDAEEJBBPI);
		}
		if (LGOLGBBMJHD)
		{
			num += 2;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBDLAEOIKNA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBDLAEOIKNA()
	{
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
			case 10u:
				if (KOEIEKEIHFI == null)
				{
					DOHHHKIDDEJ = new EJKHKBIHDOP();
				}
				NJLELAOLJLP.ReadMessage(DOHHHKIDDEJ);
				break;
			case 18u:
				if (JHBFGMCKEMA == null)
				{
					PLMEBHMAGNF = new LKLLHFJLLHI();
				}
				NJLELAOLJLP.ReadMessage(PLMEBHMAGNF);
				break;
			case 26u:
				JPBHENFAILP.AddEntriesFrom(ref NJLELAOLJLP, GCEMBEDKHDE);
				break;
			case 32u:
				HABPJCKEHLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				LAKHOHGFDJH.AddEntriesFrom(ref NJLELAOLJLP, MHHBMHMKDIC);
				break;
			case 50u:
				if (KJLDEMEDAIK == null)
				{
					ICDAEEJBBPI = new FDMMKOAFLHI();
				}
				NJLELAOLJLP.ReadMessage(ICDAEEJBBPI);
				break;
			case 56u:
				LGOLGBBMJHD = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				OKDJILPKGKL = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OBDLAEOIKNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KOEIEKEIHFI != null)
		{
			if (KOEIEKEIHFI == null)
			{
				DOHHHKIDDEJ = new EJKHKBIHDOP();
			}
			DOHHHKIDDEJ.MergeFrom(FAGMGGJEEDO.DOHHHKIDDEJ);
		}
		if (FAGMGGJEEDO.JHBFGMCKEMA != null)
		{
			if (JHBFGMCKEMA == null)
			{
				PLMEBHMAGNF = new LKLLHFJLLHI();
			}
			PLMEBHMAGNF.MergeFrom(FAGMGGJEEDO.PLMEBHMAGNF);
		}
		JPBHENFAILP.Add(FAGMGGJEEDO.JPBHENFAILP);
		if (FAGMGGJEEDO.HABPJCKEHLO != 0)
		{
			HABPJCKEHLO = FAGMGGJEEDO.HABPJCKEHLO;
		}
		LAKHOHGFDJH.Add(FAGMGGJEEDO.LAKHOHGFDJH);
		if (FAGMGGJEEDO.KJLDEMEDAIK != null)
		{
			if (KJLDEMEDAIK == null)
			{
				ICDAEEJBBPI = new FDMMKOAFLHI();
			}
			ICDAEEJBBPI.MergeFrom(FAGMGGJEEDO.ICDAEEJBBPI);
		}
		if (FAGMGGJEEDO.LGOLGBBMJHD)
		{
			LGOLGBBMJHD = FAGMGGJEEDO.LGOLGBBMJHD;
		}
		if (FAGMGGJEEDO.OKDJILPKGKL != 0)
		{
			OKDJILPKGKL = FAGMGGJEEDO.OKDJILPKGKL;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KOEIEKEIHFI != null)
		{
			num ^= DOHHHKIDDEJ.GetHashCode();
		}
		if (JHBFGMCKEMA != null)
		{
			num ^= PLMEBHMAGNF.GetHashCode();
		}
		num ^= CJFIBLPMPJH.GetHashCode();
		if (HABPJCKEHLO != 0)
		{
			num ^= HABPJCKEHLO.GetHashCode();
		}
		num ^= EGPGAHEBPAC.GetHashCode();
		if (KJLDEMEDAIK != null)
		{
			num ^= ICDAEEJBBPI.GetHashCode();
		}
		if (LGOLGBBMJHD)
		{
			num ^= LGOLGBBMJHD.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OBDLAEOIKNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(DOHHHKIDDEJ, FAGMGGJEEDO.DOHHHKIDDEJ))
		{
			return false;
		}
		if (!object.Equals(PLMEBHMAGNF, FAGMGGJEEDO.PLMEBHMAGNF))
		{
			return false;
		}
		if (!CJFIBLPMPJH.Equals(FAGMGGJEEDO.CJFIBLPMPJH))
		{
			return false;
		}
		if (HABPJCKEHLO != FAGMGGJEEDO.HABPJCKEHLO)
		{
			return false;
		}
		if (!EGPGAHEBPAC.Equals(FAGMGGJEEDO.EGPGAHEBPAC))
		{
			return false;
		}
		if (!object.Equals(ICDAEEJBBPI, FAGMGGJEEDO.ICDAEEJBBPI))
		{
			return false;
		}
		if (LGOLGBBMJHD != FAGMGGJEEDO.LGOLGBBMJHD)
		{
			return false;
		}
		if (OKDJILPKGKL != FAGMGGJEEDO.OKDJILPKGKL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KOEIEKEIHFI != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(DOHHHKIDDEJ);
		}
		if (JHBFGMCKEMA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(PLMEBHMAGNF);
		}
		JPBHENFAILP.WriteTo(ref PIDKCNDGKEF, GCEMBEDKHDE);
		if (HABPJCKEHLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HABPJCKEHLO);
		}
		LAKHOHGFDJH.WriteTo(ref PIDKCNDGKEF, MHHBMHMKDIC);
		if (KJLDEMEDAIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ICDAEEJBBPI);
		}
		if (LGOLGBBMJHD)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(LGOLGBBMJHD);
		}
		if (OKDJILPKGKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(OKDJILPKGKL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public OBDLAEOIKNA Clone()
	{
		return new OBDLAEOIKNA(this);
	}
}
