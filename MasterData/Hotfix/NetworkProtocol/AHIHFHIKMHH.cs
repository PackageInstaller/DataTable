using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AHIHFHIKMHH : IMessage<AHIHFHIKMHH>, IMessage, IEquatable<AHIHFHIKMHH>, IDeepCloneable<AHIHFHIKMHH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AHIHFHIKMHH> MMNJJHHIGGP = new MessageParser<AHIHFHIKMHH>(() => new AHIHFHIKMHH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KABCJDMEANE = 1;

	private static readonly FieldCodec<PBFKEBDAPEC> CKDFNGMAMCA = FieldCodec.ForMessage(10u, PBFKEBDAPEC.IDHIIDONIOL);

	private readonly RepeatedField<PBFKEBDAPEC> MNKFNLNMKAD = new RepeatedField<PBFKEBDAPEC>();

	public const int BNBJJDONLGG = 2;

	private static readonly MapField<uint, uint>.Codec COIINDLNINJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> JJOMMLJLEMJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AHIHFHIKMHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PBFKEBDAPEC> ACIDBBLGGGK => MNKFNLNMKAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CIONHHIPDAC => JJOMMLJLEMJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHIHFHIKMHH(AHIHFHIKMHH FAGMGGJEEDO)
		: this()
	{
		MNKFNLNMKAD = FAGMGGJEEDO.MNKFNLNMKAD.Clone();
		JJOMMLJLEMJ = FAGMGGJEEDO.JJOMMLJLEMJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11021u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MNKFNLNMKAD.CalculateSize(CKDFNGMAMCA);
		num += JJOMMLJLEMJ.CalculateSize(COIINDLNINJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AHIHFHIKMHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MNKFNLNMKAD.Equals(FAGMGGJEEDO.MNKFNLNMKAD))
		{
			return false;
		}
		if (!CIONHHIPDAC.Equals(FAGMGGJEEDO.CIONHHIPDAC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AHIHFHIKMHH Clone()
	{
		return new AHIHFHIKMHH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHIHFHIKMHH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				MNKFNLNMKAD.AddEntriesFrom(ref NJLELAOLJLP, CKDFNGMAMCA);
				break;
			case 18u:
				JJOMMLJLEMJ.AddEntriesFrom(ref NJLELAOLJLP, COIINDLNINJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MNKFNLNMKAD.WriteTo(ref PIDKCNDGKEF, CKDFNGMAMCA);
		JJOMMLJLEMJ.WriteTo(ref PIDKCNDGKEF, COIINDLNINJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AHIHFHIKMHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MNKFNLNMKAD.Add(FAGMGGJEEDO.MNKFNLNMKAD);
			JJOMMLJLEMJ.Add(FAGMGGJEEDO.JJOMMLJLEMJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MNKFNLNMKAD.GetHashCode();
		num ^= CIONHHIPDAC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHIHFHIKMHH);
	}
}
