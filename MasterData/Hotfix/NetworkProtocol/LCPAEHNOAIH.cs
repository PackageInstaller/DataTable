using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCPAEHNOAIH : IMessage<LCPAEHNOAIH>, IMessage, IEquatable<LCPAEHNOAIH>, IDeepCloneable<LCPAEHNOAIH>, IBufferMessage
{
	private static readonly MessageParser<LCPAEHNOAIH> MMNJJHHIGGP = new MessageParser<LCPAEHNOAIH>(() => new LCPAEHNOAIH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFGGNAABDNO = 1;

	private uint LEFJACKMMLB;

	public const int CLCNCIJILLL = 2;

	private static readonly FieldCodec<DHANCALJHHC> JAHDEKGOLIA = FieldCodec.ForMessage(18u, DHANCALJHHC.IDHIIDONIOL);

	private readonly RepeatedField<DHANCALJHHC> JAHCAJPGKKC = new RepeatedField<DHANCALJHHC>();

	public const int IDDPMMJGKGP = 3;

	private long AIFMLGLFOKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LCPAEHNOAIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ILPBKBJOJJO
	{
		get
		{
			return LEFJACKMMLB;
		}
		set
		{
			LEFJACKMMLB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DHANCALJHHC> CGEIPFNNNGC => JAHCAJPGKKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KNJNPBAADPA
	{
		get
		{
			return AIFMLGLFOKN;
		}
		set
		{
			AIFMLGLFOKN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCPAEHNOAIH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LCPAEHNOAIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ILPBKBJOJJO != 0)
			{
				ILPBKBJOJJO = FAGMGGJEEDO.ILPBKBJOJJO;
			}
			JAHCAJPGKKC.Add(FAGMGGJEEDO.JAHCAJPGKKC);
			if (FAGMGGJEEDO.KNJNPBAADPA != 0L)
			{
				KNJNPBAADPA = FAGMGGJEEDO.KNJNPBAADPA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LCPAEHNOAIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ILPBKBJOJJO != FAGMGGJEEDO.ILPBKBJOJJO)
		{
			return false;
		}
		if (!JAHCAJPGKKC.Equals(FAGMGGJEEDO.JAHCAJPGKKC))
		{
			return false;
		}
		if (KNJNPBAADPA != FAGMGGJEEDO.KNJNPBAADPA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCPAEHNOAIH Clone()
	{
		return new LCPAEHNOAIH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ILPBKBJOJJO != 0)
		{
			num ^= ILPBKBJOJJO.GetHashCode();
		}
		num ^= JAHCAJPGKKC.GetHashCode();
		if (KNJNPBAADPA != 0L)
		{
			num ^= KNJNPBAADPA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 8u:
				ILPBKBJOJJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JAHCAJPGKKC.AddEntriesFrom(ref NJLELAOLJLP, JAHDEKGOLIA);
				break;
			case 24u:
				KNJNPBAADPA = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCPAEHNOAIH(LCPAEHNOAIH FAGMGGJEEDO)
		: this()
	{
		LEFJACKMMLB = FAGMGGJEEDO.LEFJACKMMLB;
		JAHCAJPGKKC = FAGMGGJEEDO.JAHCAJPGKKC.Clone();
		AIFMLGLFOKN = FAGMGGJEEDO.AIFMLGLFOKN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCPAEHNOAIH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ILPBKBJOJJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ILPBKBJOJJO);
		}
		JAHCAJPGKKC.WriteTo(ref PIDKCNDGKEF, JAHDEKGOLIA);
		if (KNJNPBAADPA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(KNJNPBAADPA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ILPBKBJOJJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILPBKBJOJJO);
		}
		num += JAHCAJPGKKC.CalculateSize(JAHDEKGOLIA);
		if (KNJNPBAADPA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KNJNPBAADPA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
