using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public sealed class DCIOMOOKFHO
{
	private readonly RectTransform MFAHAINNDBK;

	private readonly RectTransform OLEODOFMOLP;

	private readonly List<DHIKGMEDAIK> OALBEGKHIIL = new List<DHIKGMEDAIK>();

	public DCIOMOOKFHO(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MFAHAINNDBK = component.GMBACJEEACH<RectTransform>("mTrans_Content");
		OLEODOFMOLP = component.GMBACJEEACH<RectTransform>("mTrans_HyperlinkInfoItem");
	}

	public void NEPDCPHDPAO(string OBGGDNDAEMK)
	{
		List<ALMPEHALBOG> list = NADEDIJAIAF.CHOOGPNOKJA(OBGGDNDAEMK);
		OALBEGKHIIL.Clear();
		HNPDKPBBNJF.ABABFFDGNDJ(MFAHAINNDBK, ECACABAAFDJ: false);
		for (int i = 0; i < list.Count; i++)
		{
			Transform transform = ((MFAHAINNDBK.childCount <= i) ? Object.Instantiate(OLEODOFMOLP, MFAHAINNDBK, worldPositionStays: false) : MFAHAINNDBK.GetChild(i));
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			DHIKGMEDAIK dHIKGMEDAIK = new DHIKGMEDAIK(transform);
			ALMPEHALBOG aLMPEHALBOG = list.get_Item(i);
			dHIKGMEDAIK.PKBKGFGNFBL(aLMPEHALBOG.MOLMKCBPIAH, aLMPEHALBOG.CBKAMNBKFLA);
			OALBEGKHIIL.Add(dHIKGMEDAIK);
		}
	}
}
