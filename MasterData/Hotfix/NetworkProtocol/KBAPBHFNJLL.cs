using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KBAPBHFNJLL : IMessage<KBAPBHFNJLL>, IMessage, IEquatable<KBAPBHFNJLL>, IDeepCloneable<KBAPBHFNJLL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KBAPBHFNJLL> MMNJJHHIGGP = new MessageParser<KBAPBHFNJLL>(() => new KBAPBHFNJLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOPHDPGKELC = 1;

	private MHEIKBCAMLJ NEOAFFKAGNG;

	public const int FJBKHLDDEHP = 2;

	private uint LMGEFNHHCJA;

	public const int MEMAIFLBBKF = 3;

	private bool KGKGACKEJHA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KBAPBHFNJLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHEIKBCAMLJ GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HKAFINEKHHO
	{
		get
		{
			return LMGEFNHHCJA;
		}
		set
		{
			LMGEFNHHCJA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool EIODCFPPAHE
	{
		get
		{
			return KGKGACKEJHA;
		}
		set
		{
			KGKGACKEJHA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		if (HKAFINEKHHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKAFINEKHHO);
		}
		if (EIODCFPPAHE)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBAPBHFNJLL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KBAPBHFNJLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new MHEIKBCAMLJ();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		if (FAGMGGJEEDO.HKAFINEKHHO != 0)
		{
			HKAFINEKHHO = FAGMGGJEEDO.HKAFINEKHHO;
		}
		if (FAGMGGJEEDO.EIODCFPPAHE)
		{
			EIODCFPPAHE = FAGMGGJEEDO.EIODCFPPAHE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KBAPBHFNJLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (HKAFINEKHHO != FAGMGGJEEDO.HKAFINEKHHO)
		{
			return false;
		}
		if (EIODCFPPAHE != FAGMGGJEEDO.EIODCFPPAHE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBAPBHFNJLL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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
			case 10u:
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new MHEIKBCAMLJ();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			case 16u:
				HKAFINEKHHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EIODCFPPAHE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11921u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		if (HKAFINEKHHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HKAFINEKHHO);
		}
		if (EIODCFPPAHE)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(EIODCFPPAHE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		if (HKAFINEKHHO != 0)
		{
			num ^= HKAFINEKHHO.GetHashCode();
		}
		if (EIODCFPPAHE)
		{
			num ^= EIODCFPPAHE.GetHashCode();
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
	public KBAPBHFNJLL(KBAPBHFNJLL FAGMGGJEEDO)
		: this()
	{
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		LMGEFNHHCJA = FAGMGGJEEDO.LMGEFNHHCJA;
		KGKGACKEJHA = FAGMGGJEEDO.KGKGACKEJHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBAPBHFNJLL Clone()
	{
		return new KBAPBHFNJLL(this);
	}
}
