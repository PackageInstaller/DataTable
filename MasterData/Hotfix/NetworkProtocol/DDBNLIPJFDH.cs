using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DDBNLIPJFDH : IMessage<DDBNLIPJFDH>, IMessage, IEquatable<DDBNLIPJFDH>, IDeepCloneable<DDBNLIPJFDH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DDBNLIPJFDH> MMNJJHHIGGP = new MessageParser<DDBNLIPJFDH>(() => new DDBNLIPJFDH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OCOGDPOFJIB = 1;

	private uint OOJLOAJKAPJ;

	public const int CBMEEOBDKHF = 2;

	private uint MPMBAHDBPEG;

	public const int IELBJIBPEDC = 3;

	private uint KGHLHFCGIDJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DDBNLIPJFDH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(82);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGNBMOKEJJL
	{
		get
		{
			return MPMBAHDBPEG;
		}
		set
		{
			MPMBAHDBPEG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HOLIBPEEAEM
	{
		get
		{
			return KGHLHFCGIDJ;
		}
		set
		{
			KGHLHFCGIDJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KOIMMNKCGEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KOIMMNKCGEE);
		}
		if (FGNBMOKEJJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FGNBMOKEJJL);
		}
		if (HOLIBPEEAEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HOLIBPEEAEM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DDBNLIPJFDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KOIMMNKCGEE != 0)
			{
				KOIMMNKCGEE = FAGMGGJEEDO.KOIMMNKCGEE;
			}
			if (FAGMGGJEEDO.FGNBMOKEJJL != 0)
			{
				FGNBMOKEJJL = FAGMGGJEEDO.FGNBMOKEJJL;
			}
			if (FAGMGGJEEDO.HOLIBPEEAEM != 0)
			{
				HOLIBPEEAEM = FAGMGGJEEDO.HOLIBPEEAEM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDBNLIPJFDH()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DDBNLIPJFDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KOIMMNKCGEE != FAGMGGJEEDO.KOIMMNKCGEE)
		{
			return false;
		}
		if (FGNBMOKEJJL != FAGMGGJEEDO.FGNBMOKEJJL)
		{
			return false;
		}
		if (HOLIBPEEAEM != FAGMGGJEEDO.HOLIBPEEAEM)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KOIMMNKCGEE != 0)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		if (FGNBMOKEJJL != 0)
		{
			num ^= FGNBMOKEJJL.GetHashCode();
		}
		if (HOLIBPEEAEM != 0)
		{
			num ^= HOLIBPEEAEM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDBNLIPJFDH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KOIMMNKCGEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIMMNKCGEE);
		}
		if (FGNBMOKEJJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGNBMOKEJJL);
		}
		if (HOLIBPEEAEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOLIBPEEAEM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDBNLIPJFDH(DDBNLIPJFDH FAGMGGJEEDO)
		: this()
	{
		OOJLOAJKAPJ = FAGMGGJEEDO.OOJLOAJKAPJ;
		MPMBAHDBPEG = FAGMGGJEEDO.MPMBAHDBPEG;
		KGHLHFCGIDJ = FAGMGGJEEDO.KGHLHFCGIDJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10355u;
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
				KOIMMNKCGEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FGNBMOKEJJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HOLIBPEEAEM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDBNLIPJFDH Clone()
	{
		return new DDBNLIPJFDH(this);
	}
}
