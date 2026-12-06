using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NLJPNEBGLJL : IMessage<NLJPNEBGLJL>, IMessage, IEquatable<NLJPNEBGLJL>, IDeepCloneable<NLJPNEBGLJL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NLJPNEBGLJL> MMNJJHHIGGP = new MessageParser<NLJPNEBGLJL>(() => new NLJPNEBGLJL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LIMJGOOJELB = 1;

	private static readonly FieldCodec<MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC> GGCHOCPNJEC = FieldCodec.ForMessage(10u, MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC.IDHIIDONIOL);

	private readonly RepeatedField<MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC> BFMJDCHJIKG = new RepeatedField<MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NLJPNEBGLJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(109);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC> OAEKDPPHBAH => BFMJDCHJIKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BFMJDCHJIKG.CalculateSize(GGCHOCPNJEC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLJPNEBGLJL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLJPNEBGLJL Clone()
	{
		return new NLJPNEBGLJL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BFMJDCHJIKG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NLJPNEBGLJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BFMJDCHJIKG.Equals(FAGMGGJEEDO.BFMJDCHJIKG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BFMJDCHJIKG.WriteTo(ref PIDKCNDGKEF, GGCHOCPNJEC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				BFMJDCHJIKG.AddEntriesFrom(ref NJLELAOLJLP, GGCHOCPNJEC);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLJPNEBGLJL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLJPNEBGLJL(NLJPNEBGLJL FAGMGGJEEDO)
		: this()
	{
		BFMJDCHJIKG = FAGMGGJEEDO.BFMJDCHJIKG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 25006u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NLJPNEBGLJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BFMJDCHJIKG.Add(FAGMGGJEEDO.BFMJDCHJIKG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
