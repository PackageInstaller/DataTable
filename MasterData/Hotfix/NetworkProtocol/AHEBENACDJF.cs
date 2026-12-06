using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AHEBENACDJF : IMessage<AHEBENACDJF>, IMessage, IEquatable<AHEBENACDJF>, IDeepCloneable<AHEBENACDJF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AHEBENACDJF> MMNJJHHIGGP = new MessageParser<AHEBENACDJF>(() => new AHEBENACDJF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int JKIFANMGJHP = 2;

	private static readonly FieldCodec<uint> COCAEKHMIBP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JFODELPEEKN = new RepeatedField<uint>();

	public const int NINFINNNAFG = 3;

	private static readonly FieldCodec<uint> NOALHNEMIBI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PFLBNEPEIAG = new RepeatedField<uint>();

	public const int FALJDJMFDEP = 4;

	private static readonly FieldCodec<ABODIJCIPCF> EODKOOABNED = FieldCodec.ForMessage(34u, ABODIJCIPCF.IDHIIDONIOL);

	private readonly RepeatedField<ABODIJCIPCF> PLNKOGEGCOL = new RepeatedField<ABODIJCIPCF>();

	public const int IICHEEPEMPG = 5;

	private static readonly FieldCodec<ABODIJCIPCF> JGHABPEDFJP = FieldCodec.ForMessage(42u, ABODIJCIPCF.IDHIIDONIOL);

	private readonly RepeatedField<ABODIJCIPCF> MEMLMKLFLFE = new RepeatedField<ABODIJCIPCF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AHEBENACDJF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(44);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JJHDGILECMH => JFODELPEEKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NADAMEDAMIO => PFLBNEPEIAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ABODIJCIPCF> OOODJBMJMJI => PLNKOGEGCOL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ABODIJCIPCF> LFMMFFJKAGN => MEMLMKLFLFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHEBENACDJF(AHEBENACDJF FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JFODELPEEKN = FAGMGGJEEDO.JFODELPEEKN.Clone();
		PFLBNEPEIAG = FAGMGGJEEDO.PFLBNEPEIAG.Clone();
		PLNKOGEGCOL = FAGMGGJEEDO.PLNKOGEGCOL.Clone();
		MEMLMKLFLFE = FAGMGGJEEDO.MEMLMKLFLFE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AHEBENACDJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!JFODELPEEKN.Equals(FAGMGGJEEDO.JFODELPEEKN))
		{
			return false;
		}
		if (!PFLBNEPEIAG.Equals(FAGMGGJEEDO.PFLBNEPEIAG))
		{
			return false;
		}
		if (!PLNKOGEGCOL.Equals(FAGMGGJEEDO.PLNKOGEGCOL))
		{
			return false;
		}
		if (!MEMLMKLFLFE.Equals(FAGMGGJEEDO.MEMLMKLFLFE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AHEBENACDJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			JFODELPEEKN.Add(FAGMGGJEEDO.JFODELPEEKN);
			PFLBNEPEIAG.Add(FAGMGGJEEDO.PFLBNEPEIAG);
			PLNKOGEGCOL.Add(FAGMGGJEEDO.PLNKOGEGCOL);
			MEMLMKLFLFE.Add(FAGMGGJEEDO.MEMLMKLFLFE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHEBENACDJF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		JFODELPEEKN.WriteTo(ref PIDKCNDGKEF, COCAEKHMIBP);
		PFLBNEPEIAG.WriteTo(ref PIDKCNDGKEF, NOALHNEMIBI);
		PLNKOGEGCOL.WriteTo(ref PIDKCNDGKEF, EODKOOABNED);
		MEMLMKLFLFE.WriteTo(ref PIDKCNDGKEF, JGHABPEDFJP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += JFODELPEEKN.CalculateSize(COCAEKHMIBP);
		num += PFLBNEPEIAG.CalculateSize(NOALHNEMIBI);
		num += PLNKOGEGCOL.CalculateSize(EODKOOABNED);
		num += MEMLMKLFLFE.CalculateSize(JGHABPEDFJP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10457u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHEBENACDJF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AHEBENACDJF Clone()
	{
		return new AHEBENACDJF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= JFODELPEEKN.GetHashCode();
		num ^= PFLBNEPEIAG.GetHashCode();
		num ^= PLNKOGEGCOL.GetHashCode();
		num ^= MEMLMKLFLFE.GetHashCode();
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JFODELPEEKN.AddEntriesFrom(ref NJLELAOLJLP, COCAEKHMIBP);
				break;
			case 24u:
			case 26u:
				PFLBNEPEIAG.AddEntriesFrom(ref NJLELAOLJLP, NOALHNEMIBI);
				break;
			case 34u:
				PLNKOGEGCOL.AddEntriesFrom(ref NJLELAOLJLP, EODKOOABNED);
				break;
			case 42u:
				MEMLMKLFLFE.AddEntriesFrom(ref NJLELAOLJLP, JGHABPEDFJP);
				break;
			}
		}
	}
}
