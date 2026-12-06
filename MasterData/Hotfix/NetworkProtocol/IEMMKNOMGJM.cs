using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IEMMKNOMGJM : IMessage<IEMMKNOMGJM>, IMessage, IEquatable<IEMMKNOMGJM>, IDeepCloneable<IEMMKNOMGJM>, IBufferMessage
{
	private static readonly MessageParser<IEMMKNOMGJM> MMNJJHHIGGP = new MessageParser<IEMMKNOMGJM>(() => new IEMMKNOMGJM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJCMNFHNIKP = 1;

	private CEAEFDODDFO MAAOHANENIJ;

	public const int KNAAPMHBHDA = 5;

	private GHAIJHLMINJ LDBCLKEICOM;

	public const int LHGFICFKKLG = 7;

	private LFDNCDBCDAB GJJHHMAPPLN;

	public const int GNMNBFNMNBA = 9;

	private LFDNCDBCDAB DMMAKCABIPK;

	public const int FMOIIJMABOJ = 8;

	private LFDNCDBCDAB FFDPNEMJJPJ;

	public const int IHMMMIEBNCH = 4;

	private uint GFKDJGKEPLO;

	public const int HCOHDKJEGLB = 10;

	private static readonly FieldCodec<ulong> DIAIMPANCCB = FieldCodec.ForUInt64(82u);

	private readonly RepeatedField<ulong> KDMHOCADNGI = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IEMMKNOMGJM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEAEFDODDFO AFALBEJNOGK
	{
		get
		{
			return MAAOHANENIJ;
		}
		set
		{
			MAAOHANENIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHAIJHLMINJ GOKKPHDNOII
	{
		get
		{
			return LDBCLKEICOM;
		}
		set
		{
			LDBCLKEICOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB PONHBJHPIAP
	{
		get
		{
			return GJJHHMAPPLN;
		}
		set
		{
			GJJHHMAPPLN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LFDNCDBCDAB BKHPHPEPNJJ
	{
		get
		{
			return DMMAKCABIPK;
		}
		set
		{
			DMMAKCABIPK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB OCCGECDCILC
	{
		get
		{
			return FFDPNEMJJPJ;
		}
		set
		{
			FFDPNEMJJPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GDLGPGPGPIA
	{
		get
		{
			return GFKDJGKEPLO;
		}
		set
		{
			GFKDJGKEPLO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> HHPLEHHLHJN => KDMHOCADNGI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEMMKNOMGJM(IEMMKNOMGJM FAGMGGJEEDO)
		: this()
	{
		MAAOHANENIJ = ((FAGMGGJEEDO.MAAOHANENIJ != null) ? FAGMGGJEEDO.MAAOHANENIJ.Clone() : null);
		LDBCLKEICOM = ((FAGMGGJEEDO.LDBCLKEICOM != null) ? FAGMGGJEEDO.LDBCLKEICOM.Clone() : null);
		GJJHHMAPPLN = ((FAGMGGJEEDO.GJJHHMAPPLN != null) ? FAGMGGJEEDO.GJJHHMAPPLN.Clone() : null);
		DMMAKCABIPK = ((FAGMGGJEEDO.DMMAKCABIPK != null) ? FAGMGGJEEDO.DMMAKCABIPK.Clone() : null);
		FFDPNEMJJPJ = ((FAGMGGJEEDO.FFDPNEMJJPJ != null) ? FAGMGGJEEDO.FFDPNEMJJPJ.Clone() : null);
		GFKDJGKEPLO = FAGMGGJEEDO.GFKDJGKEPLO;
		KDMHOCADNGI = FAGMGGJEEDO.KDMHOCADNGI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MAAOHANENIJ != null)
		{
			num ^= AFALBEJNOGK.GetHashCode();
		}
		if (LDBCLKEICOM != null)
		{
			num ^= GOKKPHDNOII.GetHashCode();
		}
		if (GJJHHMAPPLN != null)
		{
			num ^= PONHBJHPIAP.GetHashCode();
		}
		if (DMMAKCABIPK != null)
		{
			num ^= BKHPHPEPNJJ.GetHashCode();
		}
		if (FFDPNEMJJPJ != null)
		{
			num ^= OCCGECDCILC.GetHashCode();
		}
		if (GDLGPGPGPIA != 0)
		{
			num ^= GDLGPGPGPIA.GetHashCode();
		}
		num ^= KDMHOCADNGI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				if (MAAOHANENIJ == null)
				{
					AFALBEJNOGK = new CEAEFDODDFO();
				}
				NJLELAOLJLP.ReadMessage(AFALBEJNOGK);
				break;
			case 32u:
				GDLGPGPGPIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (LDBCLKEICOM == null)
				{
					GOKKPHDNOII = new GHAIJHLMINJ();
				}
				NJLELAOLJLP.ReadMessage(GOKKPHDNOII);
				break;
			case 58u:
				if (GJJHHMAPPLN == null)
				{
					PONHBJHPIAP = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(PONHBJHPIAP);
				break;
			case 66u:
				if (FFDPNEMJJPJ == null)
				{
					OCCGECDCILC = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(OCCGECDCILC);
				break;
			case 74u:
				if (DMMAKCABIPK == null)
				{
					BKHPHPEPNJJ = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(BKHPHPEPNJJ);
				break;
			case 80u:
			case 82u:
				KDMHOCADNGI.AddEntriesFrom(ref NJLELAOLJLP, DIAIMPANCCB);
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
	public bool Equals(IEMMKNOMGJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(AFALBEJNOGK, FAGMGGJEEDO.AFALBEJNOGK))
		{
			return false;
		}
		if (!object.Equals(GOKKPHDNOII, FAGMGGJEEDO.GOKKPHDNOII))
		{
			return false;
		}
		if (!object.Equals(PONHBJHPIAP, FAGMGGJEEDO.PONHBJHPIAP))
		{
			return false;
		}
		if (!object.Equals(BKHPHPEPNJJ, FAGMGGJEEDO.BKHPHPEPNJJ))
		{
			return false;
		}
		if (!object.Equals(OCCGECDCILC, FAGMGGJEEDO.OCCGECDCILC))
		{
			return false;
		}
		if (GDLGPGPGPIA != FAGMGGJEEDO.GDLGPGPGPIA)
		{
			return false;
		}
		if (!KDMHOCADNGI.Equals(FAGMGGJEEDO.KDMHOCADNGI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEMMKNOMGJM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MAAOHANENIJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFALBEJNOGK);
		}
		if (LDBCLKEICOM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOKKPHDNOII);
		}
		if (GJJHHMAPPLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PONHBJHPIAP);
		}
		if (DMMAKCABIPK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKHPHPEPNJJ);
		}
		if (FFDPNEMJJPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCCGECDCILC);
		}
		if (GDLGPGPGPIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDLGPGPGPIA);
		}
		num += KDMHOCADNGI.CalculateSize(DIAIMPANCCB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEMMKNOMGJM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IEMMKNOMGJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MAAOHANENIJ != null)
		{
			if (MAAOHANENIJ == null)
			{
				AFALBEJNOGK = new CEAEFDODDFO();
			}
			AFALBEJNOGK.MergeFrom(FAGMGGJEEDO.AFALBEJNOGK);
		}
		if (FAGMGGJEEDO.LDBCLKEICOM != null)
		{
			if (LDBCLKEICOM == null)
			{
				GOKKPHDNOII = new GHAIJHLMINJ();
			}
			GOKKPHDNOII.MergeFrom(FAGMGGJEEDO.GOKKPHDNOII);
		}
		if (FAGMGGJEEDO.GJJHHMAPPLN != null)
		{
			if (GJJHHMAPPLN == null)
			{
				PONHBJHPIAP = new LFDNCDBCDAB();
			}
			PONHBJHPIAP.MergeFrom(FAGMGGJEEDO.PONHBJHPIAP);
		}
		if (FAGMGGJEEDO.DMMAKCABIPK != null)
		{
			if (DMMAKCABIPK == null)
			{
				BKHPHPEPNJJ = new LFDNCDBCDAB();
			}
			BKHPHPEPNJJ.MergeFrom(FAGMGGJEEDO.BKHPHPEPNJJ);
		}
		if (FAGMGGJEEDO.FFDPNEMJJPJ != null)
		{
			if (FFDPNEMJJPJ == null)
			{
				OCCGECDCILC = new LFDNCDBCDAB();
			}
			OCCGECDCILC.MergeFrom(FAGMGGJEEDO.OCCGECDCILC);
		}
		if (FAGMGGJEEDO.GDLGPGPGPIA != 0)
		{
			GDLGPGPGPIA = FAGMGGJEEDO.GDLGPGPGPIA;
		}
		KDMHOCADNGI.Add(FAGMGGJEEDO.KDMHOCADNGI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MAAOHANENIJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(AFALBEJNOGK);
		}
		if (GDLGPGPGPIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GDLGPGPGPIA);
		}
		if (LDBCLKEICOM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GOKKPHDNOII);
		}
		if (GJJHHMAPPLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PONHBJHPIAP);
		}
		if (FFDPNEMJJPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(OCCGECDCILC);
		}
		if (DMMAKCABIPK != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(BKHPHPEPNJJ);
		}
		KDMHOCADNGI.WriteTo(ref PIDKCNDGKEF, DIAIMPANCCB);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEMMKNOMGJM Clone()
	{
		return new IEMMKNOMGJM(this);
	}
}
