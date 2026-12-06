using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBNPBKKNGHC : FNJFJGIKAEC, IMessage<HBNPBKKNGHC>, IMessage, IEquatable<HBNPBKKNGHC>, IDeepCloneable<HBNPBKKNGHC>
{
	private static readonly MessageParser<HBNPBKKNGHC> MMNJJHHIGGP = new MessageParser<HBNPBKKNGHC>(() => new HBNPBKKNGHC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int LOAPFBHDOMJ = 3;

	private uint OBENDHOHDBJ;

	public const int OGGKMPOMEOH = 4;

	private string BCMOCLBBOBE = "";

	public const int PIDNAHOEHBM = 5;

	private static readonly FieldCodec<uint> OAIMGGIAGLF = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OLLFNLGEPMJ = new RepeatedField<uint>();

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int ENOHJGFBMOJ = 7;

	private JPKBLHJDOAI FIJGNKEPAHO;

	[DebuggerNonUserCode]
	public static MessageParser<HBNPBKKNGHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerRankReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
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
	public uint AHLAFIEFBED
	{
		get
		{
			return OBENDHOHDBJ;
		}
		set
		{
			OBENDHOHDBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NNNPBEJJEGB
	{
		get
		{
			return BCMOCLBBOBE;
		}
		set
		{
			BCMOCLBBOBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IHGMJOAKGED => OLLFNLGEPMJ;

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LIKDJPIGFAF
	{
		get
		{
			return FIJGNKEPAHO;
		}
		set
		{
			FIJGNKEPAHO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint FABLLFFFNCE => AHLAFIEFBED;

	public string JJKHNFCHHJJ => NNNPBEJJEGB;

	public RepeatedField<uint> CNLBPPIMJAB => IHGMJOAKGED;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI HPHDIBDIACK => LIKDJPIGFAF;

	[DebuggerNonUserCode]
	public HBNPBKKNGHC Clone()
	{
		return new HBNPBKKNGHC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBNPBKKNGHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.AHLAFIEFBED != 0)
		{
			AHLAFIEFBED = FAGMGGJEEDO.AHLAFIEFBED;
		}
		if (FAGMGGJEEDO.NNNPBEJJEGB.Length != 0)
		{
			NNNPBEJJEGB = FAGMGGJEEDO.NNNPBEJJEGB;
		}
		OLLFNLGEPMJ.Add(FAGMGGJEEDO.OLLFNLGEPMJ);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.FIJGNKEPAHO != null)
		{
			if (FIJGNKEPAHO == null)
			{
				FIJGNKEPAHO = new JPKBLHJDOAI();
			}
			LIKDJPIGFAF.MergeFrom(FAGMGGJEEDO.LIKDJPIGFAF);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HBNPBKKNGHC()
	{
	}

	[DebuggerNonUserCode]
	public HBNPBKKNGHC(HBNPBKKNGHC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OBENDHOHDBJ = FAGMGGJEEDO.OBENDHOHDBJ;
		BCMOCLBBOBE = FAGMGGJEEDO.BCMOCLBBOBE;
		OLLFNLGEPMJ = FAGMGGJEEDO.OLLFNLGEPMJ.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		LIKDJPIGFAF = ((FAGMGGJEEDO.FIJGNKEPAHO != null) ? FAGMGGJEEDO.LIKDJPIGFAF.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(HBNPBKKNGHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (AHLAFIEFBED != FAGMGGJEEDO.AHLAFIEFBED)
		{
			return false;
		}
		if (NNNPBEJJEGB != FAGMGGJEEDO.NNNPBEJJEGB)
		{
			return false;
		}
		if (!OLLFNLGEPMJ.Equals(FAGMGGJEEDO.OLLFNLGEPMJ))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(LIKDJPIGFAF, FAGMGGJEEDO.LIKDJPIGFAF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AHLAFIEFBED = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NNNPBEJJEGB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				OLLFNLGEPMJ.AddEntriesFrom(NJLELAOLJLP, OAIMGGIAGLF);
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (FIJGNKEPAHO == null)
				{
					FIJGNKEPAHO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FIJGNKEPAHO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (AHLAFIEFBED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHLAFIEFBED);
		}
		if (NNNPBEJJEGB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NNNPBEJJEGB);
		}
		num += OLLFNLGEPMJ.CalculateSize(OAIMGGIAGLF);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (FIJGNKEPAHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LIKDJPIGFAF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBNPBKKNGHC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (AHLAFIEFBED != 0)
		{
			num ^= AHLAFIEFBED.GetHashCode();
		}
		if (NNNPBEJJEGB.Length != 0)
		{
			num ^= NNNPBEJJEGB.GetHashCode();
		}
		num ^= OLLFNLGEPMJ.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (FIJGNKEPAHO != null)
		{
			num ^= LIKDJPIGFAF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (AHLAFIEFBED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AHLAFIEFBED);
		}
		if (NNNPBEJJEGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NNNPBEJJEGB);
		}
		OLLFNLGEPMJ.WriteTo(PIDKCNDGKEF, OAIMGGIAGLF);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (FIJGNKEPAHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LIKDJPIGFAF);
		}
	}
}
