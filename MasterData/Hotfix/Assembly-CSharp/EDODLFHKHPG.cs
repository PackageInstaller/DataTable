using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class EDODLFHKHPG
{
	protected KGBHAHGCDBB PDCNHACENNP;

	private int EMNFHNOIAOH;

	[CompilerGenerated]
	private int AFJCFJNLHGK__BackingField;

	private List<EDODLFHKHPG> JKBDCCKAGGL;

	private EDODLFHKHPG JMEKFDBFBDE;

	protected readonly GameObject LLJMDMEOLKJ;

	[CompilerGenerated]
	private bool DHEODBMEOKD__BackingField;

	private int FBKDJEFCMAO;

	private int EFFDEHPMIIM;

	protected int LOHPBLLFIJH
	{
		[CompilerGenerated]
		get
		{
			return AFJCFJNLHGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFJCFJNLHGK__BackingField = value;
		}
	}

	public EDODLFHKHPG MJKGBIBNEHC => JMEKFDBFBDE;

	public bool GHBBPPICJHA
	{
		[CompilerGenerated]
		get
		{
			return DHEODBMEOKD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			DHEODBMEOKD__BackingField = value;
		}
	}

	public void OnTriggerEnter(bool FPHBDIAKPAP)
	{
		EMNFHNOIAOH++;
		if (FPHBDIAKPAP)
		{
			int iMBDBDFDNLH = LOHPBLLFIJH + 1;
			LOHPBLLFIJH = iMBDBDFDNLH;
		}
		OAAGAJGJBEC();
		if (JKBDCCKAGGL == null)
		{
			return;
		}
		foreach (EDODLFHKHPG item in JKBDCCKAGGL)
		{
			item.OnTriggerEnter(FPHBDIAKPAP);
		}
	}

	public void PMAMIFNFFFL()
	{
		EFFDEHPMIIM++;
		if (EFFDEHPMIIM == 1)
		{
			CPDGGPLMKMI();
		}
	}

	public void EIDMPBHNJOE()
	{
		if (JMEKFDBFBDE != null)
		{
			JMEKFDBFBDE.JKBDCCKAGGL?.Remove(this);
			JMEKFDBFBDE = null;
		}
	}

	public void BIBLLGDHIOK()
	{
		if (FBKDJEFCMAO > 0)
		{
			FBKDJEFCMAO--;
			if (FBKDJEFCMAO == 0)
			{
				CPDGGPLMKMI();
			}
		}
	}

	protected abstract void GHKOIIKCDEG();

	public void OnTriggerExit(bool FPHBDIAKPAP)
	{
		if (EMNFHNOIAOH > 0)
		{
			EMNFHNOIAOH--;
			if (FPHBDIAKPAP && LOHPBLLFIJH > 0)
			{
				int iMBDBDFDNLH = LOHPBLLFIJH - 1;
				LOHPBLLFIJH = iMBDBDFDNLH;
			}
			OAAGAJGJBEC();
			if (JKBDCCKAGGL == null)
			{
				return;
			}
			{
				foreach (EDODLFHKHPG item in JKBDCCKAGGL)
				{
					item.OnTriggerExit(FPHBDIAKPAP);
				}
				return;
			}
		}
		Debug.LogError($"{LLJMDMEOLKJ}相机虚化引用计数异常！", LLJMDMEOLKJ);
	}

	public void COPDOBEJKKM()
	{
		if (FBKDJEFCMAO > 0)
		{
			FBKDJEFCMAO = 0;
			CPDGGPLMKMI();
		}
	}

	private void OAAGAJGJBEC()
	{
		if (EFFDEHPMIIM > 0 || (EMNFHNOIAOH > 0 && FBKDJEFCMAO <= 0))
		{
			GHKOIIKCDEG();
			GHBBPPICJHA = false;
		}
		else
		{
			FIGCDKOJIOO();
			GHBBPPICJHA = true;
		}
	}

	protected abstract void FIGCDKOJIOO();

	public void FAAEJELHCGO()
	{
		FBKDJEFCMAO++;
		if (FBKDJEFCMAO == 1)
		{
			CPDGGPLMKMI();
		}
	}

	public void CPDGGPLMKMI()
	{
		OAAGAJGJBEC();
		if (JKBDCCKAGGL == null)
		{
			return;
		}
		foreach (EDODLFHKHPG item in JKBDCCKAGGL)
		{
			item.OAAGAJGJBEC();
		}
	}

	protected EDODLFHKHPG(GameObject BPNAMLNEDMJ, KGBHAHGCDBB FABFKGGONJL)
	{
		LLJMDMEOLKJ = BPNAMLNEDMJ;
		PDCNHACENNP = FABFKGGONJL;
	}

	public void PPKGGIMBIIH(EDODLFHKHPG NMHIDLMLBHE)
	{
		NMHIDLMLBHE.EIDMPBHNJOE();
		if (JKBDCCKAGGL == null)
		{
			JKBDCCKAGGL = new List<EDODLFHKHPG>();
		}
		JKBDCCKAGGL.Add(NMHIDLMLBHE);
		NMHIDLMLBHE.JMEKFDBFBDE = this;
	}

	public void LCDMJKMIPPC()
	{
		if (EFFDEHPMIIM > 0)
		{
			EFFDEHPMIIM--;
			if (EFFDEHPMIIM == 0)
			{
				CPDGGPLMKMI();
			}
		}
	}
}
