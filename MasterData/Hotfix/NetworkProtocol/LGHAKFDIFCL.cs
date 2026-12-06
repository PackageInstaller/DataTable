using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LGHAKFDIFCL : IMessage<LGHAKFDIFCL>, IMessage, IEquatable<LGHAKFDIFCL>, IDeepCloneable<LGHAKFDIFCL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LGHAKFDIFCL> MMNJJHHIGGP = new MessageParser<LGHAKFDIFCL>(() => new LGHAKFDIFCL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPOMIMPFNHI = 1;

	private uint CPMEEIPPOEH;

	public const int LJGGHNHHPIM = 2;

	private uint HJEGDGOMLNL;

	public const int KEGGPJLAGNJ = 3;

	private static readonly FieldCodec<uint> DDKCOEOONJH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ONLKLGKEOJO = new RepeatedField<uint>();

	public const int NPEDAOOKFKG = 4;

	private uint DCJMBCCLLFK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LGHAKFDIFCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MOLPHLKCLKJ
	{
		get
		{
			return CPMEEIPPOEH;
		}
		set
		{
			CPMEEIPPOEH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKCIGCHBGCD
	{
		get
		{
			return HJEGDGOMLNL;
		}
		set
		{
			HJEGDGOMLNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> HKIJPPHJGGG => ONLKLGKEOJO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EGCOAJNHLFH
	{
		get
		{
			return DCJMBCCLLFK;
		}
		set
		{
			DCJMBCCLLFK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGHAKFDIFCL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOLPHLKCLKJ != 0)
		{
			num ^= MOLPHLKCLKJ.GetHashCode();
		}
		if (GKCIGCHBGCD != 0)
		{
			num ^= GKCIGCHBGCD.GetHashCode();
		}
		num ^= ONLKLGKEOJO.GetHashCode();
		if (EGCOAJNHLFH != 0)
		{
			num ^= EGCOAJNHLFH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11148u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGHAKFDIFCL Clone()
	{
		return new LGHAKFDIFCL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MOLPHLKCLKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MOLPHLKCLKJ);
		}
		if (GKCIGCHBGCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GKCIGCHBGCD);
		}
		ONLKLGKEOJO.WriteTo(ref PIDKCNDGKEF, DDKCOEOONJH);
		if (EGCOAJNHLFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EGCOAJNHLFH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGHAKFDIFCL(LGHAKFDIFCL FAGMGGJEEDO)
		: this()
	{
		CPMEEIPPOEH = FAGMGGJEEDO.CPMEEIPPOEH;
		HJEGDGOMLNL = FAGMGGJEEDO.HJEGDGOMLNL;
		ONLKLGKEOJO = FAGMGGJEEDO.ONLKLGKEOJO.Clone();
		DCJMBCCLLFK = FAGMGGJEEDO.DCJMBCCLLFK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LGHAKFDIFCL()
	{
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
				MOLPHLKCLKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GKCIGCHBGCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				ONLKLGKEOJO.AddEntriesFrom(ref NJLELAOLJLP, DDKCOEOONJH);
				break;
			case 32u:
				EGCOAJNHLFH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MOLPHLKCLKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOLPHLKCLKJ);
		}
		if (GKCIGCHBGCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKCIGCHBGCD);
		}
		num += ONLKLGKEOJO.CalculateSize(DDKCOEOONJH);
		if (EGCOAJNHLFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGCOAJNHLFH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LGHAKFDIFCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOLPHLKCLKJ != FAGMGGJEEDO.MOLPHLKCLKJ)
		{
			return false;
		}
		if (GKCIGCHBGCD != FAGMGGJEEDO.GKCIGCHBGCD)
		{
			return false;
		}
		if (!ONLKLGKEOJO.Equals(FAGMGGJEEDO.ONLKLGKEOJO))
		{
			return false;
		}
		if (EGCOAJNHLFH != FAGMGGJEEDO.EGCOAJNHLFH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LGHAKFDIFCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MOLPHLKCLKJ != 0)
			{
				MOLPHLKCLKJ = FAGMGGJEEDO.MOLPHLKCLKJ;
			}
			if (FAGMGGJEEDO.GKCIGCHBGCD != 0)
			{
				GKCIGCHBGCD = FAGMGGJEEDO.GKCIGCHBGCD;
			}
			ONLKLGKEOJO.Add(FAGMGGJEEDO.ONLKLGKEOJO);
			if (FAGMGGJEEDO.EGCOAJNHLFH != 0)
			{
				EGCOAJNHLFH = FAGMGGJEEDO.EGCOAJNHLFH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
