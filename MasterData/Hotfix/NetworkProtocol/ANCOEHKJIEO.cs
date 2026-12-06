using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ANCOEHKJIEO : IMessage<ANCOEHKJIEO>, IMessage, IEquatable<ANCOEHKJIEO>, IDeepCloneable<ANCOEHKJIEO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ANCOEHKJIEO> MMNJJHHIGGP = new MessageParser<ANCOEHKJIEO>(() => new ANCOEHKJIEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ODJPJOIBBBB = 1;

	private DFGPFMGIGFB PCIAHIGBHBG;

	public const int GFFKMDNFIBN = 2;

	private static readonly FieldCodec<CAEGLBFAMDG> AFAHOKMMKID = FieldCodec.ForMessage(18u, CAEGLBFAMDG.IDHIIDONIOL);

	private readonly RepeatedField<CAEGLBFAMDG> AILMACHBHLC = new RepeatedField<CAEGLBFAMDG>();

	public const int LHJBCCHLLHB = 3;

	private BJADCFOKLJF OABFILPBLDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ANCOEHKJIEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFGPFMGIGFB LKENPCMGGMN
	{
		get
		{
			return PCIAHIGBHBG;
		}
		set
		{
			PCIAHIGBHBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CAEGLBFAMDG> FDADICAIGDD => AILMACHBHLC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJADCFOKLJF BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12319u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PCIAHIGBHBG != null)
		{
			num ^= LKENPCMGGMN.GetHashCode();
		}
		num ^= AILMACHBHLC.GetHashCode();
		if (BFNMHCFDELN != BJADCFOKLJF.None)
		{
			num ^= BFNMHCFDELN.GetHashCode();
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
		if (PCIAHIGBHBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LKENPCMGGMN);
		}
		AILMACHBHLC.WriteTo(ref PIDKCNDGKEF, AFAHOKMMKID);
		if (BFNMHCFDELN != BJADCFOKLJF.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANCOEHKJIEO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ANCOEHKJIEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PCIAHIGBHBG != null)
		{
			if (PCIAHIGBHBG == null)
			{
				LKENPCMGGMN = new DFGPFMGIGFB();
			}
			LKENPCMGGMN.MergeFrom(FAGMGGJEEDO.LKENPCMGGMN);
		}
		AILMACHBHLC.Add(FAGMGGJEEDO.AILMACHBHLC);
		if (FAGMGGJEEDO.BFNMHCFDELN != BJADCFOKLJF.None)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANCOEHKJIEO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ANCOEHKJIEO(ANCOEHKJIEO FAGMGGJEEDO)
		: this()
	{
		PCIAHIGBHBG = ((FAGMGGJEEDO.PCIAHIGBHBG != null) ? FAGMGGJEEDO.PCIAHIGBHBG.Clone() : null);
		AILMACHBHLC = FAGMGGJEEDO.AILMACHBHLC.Clone();
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PCIAHIGBHBG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LKENPCMGGMN);
		}
		num += AILMACHBHLC.CalculateSize(AFAHOKMMKID);
		if (BFNMHCFDELN != BJADCFOKLJF.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ANCOEHKJIEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LKENPCMGGMN, FAGMGGJEEDO.LKENPCMGGMN))
		{
			return false;
		}
		if (!AILMACHBHLC.Equals(FAGMGGJEEDO.AILMACHBHLC))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ANCOEHKJIEO Clone()
	{
		return new ANCOEHKJIEO(this);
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
				if (PCIAHIGBHBG == null)
				{
					LKENPCMGGMN = new DFGPFMGIGFB();
				}
				NJLELAOLJLP.ReadMessage(LKENPCMGGMN);
				break;
			case 18u:
				AILMACHBHLC.AddEntriesFrom(ref NJLELAOLJLP, AFAHOKMMKID);
				break;
			case 24u:
				BFNMHCFDELN = (BJADCFOKLJF)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}
}
