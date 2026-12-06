using System;
using CommonFrameWork;
using UnityEngine;

public class JNJINNKAPDP : JKJNNFAAMBO
{
	public HKGPJAKNMDP KFJFOAFFLML;

	public override void LPGHBBNLIFA(GameObject NDENGPPDCPL, object NEEBPPIPBBP)
	{
		base.LPGHBBNLIFA(NDENGPPDCPL, NEEBPPIPBBP);
		if (!(NEEBPPIPBBP is HKGPJAKNMDP))
		{
			Debug.LogError("传入错误数据，无法生成tips + " + NEEBPPIPBBP);
			return;
		}
		KFJFOAFFLML = NEEBPPIPBBP as HKGPJAKNMDP;
		NLIODEOLIOF();
	}

	public override void HMNPJGGCJKO(GameObject MPKNKOHEBDC)
	{
		base.HMNPJGGCJKO(MPKNKOHEBDC);
	}

	public void NLIODEOLIOF()
	{
		if (KFJFOAFFLML == null)
		{
			Debug.LogError("技能数据有误！");
		}
		else if (!(AGMHAEHFNFB.text != string.Empty))
		{
			AGMHAEHFNFB.text = "名称：" + JPKBLHJDOAI.MEKONCAOKFG(KFJFOAFFLML.OHJJNCNJCCN.LOFOELMBDBM) + "\n描述：" + JPKBLHJDOAI.MEKONCAOKFG(KFJFOAFFLML.OHJJNCNJCCN.JNKJGPLPKNN) + "\n冷却：" + KFJFOAFFLML.OHJJNCNJCCN.JPEPGMMLEKA + "回合";
		}
	}

	public override bool EMFPPBHFCIN(Vector2 ENACNMMAJHA)
	{
		if (Math.Abs(LALDKNKNJEA.anchoredPosition.x - ENACNMMAJHA.x) >= LALDKNKNJEA.sizeDelta.x && Math.Abs(LALDKNKNJEA.anchoredPosition.y - ENACNMMAJHA.y) >= LALDKNKNJEA.sizeDelta.y)
		{
			return false;
		}
		return true;
	}

	public override void IHFGDHGIMHD(GameObject MPKNKOHEBDC)
	{
		NLIODEOLIOF();
		base.IHFGDHGIMHD(MPKNKOHEBDC);
		LAEFAGMFMJP(Singleton<KCKFAOPPOGK>.Instance.HANAAILBLBF());
	}

	public override void LAEFAGMFMJP(Vector2 ENACNMMAJHA)
	{
		LALDKNKNJEA.anchoredPosition = new Vector2(0f, 150f);
	}
}
