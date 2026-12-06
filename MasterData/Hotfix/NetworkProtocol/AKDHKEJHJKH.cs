using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AKDHKEJHJKH : IMessage<AKDHKEJHJKH>, IMessage, IEquatable<AKDHKEJHJKH>, IDeepCloneable<AKDHKEJHJKH>, IBufferMessage
{
	private static readonly MessageParser<AKDHKEJHJKH> MMNJJHHIGGP = new MessageParser<AKDHKEJHJKH>(() => new AKDHKEJHJKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int PKMCGOONEMO = 2;

	private uint EBBDPNHBOHJ;

	public const int ALIFHPOOCBH = 3;

	private uint GLPFBOCKNEF;

	public const int EMGNCDIGPMG = 4;

	private uint NBAHGEENMPH;

	public const int GDKHBOOJABM = 5;

	private uint AGOIOPCCHFG;

	public const int AGMJABOKMPD = 6;

	private uint HPOOBBILFNL;

	public const int MJCJGJOMKKM = 7;

	private uint KKBONFOLMDJ;

	public const int IGMMOJJLAPD = 8;

	private uint DMNMCDMGBFB;

	public const int JBEFHJNMHEA = 9;

	private uint KENCJFABGJG;

	public const int NPFJOFEKLIN = 10;

	private uint NDLEAEOCKNF;

	public const int GANJKIFJGNL = 12;

	private uint HMDNPLIMFDN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AKDHKEJHJKH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CJPAFMFODHK
	{
		get
		{
			return EBBDPNHBOHJ;
		}
		set
		{
			EBBDPNHBOHJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BIGKPIDLALL
	{
		get
		{
			return GLPFBOCKNEF;
		}
		set
		{
			GLPFBOCKNEF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PBHLHLOBMAD
	{
		get
		{
			return NBAHGEENMPH;
		}
		set
		{
			NBAHGEENMPH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOLNHJPCGLC
	{
		get
		{
			return HPOOBBILFNL;
		}
		set
		{
			HPOOBBILFNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ODMAPFKNDAO
	{
		get
		{
			return KKBONFOLMDJ;
		}
		set
		{
			KKBONFOLMDJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HJGGDGCBOKG
	{
		get
		{
			return DMNMCDMGBFB;
		}
		set
		{
			DMNMCDMGBFB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFNKJBBOGNO
	{
		get
		{
			return KENCJFABGJG;
		}
		set
		{
			KENCJFABGJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OAHDPNMNEPF
	{
		get
		{
			return NDLEAEOCKNF;
		}
		set
		{
			NDLEAEOCKNF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AKDHKEJHJKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.CJPAFMFODHK != 0)
			{
				CJPAFMFODHK = FAGMGGJEEDO.CJPAFMFODHK;
			}
			if (FAGMGGJEEDO.BIGKPIDLALL != 0)
			{
				BIGKPIDLALL = FAGMGGJEEDO.BIGKPIDLALL;
			}
			if (FAGMGGJEEDO.PBHLHLOBMAD != 0)
			{
				PBHLHLOBMAD = FAGMGGJEEDO.PBHLHLOBMAD;
			}
			if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
			{
				FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
			}
			if (FAGMGGJEEDO.BOLNHJPCGLC != 0)
			{
				BOLNHJPCGLC = FAGMGGJEEDO.BOLNHJPCGLC;
			}
			if (FAGMGGJEEDO.ODMAPFKNDAO != 0)
			{
				ODMAPFKNDAO = FAGMGGJEEDO.ODMAPFKNDAO;
			}
			if (FAGMGGJEEDO.HJGGDGCBOKG != 0)
			{
				HJGGDGCBOKG = FAGMGGJEEDO.HJGGDGCBOKG;
			}
			if (FAGMGGJEEDO.OFNKJBBOGNO != 0)
			{
				OFNKJBBOGNO = FAGMGGJEEDO.OFNKJBBOGNO;
			}
			if (FAGMGGJEEDO.OAHDPNMNEPF != 0)
			{
				OAHDPNMNEPF = FAGMGGJEEDO.OAHDPNMNEPF;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKDHKEJHJKH(AKDHKEJHJKH FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		EBBDPNHBOHJ = FAGMGGJEEDO.EBBDPNHBOHJ;
		GLPFBOCKNEF = FAGMGGJEEDO.GLPFBOCKNEF;
		NBAHGEENMPH = FAGMGGJEEDO.NBAHGEENMPH;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		HPOOBBILFNL = FAGMGGJEEDO.HPOOBBILFNL;
		KKBONFOLMDJ = FAGMGGJEEDO.KKBONFOLMDJ;
		DMNMCDMGBFB = FAGMGGJEEDO.DMNMCDMGBFB;
		KENCJFABGJG = FAGMGGJEEDO.KENCJFABGJG;
		NDLEAEOCKNF = FAGMGGJEEDO.NDLEAEOCKNF;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CJPAFMFODHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BIGKPIDLALL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PBHLHLOBMAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BOLNHJPCGLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ODMAPFKNDAO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HJGGDGCBOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OFNKJBBOGNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OAHDPNMNEPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKDHKEJHJKH()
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
	public bool Equals(AKDHKEJHJKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (CJPAFMFODHK != FAGMGGJEEDO.CJPAFMFODHK)
		{
			return false;
		}
		if (BIGKPIDLALL != FAGMGGJEEDO.BIGKPIDLALL)
		{
			return false;
		}
		if (PBHLHLOBMAD != FAGMGGJEEDO.PBHLHLOBMAD)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (BOLNHJPCGLC != FAGMGGJEEDO.BOLNHJPCGLC)
		{
			return false;
		}
		if (ODMAPFKNDAO != FAGMGGJEEDO.ODMAPFKNDAO)
		{
			return false;
		}
		if (HJGGDGCBOKG != FAGMGGJEEDO.HJGGDGCBOKG)
		{
			return false;
		}
		if (OFNKJBBOGNO != FAGMGGJEEDO.OFNKJBBOGNO)
		{
			return false;
		}
		if (OAHDPNMNEPF != FAGMGGJEEDO.OAHDPNMNEPF)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (CJPAFMFODHK != 0)
		{
			num ^= CJPAFMFODHK.GetHashCode();
		}
		if (BIGKPIDLALL != 0)
		{
			num ^= BIGKPIDLALL.GetHashCode();
		}
		if (PBHLHLOBMAD != 0)
		{
			num ^= PBHLHLOBMAD.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (BOLNHJPCGLC != 0)
		{
			num ^= BOLNHJPCGLC.GetHashCode();
		}
		if (ODMAPFKNDAO != 0)
		{
			num ^= ODMAPFKNDAO.GetHashCode();
		}
		if (HJGGDGCBOKG != 0)
		{
			num ^= HJGGDGCBOKG.GetHashCode();
		}
		if (OFNKJBBOGNO != 0)
		{
			num ^= OFNKJBBOGNO.GetHashCode();
		}
		if (OAHDPNMNEPF != 0)
		{
			num ^= OAHDPNMNEPF.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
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
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (CJPAFMFODHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CJPAFMFODHK);
		}
		if (BIGKPIDLALL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BIGKPIDLALL);
		}
		if (PBHLHLOBMAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PBHLHLOBMAD);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (BOLNHJPCGLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BOLNHJPCGLC);
		}
		if (ODMAPFKNDAO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ODMAPFKNDAO);
		}
		if (HJGGDGCBOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HJGGDGCBOKG);
		}
		if (OFNKJBBOGNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OFNKJBBOGNO);
		}
		if (OAHDPNMNEPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OAHDPNMNEPF);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKDHKEJHJKH Clone()
	{
		return new AKDHKEJHJKH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKDHKEJHJKH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (CJPAFMFODHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CJPAFMFODHK);
		}
		if (BIGKPIDLALL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIGKPIDLALL);
		}
		if (PBHLHLOBMAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBHLHLOBMAD);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (BOLNHJPCGLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOLNHJPCGLC);
		}
		if (ODMAPFKNDAO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODMAPFKNDAO);
		}
		if (HJGGDGCBOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJGGDGCBOKG);
		}
		if (OFNKJBBOGNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFNKJBBOGNO);
		}
		if (OAHDPNMNEPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAHDPNMNEPF);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
