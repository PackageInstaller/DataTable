using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CDGIGKCKBGD : IMessage<CDGIGKCKBGD>, IMessage, IEquatable<CDGIGKCKBGD>, IDeepCloneable<CDGIGKCKBGD>, IBufferMessage
{
	private static readonly MessageParser<CDGIGKCKBGD> MMNJJHHIGGP = new MessageParser<CDGIGKCKBGD>(() => new CDGIGKCKBGD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FAJAKBGJFKC = 1;

	private KEODDBIBANI GPDKLIIJFHF;

	public const int LPIGENGLMLC = 2;

	private static readonly FieldCodec<KEODDBIBANI> IMFAPCLOAHO = FieldCodec.ForMessage(18u, KEODDBIBANI.IDHIIDONIOL);

	private readonly RepeatedField<KEODDBIBANI> EOFPNCOJOCK = new RepeatedField<KEODDBIBANI>();

	public const int DDHAGAJKEMK = 3;

	private int EEHKGPCDJJP;

	public const int DNBEMJFHGLB = 4;

	private uint EJNLGPOEKDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CDGIGKCKBGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEODDBIBANI JEIHABHDHOH
	{
		get
		{
			return GPDKLIIJFHF;
		}
		set
		{
			GPDKLIIJFHF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KEODDBIBANI> BONNJGHCNBD => EOFPNCOJOCK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NKADKGAMLLJ
	{
		get
		{
			return EEHKGPCDJJP;
		}
		set
		{
			EEHKGPCDJJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HMBAIKJEIPK
	{
		get
		{
			return EJNLGPOEKDO;
		}
		set
		{
			EJNLGPOEKDO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDGIGKCKBGD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CDGIGKCKBGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JEIHABHDHOH, FAGMGGJEEDO.JEIHABHDHOH))
		{
			return false;
		}
		if (!EOFPNCOJOCK.Equals(FAGMGGJEEDO.EOFPNCOJOCK))
		{
			return false;
		}
		if (NKADKGAMLLJ != FAGMGGJEEDO.NKADKGAMLLJ)
		{
			return false;
		}
		if (HMBAIKJEIPK != FAGMGGJEEDO.HMBAIKJEIPK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDGIGKCKBGD(CDGIGKCKBGD FAGMGGJEEDO)
		: this()
	{
		GPDKLIIJFHF = ((FAGMGGJEEDO.GPDKLIIJFHF != null) ? FAGMGGJEEDO.GPDKLIIJFHF.Clone() : null);
		EOFPNCOJOCK = FAGMGGJEEDO.EOFPNCOJOCK.Clone();
		EEHKGPCDJJP = FAGMGGJEEDO.EEHKGPCDJJP;
		EJNLGPOEKDO = FAGMGGJEEDO.EJNLGPOEKDO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPDKLIIJFHF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JEIHABHDHOH);
		}
		EOFPNCOJOCK.WriteTo(ref PIDKCNDGKEF, IMFAPCLOAHO);
		if (NKADKGAMLLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(NKADKGAMLLJ);
		}
		if (HMBAIKJEIPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HMBAIKJEIPK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CDGIGKCKBGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPDKLIIJFHF != null)
		{
			if (GPDKLIIJFHF == null)
			{
				JEIHABHDHOH = new KEODDBIBANI();
			}
			JEIHABHDHOH.MergeFrom(FAGMGGJEEDO.JEIHABHDHOH);
		}
		EOFPNCOJOCK.Add(FAGMGGJEEDO.EOFPNCOJOCK);
		if (FAGMGGJEEDO.NKADKGAMLLJ != 0)
		{
			NKADKGAMLLJ = FAGMGGJEEDO.NKADKGAMLLJ;
		}
		if (FAGMGGJEEDO.HMBAIKJEIPK != 0)
		{
			HMBAIKJEIPK = FAGMGGJEEDO.HMBAIKJEIPK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPDKLIIJFHF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEIHABHDHOH);
		}
		num += EOFPNCOJOCK.CalculateSize(IMFAPCLOAHO);
		if (NKADKGAMLLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NKADKGAMLLJ);
		}
		if (HMBAIKJEIPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMBAIKJEIPK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDGIGKCKBGD Clone()
	{
		return new CDGIGKCKBGD(this);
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
			case 10u:
				if (GPDKLIIJFHF == null)
				{
					JEIHABHDHOH = new KEODDBIBANI();
				}
				NJLELAOLJLP.ReadMessage(JEIHABHDHOH);
				break;
			case 18u:
				EOFPNCOJOCK.AddEntriesFrom(ref NJLELAOLJLP, IMFAPCLOAHO);
				break;
			case 24u:
				NKADKGAMLLJ = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				HMBAIKJEIPK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPDKLIIJFHF != null)
		{
			num ^= JEIHABHDHOH.GetHashCode();
		}
		num ^= EOFPNCOJOCK.GetHashCode();
		if (NKADKGAMLLJ != 0)
		{
			num ^= NKADKGAMLLJ.GetHashCode();
		}
		if (HMBAIKJEIPK != 0)
		{
			num ^= HMBAIKJEIPK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDGIGKCKBGD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
