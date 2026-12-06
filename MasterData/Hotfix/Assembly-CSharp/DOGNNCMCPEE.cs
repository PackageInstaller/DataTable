using System.Runtime.CompilerServices;
using LitJson;

public class DOGNNCMCPEE : KJACHEJHFFE, LKHMNFOOKPM
{
	public sealed class MOCPPAPAHOE
	{
		[CompilerGenerated]
		private string OKCJANNEIFN__BackingField = string.Empty;

		[CompilerGenerated]
		private int NEEBBMGPBFL__BackingField;

		[CompilerGenerated]
		private bool CDDNHMAGOGG__BackingField;

		public string OMLJOLDNBOE
		{
			[CompilerGenerated]
			get
			{
				return OKCJANNEIFN__BackingField;
			}
			[CompilerGenerated]
			set
			{
				OKCJANNEIFN__BackingField = value;
			}
		}

		public int DNKINNAGKKE
		{
			[CompilerGenerated]
			get
			{
				return NEEBBMGPBFL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				NEEBBMGPBFL__BackingField = value;
			}
		}

		public bool PIGBKLHFGHF
		{
			[CompilerGenerated]
			get
			{
				return CDDNHMAGOGG__BackingField;
			}
			[CompilerGenerated]
			set
			{
				CDDNHMAGOGG__BackingField = value;
			}
		}
	}

	public const int IGNHJDNHOAG = 0;

	public const int EPCLEIAGBJO = -1;

	public const int OPMBLAEFHIN = -2;

	private readonly string ICHGIPJLLOM;

	private readonly int NAIOFBIHNHJ;

	public const string BCBHOOCGPDH = "squad_blackboard";

	public void PGOBNPCMNHA()
	{
	}

	public JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = new JsonData();
		jsonData.SetJsonType(JsonType.Object);
		jsonData.set_Item("node_type", (JsonData)"action");
		jsonData.set_Item("action_type", (JsonData)OMIOPPNLOAL.FGKBDPGEDFA);
		JsonData jsonData2 = new JsonData();
		jsonData2.SetJsonType(JsonType.Object);
		jsonData2.set_Item("key", (JsonData)ICHGIPJLLOM);
		jsonData2.set_Item("value", (JsonData)NAIOFBIHNHJ);
		jsonData.set_Item("params", jsonData2);
		return jsonData;
	}

	public KJDPLLNIBGE LNKGGAMBIDN(ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		DDAGPFOHOGC dDAGPFOHOGC = JDNMKPCKAOB.KMINPCPMAPL;
		if (dDAGPFOHOGC == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		if (!dDAGPFOHOGC.EJFKOLNJNDA("squad_blackboard", out var IMBDBDFDNLH) || !(IMBDBDFDNLH is DDAGPFOHOGC dDAGPFOHOGC2))
		{
			return KJDPLLNIBGE.FAIL;
		}
		try
		{
			dDAGPFOHOGC2.FEFCMDCNIAL(ICHGIPJLLOM, NAIOFBIHNHJ);
			return KJDPLLNIBGE.SUCC;
		}
		catch
		{
			return KJDPLLNIBGE.FAIL;
		}
	}

	internal DOGNNCMCPEE(string JJHIEGJDPCP, int IMBDBDFDNLH)
	{
		ICHGIPJLLOM = JJHIEGJDPCP;
		NAIOFBIHNHJ = IMBDBDFDNLH;
	}
}
