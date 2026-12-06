using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HPBPNDBPIND : IMessage<HPBPNDBPIND>, IMessage, IEquatable<HPBPNDBPIND>, IDeepCloneable<HPBPNDBPIND>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HPBPNDBPIND> MMNJJHHIGGP = new MessageParser<HPBPNDBPIND>(() => new HPBPNDBPIND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int INCDJICBNBK = 1;

	private ulong DJCMAMKCPPM;

	public const int FGHBIEJGPAL = 2;

	private string PNAEENDMOFE = "";

	public const int EGBJCDFMHGB = 3;

	private DKBLEJMPCPE PNILCIBEBOB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HPBPNDBPIND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatChannelReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong OEEJMMKLOLE
	{
		get
		{
			return DJCMAMKCPPM;
		}
		set
		{
			DJCMAMKCPPM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKBLEJMPCPE NHEALLGIAOD
	{
		get
		{
			return PNILCIBEBOB;
		}
		set
		{
			PNILCIBEBOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPBPNDBPIND(HPBPNDBPIND FAGMGGJEEDO)
		: this()
	{
		DJCMAMKCPPM = FAGMGGJEEDO.DJCMAMKCPPM;
		PNAEENDMOFE = FAGMGGJEEDO.PNAEENDMOFE;
		PNILCIBEBOB = ((FAGMGGJEEDO.PNILCIBEBOB != null) ? FAGMGGJEEDO.PNILCIBEBOB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HPBPNDBPIND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OEEJMMKLOLE != 0L)
		{
			OEEJMMKLOLE = FAGMGGJEEDO.OEEJMMKLOLE;
		}
		if (FAGMGGJEEDO.NGKDJOAJPGD.Length != 0)
		{
			NGKDJOAJPGD = FAGMGGJEEDO.NGKDJOAJPGD;
		}
		if (FAGMGGJEEDO.PNILCIBEBOB != null)
		{
			if (PNILCIBEBOB == null)
			{
				NHEALLGIAOD = new DKBLEJMPCPE();
			}
			NHEALLGIAOD.MergeFrom(FAGMGGJEEDO.NHEALLGIAOD);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPBPNDBPIND Clone()
	{
		return new HPBPNDBPIND(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HPBPNDBPIND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OEEJMMKLOLE != FAGMGGJEEDO.OEEJMMKLOLE)
		{
			return false;
		}
		if (NGKDJOAJPGD != FAGMGGJEEDO.NGKDJOAJPGD)
		{
			return false;
		}
		if (!object.Equals(NHEALLGIAOD, FAGMGGJEEDO.NHEALLGIAOD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HPBPNDBPIND()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OEEJMMKLOLE != 0L)
		{
			num ^= OEEJMMKLOLE.GetHashCode();
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (PNILCIBEBOB != null)
		{
			num ^= NHEALLGIAOD.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OEEJMMKLOLE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(OEEJMMKLOLE);
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NGKDJOAJPGD);
		}
		if (PNILCIBEBOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NHEALLGIAOD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPBPNDBPIND);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OEEJMMKLOLE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(OEEJMMKLOLE);
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGKDJOAJPGD);
		}
		if (PNILCIBEBOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHEALLGIAOD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				OEEJMMKLOLE = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				NGKDJOAJPGD = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (PNILCIBEBOB == null)
				{
					NHEALLGIAOD = new DKBLEJMPCPE();
				}
				NJLELAOLJLP.ReadMessage(NHEALLGIAOD);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11730u;
	}
}
