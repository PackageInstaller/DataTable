using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using XLua.LuaUiBind;

namespace DarkSpace.UI;

public class DzCarrierSavePoint : MonoBehaviour
{
	private Transform KHEDLCLBCAL;

	private GameObject FKKPFACNMCL;

	private readonly Dictionary<uint, GameObject> GCGIAJIMDHG = new Dictionary<uint, GameObject>();

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private void BCBEMNDAONI()
	{
		if (DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC == null || DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.GGAGNBFFAGH.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, bool> item in DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.GGAGNBFFAGH)
		{
			if (!GCGIAJIMDHG.ContainsKey(item.Key))
			{
				GameObject value = Object.Instantiate(FKKPFACNMCL, FKKPFACNMCL.transform.parent);
				GCGIAJIMDHG.Add(item.Key, value);
			}
			Animator component = GCGIAJIMDHG.get_Item(item.Key).GetComponent<Animator>();
			if (item.Value)
			{
				component.SetInteger(GGKJCGLJEKO, 4);
			}
		}
	}

	private void OnEnable()
	{
		BCBEMNDAONI();
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2000033u, DHCJPAIGBHC);
		Singleton<MessageSystemEx>.Instance.AddListener(2000034u, DHCJPAIGBHC);
		LONANJHGOPE();
	}

	public void LONANJHGOPE()
	{
		if (DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC != null && DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.GGAGNBFFAGH.Count != 0)
		{
			ScrollListChild component = GetComponent<ScrollListChild>();
			KHEDLCLBCAL = component.GHHMGPGKEBD();
			LuaBindingNew component2 = KHEDLCLBCAL.GetComponent<LuaBindingNew>();
			FKKPFACNMCL = component2.GMBACJEEACH<Transform>("mRepeatPoint").gameObject;
			BCBEMNDAONI();
			KJHGODLMEFI();
		}
	}

	public void DHCJPAIGBHC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return;
		}
		bool flag = !(bool)DKMPBDOFJNA.PGLIFEADPLM;
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)DKMPBDOFJNA.NGKDJOAJPGD;
		uint num = DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.AJPJMJOIHAN.KPNGOLPJMBL.BJHIGAPDGBP;
		foreach (KeyValuePair<uint, GameObject> item in GCGIAJIMDHG)
		{
			if (bDMBBEEBBJP.CNOBGOCOIDG.BJHIGAPDGBP.Equals(item.Key))
			{
				Animator component = item.Value.GetComponent<Animator>();
				if (bDMBBEEBBJP.CNOBGOCOIDG.BJHIGAPDGBP == num)
				{
					component.SetInteger(GGKJCGLJEKO, 3);
				}
				else
				{
					component.SetInteger(GGKJCGLJEKO, (!flag) ? 1 : 3);
				}
			}
		}
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000033u, DHCJPAIGBHC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000034u, DHCJPAIGBHC);
		GCGIAJIMDHG.Clear();
		Object.Destroy(KHEDLCLBCAL);
		Object.Destroy(FKKPFACNMCL);
	}

	private void KJHGODLMEFI()
	{
		GameObject fKKPFACNMCL = FKKPFACNMCL;
		fKKPFACNMCL.transform.Find("GrpLine").gameObject.SetActive(value: false);
		fKKPFACNMCL.transform.SetAsLastSibling();
	}
}
