using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GOJEAKILHLK : IMessage<GOJEAKILHLK>, IMessage, IEquatable<GOJEAKILHLK>, IDeepCloneable<GOJEAKILHLK>, IBufferMessage, DJNHOCIIBMF
{
	public enum HGAGGCPAGMF
	{
		None = 0,
		LobbyButtGameStart = 2,
		LobbyFitnessGameStart = 3
	}

	private static readonly MessageParser<GOJEAKILHLK> MMNJJHHIGGP = new MessageParser<GOJEAKILHLK>(() => new GOJEAKILHLK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private DAECCEJLGBO GCMIOPOCHGH;

	public const int GMLPFAEGFII = 2;

	public const int JLKBJHDJENC = 3;

	private object ILJDKHCCAEA;

	private HGAGGCPAGMF GLBCJIHJHJE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GOJEAKILHLK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(2);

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
			if (GLBCJIHJHJE != HGAGGCPAGMF.LobbyButtGameStart)
			{
				return null;
			}
			return (EGLBGLEHHDF)ILJDKHCCAEA;
		}
		set
		{
			ILJDKHCCAEA = value;
			GLBCJIHJHJE = ((value != null) ? HGAGGCPAGMF.LobbyButtGameStart : HGAGGCPAGMF.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DEACFAAHHEG DKNJDLMAHBO
	{
		get
		{
			if (GLBCJIHJHJE != HGAGGCPAGMF.LobbyFitnessGameStart)
			{
				return null;
			}
			return (DEACFAAHHEG)ILJDKHCCAEA;
		}
		set
		{
			ILJDKHCCAEA = value;
			GLBCJIHJHJE = ((value != null) ? HGAGGCPAGMF.LobbyFitnessGameStart : HGAGGCPAGMF.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HGAGGCPAGMF PFNMHJLABHN => GLBCJIHJHJE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOJEAKILHLK(GOJEAKILHLK FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		switch (FAGMGGJEEDO.PFNMHJLABHN)
		{
		case HGAGGCPAGMF.LobbyButtGameStart:
			JPHPEOHJEFE = FAGMGGJEEDO.JPHPEOHJEFE.Clone();
			break;
		case HGAGGCPAGMF.LobbyFitnessGameStart:
			DKNJDLMAHBO = FAGMGGJEEDO.DKNJDLMAHBO.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GOJEAKILHLK FAGMGGJEEDO)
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
		case HGAGGCPAGMF.LobbyButtGameStart:
			if (JPHPEOHJEFE == null)
			{
				JPHPEOHJEFE = new EGLBGLEHHDF();
			}
			JPHPEOHJEFE.MergeFrom(FAGMGGJEEDO.JPHPEOHJEFE);
			break;
		case HGAGGCPAGMF.LobbyFitnessGameStart:
			if (DKNJDLMAHBO == null)
			{
				DKNJDLMAHBO = new DEACFAAHHEG();
			}
			DKNJDLMAHBO.MergeFrom(FAGMGGJEEDO.DKNJDLMAHBO);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOJEAKILHLK);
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
		if (GLBCJIHJHJE == HGAGGCPAGMF.LobbyButtGameStart)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JPHPEOHJEFE);
		}
		if (GLBCJIHJHJE == HGAGGCPAGMF.LobbyFitnessGameStart)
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
				if (GLBCJIHJHJE == HGAGGCPAGMF.LobbyButtGameStart)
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
				if (GLBCJIHJHJE == HGAGGCPAGMF.LobbyFitnessGameStart)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GOJEAKILHLK FAGMGGJEEDO)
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
	public GOJEAKILHLK()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GLBCJIHJHJE == HGAGGCPAGMF.LobbyButtGameStart)
		{
			num ^= JPHPEOHJEFE.GetHashCode();
		}
		if (GLBCJIHJHJE == HGAGGCPAGMF.LobbyFitnessGameStart)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29702u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (GLBCJIHJHJE == HGAGGCPAGMF.LobbyButtGameStart)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JPHPEOHJEFE);
		}
		if (GLBCJIHJHJE == HGAGGCPAGMF.LobbyFitnessGameStart)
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
	public void HMLDMKKDLEE()
	{
		GLBCJIHJHJE = HGAGGCPAGMF.None;
		ILJDKHCCAEA = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOJEAKILHLK Clone()
	{
		return new GOJEAKILHLK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
