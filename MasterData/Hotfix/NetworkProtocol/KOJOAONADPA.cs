using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KOJOAONADPA : IMessage<KOJOAONADPA>, IMessage, IEquatable<KOJOAONADPA>, IDeepCloneable<KOJOAONADPA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KOJOAONADPA> MMNJJHHIGGP = new MessageParser<KOJOAONADPA>(() => new KOJOAONADPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IDDNPEIEHDO = 1;

	private ulong CMKHAPCDGJO;

	public const int OHPAHHNAPFA = 2;

	private static readonly FieldCodec<PKGAMGGALAG> BPDAOKHGMDL = FieldCodec.ForMessage(18u, PKGAMGGALAG.IDHIIDONIOL);

	private readonly RepeatedField<PKGAMGGALAG> JLIJHAEAKIK = new RepeatedField<PKGAMGGALAG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KOJOAONADPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DGJFHJJCANC.AJBGJDMNCDO.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JAKBEEPLLGA
	{
		get
		{
			return CMKHAPCDGJO;
		}
		set
		{
			CMKHAPCDGJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PKGAMGGALAG> KJMIGODKNEA => JLIJHAEAKIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOJOAONADPA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JAKBEEPLLGA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(JAKBEEPLLGA);
		}
		JLIJHAEAKIK.WriteTo(ref PIDKCNDGKEF, BPDAOKHGMDL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KOJOAONADPA Clone()
	{
		return new KOJOAONADPA(this);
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
				JAKBEEPLLGA = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				JLIJHAEAKIK.AddEntriesFrom(ref NJLELAOLJLP, BPDAOKHGMDL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KOJOAONADPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JAKBEEPLLGA != 0L)
			{
				JAKBEEPLLGA = FAGMGGJEEDO.JAKBEEPLLGA;
			}
			JLIJHAEAKIK.Add(FAGMGGJEEDO.JLIJHAEAKIK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JAKBEEPLLGA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JAKBEEPLLGA);
		}
		num += JLIJHAEAKIK.CalculateSize(BPDAOKHGMDL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 1205u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KOJOAONADPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JAKBEEPLLGA != FAGMGGJEEDO.JAKBEEPLLGA)
		{
			return false;
		}
		if (!JLIJHAEAKIK.Equals(FAGMGGJEEDO.JLIJHAEAKIK))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JAKBEEPLLGA != 0L)
		{
			num ^= JAKBEEPLLGA.GetHashCode();
		}
		num ^= JLIJHAEAKIK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KOJOAONADPA(KOJOAONADPA FAGMGGJEEDO)
		: this()
	{
		CMKHAPCDGJO = FAGMGGJEEDO.CMKHAPCDGJO;
		JLIJHAEAKIK = FAGMGGJEEDO.JLIJHAEAKIK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KOJOAONADPA()
	{
	}
}
