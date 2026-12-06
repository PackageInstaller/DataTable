using CommonFrameWork;
using UnityEngine;

public abstract class DarKovMonoDebugBase<T> : DarKovMonoDebugBase where T : MonoBehaviour
{
	protected static T NEHNHKGKEHF;

	public static T IMEHFOJFKKB => NEHNHKGKEHF;

	protected DarKovMonoDebugBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarg 192 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void Awake()
	{
		NEHNHKGKEHF = this as T;
	}
}
public abstract class DarKovMonoDebugBase : MonoBehaviour, ABJAPFHONLN
{
	private string GALGCAFLECD = string.Empty;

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

	public abstract string NFOHNMBCPAM();

	public void OAFCDALCGPN(string EFAOABPGIJN)
	{
		GALGCAFLECD = EFAOABPGIJN;
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH)
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<JGGDICDAECD>(new JGGDICDAECD
			{
				BJCJGFONDCH = GALGCAFLECD
			}, IMKEABDMKBO));
			return;
		}
		FPMEMJGMAJF jJKNCOLEFOO = ((Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC) ? null : new FPMEMJGMAJF(IMKEABDMKBO));
		LMPEDABGEMK.DGFCIHCNDKP(GALGCAFLECD, out var DKMPBDOFJNA, jJKNCOLEFOO);
		if (!string.IsNullOrEmpty(DKMPBDOFJNA))
		{
			PDOCNHDPILG.DLPJCGHFIBL(DKMPBDOFJNA);
		}
	}

	public abstract FBBHDKMEKOM DMEBMIFKMJC();
}
