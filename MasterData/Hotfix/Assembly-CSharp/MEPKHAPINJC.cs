using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class MEPKHAPINJC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct OCFBLDIGJEI
	{
		public int AHJGAFOLMPA;

		public int NPFIMMGKEMM;
	}

	private struct MPDBFLLLAML
	{
		public GameObject LLJMDMEOLKJ;

		public Transform PPJGFEAOAKE;

		public Animator JODIKCJCEIP;

		public Text MFNGGBABDJM;

		public Text EELCEHNPBPP;
	}

	private Action<uint> JOCLBKEECAA;

	private Action<bool> DGKLALDGEFL;

	private OCFBLDIGJEI PBPBNIGPHEK;

	private EFGNGENFLDC JHCEICKGPPH = new EFGNGENFLDC();

	private List<MPDBFLLLAML> ACOPHEOCLFG = new List<MPDBFLLLAML>();

	private List<MPDBFLLLAML> JMFEFCHIIDC = new List<MPDBFLLLAML>();

	private bool EFHPOKIFIBD;

	private void MDNNNJLGNBP(MPDBFLLLAML OIAPNLFMIFI, bool GFDABLKFBKG)
	{
		OIAPNLFMIFI.JODIKCJCEIP.SetBool("White", GFDABLKFBKG);
	}

	private void BMFKHAIBGNJ()
	{
		ScrollListChild component = JHCEICKGPPH.OBHFEJJLJOJ.GetComponent<ScrollListChild>();
		if (component == null)
		{
			Debug.LogError("Day item prefab is not assigned!");
			return;
		}
		for (int i = 1; i <= 31; i++)
		{
			MPDBFLLLAML item = new MPDBFLLLAML
			{
				LLJMDMEOLKJ = UnityEngine.Object.Instantiate(component.childItem.gameObject)
			};
			MHCKECCEIAH.AEADHDGMMFL(item.LLJMDMEOLKJ, JHCEICKGPPH.OBHFEJJLJOJ);
			item.PPJGFEAOAKE = item.LLJMDMEOLKJ.transform;
			item.JODIKCJCEIP = item.PPJGFEAOAKE.GetComponent<Animator>();
			item.MFNGGBABDJM = item.PPJGFEAOAKE.Find("Text_B").GetComponent<Text>();
			item.EELCEHNPBPP = item.PPJGFEAOAKE.Find("Text_W").GetComponent<Text>();
			item.MFNGGBABDJM.text = i.ToString();
			item.EELCEHNPBPP.text = i.ToString();
			item.LLJMDMEOLKJ.name = i.ToString();
			JMFEFCHIIDC.Add(item);
		}
		JHCEICKGPPH.MCBKJNOFKLC.enabled = true;
		JHCEICKGPPH.MCBKJNOFKLC.IABIILBFNNG(IOBFIEHDJFD, PBPBNIGPHEK.NPFIMMGKEMM);
	}

	private void IOBFIEHDJFD(GameObject LLJMDMEOLKJ)
	{
		if (LLJMDMEOLKJ != null)
		{
			int num = int.Parse(LLJMDMEOLKJ.name);
			if (PBPBNIGPHEK.NPFIMMGKEMM != num)
			{
				MDNNNJLGNBP(JMFEFCHIIDC.get_Item(PBPBNIGPHEK.NPFIMMGKEMM - 1), GFDABLKFBKG: false);
				PBPBNIGPHEK.NPFIMMGKEMM = num;
				MDNNNJLGNBP(JMFEFCHIIDC.get_Item(PBPBNIGPHEK.NPFIMMGKEMM - 1), GFDABLKFBKG: true);
			}
		}
	}

	private void JHNBPBCNKNA()
	{
		ScrollListChild component = JHCEICKGPPH.BBKEOFOMOBF.GetComponent<ScrollListChild>();
		if (component == null)
		{
			Debug.LogError("Month item prefab is not assigned!");
			return;
		}
		for (int i = 1; i <= 12; i++)
		{
			MPDBFLLLAML item = new MPDBFLLLAML
			{
				LLJMDMEOLKJ = UnityEngine.Object.Instantiate(component.childItem.gameObject)
			};
			MHCKECCEIAH.AEADHDGMMFL(item.LLJMDMEOLKJ, JHCEICKGPPH.BBKEOFOMOBF);
			item.PPJGFEAOAKE = item.LLJMDMEOLKJ.transform;
			item.JODIKCJCEIP = item.PPJGFEAOAKE.GetComponent<Animator>();
			item.MFNGGBABDJM = item.PPJGFEAOAKE.Find("Text_B").GetComponent<Text>();
			item.EELCEHNPBPP = item.PPJGFEAOAKE.Find("Text_W").GetComponent<Text>();
			item.MFNGGBABDJM.text = i.ToString();
			item.EELCEHNPBPP.text = i.ToString();
			item.LLJMDMEOLKJ.name = i.ToString();
			ACOPHEOCLFG.Add(item);
		}
		JHCEICKGPPH.MNHCKICDDIO.enabled = true;
		JHCEICKGPPH.MNHCKICDDIO.IABIILBFNNG(GHJIECIDEDD, PBPBNIGPHEK.AHJGAFOLMPA);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		PBPBNIGPHEK = default;
		PBPBNIGPHEK.AHJGAFOLMPA = 1;
		PBPBNIGPHEK.NPFIMMGKEMM = 1;
		JOCLBKEECAA = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		PBPBNIGPHEK.AHJGAFOLMPA = 1;
		PBPBNIGPHEK.NPFIMMGKEMM = 1;
		List<object> list = MMCIMBBDCPD.CEGOMBCLFEM as List<object>;
		JOCLBKEECAA = list.get_Item(0) as Action<uint>;
		MBJPAECAGDG((int)list.get_Item(1));
		EFHPOKIFIBD = (bool)list.get_Item(2);
		DGKLALDGEFL = list.get_Item(3) as Action<bool>;
		JHCEICKGPPH.BIPHEMFGAFD(MJNHLHOIFMD);
		MHCKECCEIAH.DCCGIKDBLPO(JHCEICKGPPH.GDAFPBPJKPG.gameObject).onClick = ENGADFKMDHK;
		MHCKECCEIAH.DCCGIKDBLPO(JHCEICKGPPH.DCIBENLFOJL.gameObject).onClick = ENGADFKMDHK;
		MHCKECCEIAH.DCCGIKDBLPO(JHCEICKGPPH.EKLHLCICAGO.gameObject).onClick = DHKANLEIBBF;
		if (JHCEICKGPPH.CHKOOPDMDJO.gameObject != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(JHCEICKGPPH.CHKOOPDMDJO.gameObject).onClick = IJFAKOANHIJ;
		}
		else
		{
			Debug.LogError("~~UICommonBirthModifyPanel~mView.mBtn_HideBirthday=null");
		}
		JHNBPBCNKNA();
		BMFKHAIBGNJ();
		PMODFHONBJK(CDDDIBLCFOP(PBPBNIGPHEK.AHJGAFOLMPA));
		ADCEMEHOMOE(3, (object BPHHALPPCME) =>
		{
			MDNNNJLGNBP(ACOPHEOCLFG.get_Item(PBPBNIGPHEK.AHJGAFOLMPA - 1), GFDABLKFBKG: true);
			MDNNNJLGNBP(JMFEFCHIIDC.get_Item(PBPBNIGPHEK.NPFIMMGKEMM - 1), GFDABLKFBKG: true);
		});
		ONNNMLDNEAM();
		EHCCJFCGBOJ(EFHPOKIFIBD);
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		if (JOCLBKEECAA != null)
		{
			if (Singleton<FKFBKLPKHDB>.Instance.IHNLLJBCHIH)
			{
				return;
			}
			BCKFOBPJPCB();
			int obj = PBPBNIGPHEK.AHJGAFOLMPA * 100 + PBPBNIGPHEK.NPFIMMGKEMM;
			JOCLBKEECAA((uint)obj);
		}
		ENGADFKMDHK(null);
	}

	public static void LCKCLOLFOPE(int PBPBNIGPHEK, Action<uint> JJKNCOLEFOO, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default, bool EFHPOKIFIBD = false, Action<bool> GNPJOMBLMOO = null)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonBirthModifyPanel, new List<object> { JJKNCOLEFOO, PBPBNIGPHEK, EFHPOKIFIBD, GNPJOMBLMOO }, 0u, NCIOMIIICEK);
	}

	private int CDDDIBLCFOP(int AHJGAFOLMPA)
	{
		return DateTime.DaysInMonth(2020, AHJGAFOLMPA);
	}

	private void GHJIECIDEDD(GameObject LLJMDMEOLKJ)
	{
		if (LLJMDMEOLKJ != null)
		{
			int num = int.Parse(LLJMDMEOLKJ.name);
			if (PBPBNIGPHEK.AHJGAFOLMPA != num)
			{
				MDNNNJLGNBP(ACOPHEOCLFG.get_Item(PBPBNIGPHEK.AHJGAFOLMPA - 1), GFDABLKFBKG: false);
				PBPBNIGPHEK.AHJGAFOLMPA = num;
				MDNNNJLGNBP(ACOPHEOCLFG.get_Item(PBPBNIGPHEK.AHJGAFOLMPA - 1), GFDABLKFBKG: true);
				PMODFHONBJK(CDDDIBLCFOP(PBPBNIGPHEK.AHJGAFOLMPA));
			}
		}
	}

	private void PMODFHONBJK(int NPFIMMGKEMM)
	{
		for (int i = 29; i <= 31; i++)
		{
			JMFEFCHIIDC.get_Item(i - 1).LLJMDMEOLKJ.SetActive(i <= NPFIMMGKEMM);
		}
	}

	private void IJFAKOANHIJ(GameObject PJIBLJBPEAO)
	{
		bool flag = !EFHPOKIFIBD;
		EHCCJFCGBOJ(flag);
		EFHPOKIFIBD = !EFHPOKIFIBD;
		DGKLALDGEFL?.Invoke(flag);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < JMFEFCHIIDC.Count; i++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(JMFEFCHIIDC.get_Item(i).LLJMDMEOLKJ);
		}
		for (int j = 0; j < ACOPHEOCLFG.Count; j++)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(ACOPHEOCLFG.get_Item(j).LLJMDMEOLKJ);
		}
		JHCEICKGPPH.MNHCKICDDIO.Reset();
		JHCEICKGPPH.MNHCKICDDIO.enabled = false;
		JHCEICKGPPH.MCBKJNOFKLC.enabled = false;
	}

	public void MBJPAECAGDG(int AAKJGIKOJIA)
	{
		if (AAKJGIKOJIA > 0)
		{
			PBPBNIGPHEK.AHJGAFOLMPA = AAKJGIKOJIA / 100;
			PBPBNIGPHEK.NPFIMMGKEMM = AAKJGIKOJIA % 100;
		}
		else
		{
			PBPBNIGPHEK.AHJGAFOLMPA = 1;
			PBPBNIGPHEK.NPFIMMGKEMM = 1;
		}
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(object BPHHALPPCME)
	{
		MDNNNJLGNBP(ACOPHEOCLFG.get_Item(PBPBNIGPHEK.AHJGAFOLMPA - 1), GFDABLKFBKG: true);
		MDNNNJLGNBP(JMFEFCHIIDC.get_Item(PBPBNIGPHEK.NPFIMMGKEMM - 1), GFDABLKFBKG: true);
	}

	public MEPKHAPINJC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void BCKFOBPJPCB()
	{
		GameObject gameObject = JHCEICKGPPH.MNHCKICDDIO.OCIDLLOJCDO();
		GameObject gameObject2 = JHCEICKGPPH.MCBKJNOFKLC.OCIDLLOJCDO();
		if (gameObject != null && gameObject2 != null)
		{
			string name = gameObject.name;
			string name2 = gameObject2.name;
			int num = CDDDIBLCFOP(int.Parse(name));
			PBPBNIGPHEK.AHJGAFOLMPA = int.Parse(name);
			PBPBNIGPHEK.NPFIMMGKEMM = int.Parse(name2);
			PBPBNIGPHEK.NPFIMMGKEMM = ((PBPBNIGPHEK.NPFIMMGKEMM > num) ? num : PBPBNIGPHEK.NPFIMMGKEMM);
		}
	}

	private void ONNNMLDNEAM()
	{
		bool flag = Singleton<FKFBKLPKHDB>.Instance.IHNLLJBCHIH;
		GFButton componentInChildren = JHCEICKGPPH.EKLHLCICAGO.transform.GetComponentInChildren<GFButton>();
		if (componentInChildren != null)
		{
			componentInChildren.NPHPGCCJMMO(!flag);
		}
		UIContainer component = JHCEICKGPPH.CELCJNLKPAD.GetComponent<UIContainer>();
		if (component != null)
		{
			if (flag)
			{
				component.MHLFEFBFICI(480003u);
			}
			else
			{
				component.MHLFEFBFICI(18u);
			}
		}
	}

	private void EHCCJFCGBOJ(bool BLHNJHGKCPH)
	{
		if (JHCEICKGPPH.CDCHLLMNFCA.gameObject != null)
		{
			JHCEICKGPPH.CDCHLLMNFCA.gameObject.KJKHOEOBEPE(BLHNJHGKCPH);
		}
		else
		{
			Debug.LogError("~~UICommonBirthModifyPanel~mView.mTrans_ImgOn=null");
		}
	}

	public void ENGADFKMDHK(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
