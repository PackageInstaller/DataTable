using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class JHADPENEBJO : ANMBJPNCFOB
{
	[CompilerGenerated]
	private List<DMKMMCGGAKC> JCBPLACLELG__BackingField;

	public List<DMKMMCGGAKC> GEADCPFGLDB
	{
		[CompilerGenerated]
		get
		{
			return JCBPLACLELG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCBPLACLELG__BackingField = value;
		}
	}

	public List<string> KGGDKODDBPK()
	{
		List<string> list = new List<string>();
		List<string> list2 = ResUtils.KEDDAJKHPEF();
		if (list2 != null && list2.Count != 0)
		{
			foreach (string item in list2)
			{
				List<string> list3 = HJKEJOAHJMN.FAKPCBHHFKF(item);
				if (list3 == null)
				{
					continue;
				}
				foreach (string item2 in list3)
				{
					string[] array = item2.Split(';');
					if (array.Length >= 2)
					{
						list.Add(array[0]);
					}
				}
			}
		}
		return list;
	}

	protected override void GMCLLBHDDGA()
	{
		foreach (DMKMMCGGAKC item in GEADCPFGLDB)
		{
			GameSettingConfig.SetInt(ResUtils.EOIHAILPIJJ + (int)item, 0);
			ResUtils.JDGMAGAEMFP((int)item, ResUtils.APJHBOLHAGN.Finish);
		}
		base.GMCLLBHDDGA();
	}

	public void LPGHBBNLIFA(DMKMMCGGAKC GGJODPLAGIM)
	{
		GEADCPFGLDB = new List<DMKMMCGGAKC> { GGJODPLAGIM };
		DPCMKELPGFE = DIIJJEMBOJK.DownloadCriware;
		OLEKLGOMEEK.Enqueue(new GGDLPHDOJLF(this));
		OLEKLGOMEEK.Enqueue(new LHBLEHIJOPA(this));
		OLEKLGOMEEK.Enqueue(new DLEPOEDNCIM(this));
		OLEKLGOMEEK.Enqueue(new JEIFEEOBOCC(this));
		OLEKLGOMEEK.Enqueue(new JJCEBKDNIKF(this));
	}

	public override void EBKCLCBFKAL()
	{
		base.EBKCLCBFKAL();
		foreach (DMKMMCGGAKC item in GEADCPFGLDB)
		{
			Singleton<GLPNLDJOLPF>.Instance.KGGHDKFCOEP(item, null, HOCFLLMOHIJ: false);
		}
	}
}
