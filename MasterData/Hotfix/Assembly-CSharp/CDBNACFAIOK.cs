using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using StaticTable;

public class CDBNACFAIOK
{
	protected Queue<COIBJPMEEPD> OLEKLGOMEEK = new Queue<COIBJPMEEPD>();

	private bool LCDCJGGPKIN;

	protected DDDLCOPCDDI HJKEJOAHJMN;

	[CompilerGenerated]
	private Action NEEMFPHDNIL__BackingField;

	[CompilerGenerated]
	private bool MKELJBAFIDI__BackingField;

	public Action OFELCHAIOGD
	{
		[CompilerGenerated]
		get
		{
			return NEEMFPHDNIL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NEEMFPHDNIL__BackingField = value;
		}
	}

	public bool KBDLKCCAOKG
	{
		[CompilerGenerated]
		get
		{
			return MKELJBAFIDI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKELJBAFIDI__BackingField = value;
		}
	}

	protected virtual void CCKPNDHDCNJ()
	{
		string content = HOMJKCMHFCE.OEFJKLGKDEC(104327);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, null, null, -100, showCancelButton: false);
	}

	protected virtual void GMCLLBHDDGA()
	{
		OFELCHAIOGD?.Invoke();
	}

	public virtual void EKELMLFAEFL()
	{
		LCDCJGGPKIN = false;
		if (OLEKLGOMEEK.Count != 0)
		{
			OLEKLGOMEEK.Peek()?.EKELMLFAEFL();
		}
	}

	public virtual void GCOIBHGFMOC()
	{
		LCDCJGGPKIN = false;
		foreach (COIBJPMEEPD item in OLEKLGOMEEK)
		{
			item?.GCOIBHGFMOC();
		}
	}

	protected virtual void CGCFEGAGNJK()
	{
		FLKHFKCODLD();
		CCKPNDHDCNJ();
	}

	public void Start()
	{
		if (OLEKLGOMEEK != null && OLEKLGOMEEK.Count != 0)
		{
			OLEKLGOMEEK.Peek()?.Start();
		}
	}

	public void Update()
	{
		if (OLEKLGOMEEK.Count == 0 || LCDCJGGPKIN)
		{
			return;
		}
		COIBJPMEEPD cOIBJPMEEPD = OLEKLGOMEEK.Peek();
		if (cOIBJPMEEPD != null && cOIBJPMEEPD.EJDNGDNKGOK())
		{
			OLEKLGOMEEK.Dequeue();
			cOIBJPMEEPD?.GCOIBHGFMOC();
			if (OLEKLGOMEEK.Count != 0)
			{
				OLEKLGOMEEK.Peek().Start();
			}
			else
			{
				GMCLLBHDDGA();
			}
		}
		else
		{
			cOIBJPMEEPD?.Update();
			if (cOIBJPMEEPD != null && cOIBJPMEEPD.BEHJPHMPDJJ())
			{
				CGCFEGAGNJK();
			}
		}
	}

	public virtual void FANBMNGPLKC()
	{
		LCDCJGGPKIN = true;
		OLEKLGOMEEK.Peek()?.FANBMNGPLKC();
	}

	public void ENGADFKMDHK()
	{
		KBDLKCCAOKG = true;
		foreach (COIBJPMEEPD item in OLEKLGOMEEK)
		{
			item.FLKHFKCODLD();
			item.GCOIBHGFMOC();
		}
		OLEKLGOMEEK.Clear();
		FALCDMCOLAO();
		OFELCHAIOGD?.Invoke();
	}

	public virtual void FLKHFKCODLD()
	{
		KBDLKCCAOKG = true;
		foreach (COIBJPMEEPD item in OLEKLGOMEEK)
		{
			item.FLKHFKCODLD();
			item.GCOIBHGFMOC();
		}
		OLEKLGOMEEK.Clear();
		OFELCHAIOGD?.Invoke();
	}

	public void IEABPMICAFK(DDDLCOPCDDI OHOBGIGFMNL)
	{
		HJKEJOAHJMN = OHOBGIGFMNL;
	}

	public bool EJDNGDNKGOK()
	{
		if (OLEKLGOMEEK.Count == 0)
		{
			return true;
		}
		return false;
	}

	public virtual void LPGHBBNLIFA()
	{
	}

	protected virtual void FALCDMCOLAO()
	{
	}
}
