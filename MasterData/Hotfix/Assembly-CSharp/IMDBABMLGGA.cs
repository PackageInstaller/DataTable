using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMDBABMLGGA
{
	private Transform EANLGNOHIBE;

	private Text AHNJGPBKOAL;

	public IMDBABMLGGA(Transform KMJIHGABOMM)
	{
		EANLGNOHIBE = KMJIHGABOMM;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		AHNJGPBKOAL = component.GMBACJEEACH<Text>("mTextScore");
		EDCPAHMMPKP();
	}

	public void GCOIBHGFMOC()
	{
		if (EANLGNOHIBE != null)
		{
			Object.Destroy(EANLGNOHIBE.gameObject);
		}
	}

	public void EDCPAHMMPKP()
	{
		long num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
		AHNJGPBKOAL.text = num.ToString();
	}
}
