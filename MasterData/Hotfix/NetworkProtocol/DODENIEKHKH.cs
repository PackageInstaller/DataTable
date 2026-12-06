using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DODENIEKHKH : IMessage<DODENIEKHKH>, IMessage, IEquatable<DODENIEKHKH>, IDeepCloneable<DODENIEKHKH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DODENIEKHKH> MMNJJHHIGGP = new MessageParser<DODENIEKHKH>(() => new DODENIEKHKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int PLJEOCLHACP = 2;

	private bool OLDNAKMMHIL;

	public const int NPLDFFLMEFO = 3;

	private static readonly FieldCodec<HHMIHELLKCN> OOKFEIHPHHG = FieldCodec.ForMessage(26u, HHMIHELLKCN.IDHIIDONIOL);

	private readonly RepeatedField<HHMIHELLKCN> FLFFCKCJLNN = new RepeatedField<HHMIHELLKCN>();

	public const int KDFOIHFAAOO = 4;

	private uint NPLLNEFOLKK;

	public const int HALAFFGELJD = 5;

	private static readonly FieldCodec<NBCLEJGIAPP> NOHLOMOIKGO = FieldCodec.ForMessage(42u, NBCLEJGIAPP.IDHIIDONIOL);

	private readonly RepeatedField<NBCLEJGIAPP> OHCHGCAGFHP = new RepeatedField<NBCLEJGIAPP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DODENIEKHKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(33);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public bool COLCLFFJDDI
	{
		get
		{
			return OLDNAKMMHIL;
		}
		set
		{
			OLDNAKMMHIL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HHMIHELLKCN> AKPBPMDOOCA => FLFFCKCJLNN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NBCLEJGIAPP> MJFDPNPHDCJ => OHCHGCAGFHP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DODENIEKHKH Clone()
	{
		return new DODENIEKHKH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22146u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DODENIEKHKH FAGMGGJEEDO)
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
		if (COLCLFFJDDI != FAGMGGJEEDO.COLCLFFJDDI)
		{
			return false;
		}
		if (!FLFFCKCJLNN.Equals(FAGMGGJEEDO.FLFFCKCJLNN))
		{
			return false;
		}
		if (IFAGJBMDIEC != FAGMGGJEEDO.IFAGJBMDIEC)
		{
			return false;
		}
		if (!OHCHGCAGFHP.Equals(FAGMGGJEEDO.OHCHGCAGFHP))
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
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (COLCLFFJDDI)
		{
			num ^= COLCLFFJDDI.GetHashCode();
		}
		num ^= FLFFCKCJLNN.GetHashCode();
		if (IFAGJBMDIEC != 0)
		{
			num ^= IFAGJBMDIEC.GetHashCode();
		}
		num ^= OHCHGCAGFHP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				COLCLFFJDDI = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				FLFFCKCJLNN.AddEntriesFrom(ref NJLELAOLJLP, OOKFEIHPHHG);
				break;
			case 32u:
				IFAGJBMDIEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OHCHGCAGFHP.AddEntriesFrom(ref NJLELAOLJLP, NOHLOMOIKGO);
				break;
			}
		}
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
		if (COLCLFFJDDI)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(COLCLFFJDDI);
		}
		FLFFCKCJLNN.WriteTo(ref PIDKCNDGKEF, OOKFEIHPHHG);
		if (IFAGJBMDIEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IFAGJBMDIEC);
		}
		OHCHGCAGFHP.WriteTo(ref PIDKCNDGKEF, NOHLOMOIKGO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DODENIEKHKH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DODENIEKHKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.COLCLFFJDDI)
			{
				COLCLFFJDDI = FAGMGGJEEDO.COLCLFFJDDI;
			}
			FLFFCKCJLNN.Add(FAGMGGJEEDO.FLFFCKCJLNN);
			if (FAGMGGJEEDO.IFAGJBMDIEC != 0)
			{
				IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
			}
			OHCHGCAGFHP.Add(FAGMGGJEEDO.OHCHGCAGFHP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DODENIEKHKH(DODENIEKHKH FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		OLDNAKMMHIL = FAGMGGJEEDO.OLDNAKMMHIL;
		FLFFCKCJLNN = FAGMGGJEEDO.FLFFCKCJLNN.Clone();
		NPLLNEFOLKK = FAGMGGJEEDO.NPLLNEFOLKK;
		OHCHGCAGFHP = FAGMGGJEEDO.OHCHGCAGFHP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (COLCLFFJDDI)
		{
			num += 2;
		}
		num += FLFFCKCJLNN.CalculateSize(OOKFEIHPHHG);
		if (IFAGJBMDIEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAGJBMDIEC);
		}
		num += OHCHGCAGFHP.CalculateSize(NOHLOMOIKGO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DODENIEKHKH()
	{
	}
}
