using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PHOMDGCENGE : IMessage<PHOMDGCENGE>, IMessage, IEquatable<PHOMDGCENGE>, IDeepCloneable<PHOMDGCENGE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PHOMDGCENGE> MMNJJHHIGGP = new MessageParser<PHOMDGCENGE>(() => new PHOMDGCENGE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int HICFOOOHBNE = 2;

	private bool OJOPBDBEOMN;

	public const int KDFOIHFAAOO = 3;

	private uint NPLLNEFOLKK;

	public const int LOBJBGNCHPA = 4;

	private static readonly FieldCodec<uint> EJJEIBJGCHF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OCNLAJNNFIF = new RepeatedField<uint>();

	public const int PMGPFOBPPBJ = 6;

	private static readonly MapField<uint, uint>.Codec FHGLPCFLHDI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> CDKOIPEOELP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PHOMDGCENGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JGOPABKBGML
	{
		get
		{
			return OJOPBDBEOMN;
		}
		set
		{
			OJOPBDBEOMN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IFAGJBMDIEC
	{
		get
		{
			return NPLLNEFOLKK;
		}
		set
		{
			NPLLNEFOLKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PCDMDCIAPAO => OCNLAJNNFIF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HEGCDOHBGGG => CDKOIPEOELP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHOMDGCENGE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22132u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHOMDGCENGE Clone()
	{
		return new PHOMDGCENGE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (JGOPABKBGML)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(JGOPABKBGML);
		}
		if (IFAGJBMDIEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IFAGJBMDIEC);
		}
		OCNLAJNNFIF.WriteTo(ref PIDKCNDGKEF, EJJEIBJGCHF);
		CDKOIPEOELP.WriteTo(ref PIDKCNDGKEF, FHGLPCFLHDI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PHOMDGCENGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.JGOPABKBGML)
			{
				JGOPABKBGML = FAGMGGJEEDO.JGOPABKBGML;
			}
			if (FAGMGGJEEDO.IFAGJBMDIEC != 0)
			{
				IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
			}
			OCNLAJNNFIF.Add(FAGMGGJEEDO.OCNLAJNNFIF);
			CDKOIPEOELP.Add(FAGMGGJEEDO.CDKOIPEOELP);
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
			case 8u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JGOPABKBGML = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				IFAGJBMDIEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				OCNLAJNNFIF.AddEntriesFrom(ref NJLELAOLJLP, EJJEIBJGCHF);
				break;
			case 50u:
				CDKOIPEOELP.AddEntriesFrom(ref NJLELAOLJLP, FHGLPCFLHDI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHOMDGCENGE(PHOMDGCENGE FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		OJOPBDBEOMN = FAGMGGJEEDO.OJOPBDBEOMN;
		NPLLNEFOLKK = FAGMGGJEEDO.NPLLNEFOLKK;
		OCNLAJNNFIF = FAGMGGJEEDO.OCNLAJNNFIF.Clone();
		CDKOIPEOELP = FAGMGGJEEDO.CDKOIPEOELP.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHOMDGCENGE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PHOMDGCENGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (JGOPABKBGML != FAGMGGJEEDO.JGOPABKBGML)
		{
			return false;
		}
		if (IFAGJBMDIEC != FAGMGGJEEDO.IFAGJBMDIEC)
		{
			return false;
		}
		if (!OCNLAJNNFIF.Equals(FAGMGGJEEDO.OCNLAJNNFIF))
		{
			return false;
		}
		if (!HEGCDOHBGGG.Equals(FAGMGGJEEDO.HEGCDOHBGGG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (JGOPABKBGML)
		{
			num += 2;
		}
		if (IFAGJBMDIEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAGJBMDIEC);
		}
		num += OCNLAJNNFIF.CalculateSize(EJJEIBJGCHF);
		num += CDKOIPEOELP.CalculateSize(FHGLPCFLHDI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (JGOPABKBGML)
		{
			num ^= JGOPABKBGML.GetHashCode();
		}
		if (IFAGJBMDIEC != 0)
		{
			num ^= IFAGJBMDIEC.GetHashCode();
		}
		num ^= OCNLAJNNFIF.GetHashCode();
		num ^= HEGCDOHBGGG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
