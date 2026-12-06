using System.Collections.Generic;
using UnityEngine;

public class OKBCFGJBKMD
{
	public float PDKMGCEFBPI = 10f;

	public float PDCGBGCPIGD;

	public float HKPDMIHGLFL = 1f;

	public IHACMJIFKLI LNIBOOHEIAD;

	public bool CPOIKNMJNKG;

	public Vector3 KKLEBCIDJOC;

	public float LOLHBMFBOKF;

	private Dictionary<string, object> KBLEHJKFNML = new Dictionary<string, object>();

	public void ACFPLFJPMBA()
	{
		KBLEHJKFNML.Clear();
	}

	public T BDCJABPHONE<T>(string JJHIEGJDPCP, T ILCDJPJKMIA = default(T))
	{
		if (KBLEHJKFNML.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return (T)value;
		}
		return ILCDJPJKMIA;
	}

	public void KHDNOAGFLFD(string JJHIEGJDPCP)
	{
		KBLEHJKFNML.Remove(JJHIEGJDPCP);
	}

	public bool DJBIKILEOPP(string JJHIEGJDPCP)
	{
		return KBLEHJKFNML.ContainsKey(JJHIEGJDPCP);
	}

	public void HEFNMPNECFI<T>(string JJHIEGJDPCP, T IMBDBDFDNLH)
	{
		if (KBLEHJKFNML.ContainsKey(JJHIEGJDPCP))
		{
			KBLEHJKFNML.set_Item(JJHIEGJDPCP, (object)IMBDBDFDNLH);
		}
		else
		{
			KBLEHJKFNML.Add(JJHIEGJDPCP, IMBDBDFDNLH);
		}
	}
}
