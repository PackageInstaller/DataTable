using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using LitJson;

public abstract class NNLJABKOJOH : Sequence, MLDEKKGCFHG, LODGNKNKJBI
{
	public NCKPFMJOBJH FCLPJNCIBBB;

	private EECGILIAIAN DANGLOLIBAD;

	[DarkovBehaviorDesignerExportParam("min_commit_ms", "最小承诺运行时间(ms)", "候选项被选中后至少运行的时间。默认 0，<=0 表示无最小承诺限制。")]
	public int FFIGKOHPOCG;

	private bool KGKIJELOKMP;

	[CompilerGenerated]
	private readonly string OMGKMLPPLGL__BackingField;

	[CompilerGenerated]
	private readonly string OBPPLHCHCBG__BackingField;

	protected abstract string GAHHEFMMLNF { get; }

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

	public virtual JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = new JsonData();
		jsonData.set_Item("node_type", (JsonData)"utility_candidate");
		JsonData jsonData2 = new JsonData();
		jsonData2.SetJsonType(JsonType.Object);
		jsonData.set_Item("params", jsonData2);
		jsonData.set_Item("score_type", (JsonData)GAHHEFMMLNF);
		if (FFIGKOHPOCG > 0)
		{
			jsonData.set_Item("min_commit_ms", (JsonData)FFIGKOHPOCG);
		}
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

	public void PCCFLJFFNDB(EECGILIAIAN FBDAJJHBKAD)
	{
		DANGLOLIBAD = FBDAJJHBKAD;
	}

	public virtual long OOPCDMFNNIE(ENDHLKKDEPG JDNMKPCKAOB)
	{
		return 0L;
	}

	protected void ADNOMJPDFDF()
	{
		if (FCLPJNCIBBB == null)
		{
			FCLPJNCIBBB = Owner?.DarKovBtComp as NCKPFMJOBJH;
		}
	}

	public override bool CanRunParallelChildren()
	{
		return KGKIJELOKMP;
	}

	public override TaskStatus OnUpdate()
	{
		foreach (BehaviorTree.Task child in children)
		{
			_ = child;
		}
		return base.OnUpdate();
	}

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		FCLPJNCIBBB = Owner.DarKovBtComp as NCKPFMJOBJH;
	}
}
