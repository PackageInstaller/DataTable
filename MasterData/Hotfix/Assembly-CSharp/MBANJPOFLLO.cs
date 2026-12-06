using System.Text;
using Sirenix.Utilities;
using UnityEngine;

public class MBANJPOFLLO
{
	public enum JHPLLNEMJFF
	{
		GameObject,
		Assets
	}

	private string[] GAIFKBKLEJD;

	private int CLJAGNNBCDP = -1;

	private EANPKNCEIEJ IFLHGGLPMDF = new EANPKNCEIEJ();

	public void BKKEHKLFGNB((string a, string b) DIIACNDBBAD, (string a, string b) JNHENNBEPJA, params JHPLLNEMJFF[] LCHEENAAGGA)
	{
		IFLHGGLPMDF.BODGGEIHLON(DIIACNDBBAD, JNHENNBEPJA, LCHEENAAGGA.ToHashSet());
		Debug.LogError($"创建对比记录 tag = {LCHEENAAGGA} 数据");
	}

	public void IDOKPDGNHEP()
	{
		if (GAIFKBKLEJD == null || GAIFKBKLEJD.Length == 0)
		{
			Debug.LogError("请初始化记录器 执行 SetStep，传入记录数据为 null");
			return;
		}
		string text = GAIFKBKLEJD[CLJAGNNBCDP];
		IDOKPDGNHEP(text);
		Debug.LogError("记录检查点 = " + text + " 数据");
	}

	public void CMMDDELEOHF(string AFPGIDGNBID)
	{
		if (GAIFKBKLEJD == null || GAIFKBKLEJD.Length == 0)
		{
			Debug.LogError("请初始化记录器 执行 SetStep，传入记录数据为 null");
			return;
		}
		string text = GAIFKBKLEJD[CLJAGNNBCDP];
		string text2 = (IFLHGGLPMDF.CMMDDELEOHF(text, AFPGIDGNBID) ? "存在" : "不存在");
		Debug.LogError("Assets = " + AFPGIDGNBID + " 在 " + text + " 中 = " + text2);
	}

	private string CKJJKFLLPIE(params string[] AFGENGNGGDF)
	{
		if (AFGENGNGGDF == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in AFGENGNGGDF)
		{
			stringBuilder.Append(value);
			stringBuilder.Append("-");
		}
		return stringBuilder.ToString();
	}

	private void IDOKPDGNHEP(string MBMCKFJEKAF)
	{
	}

	public void MNKHDIHLMBK(params string[] AFGENGNGGDF)
	{
		GAIFKBKLEJD = AFGENGNGGDF;
		CLJAGNNBCDP = -1;
		IFLHGGLPMDF.EIBHFOGAMMM();
		Debug.LogError("初始化记录点 tags = " + CKJJKFLLPIE(GAIFKBKLEJD));
		PNGAFCEABAP();
	}

	public void PNGAFCEABAP()
	{
		CLJAGNNBCDP++;
		if (CLJAGNNBCDP < 0)
		{
			Debug.LogError("未知错误,一般代码出现了严重的问题");
			return;
		}
		if (CLJAGNNBCDP >= GAIFKBKLEJD.Length)
		{
			Debug.LogError("已经到达上限，已经可以生成对应的记录，如果需要重新记录请重置");
			CLJAGNNBCDP--;
		}
		Debug.LogError($"跳转到下一个记录点成功 当前 检查点 = {GAIFKBKLEJD[CLJAGNNBCDP]} step = {CLJAGNNBCDP}");
	}

	public void LAANNJGKGFA((string a, string b) DIIACNDBBAD, params JHPLLNEMJFF[] LCHEENAAGGA)
	{
		IFLHGGLPMDF.LAANNJGKGFA(DIIACNDBBAD, LCHEENAAGGA.ToHashSet());
		Debug.LogError($"创建对比记录 tag = {LCHEENAAGGA} 数据");
	}

	private void EIPHNADLMNH(AHLDGDCHIPA.DDNLDIFHMHD OBEHNOOLDJK, string LCHEENAAGGA, JHPLLNEMJFF LMBHOHNMDID)
	{
		IFLHGGLPMDF.BMHNFIHMHCD(LCHEENAAGGA, LMBHOHNMDID, OBEHNOOLDJK);
	}
}
