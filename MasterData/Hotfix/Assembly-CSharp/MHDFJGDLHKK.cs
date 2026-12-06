using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime.Tasks;
using LitJson;

public abstract class MHDFJGDLHKK : Decorator, KJACHEJHFFE, LODGNKNKJBI
{
	public const string BBEIHACLMFM = "新暗区";

	[CompilerGenerated]
	private readonly string OBPPLHCHCBG__BackingField;

	[CompilerGenerated]
	private readonly string OMGKMLPPLGL__BackingField;

	public virtual string CBKAMNBKFLA
	{
		[CompilerGenerated]
		get
		{
			return OBPPLHCHCBG__BackingField;
		}
	}

	public virtual string EOKMEBKMKNC
	{
		[CompilerGenerated]
		get
		{
			return OMGKMLPPLGL__BackingField;
		}
	}

	public bool FEMOBHOGCKG()
	{
		return true;
	}

	public abstract string JHIGGHJAAOF();

	private string CONGGHPNGCB()
	{
		return JHIGGHJAAOF();
	}

	public virtual JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = new JsonData { ["node_type"] = CONGGHPNGCB() };
		JsonData jsonData2 = new JsonData();
		jsonData.set_Item("params", jsonData2);
		if (!string.IsNullOrEmpty(CBKAMNBKFLA))
		{
			jsonData2.set_Item("description", (JsonData)CBKAMNBKFLA);
		}
		if (!string.IsNullOrEmpty(EOKMEBKMKNC))
		{
			jsonData2.set_Item("expression", (JsonData)EOKMEBKMKNC);
		}
		return jsonData;
	}

	public KJDPLLNIBGE LNKGGAMBIDN(ENDHLKKDEPG JDNMKPCKAOB)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void PGOBNPCMNHA()
	{
	}
}
