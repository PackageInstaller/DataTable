using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OEHOEIKKKMH : IMessage<OEHOEIKKKMH>, IMessage, IEquatable<OEHOEIKKKMH>, IDeepCloneable<OEHOEIKKKMH>, IBufferMessage
{
	private static readonly MessageParser<OEHOEIKKKMH> MMNJJHHIGGP = new MessageParser<OEHOEIKKKMH>(() => new OEHOEIKKKMH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int FLIHMMPLEJM = 2;

	private IFJCENJHPJC INLCOHFKPJP;

	public const int BLHBOOEJEHH = 3;

	private int DPJAPMFIFIF;

	public const int MPBILGGHGMF = 4;

	private static readonly FieldCodec<int> PFKGBECLCGN = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> OALOFBOGFDP = new RepeatedField<int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OEHOEIKKKMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFJCENJHPJC IMEHFOJFKKB
	{
		get
		{
			return INLCOHFKPJP;
		}
		set
		{
			INLCOHFKPJP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PIHCOFLJBDH
	{
		get
		{
			return DPJAPMFIFIF;
		}
		set
		{
			DPJAPMFIFIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> NFINBOEOCOC => OALOFBOGFDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEHOEIKKKMH(OEHOEIKKKMH FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		INLCOHFKPJP = ((FAGMGGJEEDO.INLCOHFKPJP != null) ? FAGMGGJEEDO.INLCOHFKPJP.Clone() : null);
		DPJAPMFIFIF = FAGMGGJEEDO.DPJAPMFIFIF;
		OALOFBOGFDP = FAGMGGJEEDO.OALOFBOGFDP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEHOEIKKKMH Clone()
	{
		return new OEHOEIKKKMH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (INLCOHFKPJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IMEHFOJFKKB);
		}
		if (PIHCOFLJBDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PIHCOFLJBDH);
		}
		OALOFBOGFDP.WriteTo(ref PIDKCNDGKEF, PFKGBECLCGN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OEHOEIKKKMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (!object.Equals(IMEHFOJFKKB, FAGMGGJEEDO.IMEHFOJFKKB))
		{
			return false;
		}
		if (PIHCOFLJBDH != FAGMGGJEEDO.PIHCOFLJBDH)
		{
			return false;
		}
		if (!OALOFBOGFDP.Equals(FAGMGGJEEDO.OALOFBOGFDP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OEHOEIKKKMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
		{
			GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
		}
		if (FAGMGGJEEDO.INLCOHFKPJP != null)
		{
			if (INLCOHFKPJP == null)
			{
				IMEHFOJFKKB = new IFJCENJHPJC();
			}
			IMEHFOJFKKB.MergeFrom(FAGMGGJEEDO.IMEHFOJFKKB);
		}
		if (FAGMGGJEEDO.PIHCOFLJBDH != 0)
		{
			PIHCOFLJBDH = FAGMGGJEEDO.PIHCOFLJBDH;
		}
		OALOFBOGFDP.Add(FAGMGGJEEDO.OALOFBOGFDP);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (INLCOHFKPJP != null)
		{
			num ^= IMEHFOJFKKB.GetHashCode();
		}
		if (PIHCOFLJBDH != 0)
		{
			num ^= PIHCOFLJBDH.GetHashCode();
		}
		num ^= OALOFBOGFDP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEHOEIKKKMH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEHOEIKKKMH()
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (INLCOHFKPJP == null)
				{
					IMEHFOJFKKB = new IFJCENJHPJC();
				}
				NJLELAOLJLP.ReadMessage(IMEHFOJFKKB);
				break;
			case 24u:
				PIHCOFLJBDH = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
			case 34u:
				OALOFBOGFDP.AddEntriesFrom(ref NJLELAOLJLP, PFKGBECLCGN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (INLCOHFKPJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IMEHFOJFKKB);
		}
		if (PIHCOFLJBDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PIHCOFLJBDH);
		}
		num += OALOFBOGFDP.CalculateSize(PFKGBECLCGN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
