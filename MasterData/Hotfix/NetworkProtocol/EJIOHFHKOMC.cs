using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EJIOHFHKOMC : IMessage<EJIOHFHKOMC>, IMessage, IEquatable<EJIOHFHKOMC>, IDeepCloneable<EJIOHFHKOMC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EJIOHFHKOMC> MMNJJHHIGGP = new MessageParser<EJIOHFHKOMC>(() => new EJIOHFHKOMC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IACFADAFLIG = 1;

	private NODFEJPDEFA AKPNOFKMICD;

	public const int DCNKPNMMNFE = 2;

	private uint HJNAFFBFFLN;

	public const int BKMJPKFBMHM = 3;

	private static readonly FieldCodec<uint> GEHEKIGBFEF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EJDIIPHGEJD = new RepeatedField<uint>();

	public const int AGKACFFOMEG = 4;

	private uint INNCKILGHPN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EJIOHFHKOMC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NODFEJPDEFA OJAABOLCFIE
	{
		get
		{
			return AKPNOFKMICD;
		}
		set
		{
			AKPNOFKMICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PNHBNHHPGEF
	{
		get
		{
			return HJNAFFBFFLN;
		}
		set
		{
			HJNAFFBFFLN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MOJENHHBOMH => EJDIIPHGEJD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OJAABOLCFIE);
		}
		if (PNHBNHHPGEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PNHBNHHPGEF);
		}
		EJDIIPHGEJD.WriteTo(ref PIDKCNDGKEF, GEHEKIGBFEF);
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJIOHFHKOMC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num ^= OJAABOLCFIE.GetHashCode();
		}
		if (PNHBNHHPGEF != 0)
		{
			num ^= PNHBNHHPGEF.GetHashCode();
		}
		num ^= EJDIIPHGEJD.GetHashCode();
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EJIOHFHKOMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OJAABOLCFIE != FAGMGGJEEDO.OJAABOLCFIE)
		{
			return false;
		}
		if (PNHBNHHPGEF != FAGMGGJEEDO.PNHBNHHPGEF)
		{
			return false;
		}
		if (!EJDIIPHGEJD.Equals(FAGMGGJEEDO.EJDIIPHGEJD))
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJIOHFHKOMC Clone()
	{
		return new EJIOHFHKOMC(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12189u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EJIOHFHKOMC(EJIOHFHKOMC FAGMGGJEEDO)
		: this()
	{
		AKPNOFKMICD = FAGMGGJEEDO.AKPNOFKMICD;
		HJNAFFBFFLN = FAGMGGJEEDO.HJNAFFBFFLN;
		EJDIIPHGEJD = FAGMGGJEEDO.EJDIIPHGEJD.Clone();
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				OJAABOLCFIE = (NODFEJPDEFA)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				PNHBNHHPGEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				EJDIIPHGEJD.AddEntriesFrom(ref NJLELAOLJLP, GEHEKIGBFEF);
				break;
			case 32u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EJIOHFHKOMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OJAABOLCFIE != NODFEJPDEFA.DzDefault)
			{
				OJAABOLCFIE = FAGMGGJEEDO.OJAABOLCFIE;
			}
			if (FAGMGGJEEDO.PNHBNHHPGEF != 0)
			{
				PNHBNHHPGEF = FAGMGGJEEDO.PNHBNHHPGEF;
			}
			EJDIIPHGEJD.Add(FAGMGGJEEDO.EJDIIPHGEJD);
			if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
			{
				BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EJIOHFHKOMC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OJAABOLCFIE);
		}
		if (PNHBNHHPGEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNHBNHHPGEF);
		}
		num += EJDIIPHGEJD.CalculateSize(GEHEKIGBFEF);
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
