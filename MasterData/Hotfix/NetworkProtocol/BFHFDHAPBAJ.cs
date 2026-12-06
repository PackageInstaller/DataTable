using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BFHFDHAPBAJ : IMessage<BFHFDHAPBAJ>, IMessage, IEquatable<BFHFDHAPBAJ>, IDeepCloneable<BFHFDHAPBAJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BFHFDHAPBAJ> MMNJJHHIGGP = new MessageParser<BFHFDHAPBAJ>(() => new BFHFDHAPBAJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AEANHKOFHGC = 1;

	private ulong MEPGOEMFHGD;

	public const int KJLCOJLPAMI = 2;

	private bool KLKINHBGLJO;

	public const int MCMMJDONICN = 3;

	private bool KFOHIHHCNMK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BFHFDHAPBAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PAOIKBEKPFM
	{
		get
		{
			return MEPGOEMFHGD;
		}
		set
		{
			MEPGOEMFHGD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CLFGJDFPJFD
	{
		get
		{
			return KLKINHBGLJO;
		}
		set
		{
			KLKINHBGLJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PJIFOMMHDOI
	{
		get
		{
			return KFOHIHHCNMK;
		}
		set
		{
			KFOHIHHCNMK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFHFDHAPBAJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BFHFDHAPBAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PAOIKBEKPFM != FAGMGGJEEDO.PAOIKBEKPFM)
		{
			return false;
		}
		if (CLFGJDFPJFD != FAGMGGJEEDO.CLFGJDFPJFD)
		{
			return false;
		}
		if (PJIFOMMHDOI != FAGMGGJEEDO.PJIFOMMHDOI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PAOIKBEKPFM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PAOIKBEKPFM);
		}
		if (CLFGJDFPJFD)
		{
			num += 2;
		}
		if (PJIFOMMHDOI)
		{
			num += 2;
		}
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
		if (PAOIKBEKPFM != 0L)
		{
			num ^= PAOIKBEKPFM.GetHashCode();
		}
		if (CLFGJDFPJFD)
		{
			num ^= CLFGJDFPJFD.GetHashCode();
		}
		if (PJIFOMMHDOI)
		{
			num ^= PJIFOMMHDOI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFHFDHAPBAJ Clone()
	{
		return new BFHFDHAPBAJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFHFDHAPBAJ()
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
			case 8u:
				PAOIKBEKPFM = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				CLFGJDFPJFD = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				PJIFOMMHDOI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BFHFDHAPBAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PAOIKBEKPFM != 0L)
			{
				PAOIKBEKPFM = FAGMGGJEEDO.PAOIKBEKPFM;
			}
			if (FAGMGGJEEDO.CLFGJDFPJFD)
			{
				CLFGJDFPJFD = FAGMGGJEEDO.CLFGJDFPJFD;
			}
			if (FAGMGGJEEDO.PJIFOMMHDOI)
			{
				PJIFOMMHDOI = FAGMGGJEEDO.PJIFOMMHDOI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PAOIKBEKPFM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(PAOIKBEKPFM);
		}
		if (CLFGJDFPJFD)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CLFGJDFPJFD);
		}
		if (PJIFOMMHDOI)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(PJIFOMMHDOI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BFHFDHAPBAJ(BFHFDHAPBAJ FAGMGGJEEDO)
		: this()
	{
		MEPGOEMFHGD = FAGMGGJEEDO.MEPGOEMFHGD;
		KLKINHBGLJO = FAGMGGJEEDO.KLKINHBGLJO;
		KFOHIHHCNMK = FAGMGGJEEDO.KFOHIHHCNMK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21914u;
	}
}
