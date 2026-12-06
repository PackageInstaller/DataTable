using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBMMFGFPBJJ
{
	[CompilerGenerated]
	private uint PDPMDLFAKGG__BackingField;

	private int CCAHDMJKLIO;

	private Action<uint, bool> ACCJLLHCKAF;

	private Action<bool> ODEILNBJJGD;

	private bool MIJLHHEOBEK;

	private bool ECFOIFEHMAO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text DCMBJCNLOPN;

	private Toggle APFPEMNENBM;

	public uint MCECGOJNAPA
	{
		[CompilerGenerated]
		get
		{
			return PDPMDLFAKGG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDPMDLFAKGG__BackingField = value;
		}
	}

	private void NNOOAIPJDMF(bool IMBDBDFDNLH)
	{
		if (ECFOIFEHMAO)
		{
			PDOCNHDPILG.DLPJCGHFIBL("当期 Buff 不能取消");
			return;
		}
		MIJLHHEOBEK = IMBDBDFDNLH;
		if (CCAHDMJKLIO == 0 && ODEILNBJJGD != null)
		{
			ODEILNBJJGD(IMBDBDFDNLH);
		}
		else if (CCAHDMJKLIO == 1 && ACCJLLHCKAF != null)
		{
			ACCJLLHCKAF(MCECGOJNAPA, IMBDBDFDNLH);
		}
	}

	public void IIFNMNNDCJO(string FGEANDDHBBM, string CKDEHPPKOEB, bool POFJKLLLEKK, Action<bool> DEEPBFPOMIB)
	{
		CCAHDMJKLIO = 0;
		ECFOIFEHMAO = false;
		ODEILNBJJGD = DEEPBFPOMIB;
		MIJLHHEOBEK = POFJKLLLEKK;
		if (MDPHBEDHNFI != null)
		{
			MDPHBEDHNFI.text = FGEANDDHBBM;
		}
		if (DCMBJCNLOPN != null)
		{
			DCMBJCNLOPN.text = CKDEHPPKOEB;
		}
		BCBECPOLFCO(POFJKLLLEKK);
		MLPJFCKHLEJ(NMBFAHLNFFF: true);
	}

	public JBMMFGFPBJJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (APFPEMNENBM != null)
		{
			APFPEMNENBM.onValueChanged.AddListener(NNOOAIPJDMF);
		}
	}

	private void MLPJFCKHLEJ(bool NMBFAHLNFFF)
	{
		if (APFPEMNENBM != null)
		{
			APFPEMNENBM.interactable = NMBFAHLNFFF;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public bool NOPBNHFAIEK()
	{
		return MIJLHHEOBEK;
	}

	private void BCBECPOLFCO(bool EMEDAGGALIB)
	{
		MIJLHHEOBEK = EMEDAGGALIB;
		if (APFPEMNENBM != null)
		{
			APFPEMNENBM.SetIsOnWithoutNotify(EMEDAGGALIB);
		}
	}

	public void BKEKBKEIDAG(string FGEANDDHBBM, string CKDEHPPKOEB)
	{
		CCAHDMJKLIO = 2;
		ECFOIFEHMAO = true;
		MIJLHHEOBEK = true;
		if (MDPHBEDHNFI != null)
		{
			MDPHBEDHNFI.text = FGEANDDHBBM;
		}
		if (DCMBJCNLOPN != null)
		{
			DCMBJCNLOPN.text = CKDEHPPKOEB;
		}
		if (APFPEMNENBM != null)
		{
			APFPEMNENBM.isOn = true;
			MLPJFCKHLEJ(NMBFAHLNFFF: false);
		}
	}

	public void BBEOFKFPKNI(uint JDIOPLGDMBD, string FGEANDDHBBM, string CKDEHPPKOEB, bool POFJKLLLEKK, Action<uint, bool> DEEPBFPOMIB)
	{
		CCAHDMJKLIO = 1;
		ECFOIFEHMAO = false;
		ACCJLLHCKAF = DEEPBFPOMIB;
		MIJLHHEOBEK = POFJKLLLEKK;
		MCECGOJNAPA = JDIOPLGDMBD;
		if (MDPHBEDHNFI != null)
		{
			MDPHBEDHNFI.text = FGEANDDHBBM;
		}
		if (DCMBJCNLOPN != null)
		{
			DCMBJCNLOPN.text = CKDEHPPKOEB;
		}
		BCBECPOLFCO(POFJKLLLEKK);
		MLPJFCKHLEJ(NMBFAHLNFFF: true);
	}

	public void FFGCBKGDJDD(bool JMBBEPDJFAH)
	{
		MIJLHHEOBEK = JMBBEPDJFAH;
		BCBECPOLFCO(JMBBEPDJFAH);
		if (APFPEMNENBM != null && APFPEMNENBM.isOn != JMBBEPDJFAH)
		{
			APFPEMNENBM.SetIsOnWithoutNotify(JMBBEPDJFAH);
		}
	}

	public void MHEEICBDOEE()
	{
		if (APFPEMNENBM != null)
		{
			APFPEMNENBM.onValueChanged.RemoveListener(NNOOAIPJDMF);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		APFPEMNENBM = EBPOFLJGDIC.GMBACJEEACH<Toggle>("mToggle");
	}
}
