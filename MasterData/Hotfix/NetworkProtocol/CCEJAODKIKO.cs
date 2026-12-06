using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CCEJAODKIKO : IMessage<CCEJAODKIKO>, IMessage, IEquatable<CCEJAODKIKO>, IDeepCloneable<CCEJAODKIKO>, IBufferMessage
{
	public enum EFBEAJPLKIF
	{
		None = 0,
		EventOxygenInit = 100,
		EventOxygenSync = 101,
		EventCarInit = 102,
		EventDarkCarSync = 103
	}

	private static readonly MessageParser<CCEJAODKIKO> MMNJJHHIGGP = new MessageParser<CCEJAODKIKO>(() => new CCEJAODKIKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JGNLIHIECEH = 100;

	public const int CPKFEPENJAO = 101;

	public const int OCIKOFGGBGO = 102;

	public const int LIPDBLMMCDN = 103;

	private object IFGEKNPHOLG;

	private EFBEAJPLKIF NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CCEJAODKIKO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(35);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILLHJMBJLDK GCKDDNAGLEI
	{
		get
		{
			if (NFMKFPDAPIK != EFBEAJPLKIF.EventOxygenInit)
			{
				return null;
			}
			return (ILLHJMBJLDK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? EFBEAJPLKIF.EventOxygenInit : EFBEAJPLKIF.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFCAJGMIOFA DJNBJMHADGH
	{
		get
		{
			if (NFMKFPDAPIK != EFBEAJPLKIF.EventOxygenSync)
			{
				return null;
			}
			return (MFCAJGMIOFA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? EFBEAJPLKIF.EventOxygenSync : EFBEAJPLKIF.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCOOHIHCDGI PBEJIANKINF
	{
		get
		{
			if (NFMKFPDAPIK != EFBEAJPLKIF.EventCarInit)
			{
				return null;
			}
			return (HCOOHIHCDGI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? EFBEAJPLKIF.EventCarInit : EFBEAJPLKIF.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANGLNINNNMI JJPHJBOFMIF
	{
		get
		{
			if (NFMKFPDAPIK != EFBEAJPLKIF.EventDarkCarSync)
			{
				return null;
			}
			return (ANGLNINNNMI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? EFBEAJPLKIF.EventDarkCarSync : EFBEAJPLKIF.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EFBEAJPLKIF BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CCEJAODKIKO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventOxygenInit)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(GCKDDNAGLEI);
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventOxygenSync)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(DJNBJMHADGH);
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventCarInit)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(PBEJIANKINF);
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventDarkCarSync)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(JJPHJBOFMIF);
		}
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
	public override int GetHashCode()
	{
		int num = 1;
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventOxygenInit)
		{
			num ^= GCKDDNAGLEI.GetHashCode();
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventOxygenSync)
		{
			num ^= DJNBJMHADGH.GetHashCode();
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventCarInit)
		{
			num ^= PBEJIANKINF.GetHashCode();
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventDarkCarSync)
		{
			num ^= JJPHJBOFMIF.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCEJAODKIKO(CCEJAODKIKO FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case EFBEAJPLKIF.EventOxygenInit:
			GCKDDNAGLEI = FAGMGGJEEDO.GCKDDNAGLEI.Clone();
			break;
		case EFBEAJPLKIF.EventOxygenSync:
			DJNBJMHADGH = FAGMGGJEEDO.DJNBJMHADGH.Clone();
			break;
		case EFBEAJPLKIF.EventCarInit:
			PBEJIANKINF = FAGMGGJEEDO.PBEJIANKINF.Clone();
			break;
		case EFBEAJPLKIF.EventDarkCarSync:
			JJPHJBOFMIF = FAGMGGJEEDO.JJPHJBOFMIF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CCEJAODKIKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case EFBEAJPLKIF.EventOxygenInit:
			if (GCKDDNAGLEI == null)
			{
				GCKDDNAGLEI = new ILLHJMBJLDK();
			}
			GCKDDNAGLEI.MergeFrom(FAGMGGJEEDO.GCKDDNAGLEI);
			break;
		case EFBEAJPLKIF.EventOxygenSync:
			if (DJNBJMHADGH == null)
			{
				DJNBJMHADGH = new MFCAJGMIOFA();
			}
			DJNBJMHADGH.MergeFrom(FAGMGGJEEDO.DJNBJMHADGH);
			break;
		case EFBEAJPLKIF.EventCarInit:
			if (PBEJIANKINF == null)
			{
				PBEJIANKINF = new HCOOHIHCDGI();
			}
			PBEJIANKINF.MergeFrom(FAGMGGJEEDO.PBEJIANKINF);
			break;
		case EFBEAJPLKIF.EventDarkCarSync:
			if (JJPHJBOFMIF == null)
			{
				JJPHJBOFMIF = new ANGLNINNNMI();
			}
			JJPHJBOFMIF.MergeFrom(FAGMGGJEEDO.JJPHJBOFMIF);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCEJAODKIKO Clone()
	{
		return new CCEJAODKIKO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventOxygenInit)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GCKDDNAGLEI);
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventOxygenSync)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DJNBJMHADGH);
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventCarInit)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PBEJIANKINF);
		}
		if (NFMKFPDAPIK == EFBEAJPLKIF.EventDarkCarSync)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JJPHJBOFMIF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = EFBEAJPLKIF.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CCEJAODKIKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GCKDDNAGLEI, FAGMGGJEEDO.GCKDDNAGLEI))
		{
			return false;
		}
		if (!object.Equals(DJNBJMHADGH, FAGMGGJEEDO.DJNBJMHADGH))
		{
			return false;
		}
		if (!object.Equals(PBEJIANKINF, FAGMGGJEEDO.PBEJIANKINF))
		{
			return false;
		}
		if (!object.Equals(JJPHJBOFMIF, FAGMGGJEEDO.JJPHJBOFMIF))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 802u:
			{
				ILLHJMBJLDK iLLHJMBJLDK = new ILLHJMBJLDK();
				if (NFMKFPDAPIK == EFBEAJPLKIF.EventOxygenInit)
				{
					iLLHJMBJLDK.MergeFrom(GCKDDNAGLEI);
				}
				NJLELAOLJLP.ReadMessage(iLLHJMBJLDK);
				GCKDDNAGLEI = iLLHJMBJLDK;
				break;
			}
			case 810u:
			{
				MFCAJGMIOFA mFCAJGMIOFA = new MFCAJGMIOFA();
				if (NFMKFPDAPIK == EFBEAJPLKIF.EventOxygenSync)
				{
					mFCAJGMIOFA.MergeFrom(DJNBJMHADGH);
				}
				NJLELAOLJLP.ReadMessage(mFCAJGMIOFA);
				DJNBJMHADGH = mFCAJGMIOFA;
				break;
			}
			case 818u:
			{
				HCOOHIHCDGI hCOOHIHCDGI = new HCOOHIHCDGI();
				if (NFMKFPDAPIK == EFBEAJPLKIF.EventCarInit)
				{
					hCOOHIHCDGI.MergeFrom(PBEJIANKINF);
				}
				NJLELAOLJLP.ReadMessage(hCOOHIHCDGI);
				PBEJIANKINF = hCOOHIHCDGI;
				break;
			}
			case 826u:
			{
				ANGLNINNNMI aNGLNINNNMI = new ANGLNINNNMI();
				if (NFMKFPDAPIK == EFBEAJPLKIF.EventDarkCarSync)
				{
					aNGLNINNNMI.MergeFrom(JJPHJBOFMIF);
				}
				NJLELAOLJLP.ReadMessage(aNGLNINNNMI);
				JJPHJBOFMIF = aNGLNINNNMI;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CCEJAODKIKO()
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
}
