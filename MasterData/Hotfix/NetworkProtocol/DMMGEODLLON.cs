using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DMMGEODLLON : IMessage<DMMGEODLLON>, IMessage, IEquatable<DMMGEODLLON>, IDeepCloneable<DMMGEODLLON>, IBufferMessage
{
	private static readonly MessageParser<DMMGEODLLON> MMNJJHHIGGP = new MessageParser<DMMGEODLLON>(() => new DMMGEODLLON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDKHLMIMDFN = 1;

	private int KNMOEHPGIFE;

	public const int LJBNANFLIFE = 2;

	private static readonly FieldCodec<int> FOAEPAHGDFL = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> MFDPKNPIHGM = new RepeatedField<int>();

	public const int FELFNMPGBEN = 3;

	private int KKDFKPJMBAO;

	public const int MGFGFDKKGAA = 4;

	private int APCNBHLJMGA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DMMGEODLLON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NIGNAOPNOIE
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
	public RepeatedField<int> DIFCCEDIELO => MFDPKNPIHGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IFPPGFFLDBH
	{
		get
		{
			return KKDFKPJMBAO;
		}
		set
		{
			KKDFKPJMBAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NIKDBKHIKCC
	{
		get
		{
			return APCNBHLJMGA;
		}
		set
		{
			APCNBHLJMGA = value;
		}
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
		num ^= MFDPKNPIHGM.GetHashCode();
		if (IFPPGFFLDBH != 0)
		{
			num ^= IFPPGFFLDBH.GetHashCode();
		}
		if (NIKDBKHIKCC != 0)
		{
			num ^= NIKDBKHIKCC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
			case 18u:
				MFDPKNPIHGM.AddEntriesFrom(ref NJLELAOLJLP, FOAEPAHGDFL);
				break;
			case 24u:
				IFPPGFFLDBH = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				NIKDBKHIKCC = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMMGEODLLON(DMMGEODLLON FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		MFDPKNPIHGM = FAGMGGJEEDO.MFDPKNPIHGM.Clone();
		KKDFKPJMBAO = FAGMGGJEEDO.KKDFKPJMBAO;
		APCNBHLJMGA = FAGMGGJEEDO.APCNBHLJMGA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DMMGEODLLON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			MFDPKNPIHGM.Add(FAGMGGJEEDO.MFDPKNPIHGM);
			if (FAGMGGJEEDO.IFPPGFFLDBH != 0)
			{
				IFPPGFFLDBH = FAGMGGJEEDO.IFPPGFFLDBH;
			}
			if (FAGMGGJEEDO.NIKDBKHIKCC != 0)
			{
				NIKDBKHIKCC = FAGMGGJEEDO.NIKDBKHIKCC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NIGNAOPNOIE);
		}
		num += MFDPKNPIHGM.CalculateSize(FOAEPAHGDFL);
		if (IFPPGFFLDBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IFPPGFFLDBH);
		}
		if (NIKDBKHIKCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NIKDBKHIKCC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMMGEODLLON Clone()
	{
		return new DMMGEODLLON(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(NIGNAOPNOIE);
		}
		MFDPKNPIHGM.WriteTo(ref PIDKCNDGKEF, FOAEPAHGDFL);
		if (IFPPGFFLDBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IFPPGFFLDBH);
		}
		if (NIKDBKHIKCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(NIKDBKHIKCC);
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
		return Equals(FAGMGGJEEDO as DMMGEODLLON);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DMMGEODLLON()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DMMGEODLLON FAGMGGJEEDO)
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
		if (!MFDPKNPIHGM.Equals(FAGMGGJEEDO.MFDPKNPIHGM))
		{
			return false;
		}
		if (IFPPGFFLDBH != FAGMGGJEEDO.IFPPGFFLDBH)
		{
			return false;
		}
		if (NIKDBKHIKCC != FAGMGGJEEDO.NIKDBKHIKCC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
}
