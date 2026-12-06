using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ALNPDBJMHJL : Singleton<ALNPDBJMHJL>
{
	public uint OABNOFIMCPP;

	public bool LPLADLCHPNO;

	[CompilerGenerated]
	private GameObject JAGFPGBFNIK__BackingField;

	public readonly int FOKNKHHCFBF = LayerMask.NameToLayer("Friend");

	public GameObject EOBODEFHHPN
	{
		[CompilerGenerated]
		get
		{
			return JAGFPGBFNIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JAGFPGBFNIK__BackingField = value;
		}
	}

	public void GFPIPDKGNPF(uint EGJHMJABBFM)
	{
		if (EGJHMJABBFM == OABNOFIMCPP)
		{
			return;
		}
		LMMHBNHCEKE();
		LPFKNBIDLKJ dataById = LKPKEOCIFAI.ILMNCICGOFK.GetDataById(EGJHMJABBFM);
		if (dataById == null)
		{
			Debug.LogError("传入的机器人ID在robot_enemy表中没有找到" + EGJHMJABBFM);
			return;
		}
		EOBODEFHHPN = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BPOAHLAKGBP(dataById);
		if (EOBODEFHHPN == null)
		{
			Debug.LogError("机器人模型加载失败" + EGJHMJABBFM);
			return;
		}
		OABNOFIMCPP = EGJHMJABBFM;
		CANKOEFNMJN();
	}

	public void HODGKLCOBBE()
	{
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GLIHJBJPEEJ.CGEHPEKLBEI();
	}

	public void LGMGCCHBDAK()
	{
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GLIHJBJPEEJ.LJCEGMNMCOC();
	}

	private void CANKOEFNMJN()
	{
		KBEBLHEANKM.CKHENGIOEJI(EOBODEFHHPN.transform, FOKNKHHCFBF);
		EOBODEFHHPN.transform.localPosition = Vector3.zero;
		EOBODEFHHPN.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
		LPFKNBIDLKJ dataById = LKPKEOCIFAI.ILMNCICGOFK.GetDataById(OABNOFIMCPP);
		_ = OABNOFIMCPP;
		HBNAENDIDKG dataById2 = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById.DMNKAJIIKHO);
		if (dataById2 != null)
		{
			string[] array = dataById2.BEEEBCFONMP.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			EOBODEFHHPN.transform.localScale = new Vector3((float)int.Parse(array[0]) / 1000f, (float)int.Parse(array[1]) / 1000f, (float)int.Parse(array[2]) / 1000f);
		}
		EOBODEFHHPN.transform.SetParent(Singleton<KPAPOJAFCEN>.Instance.KFONEAKIICM.transform);
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GLIHJBJPEEJ.CKMKPIIDJEI(EOBODEFHHPN.transform);
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GLIHJBJPEEJ.LJCEGMNMCOC();
	}

	public void ADLPEIFPJNN()
	{
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GLIHJBJPEEJ.BLJIEINFJHK();
	}

	public void GCOIBHGFMOC()
	{
		LMMHBNHCEKE();
	}

	public void LMMHBNHCEKE()
	{
		OABNOFIMCPP = 0u;
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GLIHJBJPEEJ.IFIMHCALEOC();
		if (null != EOBODEFHHPN)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EOBODEFHHPN);
			EOBODEFHHPN = null;
		}
	}
}
