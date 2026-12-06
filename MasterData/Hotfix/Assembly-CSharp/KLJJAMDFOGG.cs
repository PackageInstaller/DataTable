using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KLJJAMDFOGG
{
	private Transform HOODHEPCCMM;

	private Text AGJPLNGDACD;

	private Transform EJIEFBLIEEC;

	private ScrollListChild LNCGECFOJDD;

	private Transform EPGJJANLMOD;

	private Transform CDNDFKIEKBO;

	private MHBNKNGCEKE JGPHHHLKGFI;

	private List<MJHJCPICCOD> NDDKADLIIHM = new List<MJHJCPICCOD>();

	public void KKOIANBFKKA()
	{
		if (HOODHEPCCMM.gameObject.activeSelf)
		{
			HOODHEPCCMM.gameObject.SetActive(value: false);
		}
	}

	public MHBNKNGCEKE OMFPOKKFHHO()
	{
		return JGPHHHLKGFI;
	}

	[CompilerGenerated]
	private void FEGHICLKDLK(int FKIIPJDABHC)
	{
		if (FKIIPJDABHC == -1000001)
		{
			JGPHHHLKGFI.DBLDNHLFAPJ = EFJILGDHKJF.Getted;
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			EJIEFBLIEEC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			EPGJJANLMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CDNDFKIEKBO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			for (int i = 0; i < NDDKADLIIHM.Count; i++)
			{
				NDDKADLIIHM.get_Item(i).OEHACFHOMIH(CEBFNMDHFAA: true);
			}
			JGPHHHLKGFI.CMHJOIDCDIC();
		}
	}

	public void NDKIIECELIC(MHBNKNGCEKE DMLAAAJAFLL)
	{
		JGPHHHLKGFI = DMLAAAJAFLL;
		HOODHEPCCMM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		StringBuilder stringBuilder = new StringBuilder();
		if (DMLAAAJAFLL.FMOGPEGGEMF)
		{
			stringBuilder.Append(DMLAAAJAFLL.HOMMEDIGBKJ);
		}
		else
		{
			stringBuilder.Append("-");
		}
		stringBuilder.Append("<color=#b5b8bf>/");
		stringBuilder.Append(DMLAAAJAFLL.BMEIDPOBFAE);
		stringBuilder.Append("</color>");
		AGJPLNGDACD.text = stringBuilder.ToString();
		string[] array = DMLAAAJAFLL.JABHDJIOGKD.Split(',');
		if (array.Length >= NDDKADLIIHM.Count)
		{
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				if (i >= NDDKADLIIHM.Count)
				{
					IIFIFKEJPJF(array2[0].KBPCOLMMOPB(), array2[1].BGEHJPHGIKO(), DMLAAAJAFLL.DBLDNHLFAPJ);
				}
				else
				{
					ELJDKKKMBPP(NDDKADLIIHM.get_Item(i), array2[0].KBPCOLMMOPB(), array2[1].BGEHJPHGIKO(), DMLAAAJAFLL.DBLDNHLFAPJ);
				}
			}
		}
		else
		{
			for (int j = 0; j < NDDKADLIIHM.Count; j++)
			{
				string[] array3 = array[j].Split(':');
				if (j >= array.Length)
				{
					NDDKADLIIHM.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
				}
				else
				{
					ELJDKKKMBPP(NDDKADLIIHM.get_Item(j), array3[0].KBPCOLMMOPB(), array3[1].BGEHJPHGIKO(), DMLAAAJAFLL.DBLDNHLFAPJ);
				}
			}
		}
		switch (DMLAAAJAFLL.DBLDNHLFAPJ)
		{
		case EFJILGDHKJF.Getted:
			EJIEFBLIEEC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			EPGJJANLMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CDNDFKIEKBO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			break;
		case EFJILGDHKJF.CanGet:
			EJIEFBLIEEC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			EPGJJANLMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CDNDFKIEKBO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		case EFJILGDHKJF.DnotGet:
			EJIEFBLIEEC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			EPGJJANLMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			CDNDFKIEKBO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		case EFJILGDHKJF.None:
			EJIEFBLIEEC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			EPGJJANLMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CDNDFKIEKBO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			break;
		}
	}

	private void ELJDKKKMBPP(MJHJCPICCOD MJKHLCJIFFN, uint IHCHOJFOAAJ, int INBEPFFJIJG, EFJILGDHKJF IMNLLAPJINN)
	{
		MJKHLCJIFFN.FPNPPHIPMGF(JMIBAFKJDJF: true);
		MJKHLCJIFFN.OEFDOBHINHI(IHCHOJFOAAJ, INBEPFFJIJG, 0L);
		MJKHLCJIFFN.OEHACFHOMIH(IMNLLAPJINN == EFJILGDHKJF.Getted);
	}

	private void IIFIFKEJPJF(uint IHCHOJFOAAJ, int INBEPFFJIJG, EFJILGDHKJF IMNLLAPJINN)
	{
		MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(LNCGECFOJDD.GHHMGPGKEBD());
		mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
		mJHJCPICCOD.OEFDOBHINHI(IHCHOJFOAAJ, INBEPFFJIJG, 0L);
		mJHJCPICCOD.OEHACFHOMIH(IMNLLAPJINN == EFJILGDHKJF.Getted);
		NDDKADLIIHM.Add(mJHJCPICCOD);
	}

	private void FAGHHFMMNLH()
	{
		LuaBindingNew component = HOODHEPCCMM.GetComponent<LuaBindingNew>();
		AGJPLNGDACD = component.GMBACJEEACH<Text>("mText_Num");
		EJIEFBLIEEC = component.GMBACJEEACH<Transform>("mBtn_BtnReceive");
		LNCGECFOJDD = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EPGJJANLMOD = component.GMBACJEEACH<Transform>("mTrans_Unfinish");
		CDNDFKIEKBO = component.GMBACJEEACH<Transform>("mTrans_Finished");
		Button button = EJIEFBLIEEC.GetComponent<UIContainer>().BAELAHFIHKD();
		button.onClick.AddListener(PHLAOKNOHEO);
		button.forbidRedundantClick = true;
	}

	private void PHLAOKNOHEO()
	{
		Singleton<KILGDGPEMBF>.Instance.CHECJJHGOAC(JGPHHHLKGFI.PHFCPKNENHD, (uint)JGPHHHLKGFI.BMEIDPOBFAE, (int FKIIPJDABHC) =>
		{
			if (FKIIPJDABHC == -1000001)
			{
				JGPHHHLKGFI.DBLDNHLFAPJ = EFJILGDHKJF.Getted;
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				EJIEFBLIEEC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				EPGJJANLMOD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				CDNDFKIEKBO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				for (int i = 0; i < NDDKADLIIHM.Count; i++)
				{
					NDDKADLIIHM.get_Item(i).OEHACFHOMIH(CEBFNMDHFAA: true);
				}
				JGPHHHLKGFI.CMHJOIDCDIC();
			}
		});
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(HOODHEPCCMM.gameObject);
	}

	public KLJJAMDFOGG(Transform HOODHEPCCMM)
	{
		this.HOODHEPCCMM = HOODHEPCCMM;
		FAGHHFMMNLH();
	}
}
