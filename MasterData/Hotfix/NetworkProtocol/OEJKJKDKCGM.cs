using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class OEJKJKDKCGM : IMessage<OEJKJKDKCGM>, IMessage, IEquatable<OEJKJKDKCGM>, IDeepCloneable<OEJKJKDKCGM>, IBufferMessage
{
	private static readonly MessageParser<OEJKJKDKCGM> MMNJJHHIGGP = new MessageParser<OEJKJKDKCGM>(() => new OEJKJKDKCGM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int CINGHGMDDEL = 2;

	private GOKKBKJGFBI NGHMAPOEKGI;

	public const int LGKBPACPHND = 3;

	private static readonly FieldCodec<uint> FGOLPBMCGMA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AHJLHMFCEFM = new RepeatedField<uint>();

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 5;

	private uint ECDFHGINCPC;

	public const int JNCMKOEFAHA = 6;

	private static readonly FieldCodec<uint> FLPJGNFPCPL = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> PMIKHPJFPHG = new RepeatedField<uint>();

	public const int BKPKBAJKEBJ = 7;

	private static readonly FieldCodec<uint> AMEPPDPKJGK = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CDENKKJICPH = new RepeatedField<uint>();

	public const int KKJGICIJFBH = 8;

	private static readonly FieldCodec<uint> EKIJEFJENLA = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> KEMACHENKHI = new RepeatedField<uint>();

	public const int KIAKMIKCHMP = 9;

	private static readonly FieldCodec<uint> GNPHABDLGPE = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> JNCEDCCPGCI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OEJKJKDKCGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(30);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOKKBKJGFBI GEBEJOJPCBN
	{
		get
		{
			return NGHMAPOEKGI;
		}
		set
		{
			NGHMAPOEKGI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BKJLMNHHODF => AHJLHMFCEFM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LDDMGHHIEPM => PMIKHPJFPHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AFCJNMJPIJP => CDENKKJICPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EOKNMNJNLHK => KEMACHENKHI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BDAAMKBLNPL => JNCEDCCPGCI;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEJKJKDKCGM(OEJKJKDKCGM FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		NGHMAPOEKGI = ((FAGMGGJEEDO.NGHMAPOEKGI != null) ? FAGMGGJEEDO.NGHMAPOEKGI.Clone() : null);
		AHJLHMFCEFM = FAGMGGJEEDO.AHJLHMFCEFM.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		PMIKHPJFPHG = FAGMGGJEEDO.PMIKHPJFPHG.Clone();
		CDENKKJICPH = FAGMGGJEEDO.CDENKKJICPH.Clone();
		KEMACHENKHI = FAGMGGJEEDO.KEMACHENKHI.Clone();
		JNCEDCCPGCI = FAGMGGJEEDO.JNCEDCCPGCI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OEJKJKDKCGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!object.Equals(GEBEJOJPCBN, FAGMGGJEEDO.GEBEJOJPCBN))
		{
			return false;
		}
		if (!AHJLHMFCEFM.Equals(FAGMGGJEEDO.AHJLHMFCEFM))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (!PMIKHPJFPHG.Equals(FAGMGGJEEDO.PMIKHPJFPHG))
		{
			return false;
		}
		if (!CDENKKJICPH.Equals(FAGMGGJEEDO.CDENKKJICPH))
		{
			return false;
		}
		if (!KEMACHENKHI.Equals(FAGMGGJEEDO.KEMACHENKHI))
		{
			return false;
		}
		if (!JNCEDCCPGCI.Equals(FAGMGGJEEDO.JNCEDCCPGCI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEJKJKDKCGM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (NGHMAPOEKGI != null)
		{
			num ^= GEBEJOJPCBN.GetHashCode();
		}
		num ^= AHJLHMFCEFM.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		num ^= PMIKHPJFPHG.GetHashCode();
		num ^= CDENKKJICPH.GetHashCode();
		num ^= KEMACHENKHI.GetHashCode();
		num ^= JNCEDCCPGCI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEJKJKDKCGM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (NGHMAPOEKGI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GEBEJOJPCBN);
		}
		AHJLHMFCEFM.WriteTo(ref PIDKCNDGKEF, FGOLPBMCGMA);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		PMIKHPJFPHG.WriteTo(ref PIDKCNDGKEF, FLPJGNFPCPL);
		CDENKKJICPH.WriteTo(ref PIDKCNDGKEF, AMEPPDPKJGK);
		KEMACHENKHI.WriteTo(ref PIDKCNDGKEF, EKIJEFJENLA);
		JNCEDCCPGCI.WriteTo(ref PIDKCNDGKEF, GNPHABDLGPE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OEJKJKDKCGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.NGHMAPOEKGI != null)
		{
			if (NGHMAPOEKGI == null)
			{
				GEBEJOJPCBN = new GOKKBKJGFBI();
			}
			GEBEJOJPCBN.MergeFrom(FAGMGGJEEDO.GEBEJOJPCBN);
		}
		AHJLHMFCEFM.Add(FAGMGGJEEDO.AHJLHMFCEFM);
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		PMIKHPJFPHG.Add(FAGMGGJEEDO.PMIKHPJFPHG);
		CDENKKJICPH.Add(FAGMGGJEEDO.CDENKKJICPH);
		KEMACHENKHI.Add(FAGMGGJEEDO.KEMACHENKHI);
		JNCEDCCPGCI.Add(FAGMGGJEEDO.JNCEDCCPGCI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEJKJKDKCGM Clone()
	{
		return new OEJKJKDKCGM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (NGHMAPOEKGI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GEBEJOJPCBN);
		}
		num += AHJLHMFCEFM.CalculateSize(FGOLPBMCGMA);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		num += PMIKHPJFPHG.CalculateSize(FLPJGNFPCPL);
		num += CDENKKJICPH.CalculateSize(AMEPPDPKJGK);
		num += KEMACHENKHI.CalculateSize(EKIJEFJENLA);
		num += JNCEDCCPGCI.CalculateSize(GNPHABDLGPE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (NGHMAPOEKGI == null)
				{
					GEBEJOJPCBN = new GOKKBKJGFBI();
				}
				NJLELAOLJLP.ReadMessage(GEBEJOJPCBN);
				break;
			case 24u:
			case 26u:
				AHJLHMFCEFM.AddEntriesFrom(ref NJLELAOLJLP, FGOLPBMCGMA);
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				PMIKHPJFPHG.AddEntriesFrom(ref NJLELAOLJLP, FLPJGNFPCPL);
				break;
			case 56u:
			case 58u:
				CDENKKJICPH.AddEntriesFrom(ref NJLELAOLJLP, AMEPPDPKJGK);
				break;
			case 64u:
			case 66u:
				KEMACHENKHI.AddEntriesFrom(ref NJLELAOLJLP, EKIJEFJENLA);
				break;
			case 72u:
			case 74u:
				JNCEDCCPGCI.AddEntriesFrom(ref NJLELAOLJLP, GNPHABDLGPE);
				break;
			}
		}
	}
}
