using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NKCMCPLPOCO
{
	private Transform HOODHEPCCMM;

	private Text ALECGJNLLNK;

	private ScrollListChild FAALMOIFKAC;

	private INJMCFEFLPP JGPHHHLKGFI;

	private List<MJHJCPICCOD> NDDKADLIIHM = new List<MJHJCPICCOD>();

	public void MHEEICBDOEE()
	{
		ALECGJNLLNK = null;
		FAALMOIFKAC = null;
		JGPHHHLKGFI = null;
		for (int i = 0; i < NDDKADLIIHM.Count; i++)
		{
			NDDKADLIIHM.get_Item(i).MHEEICBDOEE();
		}
		NDDKADLIIHM = null;
		Object.Destroy(HOODHEPCCMM.gameObject);
	}

	private void IIFIFKEJPJF(uint IHCHOJFOAAJ, int INBEPFFJIJG)
	{
		MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
		mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
		mJHJCPICCOD.OEFDOBHINHI(IHCHOJFOAAJ, INBEPFFJIJG, 0L);
		NDDKADLIIHM.Add(mJHJCPICCOD);
	}

	private void ELJDKKKMBPP(MJHJCPICCOD MJKHLCJIFFN, uint IHCHOJFOAAJ, int INBEPFFJIJG)
	{
		MJKHLCJIFFN.FPNPPHIPMGF(JMIBAFKJDJF: true);
		MJKHLCJIFFN.OEFDOBHINHI(IHCHOJFOAAJ, INBEPFFJIJG, 0L);
	}

	public void KKOIANBFKKA()
	{
		if (HOODHEPCCMM.gameObject.activeSelf)
		{
			HOODHEPCCMM.gameObject.SetActive(value: false);
		}
	}

	public NKCMCPLPOCO(Transform HOODHEPCCMM)
	{
		this.HOODHEPCCMM = HOODHEPCCMM;
		FAGHHFMMNLH();
	}

	public INJMCFEFLPP OMFPOKKFHHO()
	{
		return JGPHHHLKGFI;
	}

	public void NDKIIECELIC(INJMCFEFLPP DMLAAAJAFLL)
	{
		if (!HOODHEPCCMM.gameObject.activeSelf)
		{
			HOODHEPCCMM.gameObject.SetActive(value: true);
		}
		JGPHHHLKGFI = DMLAAAJAFLL;
		ALECGJNLLNK.text = DMLAAAJAFLL.BMEIDPOBFAE.ToString();
		string[] array = DMLAAAJAFLL.JABHDJIOGKD.Split(',');
		if (array.Length >= NDDKADLIIHM.Count)
		{
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				if (i >= NDDKADLIIHM.Count)
				{
					IIFIFKEJPJF(array2[0].KBPCOLMMOPB(), array2[1].BGEHJPHGIKO());
				}
				else
				{
					ELJDKKKMBPP(NDDKADLIIHM.get_Item(i), array2[0].KBPCOLMMOPB(), array2[1].BGEHJPHGIKO());
				}
			}
			return;
		}
		for (int j = 0; j < NDDKADLIIHM.Count; j++)
		{
			string[] array3 = array[j].Split(':');
			if (j >= array.Length)
			{
				NDDKADLIIHM.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
			else
			{
				ELJDKKKMBPP(NDDKADLIIHM.get_Item(j), array3[0].KBPCOLMMOPB(), array3[1].BGEHJPHGIKO());
			}
		}
	}

	private void FAGHHFMMNLH()
	{
		LuaBindingNew component = HOODHEPCCMM.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = component.GMBACJEEACH<Text>("mText_Num");
		FAALMOIFKAC = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}
}
