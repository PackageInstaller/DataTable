using UnityEngine;

public class DzTestAssetsLoader : DzMonoDebugBase<DzTestAssetsLoader>
{
	[SerializeField]
	private MBANJPOFLLO.JHPLLNEMJFF[] types = new MBANJPOFLLO.JHPLLNEMJFF[2]
	{
		MBANJPOFLLO.JHPLLNEMJFF.Assets,
		MBANJPOFLLO.JHPLLNEMJFF.GameObject
	};

	[SerializeField]
	private string tagLevel1 = "DzGameBefore";

	[SerializeField]
	private string tagLevel2 = "DzGameStart";

	[SerializeField]
	private string tagLevel3 = "DzGameEnd";

	private MBANJPOFLLO PDNNDHJINDO = new MBANJPOFLLO();

	public string assetCheck;

	public void AHBPDEJDFPC()
	{
		if (DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.DzAssetsCompareTest))
		{
			PHKFDPAGAEB();
			EMIEFDKALKA();
		}
	}

	private void IPCAIKNLICJ()
	{
		PDNNDHJINDO.BKKEHKLFGNB((a: tagLevel1, b: tagLevel3), (a: tagLevel1, b: tagLevel2), types);
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区资源测试工具";
	}

	private void MEPHJGDAIFC()
	{
		PDNNDHJINDO.PNGAFCEABAP();
	}

	private void PHKFDPAGAEB()
	{
		PDNNDHJINDO.MNKHDIHLMBK(tagLevel1, tagLevel2, tagLevel3);
	}

	private void ELHMIIIJCJD()
	{
		PDNNDHJINDO.LAANNJGKGFA((a: tagLevel1, b: tagLevel3), types);
	}

	private void ECEMJKEHMMG()
	{
		PDNNDHJINDO.CMMDDELEOHF(assetCheck);
	}

	public void KMJIBBGPHPO()
	{
		if (DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.DzAssetsCompareTest))
		{
			MEPHJGDAIFC();
			EMIEFDKALKA();
			ELHMIIIJCJD();
		}
	}

	private void EMIEFDKALKA()
	{
		PDNNDHJINDO.IDOKPDGNHEP();
	}

	public void BJGJILIGLIG()
	{
		if (DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.DzAssetsCompareTest))
		{
			MEPHJGDAIFC();
			EMIEFDKALKA();
		}
	}
}
