using CommonFrameWork;
using UnityEngine;

public abstract class DzMonoDebugBase<T> : DzMonoDebugBase where T : MonoBehaviour
{
	protected static T NEHNHKGKEHF;

	public static T IMEHFOJFKKB => NEHNHKGKEHF;

	private void Awake()
	{
		NEHNHKGKEHF = this as T;
	}
}
public abstract class DzMonoDebugBase : MonoBehaviour, ABJAPFHONLN
{
	private string GALGCAFLECD = string.Empty;

	public void OAFCDALCGPN(string EFAOABPGIJN)
	{
		GALGCAFLECD = EFAOABPGIJN;
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH)
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<JGGDICDAECD>(new JGGDICDAECD
			{
				BJCJGFONDCH = GALGCAFLECD
			}, IMKEABDMKBO));
		}
		else
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = GALGCAFLECD
			}, IMKEABDMKBO));
		}
	}

	public abstract string NFOHNMBCPAM();

	protected virtual void IMKEABDMKBO(int IKNIIJBFJOC)
	{
		if (IKNIIJBFJOC != -1000001)
		{
			Debug.LogError("<color=red>GM命令失败!!!</color>");
			PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("执行" + GALGCAFLECD + "命令！");
		}
	}
}
