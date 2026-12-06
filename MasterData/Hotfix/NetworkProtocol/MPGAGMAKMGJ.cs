using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MPGAGMAKMGJ : IMessage<MPGAGMAKMGJ>, IMessage, IEquatable<MPGAGMAKMGJ>, IDeepCloneable<MPGAGMAKMGJ>, IBufferMessage
{
	private static readonly MessageParser<MPGAGMAKMGJ> MMNJJHHIGGP = new MessageParser<MPGAGMAKMGJ>(() => new MPGAGMAKMGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DMOJCIAFCAD = 9;

	private uint AJKLBGBADNH;

	public const int LGJGEALGIBK = 15;

	private uint JCGGNJMJEHE;

	public const int MKGEMJOFJCO = 12;

	private uint EIDNBGPJECN;

	public const int FBLLLCKLEOJ = 1;

	private static readonly MapField<uint, JHPIHPOECFM>.Codec CLDDPJOGFGO = new MapField<uint, JHPIHPOECFM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JHPIHPOECFM.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JHPIHPOECFM> LBGOLBIDGEN = new MapField<uint, JHPIHPOECFM>();

	public const int DKAMLGPCAON = 16;

	private bool DFOPBLMJJKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MPGAGMAKMGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DOHHNOFLCOA
	{
		get
		{
			return AJKLBGBADNH;
		}
		set
		{
			AJKLBGBADNH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NFDFIGIEGLN
	{
		get
		{
			return EIDNBGPJECN;
		}
		set
		{
			EIDNBGPJECN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JHPIHPOECFM> EGHIPNALKMC => LBGOLBIDGEN;

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HGOLLIJAOMA
	{
		get
		{
			return DFOPBLMJJKN;
		}
		set
		{
			DFOPBLMJJKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DOHHNOFLCOA != 0)
		{
			num ^= DOHHNOFLCOA.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (NFDFIGIEGLN != 0)
		{
			num ^= NFDFIGIEGLN.GetHashCode();
		}
		num ^= EGHIPNALKMC.GetHashCode();
		if (HGOLLIJAOMA)
		{
			num ^= HGOLLIJAOMA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LBGOLBIDGEN.WriteTo(ref PIDKCNDGKEF, CLDDPJOGFGO);
		if (DOHHNOFLCOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DOHHNOFLCOA);
		}
		if (NFDFIGIEGLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NFDFIGIEGLN);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (HGOLLIJAOMA)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteBool(HGOLLIJAOMA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MPGAGMAKMGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DOHHNOFLCOA != FAGMGGJEEDO.DOHHNOFLCOA)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (NFDFIGIEGLN != FAGMGGJEEDO.NFDFIGIEGLN)
		{
			return false;
		}
		if (!EGHIPNALKMC.Equals(FAGMGGJEEDO.EGHIPNALKMC))
		{
			return false;
		}
		if (HGOLLIJAOMA != FAGMGGJEEDO.HGOLLIJAOMA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPGAGMAKMGJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
	public MPGAGMAKMGJ(MPGAGMAKMGJ FAGMGGJEEDO)
		: this()
	{
		AJKLBGBADNH = FAGMGGJEEDO.AJKLBGBADNH;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		EIDNBGPJECN = FAGMGGJEEDO.EIDNBGPJECN;
		LBGOLBIDGEN = FAGMGGJEEDO.LBGOLBIDGEN.Clone();
		DFOPBLMJJKN = FAGMGGJEEDO.DFOPBLMJJKN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DOHHNOFLCOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOHHNOFLCOA);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (NFDFIGIEGLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFDFIGIEGLN);
		}
		num += LBGOLBIDGEN.CalculateSize(CLDDPJOGFGO);
		if (HGOLLIJAOMA)
		{
			num += 3;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPGAGMAKMGJ Clone()
	{
		return new MPGAGMAKMGJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPGAGMAKMGJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MPGAGMAKMGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DOHHNOFLCOA != 0)
			{
				DOHHNOFLCOA = FAGMGGJEEDO.DOHHNOFLCOA;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.NFDFIGIEGLN != 0)
			{
				NFDFIGIEGLN = FAGMGGJEEDO.NFDFIGIEGLN;
			}
			LBGOLBIDGEN.Add(FAGMGGJEEDO.LBGOLBIDGEN);
			if (FAGMGGJEEDO.HGOLLIJAOMA)
			{
				HGOLLIJAOMA = FAGMGGJEEDO.HGOLLIJAOMA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				LBGOLBIDGEN.AddEntriesFrom(ref NJLELAOLJLP, CLDDPJOGFGO);
				break;
			case 72u:
				DOHHNOFLCOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				NFDFIGIEGLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				HGOLLIJAOMA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
