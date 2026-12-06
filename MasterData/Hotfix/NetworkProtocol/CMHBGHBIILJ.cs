using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class CMHBGHBIILJ : IMessage<CMHBGHBIILJ>, IMessage, IEquatable<CMHBGHBIILJ>, IDeepCloneable<CMHBGHBIILJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CMHBGHBIILJ> MMNJJHHIGGP = new MessageParser<CMHBGHBIILJ>(() => new CMHBGHBIILJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KABCJDMEANE = 1;

	private static readonly FieldCodec<DKKCFKMMLAF> CKDFNGMAMCA = FieldCodec.ForMessage(10u, DKKCFKMMLAF.IDHIIDONIOL);

	private readonly RepeatedField<DKKCFKMMLAF> MNKFNLNMKAD = new RepeatedField<DKKCFKMMLAF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CMHBGHBIILJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneGunReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<DKKCFKMMLAF> ACIDBBLGGGK => MNKFNLNMKAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CMHBGHBIILJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MNKFNLNMKAD.Add(FAGMGGJEEDO.MNKFNLNMKAD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21018u;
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
		MNKFNLNMKAD.WriteTo(ref PIDKCNDGKEF, CKDFNGMAMCA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MNKFNLNMKAD.CalculateSize(CKDFNGMAMCA);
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
		return Equals(FAGMGGJEEDO as CMHBGHBIILJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMHBGHBIILJ(CMHBGHBIILJ FAGMGGJEEDO)
		: this()
	{
		MNKFNLNMKAD = FAGMGGJEEDO.MNKFNLNMKAD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CMHBGHBIILJ FAGMGGJEEDO)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CMHBGHBIILJ Clone()
	{
		return new CMHBGHBIILJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MNKFNLNMKAD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMHBGHBIILJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				MNKFNLNMKAD.AddEntriesFrom(ref NJLELAOLJLP, CKDFNGMAMCA);
			}
		}
	}
}
