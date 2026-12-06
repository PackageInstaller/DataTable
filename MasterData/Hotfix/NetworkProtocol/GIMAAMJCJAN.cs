using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GIMAAMJCJAN : IMessage<GIMAAMJCJAN>, IMessage, IEquatable<GIMAAMJCJAN>, IDeepCloneable<GIMAAMJCJAN>, IBufferMessage
{
	private static readonly MessageParser<GIMAAMJCJAN> MMNJJHHIGGP = new MessageParser<GIMAAMJCJAN>(() => new GIMAAMJCJAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IFDGBIKAIDP = 1;

	private uint ECGNGHNHPJI;

	public const int PBCOBLKCFNB = 2;

	private BNDOBNBJFBP EHHGDFBGLLJ;

	public const int JJGNCFOENJC = 3;

	private long KFFMFAAPMEB;

	public const int AFGMHBGNJGJ = 4;

	private BNDOBNBJFBP PFKMENHJJGC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GIMAAMJCJAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP GAFOABADINF
	{
		get
		{
			return EHHGDFBGLLJ;
		}
		set
		{
			EHHGDFBGLLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IBNGMANAFFF
	{
		get
		{
			return KFFMFAAPMEB;
		}
		set
		{
			KFFMFAAPMEB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNDOBNBJFBP GPHDCFACILF
	{
		get
		{
			return PFKMENHJJGC;
		}
		set
		{
			PFKMENHJJGC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GIMAAMJCJAN()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (EHHGDFBGLLJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GAFOABADINF);
		}
		if (IBNGMANAFFF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IBNGMANAFFF);
		}
		if (PFKMENHJJGC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GPHDCFACILF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GIMAAMJCJAN(GIMAAMJCJAN FAGMGGJEEDO)
		: this()
	{
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		EHHGDFBGLLJ = ((FAGMGGJEEDO.EHHGDFBGLLJ != null) ? FAGMGGJEEDO.EHHGDFBGLLJ.Clone() : null);
		KFFMFAAPMEB = FAGMGGJEEDO.KFFMFAAPMEB;
		PFKMENHJJGC = ((FAGMGGJEEDO.PFKMENHJJGC != null) ? FAGMGGJEEDO.PFKMENHJJGC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GIMAAMJCJAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
		{
			BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
		}
		if (FAGMGGJEEDO.EHHGDFBGLLJ != null)
		{
			if (EHHGDFBGLLJ == null)
			{
				GAFOABADINF = new BNDOBNBJFBP();
			}
			GAFOABADINF.MergeFrom(FAGMGGJEEDO.GAFOABADINF);
		}
		if (FAGMGGJEEDO.IBNGMANAFFF != 0L)
		{
			IBNGMANAFFF = FAGMGGJEEDO.IBNGMANAFFF;
		}
		if (FAGMGGJEEDO.PFKMENHJJGC != null)
		{
			if (PFKMENHJJGC == null)
			{
				GPHDCFACILF = new BNDOBNBJFBP();
			}
			GPHDCFACILF.MergeFrom(FAGMGGJEEDO.GPHDCFACILF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (EHHGDFBGLLJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GAFOABADINF);
		}
		if (IBNGMANAFFF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(IBNGMANAFFF);
		}
		if (PFKMENHJJGC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GPHDCFACILF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (EHHGDFBGLLJ == null)
				{
					GAFOABADINF = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(GAFOABADINF);
				break;
			case 24u:
				IBNGMANAFFF = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				if (PFKMENHJJGC == null)
				{
					GPHDCFACILF = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(GPHDCFACILF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (EHHGDFBGLLJ != null)
		{
			num ^= GAFOABADINF.GetHashCode();
		}
		if (IBNGMANAFFF != 0L)
		{
			num ^= IBNGMANAFFF.GetHashCode();
		}
		if (PFKMENHJJGC != null)
		{
			num ^= GPHDCFACILF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GIMAAMJCJAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (!object.Equals(GAFOABADINF, FAGMGGJEEDO.GAFOABADINF))
		{
			return false;
		}
		if (IBNGMANAFFF != FAGMGGJEEDO.IBNGMANAFFF)
		{
			return false;
		}
		if (!object.Equals(GPHDCFACILF, FAGMGGJEEDO.GPHDCFACILF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIMAAMJCJAN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GIMAAMJCJAN Clone()
	{
		return new GIMAAMJCJAN(this);
	}
}
