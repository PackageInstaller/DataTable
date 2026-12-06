using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class KEKHMFJDJJA : IMessage<KEKHMFJDJJA>, IMessage, IEquatable<KEKHMFJDJJA>, IDeepCloneable<KEKHMFJDJJA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KEKHMFJDJJA> MMNJJHHIGGP = new MessageParser<KEKHMFJDJJA>(() => new KEKHMFJDJJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AIEAILOBMHJ = 1;

	private uint PIFMHLNALFH;

	public const int AOBABHBAJCM = 2;

	private BJNLPKGGEOM BHBLMIKHIKF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KEKHMFJDJJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FCAFNMOEENM
	{
		get
		{
			return PIFMHLNALFH;
		}
		set
		{
			PIFMHLNALFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJNLPKGGEOM DOBPJKAEKBP
	{
		get
		{
			return BHBLMIKHIKF;
		}
		set
		{
			BHBLMIKHIKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEKHMFJDJJA()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (FCAFNMOEENM != 0)
		{
			num ^= FCAFNMOEENM.GetHashCode();
		}
		if (BHBLMIKHIKF != null)
		{
			num ^= DOBPJKAEKBP.GetHashCode();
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
		if (FCAFNMOEENM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FCAFNMOEENM);
		}
		if (BHBLMIKHIKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DOBPJKAEKBP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KEKHMFJDJJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FCAFNMOEENM != FAGMGGJEEDO.FCAFNMOEENM)
		{
			return false;
		}
		if (!object.Equals(DOBPJKAEKBP, FAGMGGJEEDO.DOBPJKAEKBP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KEKHMFJDJJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FCAFNMOEENM != 0)
		{
			FCAFNMOEENM = FAGMGGJEEDO.FCAFNMOEENM;
		}
		if (FAGMGGJEEDO.BHBLMIKHIKF != null)
		{
			if (BHBLMIKHIKF == null)
			{
				DOBPJKAEKBP = new BJNLPKGGEOM();
			}
			DOBPJKAEKBP.MergeFrom(FAGMGGJEEDO.DOBPJKAEKBP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				FCAFNMOEENM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BHBLMIKHIKF == null)
				{
					DOBPJKAEKBP = new BJNLPKGGEOM();
				}
				NJLELAOLJLP.ReadMessage(DOBPJKAEKBP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FCAFNMOEENM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FCAFNMOEENM);
		}
		if (BHBLMIKHIKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOBPJKAEKBP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KEKHMFJDJJA Clone()
	{
		return new KEKHMFJDJJA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEKHMFJDJJA);
	}

	public uint KGGCAEPMFHB()
	{
		return 20502u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KEKHMFJDJJA(KEKHMFJDJJA FAGMGGJEEDO)
		: this()
	{
		PIFMHLNALFH = FAGMGGJEEDO.PIFMHLNALFH;
		BHBLMIKHIKF = ((FAGMGGJEEDO.BHBLMIKHIKF != null) ? FAGMGGJEEDO.BHBLMIKHIKF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
