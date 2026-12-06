using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnityEngine;

[DefaultMember("Item")]
public sealed class OIMGAMBFGMK : IMessage<OIMGAMBFGMK>, IMessage, IEquatable<OIMGAMBFGMK>, IDeepCloneable<OIMGAMBFGMK>
{
	private static readonly MessageParser<OIMGAMBFGMK> MMNJJHHIGGP = new MessageParser<OIMGAMBFGMK>(() => new OIMGAMBFGMK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AKJNMAMGPDO = 1;

	private static readonly FieldCodec<NACLBMPBJGO> GHOPCPCAKGA = FieldCodec.ForMessage(10u, NACLBMPBJGO.IDHIIDONIOL);

	private readonly RepeatedField<NACLBMPBJGO> MIGCDMMOBHP = new RepeatedField<NACLBMPBJGO>();

	private readonly Dictionary<string, NACLBMPBJGO> MBAJBPFBJND = new Dictionary<string, NACLBMPBJGO>();

	public const string FDPKOGHKFDM = "m_LocalPosition";

	private readonly Dictionary<string, NACLBMPBJGO[]> FCDDGLIFIOO = new Dictionary<string, NACLBMPBJGO[]>();

	[CompilerGenerated]
	private Vector3 ENJDOLKENIF__BackingField;

	[CompilerGenerated]
	private float CNLEIBEKBOP__BackingField;

	[DebuggerNonUserCode]
	public static MessageParser<OIMGAMBFGMK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNADIGAFOEC.AJBGJDMNCDO.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NACLBMPBJGO> DGHHOHGAEDG => MIGCDMMOBHP;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public NACLBMPBJGO JOKJKBCBJAG(string JJHIEGJDPCP)
	{
		if (MBAJBPFBJND.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		return null;
	}

	public Vector3 BBFBMIELION
	{
		[CompilerGenerated]
		get
		{
			return ENJDOLKENIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENJDOLKENIF__BackingField = value;
		}
	}

	public float ECDABHLHDLE
	{
		[CompilerGenerated]
		get
		{
			return CNLEIBEKBOP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CNLEIBEKBOP__BackingField = value;
		}
	}

	private void HAOPMDENGHM()
	{
		if (FCDDGLIFIOO.ContainsKey("m_LocalPosition"))
		{
			JGIEGFKJFEH jGIEGFKJFEH = JBNIPLNKLEH("m_LocalPosition")[0].FIEDCPEEAPO.LastOrDefault();
			if (jGIEGFKJFEH == null)
			{
				ECDABHLHDLE = 0f;
			}
			else
			{
				ECDABHLHDLE = (float)jGIEGFKJFEH.FJGEBJEBPJG * 0.001f;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIMGAMBFGMK);
	}

	private static int OHPNBKIAGHH(string PDHMIFOADMN)
	{
		return PDHMIFOADMN switch
		{
			"x" => 0, 
			"y" => 1, 
			"z" => 2, 
			_ => -1, 
		};
	}

	public NACLBMPBJGO[] JBNIPLNKLEH(string LOFOELMBDBM)
	{
		FCDDGLIFIOO.TryGetValue(LOFOELMBDBM, out var value);
		return value;
	}

	private void CEPPPPGCPDB()
	{
		foreach (NACLBMPBJGO item in DGHHOHGAEDG)
		{
			string key = item.KKKCAGAAEDA.Split(FOLNGIKNDAM.NPALCHGPCEG)[0];
			string pDHMIFOADMN = item.KKKCAGAAEDA.Split(FOLNGIKNDAM.NPALCHGPCEG)[1];
			if (!FCDDGLIFIOO.ContainsKey(key))
			{
				FCDDGLIFIOO.Add(key, new NACLBMPBJGO[3]);
			}
			NACLBMPBJGO[] array = FCDDGLIFIOO.get_Item(key);
			int num = OHPNBKIAGHH(pDHMIFOADMN);
			if (num != -1)
			{
				array[num] = item;
			}
		}
		KHKHBKILFDJ();
		HAOPMDENGHM();
	}

	[DebuggerNonUserCode]
	public OIMGAMBFGMK(OIMGAMBFGMK FAGMGGJEEDO)
		: this()
	{
		MIGCDMMOBHP = FAGMGGJEEDO.MIGCDMMOBHP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public void LPGHBBNLIFA()
	{
		foreach (NACLBMPBJGO item in DGHHOHGAEDG)
		{
			string key = item.KKKCAGAAEDA;
			if (!MBAJBPFBJND.ContainsKey(key))
			{
				MBAJBPFBJND.Add(key, item);
			}
		}
		CEPPPPGCPDB();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OIMGAMBFGMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MIGCDMMOBHP.Add(FAGMGGJEEDO.MIGCDMMOBHP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MIGCDMMOBHP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	private void KHKHBKILFDJ()
	{
		if (FCDDGLIFIOO.ContainsKey("m_LocalPosition"))
		{
			NACLBMPBJGO[] array = JBNIPLNKLEH("m_LocalPosition");
			JGIEGFKJFEH jGIEGFKJFEH = array[0].FIEDCPEEAPO.LastOrDefault();
			JGIEGFKJFEH jGIEGFKJFEH2 = array[1].FIEDCPEEAPO.LastOrDefault();
			JGIEGFKJFEH jGIEGFKJFEH3 = array[2].FIEDCPEEAPO.LastOrDefault();
			if (jGIEGFKJFEH == null || jGIEGFKJFEH2 == null || jGIEGFKJFEH3 == null)
			{
				BBFBMIELION = Vector3.zero;
			}
			else
			{
				BBFBMIELION = new Vector3(jGIEGFKJFEH.DNKINNAGKKE, jGIEGFKJFEH2.DNKINNAGKKE, jGIEGFKJFEH3.DNKINNAGKKE) * 0.001f;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		MIGCDMMOBHP.WriteTo(PIDKCNDGKEF, GHOPCPCAKGA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
			}
			else
			{
				MIGCDMMOBHP.AddEntriesFrom(NJLELAOLJLP, GHOPCPCAKGA);
			}
		}
	}

	[DebuggerNonUserCode]
	public OIMGAMBFGMK()
	{
	}

	[DebuggerNonUserCode]
	public OIMGAMBFGMK Clone()
	{
		return new OIMGAMBFGMK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MIGCDMMOBHP.CalculateSize(GHOPCPCAKGA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OIMGAMBFGMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MIGCDMMOBHP.Equals(FAGMGGJEEDO.MIGCDMMOBHP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public Vector3 DIGBPALPCIE(float LMPKNNDBFFF)
	{
		Vector3 zero = Vector3.zero;
		if (FCDDGLIFIOO.ContainsKey("m_LocalPosition"))
		{
			NACLBMPBJGO[] array = FCDDGLIFIOO.get_Item("m_LocalPosition");
			zero.x = array[0].NNANHFAGKBI(LMPKNNDBFFF);
			zero.y = array[1].NNANHFAGKBI(LMPKNNDBFFF);
			zero.z = array[2].NNANHFAGKBI(LMPKNNDBFFF);
		}
		return zero;
	}
}
