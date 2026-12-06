using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBJAGEIJABJ : IMessage<JBJAGEIJABJ>, IMessage, IEquatable<JBJAGEIJABJ>, IDeepCloneable<JBJAGEIJABJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JBJAGEIJABJ> MMNJJHHIGGP = new MessageParser<JBJAGEIJABJ>(() => new JBJAGEIJABJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IDDNPEIEHDO = 1;

	private ulong CMKHAPCDGJO;

	public const int OHPAHHNAPFA = 2;

	private static readonly FieldCodec<PKGAMGGALAG> BPDAOKHGMDL = FieldCodec.ForMessage(18u, PKGAMGGALAG.IDHIIDONIOL);

	private readonly RepeatedField<PKGAMGGALAG> JLIJHAEAKIK = new RepeatedField<PKGAMGGALAG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JBJAGEIJABJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DGJFHJJCANC.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	public uint KGGCAEPMFHB()
	{
		return 1202u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBJAGEIJABJ(JBJAGEIJABJ FAGMGGJEEDO)
		: this()
	{
		CMKHAPCDGJO = FAGMGGJEEDO.CMKHAPCDGJO;
		JLIJHAEAKIK = FAGMGGJEEDO.JLIJHAEAKIK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBJAGEIJABJ Clone()
	{
		return new JBJAGEIJABJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBJAGEIJABJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBJAGEIJABJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JBJAGEIJABJ FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
	public bool Equals(JBJAGEIJABJ FAGMGGJEEDO)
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
}
