using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EGHEMKJJCAM : IMessage<EGHEMKJJCAM>, IMessage, IEquatable<EGHEMKJJCAM>, IDeepCloneable<EGHEMKJJCAM>, IBufferMessage
{
	private static readonly MessageParser<EGHEMKJJCAM> MMNJJHHIGGP = new MessageParser<EGHEMKJJCAM>(() => new EGHEMKJJCAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFLEHIOMHBP = 1;

	private static readonly FieldCodec<uint> BEBKJPADDMB = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LCHJDJJBNME = new RepeatedField<uint>();

	public const int BCAGMBNHOFL = 2;

	private uint ELBJDDJNDPJ;

	public const int POAMHHJLKPK = 3;

	private uint EJAJKCHBAIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EGHEMKJJCAM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MBKDIPHKEFF => LCHJDJJBNME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HMLOCELPAKD
	{
		get
		{
			return ELBJDDJNDPJ;
		}
		set
		{
			ELBJDDJNDPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OOPADFOEHKM
	{
		get
		{
			return EJAJKCHBAIK;
		}
		set
		{
			EJAJKCHBAIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCHJDJJBNME.GetHashCode();
		if (HMLOCELPAKD != 0)
		{
			num ^= HMLOCELPAKD.GetHashCode();
		}
		if (OOPADFOEHKM != 0)
		{
			num ^= OOPADFOEHKM.GetHashCode();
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
	public EGHEMKJJCAM Clone()
	{
		return new EGHEMKJJCAM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGHEMKJJCAM(EGHEMKJJCAM FAGMGGJEEDO)
		: this()
	{
		LCHJDJJBNME = FAGMGGJEEDO.LCHJDJJBNME.Clone();
		ELBJDDJNDPJ = FAGMGGJEEDO.ELBJDDJNDPJ;
		EJAJKCHBAIK = FAGMGGJEEDO.EJAJKCHBAIK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EGHEMKJJCAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCHJDJJBNME.Add(FAGMGGJEEDO.LCHJDJJBNME);
			if (FAGMGGJEEDO.HMLOCELPAKD != 0)
			{
				HMLOCELPAKD = FAGMGGJEEDO.HMLOCELPAKD;
			}
			if (FAGMGGJEEDO.OOPADFOEHKM != 0)
			{
				OOPADFOEHKM = FAGMGGJEEDO.OOPADFOEHKM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EGHEMKJJCAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCHJDJJBNME.Equals(FAGMGGJEEDO.LCHJDJJBNME))
		{
			return false;
		}
		if (HMLOCELPAKD != FAGMGGJEEDO.HMLOCELPAKD)
		{
			return false;
		}
		if (OOPADFOEHKM != FAGMGGJEEDO.OOPADFOEHKM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 10u:
				LCHJDJJBNME.AddEntriesFrom(ref NJLELAOLJLP, BEBKJPADDMB);
				break;
			case 16u:
				HMLOCELPAKD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OOPADFOEHKM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCHJDJJBNME.WriteTo(ref PIDKCNDGKEF, BEBKJPADDMB);
		if (HMLOCELPAKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HMLOCELPAKD);
		}
		if (OOPADFOEHKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OOPADFOEHKM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGHEMKJJCAM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGHEMKJJCAM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LCHJDJJBNME.CalculateSize(BEBKJPADDMB);
		if (HMLOCELPAKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMLOCELPAKD);
		}
		if (OOPADFOEHKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPADFOEHKM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
