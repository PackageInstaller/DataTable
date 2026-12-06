using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using LitJson;

namespace GF.DarKov;

public abstract class DarKovEnemyBtActionBase : Action, KJACHEJHFFE, LODGNKNKJBI
{
	[CompilerGenerated]
	private readonly string Expression__BackingField;

	[CompilerGenerated]
	private readonly string Description__BackingField;

	[CompilerGenerated]
	private NCKPFMJOBJH darKovBtComp__BackingField;

	private EECGILIAIAN _puppetOverride;

	protected abstract string PGCPEMEDFHF { get; }

	protected NOIBENINIII EEIBFEOJKPE => FCLPJNCIBBB.IPDNKGEFHAN();

	public virtual string EOKMEBKMKNC
	{
		[CompilerGenerated]
		get
		{
			return Expression__BackingField;
		}
	}

	public virtual string CBKAMNBKFLA
	{
		[CompilerGenerated]
		get
		{
			return Description__BackingField;
		}
	}

	protected NCKPFMJOBJH FCLPJNCIBBB
	{
		[CompilerGenerated]
		get
		{
			return darKovBtComp__BackingField;
		}
		[CompilerGenerated]
		set
		{
			darKovBtComp__BackingField = value;
		}
	}

	protected EECGILIAIAN OJMGDPAPKNL
	{
		get
		{
			EECGILIAIAN eECGILIAIAN = _puppetOverride;
			if (eECGILIAIAN == null)
			{
				NCKPFMJOBJH nCKPFMJOBJH = FCLPJNCIBBB;
				if (nCKPFMJOBJH == null)
				{
					return null;
				}
				eECGILIAIAN = nCKPFMJOBJH.NKGFNBPBCGI<EECGILIAIAN>();
			}
			return eECGILIAIAN;
		}
	}

	private void ADNOMJPDFDF()
	{
		if (FCLPJNCIBBB == null && INHKLPMILGC(out var HEPBDCAFMOL))
		{
			FCLPJNCIBBB = HEPBDCAFMOL;
		}
	}

	public sealed override TaskStatus OnUpdate()
	{
		ADNOMJPDFDF();
		return JKJHAPOBIDE();
	}

	public virtual bool FEMOBHOGCKG()
	{
		return true;
	}

	public virtual KJDPLLNIBGE LNKGGAMBIDN(ENDHLKKDEPG JDNMKPCKAOB)
	{
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void PCCFLJFFNDB(EECGILIAIAN FBDAJJHBKAD)
	{
		_puppetOverride = FBDAJJHBKAD;
	}

	public virtual void PGOBNPCMNHA()
	{
	}

	protected bool INHKLPMILGC(out NCKPFMJOBJH HEPBDCAFMOL)
	{
		HEPBDCAFMOL = Owner?.DarKovBtComp as NCKPFMJOBJH;
		return HEPBDCAFMOL != null;
	}

	public override void OnAwake()
	{
		base.OnAwake();
	}

	protected void GMLMDALGKNC(string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	public virtual JsonData LIIFHNDIJAB()
	{
		JsonData jsonData = new JsonData { ["node_type"] = "action" };
		JsonData jsonData2 = new JsonData();
		jsonData2.SetJsonType(JsonType.Object);
		jsonData.set_Item("params", jsonData2);
		jsonData.set_Item("action_type", (JsonData)PGCPEMEDFHF);
		if (!string.IsNullOrEmpty(CBKAMNBKFLA))
		{
			jsonData2.set_Item("description", (JsonData)CBKAMNBKFLA);
		}
		return jsonData;
	}

	protected T EBLKFOJMMBO<T>(string JJHIEGJDPCP) where T : SharedVariable
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	public override void OnStart()
	{
		base.OnStart();
		ADNOMJPDFDF();
	}

	protected virtual TaskStatus JKJHAPOBIDE()
	{
		/*Error: Invalid branch target*/;
	}

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		FCLPJNCIBBB = Owner?.DarKovBtComp as NCKPFMJOBJH;
		ADNOMJPDFDF();
	}
}
