using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HEOCHJLMBFC : FNJFJGIKAEC, IMessage<HEOCHJLMBFC>, IMessage, IEquatable<HEOCHJLMBFC>, IDeepCloneable<HEOCHJLMBFC>, OCKHJIPBLAO
{
	private static readonly MessageParser<HEOCHJLMBFC> MMNJJHHIGGP = new MessageParser<HEOCHJLMBFC>(() => new HEOCHJLMBFC());

	public const int OAGMJJIGLHF = 1;

	private uint EMPOALIKOMG;

	public const int AEOEBLHIPAL = 2;

	private string ILIANNGMIOO = "";

	public const int OINLMKLLJMC = 3;

	private string CLJOKNMDFLK = "";

	public const int PIGEODHGJJO = 4;

	private uint INFPLFNNIOJ;

	public const int HKKKCBGPEBO = 5;

	private uint FEJJBALAEIF;

	public IReadOnlyList<int> COKLNJOEACD;

	public IReadOnlyList<int> OAJLEIEFGOL;

	[DebuggerNonUserCode]
	public static MessageParser<HEOCHJLMBFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleBuffSettlementReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public string LKJHDNGIDPF
	{
		get
		{
			return ILIANNGMIOO;
		}
		set
		{
			ILIANNGMIOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NGDABEMGFMI
	{
		get
		{
			return CLJOKNMDFLK;
		}
		set
		{
			CLJOKNMDFLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ODEEJHLNNHA
	{
		get
		{
			return INFPLFNNIOJ;
		}
		set
		{
			INFPLFNNIOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public string KJABONJCOMM => LKJHDNGIDPF;

	public string LCFOCGLODOH => NGDABEMGFMI;

	public uint BPCIHPANPNO => ODEEJHLNNHA;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	[DebuggerNonUserCode]
	public HEOCHJLMBFC(HEOCHJLMBFC FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		ILIANNGMIOO = FAGMGGJEEDO.ILIANNGMIOO;
		CLJOKNMDFLK = FAGMGGJEEDO.CLJOKNMDFLK;
		INFPLFNNIOJ = FAGMGGJEEDO.INFPLFNNIOJ;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
	}

	[DebuggerNonUserCode]
	public bool Equals(HEOCHJLMBFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (LKJHDNGIDPF != FAGMGGJEEDO.LKJHDNGIDPF)
		{
			return false;
		}
		if (NGDABEMGFMI != FAGMGGJEEDO.NGDABEMGFMI)
		{
			return false;
		}
		if (ODEEJHLNNHA != FAGMGGJEEDO.ODEEJHLNNHA)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (LKJHDNGIDPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LKJHDNGIDPF);
		}
		if (NGDABEMGFMI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGDABEMGFMI);
		}
		if (ODEEJHLNNHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODEEJHLNNHA);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (LKJHDNGIDPF.Length != 0)
		{
			num ^= LKJHDNGIDPF.GetHashCode();
		}
		if (NGDABEMGFMI.Length != 0)
		{
			num ^= NGDABEMGFMI.GetHashCode();
		}
		if (ODEEJHLNNHA != 0)
		{
			num ^= ODEEJHLNNHA.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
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
		return Equals(FAGMGGJEEDO as HEOCHJLMBFC);
	}

	[DebuggerNonUserCode]
	public HEOCHJLMBFC()
	{
	}

	public override long GetID()
	{
		return MCECGOJNAPA;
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
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LKJHDNGIDPF = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NGDABEMGFMI = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				ODEEJHLNNHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	private IReadOnlyList<int> LCEPAIBAOFD(string HNJDLCLJMPB)
	{
		if (string.IsNullOrEmpty(HNJDLCLJMPB))
		{
			return Array.Empty<int>();
		}
		List<int> list = new List<int>();
		string[] array = HNJDLCLJMPB.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	[DebuggerNonUserCode]
	public HEOCHJLMBFC Clone()
	{
		return new HEOCHJLMBFC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (LKJHDNGIDPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LKJHDNGIDPF);
		}
		if (NGDABEMGFMI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NGDABEMGFMI);
		}
		if (ODEEJHLNNHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ODEEJHLNNHA);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
	}

	public void Init()
	{
		COKLNJOEACD = LCEPAIBAOFD(LKJHDNGIDPF);
		OAJLEIEFGOL = LCEPAIBAOFD(NGDABEMGFMI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEOCHJLMBFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.LKJHDNGIDPF.Length != 0)
			{
				LKJHDNGIDPF = FAGMGGJEEDO.LKJHDNGIDPF;
			}
			if (FAGMGGJEEDO.NGDABEMGFMI.Length != 0)
			{
				NGDABEMGFMI = FAGMGGJEEDO.NGDABEMGFMI;
			}
			if (FAGMGGJEEDO.ODEEJHLNNHA != 0)
			{
				ODEEJHLNNHA = FAGMGGJEEDO.ODEEJHLNNHA;
			}
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
		}
	}
}
