using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FMLELHKNGGH : IMessage<FMLELHKNGGH>, IMessage, IEquatable<FMLELHKNGGH>, IDeepCloneable<FMLELHKNGGH>, IBufferMessage, DJNHOCIIBMF
{
	public enum JPODKEPDKIO
	{
		None = 0,
		LobbyButtGameStart = 2,
		LobbyFitnessGameStart = 3
	}

	private static readonly MessageParser<FMLELHKNGGH> MMNJJHHIGGP = new MessageParser<FMLELHKNGGH>(() => new FMLELHKNGGH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private DAECCEJLGBO GCMIOPOCHGH;

	public const int GMLPFAEGFII = 2;

	public const int JLKBJHDJENC = 3;

	private object ILJDKHCCAEA;

	private JPODKEPDKIO GLBCJIHJHJE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FMLELHKNGGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DAECCEJLGBO NLCEOGLCJCH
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
	public EGLBGLEHHDF JPHPEOHJEFE
	{
		get
		{
			if (GLBCJIHJHJE != JPODKEPDKIO.LobbyButtGameStart)
			{
				return null;
			}
			return (EGLBGLEHHDF)ILJDKHCCAEA;
		}
		set
		{
			ILJDKHCCAEA = value;
			GLBCJIHJHJE = ((value != null) ? JPODKEPDKIO.LobbyButtGameStart : JPODKEPDKIO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DEACFAAHHEG DKNJDLMAHBO
	{
		get
		{
			if (GLBCJIHJHJE != JPODKEPDKIO.LobbyFitnessGameStart)
			{
				return null;
			}
			return (DEACFAAHHEG)ILJDKHCCAEA;
		}
		set
		{
			ILJDKHCCAEA = value;
			GLBCJIHJHJE = ((value != null) ? JPODKEPDKIO.LobbyFitnessGameStart : JPODKEPDKIO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPODKEPDKIO PFNMHJLABHN => GLBCJIHJHJE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMLELHKNGGH()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GLBCJIHJHJE == JPODKEPDKIO.LobbyButtGameStart)
		{
			num ^= JPHPEOHJEFE.GetHashCode();
		}
		if (GLBCJIHJHJE == JPODKEPDKIO.LobbyFitnessGameStart)
		{
			num ^= DKNJDLMAHBO.GetHashCode();
		}
		num ^= (int)GLBCJIHJHJE;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FMLELHKNGGH FAGMGGJEEDO)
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
		if (!object.Equals(JPHPEOHJEFE, FAGMGGJEEDO.JPHPEOHJEFE))
		{
			return false;
		}
		if (!object.Equals(DKNJDLMAHBO, FAGMGGJEEDO.DKNJDLMAHBO))
		{
			return false;
		}
		if (PFNMHJLABHN != FAGMGGJEEDO.PFNMHJLABHN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				NLCEOGLCJCH = (DAECCEJLGBO)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
			{
				EGLBGLEHHDF eGLBGLEHHDF = new EGLBGLEHHDF();
				if (GLBCJIHJHJE == JPODKEPDKIO.LobbyButtGameStart)
				{
					eGLBGLEHHDF.MergeFrom(JPHPEOHJEFE);
				}
				NJLELAOLJLP.ReadMessage(eGLBGLEHHDF);
				JPHPEOHJEFE = eGLBGLEHHDF;
				break;
			}
			case 26u:
			{
				DEACFAAHHEG dEACFAAHHEG = new DEACFAAHHEG();
				if (GLBCJIHJHJE == JPODKEPDKIO.LobbyFitnessGameStart)
				{
					dEACFAAHHEG.MergeFrom(DKNJDLMAHBO);
				}
				NJLELAOLJLP.ReadMessage(dEACFAAHHEG);
				DKNJDLMAHBO = dEACFAAHHEG;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMLELHKNGGH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void HMLDMKKDLEE()
	{
		GLBCJIHJHJE = JPODKEPDKIO.None;
		ILJDKHCCAEA = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (GLBCJIHJHJE == JPODKEPDKIO.LobbyButtGameStart)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JPHPEOHJEFE);
		}
		if (GLBCJIHJHJE == JPODKEPDKIO.LobbyFitnessGameStart)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DKNJDLMAHBO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (GLBCJIHJHJE == JPODKEPDKIO.LobbyButtGameStart)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JPHPEOHJEFE);
		}
		if (GLBCJIHJHJE == JPODKEPDKIO.LobbyFitnessGameStart)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DKNJDLMAHBO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FMLELHKNGGH(FMLELHKNGGH FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		switch (FAGMGGJEEDO.PFNMHJLABHN)
		{
		case JPODKEPDKIO.LobbyButtGameStart:
			JPHPEOHJEFE = FAGMGGJEEDO.JPHPEOHJEFE.Clone();
			break;
		case JPODKEPDKIO.LobbyFitnessGameStart:
			DKNJDLMAHBO = FAGMGGJEEDO.DKNJDLMAHBO.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29703u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMLELHKNGGH Clone()
	{
		return new FMLELHKNGGH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FMLELHKNGGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		switch (FAGMGGJEEDO.PFNMHJLABHN)
		{
		case JPODKEPDKIO.LobbyButtGameStart:
			if (JPHPEOHJEFE == null)
			{
				JPHPEOHJEFE = new EGLBGLEHHDF();
			}
			JPHPEOHJEFE.MergeFrom(FAGMGGJEEDO.JPHPEOHJEFE);
			break;
		case JPODKEPDKIO.LobbyFitnessGameStart:
			if (DKNJDLMAHBO == null)
			{
				DKNJDLMAHBO = new DEACFAAHHEG();
			}
			DKNJDLMAHBO.MergeFrom(FAGMGGJEEDO.DKNJDLMAHBO);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
