using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GHHBCGMLIEG : IMessage<GHHBCGMLIEG>, IMessage, IEquatable<GHHBCGMLIEG>, IDeepCloneable<GHHBCGMLIEG>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class AGAFOIKBOLA
	{
		public enum MLLDMFCHKFB
		{
			[OriginalName("Success")]
			Success,
			[OriginalName("UseServerData")]
			UseServerData,
			[OriginalName("ClientDataErr")]
			ClientDataErr
		}

		public enum DEKKGCODNMM
		{
			[OriginalName("NoFire")]
			NoFire,
			[OriginalName("FightBack")]
			FightBack,
			[OriginalName("NotKill")]
			NotKill,
			[OriginalName("SoundEffect")]
			SoundEffect,
			[OriginalName("CoverProtect")]
			CoverProtect
		}
	}

	private static readonly MessageParser<GHHBCGMLIEG> MMNJJHHIGGP = new MessageParser<GHHBCGMLIEG>(() => new GHHBCGMLIEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MOJMODMPPFH = 1;

	private AGAFOIKBOLA.MLLDMFCHKFB CKPCIEKGHCE;

	public const int JKNGKMLHHJC = 2;

	private static readonly FieldCodec<MKHECBNKFHP> NCAKCEDPMDG = FieldCodec.ForMessage(18u, MKHECBNKFHP.IDHIIDONIOL);

	private readonly RepeatedField<MKHECBNKFHP> IEHIGGJDGAB = new RepeatedField<MKHECBNKFHP>();

	public const int MLAAHJODCJD = 3;

	private AGAFOIKBOLA.DEKKGCODNMM NLPKAKAILEM;

	public const int CJKNAADOOHC = 4;

	private uint MEOKILPIJBK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GHHBCGMLIEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(120);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGAFOIKBOLA.MLLDMFCHKFB NJGEIMDBCCB
	{
		get
		{
			return CKPCIEKGHCE;
		}
		set
		{
			CKPCIEKGHCE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MKHECBNKFHP> GJPPMAPDKKF => IEHIGGJDGAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGAFOIKBOLA.DEKKGCODNMM IKPMHMOHAAB
	{
		get
		{
			return NLPKAKAILEM;
		}
		set
		{
			NLPKAKAILEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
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
				NJGEIMDBCCB = (AGAFOIKBOLA.MLLDMFCHKFB)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				IEHIGGJDGAB.AddEntriesFrom(ref NJLELAOLJLP, NCAKCEDPMDG);
				break;
			case 24u:
				IKPMHMOHAAB = (AGAFOIKBOLA.DEKKGCODNMM)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHHBCGMLIEG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 20020u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GHHBCGMLIEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NJGEIMDBCCB != AGAFOIKBOLA.MLLDMFCHKFB.Success)
			{
				NJGEIMDBCCB = FAGMGGJEEDO.NJGEIMDBCCB;
			}
			IEHIGGJDGAB.Add(FAGMGGJEEDO.IEHIGGJDGAB);
			if (FAGMGGJEEDO.IKPMHMOHAAB != AGAFOIKBOLA.DEKKGCODNMM.NoFire)
			{
				IKPMHMOHAAB = FAGMGGJEEDO.IKPMHMOHAAB;
			}
			if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
			{
				ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHHBCGMLIEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NJGEIMDBCCB != FAGMGGJEEDO.NJGEIMDBCCB)
		{
			return false;
		}
		if (!IEHIGGJDGAB.Equals(FAGMGGJEEDO.IEHIGGJDGAB))
		{
			return false;
		}
		if (IKPMHMOHAAB != FAGMGGJEEDO.IKPMHMOHAAB)
		{
			return false;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHHBCGMLIEG(GHHBCGMLIEG FAGMGGJEEDO)
		: this()
	{
		CKPCIEKGHCE = FAGMGGJEEDO.CKPCIEKGHCE;
		IEHIGGJDGAB = FAGMGGJEEDO.IEHIGGJDGAB.Clone();
		NLPKAKAILEM = FAGMGGJEEDO.NLPKAKAILEM;
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NJGEIMDBCCB != AGAFOIKBOLA.MLLDMFCHKFB.Success)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NJGEIMDBCCB);
		}
		IEHIGGJDGAB.WriteTo(ref PIDKCNDGKEF, NCAKCEDPMDG);
		if (IKPMHMOHAAB != AGAFOIKBOLA.DEKKGCODNMM.NoFire)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)IKPMHMOHAAB);
		}
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHHBCGMLIEG Clone()
	{
		return new GHHBCGMLIEG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHHBCGMLIEG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NJGEIMDBCCB != AGAFOIKBOLA.MLLDMFCHKFB.Success)
		{
			num ^= NJGEIMDBCCB.GetHashCode();
		}
		num ^= IEHIGGJDGAB.GetHashCode();
		if (IKPMHMOHAAB != AGAFOIKBOLA.DEKKGCODNMM.NoFire)
		{
			num ^= IKPMHMOHAAB.GetHashCode();
		}
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		if (NJGEIMDBCCB != AGAFOIKBOLA.MLLDMFCHKFB.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NJGEIMDBCCB);
		}
		num += IEHIGGJDGAB.CalculateSize(NCAKCEDPMDG);
		if (IKPMHMOHAAB != AGAFOIKBOLA.DEKKGCODNMM.NoFire)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IKPMHMOHAAB);
		}
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
