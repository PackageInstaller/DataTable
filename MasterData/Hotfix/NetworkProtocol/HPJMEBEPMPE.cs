using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HPJMEBEPMPE : IMessage<HPJMEBEPMPE>, IMessage, IEquatable<HPJMEBEPMPE>, IDeepCloneable<HPJMEBEPMPE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HPJMEBEPMPE> MMNJJHHIGGP = new MessageParser<HPJMEBEPMPE>(() => new HPJMEBEPMPE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP GCMIOPOCHGH;

	public const int BFMIPOMKCLA = 2;

	private static readonly FieldCodec<uint> IMFBHACLADK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IHFMBNPIHDE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HPJMEBEPMPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP NLCEOGLCJCH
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AICJDAFFBNB => IHFMBNPIHDE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPJMEBEPMPE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		IHFMBNPIHDE.WriteTo(ref PIDKCNDGKEF, IMFBHACLADK);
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
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10824u;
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
				NLCEOGLCJCH = (JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
			case 18u:
				IHFMBNPIHDE.AddEntriesFrom(ref NJLELAOLJLP, IMFBHACLADK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPJMEBEPMPE Clone()
	{
		return new HPJMEBEPMPE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HPJMEBEPMPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			IHFMBNPIHDE.Add(FAGMGGJEEDO.IHFMBNPIHDE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		num += IHFMBNPIHDE.CalculateSize(IMFBHACLADK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public HPJMEBEPMPE(HPJMEBEPMPE FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HPJMEBEPMPE FAGMGGJEEDO)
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
		if (!IHFMBNPIHDE.Equals(FAGMGGJEEDO.IHFMBNPIHDE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPJMEBEPMPE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklySimCombat)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= IHFMBNPIHDE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
