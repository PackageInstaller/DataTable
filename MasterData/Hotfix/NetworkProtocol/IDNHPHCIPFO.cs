using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IDNHPHCIPFO : IMessage<IDNHPHCIPFO>, IMessage, IEquatable<IDNHPHCIPFO>, IDeepCloneable<IDNHPHCIPFO>, IBufferMessage
{
	private static readonly MessageParser<IDNHPHCIPFO> MMNJJHHIGGP = new MessageParser<IDNHPHCIPFO>(() => new IDNHPHCIPFO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int KENONGHDBAP = 2;

	private uint FNMFCMADMCE;

	public const int PMKFGMNOHNA = 3;

	private uint BOPJJMDPJNJ;

	public const int OCJIHBDJGFN = 4;

	private uint IGJAKOKEEKN;

	public const int BNKKNAFEJLO = 5;

	private uint ICFBKCJAPOK;

	public const int COJFFJIKGOL = 6;

	private uint LHEAPLJAMNK;

	public const int FJPFEILNBEN = 7;

	private static readonly FieldCodec<uint> LJNNMBEHFAA = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> MJDGMALLNGP = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IDNHPHCIPFO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(199);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAHBPMFMOFJ
	{
		get
		{
			return FNMFCMADMCE;
		}
		set
		{
			FNMFCMADMCE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FPKMFENGMCB
	{
		get
		{
			return BOPJJMDPJNJ;
		}
		set
		{
			BOPJJMDPJNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLMGEAEGHLC
	{
		get
		{
			return IGJAKOKEEKN;
		}
		set
		{
			IGJAKOKEEKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGEPELLDAFP
	{
		get
		{
			return LHEAPLJAMNK;
		}
		set
		{
			LHEAPLJAMNK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JCLGBGHFCPC => MJDGMALLNGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDNHPHCIPFO(IDNHPHCIPFO FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		FNMFCMADMCE = FAGMGGJEEDO.FNMFCMADMCE;
		BOPJJMDPJNJ = FAGMGGJEEDO.BOPJJMDPJNJ;
		IGJAKOKEEKN = FAGMGGJEEDO.IGJAKOKEEKN;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		LHEAPLJAMNK = FAGMGGJEEDO.LHEAPLJAMNK;
		MJDGMALLNGP = FAGMGGJEEDO.MJDGMALLNGP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDNHPHCIPFO Clone()
	{
		return new IDNHPHCIPFO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (BAHBPMFMOFJ != 0)
		{
			num ^= BAHBPMFMOFJ.GetHashCode();
		}
		if (FPKMFENGMCB != 0)
		{
			num ^= FPKMFENGMCB.GetHashCode();
		}
		if (BLMGEAEGHLC != 0)
		{
			num ^= BLMGEAEGHLC.GetHashCode();
		}
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (FGEPELLDAFP != 0)
		{
			num ^= FGEPELLDAFP.GetHashCode();
		}
		num ^= MJDGMALLNGP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IDNHPHCIPFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (BAHBPMFMOFJ != FAGMGGJEEDO.BAHBPMFMOFJ)
		{
			return false;
		}
		if (FPKMFENGMCB != FAGMGGJEEDO.FPKMFENGMCB)
		{
			return false;
		}
		if (BLMGEAEGHLC != FAGMGGJEEDO.BLMGEAEGHLC)
		{
			return false;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (FGEPELLDAFP != FAGMGGJEEDO.FGEPELLDAFP)
		{
			return false;
		}
		if (!MJDGMALLNGP.Equals(FAGMGGJEEDO.MJDGMALLNGP))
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
			case 8u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BAHBPMFMOFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FPKMFENGMCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BLMGEAEGHLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FGEPELLDAFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				MJDGMALLNGP.AddEntriesFrom(ref NJLELAOLJLP, LJNNMBEHFAA);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDNHPHCIPFO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDNHPHCIPFO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (BAHBPMFMOFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BAHBPMFMOFJ);
		}
		if (FPKMFENGMCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPKMFENGMCB);
		}
		if (BLMGEAEGHLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BLMGEAEGHLC);
		}
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (FGEPELLDAFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FGEPELLDAFP);
		}
		MJDGMALLNGP.WriteTo(ref PIDKCNDGKEF, LJNNMBEHFAA);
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
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (BAHBPMFMOFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAHBPMFMOFJ);
		}
		if (FPKMFENGMCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKMFENGMCB);
		}
		if (BLMGEAEGHLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLMGEAEGHLC);
		}
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (FGEPELLDAFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGEPELLDAFP);
		}
		num += MJDGMALLNGP.CalculateSize(LJNNMBEHFAA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IDNHPHCIPFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.BAHBPMFMOFJ != 0)
			{
				BAHBPMFMOFJ = FAGMGGJEEDO.BAHBPMFMOFJ;
			}
			if (FAGMGGJEEDO.FPKMFENGMCB != 0)
			{
				FPKMFENGMCB = FAGMGGJEEDO.FPKMFENGMCB;
			}
			if (FAGMGGJEEDO.BLMGEAEGHLC != 0)
			{
				BLMGEAEGHLC = FAGMGGJEEDO.BLMGEAEGHLC;
			}
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			if (FAGMGGJEEDO.FGEPELLDAFP != 0)
			{
				FGEPELLDAFP = FAGMGGJEEDO.FGEPELLDAFP;
			}
			MJDGMALLNGP.Add(FAGMGGJEEDO.MJDGMALLNGP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
