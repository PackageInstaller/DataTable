using System.Diagnostics;
using UnityEngine;

public class DzPathDebug : DzMonoDebugBase<DzPathDebug>
{
	public bool isActivePathPrint;

	public bool isActiveAngleDebug;

	public bool isActiveVisibleDebug;

	public int testUId = -1;

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void DAFNBJIIGJB(BDMBBEEBBJP LHNLBNABPBD, int DHGMFPJDFNG, GDPBKBOIBCL MOCNOCHBIGD, ANPFHAINKJJ PAPJDGEPNMB, bool HCFDACIGPDE)
	{
		if (!(null == DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF) && DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF.isActiveAngleDebug && LHNLBNABPBD != null && DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF.AIJDHEOHEAO(LHNLBNABPBD))
		{
			string text = (HCFDACIGPDE ? "成功" : "失败");
			UnityEngine.Debug.LogError($" 对象 = {LHNLBNABPBD.EJNJEKKMDMC}设置Angle = {DHGMFPJDFNG} setReason = {MOCNOCHBIGD} type = {PAPJDGEPNMB} {text}");
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void DGIMFJMGMPC(BDMBBEEBBJP LHNLBNABPBD, float NLEPJEHDPIN, bool ECACABAAFDJ, bool HCFDACIGPDE, FCOOPHBBFNM MOCNOCHBIGD = FCOOPHBBFNM.ActiveInterface)
	{
		if (!(null == DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF) && DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF.isActiveVisibleDebug && LHNLBNABPBD != null && DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF.AIJDHEOHEAO(LHNLBNABPBD))
		{
			string text = (HCFDACIGPDE ? "成功" : "失败");
			UnityEngine.Debug.LogError($" 对象 = {LHNLBNABPBD.EJNJEKKMDMC} SetScale= {NLEPJEHDPIN} SetActive = {ECACABAAFDJ} reason = {MOCNOCHBIGD} {text}");
		}
	}

	[Conditional("UNITY_EDITOR")]
	public void KKPCBBEEODG(BDMBBEEBBJP LHNLBNABPBD, string BPNAMLNEDMJ)
	{
		if (isActiveAngleDebug && LHNLBNABPBD != null && AIJDHEOHEAO(LHNLBNABPBD))
		{
			UnityEngine.Debug.LogError($" 对象 = {LHNLBNABPBD.EJNJEKKMDMC} OutPut {BPNAMLNEDMJ}");
		}
	}

	public bool AIJDHEOHEAO(BDMBBEEBBJP LHNLBNABPBD)
	{
		if (LHNLBNABPBD == null)
		{
			return false;
		}
		if (LHNLBNABPBD.EJNJEKKMDMC != testUId)
		{
			return false;
		}
		return true;
	}

	public bool AIJDHEOHEAO(uint FJLPDJOIEAI)
	{
		if (FJLPDJOIEAI != testUId)
		{
			return false;
		}
		return true;
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区路径测试工具";
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void HPLIKLKPNKI(BDMBBEEBBJP LHNLBNABPBD, Vector3 KJHBGFCCFCE, GDPBKBOIBCL MOCNOCHBIGD, ANPFHAINKJJ PAPJDGEPNMB, bool HCFDACIGPDE)
	{
		if (!(null == DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF) && DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF.isActiveAngleDebug && LHNLBNABPBD != null && DzMonoDebugBase<DzPathDebug>.NEHNHKGKEHF.AIJDHEOHEAO(LHNLBNABPBD))
		{
			string text = (HCFDACIGPDE ? "成功" : "失败");
			UnityEngine.Debug.LogError($" 对象 = {LHNLBNABPBD.EJNJEKKMDMC}设置 forward= {KJHBGFCCFCE} currentPos = {LHNLBNABPBD.DIMLPEDMIBI.EKJFIIHOJHE()} setReason = {MOCNOCHBIGD} type = {PAPJDGEPNMB} {text}");
		}
	}

	public bool MHAHAKHHCLN(uint FJLPDJOIEAI)
	{
		if (!isActivePathPrint)
		{
			return false;
		}
		if (!AIJDHEOHEAO(FJLPDJOIEAI))
		{
			return false;
		}
		return true;
	}
}
