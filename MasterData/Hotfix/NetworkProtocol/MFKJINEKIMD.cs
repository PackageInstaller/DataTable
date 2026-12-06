using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MFKJINEKIMD : IMessage<MFKJINEKIMD>, IMessage, IEquatable<MFKJINEKIMD>, IDeepCloneable<MFKJINEKIMD>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class HJJOKFNNFEE
	{
		public enum LGAGOPBNLAE
		{
			[OriginalName("OpTypeNone")]
			None,
			[OriginalName("OpTypeSpawnGunGroup")]
			SpawnGunGroup,
			[OriginalName("OpTypeMoveGunGroup")]
			MoveGunGroup,
			[OriginalName("OpTypeSwapGunGroup")]
			SwapGunGroup,
			[OriginalName("OpTypeFastCombat")]
			FastCombat,
			[OriginalName("OpTypeAbandonCombat")]
			AbandonCombat,
			[OriginalName("OpTypeSetSLGCombatResult")]
			SetSlgcombatResult,
			[OriginalName("OpTypeCollect")]
			Collect,
			[OriginalName("OpTypeSelectEventOption")]
			SelectEventOption,
			[OriginalName("OpTypeManualSupply")]
			ManualSupply,
			[OriginalName("OpTypeTeleportGunGroup")]
			TeleportGunGroup
		}
	}

	private static readonly MessageParser<MFKJINEKIMD> MMNJJHHIGGP = new MessageParser<MFKJINEKIMD>(() => new MFKJINEKIMD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DJKFPGGEHGG = 1;

	private HJJOKFNNFEE.LGAGOPBNLAE KPINFJPHDIM;

	public const int LHJBCCHLLHB = 2;

	private ByteString OABFILPBLDD = ByteString.Empty;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MFKJINEKIMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HJJOKFNNFEE.LGAGOPBNLAE DGLKPNPFLJJ
	{
		get
		{
			return KPINFJPHDIM;
		}
		set
		{
			KPINFJPHDIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DGLKPNPFLJJ != HJJOKFNNFEE.LGAGOPBNLAE.None)
		{
			num ^= DGLKPNPFLJJ.GetHashCode();
		}
		if (BFNMHCFDELN.Length != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFKJINEKIMD(MFKJINEKIMD FAGMGGJEEDO)
		: this()
	{
		KPINFJPHDIM = FAGMGGJEEDO.KPINFJPHDIM;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DGLKPNPFLJJ != HJJOKFNNFEE.LGAGOPBNLAE.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)DGLKPNPFLJJ);
		}
		if (BFNMHCFDELN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteBytes(BFNMHCFDELN);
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
		return Equals(FAGMGGJEEDO as MFKJINEKIMD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DGLKPNPFLJJ != HJJOKFNNFEE.LGAGOPBNLAE.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DGLKPNPFLJJ);
		}
		if (BFNMHCFDELN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(BFNMHCFDELN);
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
				DGLKPNPFLJJ = (HJJOKFNNFEE.LGAGOPBNLAE)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				BFNMHCFDELN = NJLELAOLJLP.ReadBytes();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFKJINEKIMD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MFKJINEKIMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DGLKPNPFLJJ != FAGMGGJEEDO.DGLKPNPFLJJ)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFKJINEKIMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DGLKPNPFLJJ != HJJOKFNNFEE.LGAGOPBNLAE.None)
			{
				DGLKPNPFLJJ = FAGMGGJEEDO.DGLKPNPFLJJ;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN.Length != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFKJINEKIMD Clone()
	{
		return new MFKJINEKIMD(this);
	}
}
