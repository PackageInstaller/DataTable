using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using LitJson;

public abstract class GLIIJHFNMJD : Conditional, LODGNKNKJBI
{
	public NCKPFMJOBJH FCLPJNCIBBB;

	private EECGILIAIAN DANGLOLIBAD;

	[CompilerGenerated]
	private readonly string OMGKMLPPLGL__BackingField;

	[CompilerGenerated]
	private readonly string OBPPLHCHCBG__BackingField;

	protected abstract string EDMLKLAIHBN { get; }

	protected NOIBENINIII EEIBFEOJKPE => FCLPJNCIBBB.IPDNKGEFHAN();

	protected EECGILIAIAN OJMGDPAPKNL
	{
		get
		{
			EECGILIAIAN eECGILIAIAN = DANGLOLIBAD;
			if (eECGILIAIAN == null)
			{
				NCKPFMJOBJH fCLPJNCIBBB = FCLPJNCIBBB;
				if (fCLPJNCIBBB == null)
				{
					return null;
				}
				eECGILIAIAN = fCLPJNCIBBB.NKGFNBPBCGI<EECGILIAIAN>();
			}
			return eECGILIAIAN;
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

	public virtual string CBKAMNBKFLA
	{
		[CompilerGenerated]
		get
		{
			return OBPPLHCHCBG__BackingField;
		}
	}

	public override TaskStatus OnUpdate()
	{
		return base.OnUpdate();
	}

	protected T EBLKFOJMMBO<T>(string JJHIEGJDPCP) where T : SharedVariable
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	protected void GMLMDALGKNC(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	public void PCCFLJFFNDB(EECGILIAIAN FBDAJJHBKAD)
	{
		DANGLOLIBAD = FBDAJJHBKAD;
	}

	public virtual JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = new JsonData { ["node_type"] = "condition" };
		JsonData jsonData2 = new JsonData();
		jsonData2.SetJsonType(JsonType.Object);
		jsonData.set_Item("params", jsonData2);
		jsonData.set_Item("condition_type", (JsonData)EDMLKLAIHBN);
		if (!string.IsNullOrEmpty(EOKMEBKMKNC))
		{
			jsonData2.set_Item("expression", (JsonData)EOKMEBKMKNC);
		}
		if (!string.IsNullOrEmpty(CBKAMNBKFLA))
		{
			jsonData2.set_Item("description", (JsonData)CBKAMNBKFLA);
		}
		return jsonData;
	}

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		FCLPJNCIBBB = Owner?.DarKovBtComp as NCKPFMJOBJH;
	}
}
