using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GGEAPCAFHAK : IMessage<GGEAPCAFHAK>, IMessage, IEquatable<GGEAPCAFHAK>, IDeepCloneable<GGEAPCAFHAK>, IBufferMessage
{
	private static readonly MessageParser<GGEAPCAFHAK> MMNJJHHIGGP = new MessageParser<GGEAPCAFHAK>(() => new GGEAPCAFHAK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JMLKEGHHDFE = 1;

	private DIAACFJOICC NFIEPFHEDEK;

	public const int AFIFDJNJODJ = 2;

	private uint IOKAECFPEIB;

	public const int GGGLBCDEMCN = 3;

	private bool FFFPPMKNCEO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GGEAPCAFHAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DIAACFJOICC PINONLILILJ
	{
		get
		{
			return NFIEPFHEDEK;
		}
		set
		{
			NFIEPFHEDEK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MJBLFKOOPJB
	{
		get
		{
			return IOKAECFPEIB;
		}
		set
		{
			IOKAECFPEIB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JKJJPKGBPKF
	{
		get
		{
			return FFFPPMKNCEO;
		}
		set
		{
			FFFPPMKNCEO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GGEAPCAFHAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NFIEPFHEDEK != null)
		{
			if (NFIEPFHEDEK == null)
			{
				PINONLILILJ = new DIAACFJOICC();
			}
			PINONLILILJ.MergeFrom(FAGMGGJEEDO.PINONLILILJ);
		}
		if (FAGMGGJEEDO.MJBLFKOOPJB != 0)
		{
			MJBLFKOOPJB = FAGMGGJEEDO.MJBLFKOOPJB;
		}
		if (FAGMGGJEEDO.JKJJPKGBPKF)
		{
			JKJJPKGBPKF = FAGMGGJEEDO.JKJJPKGBPKF;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGEAPCAFHAK()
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
	public int CalculateSize()
	{
		int num = 0;
		if (NFIEPFHEDEK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PINONLILILJ);
		}
		if (MJBLFKOOPJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJBLFKOOPJB);
		}
		if (JKJJPKGBPKF)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGEAPCAFHAK Clone()
	{
		return new GGEAPCAFHAK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GGEAPCAFHAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PINONLILILJ, FAGMGGJEEDO.PINONLILILJ))
		{
			return false;
		}
		if (MJBLFKOOPJB != FAGMGGJEEDO.MJBLFKOOPJB)
		{
			return false;
		}
		if (JKJJPKGBPKF != FAGMGGJEEDO.JKJJPKGBPKF)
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
		if (NFIEPFHEDEK != null)
		{
			num ^= PINONLILILJ.GetHashCode();
		}
		if (MJBLFKOOPJB != 0)
		{
			num ^= MJBLFKOOPJB.GetHashCode();
		}
		if (JKJJPKGBPKF)
		{
			num ^= JKJJPKGBPKF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				if (NFIEPFHEDEK == null)
				{
					PINONLILILJ = new DIAACFJOICC();
				}
				NJLELAOLJLP.ReadMessage(PINONLILILJ);
				break;
			case 16u:
				MJBLFKOOPJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JKJJPKGBPKF = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGEAPCAFHAK(GGEAPCAFHAK FAGMGGJEEDO)
		: this()
	{
		NFIEPFHEDEK = ((FAGMGGJEEDO.NFIEPFHEDEK != null) ? FAGMGGJEEDO.NFIEPFHEDEK.Clone() : null);
		IOKAECFPEIB = FAGMGGJEEDO.IOKAECFPEIB;
		FFFPPMKNCEO = FAGMGGJEEDO.FFFPPMKNCEO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NFIEPFHEDEK != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PINONLILILJ);
		}
		if (MJBLFKOOPJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MJBLFKOOPJB);
		}
		if (JKJJPKGBPKF)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(JKJJPKGBPKF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGEAPCAFHAK);
	}
}
