using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IGLEJFNFCJF : EHKDLBMHLFP
{
	private uint JDELLKJPCJH;

	private long DFENLGALDEA;

	private List<MJHJCPICCOD> PBNPHDDDOHB = new List<MJHJCPICCOD>();

	private List<GameObject> AIDOPEPCGKL = new List<GameObject>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DCIBENLFOJL;

	private GFButton GDAFPBPJKPG;

	private RectTransform HJACHMMDFAL;

	private RectTransform HFGHFMJGDEH;

	private Text ALECGJNLLNK;

	private void KKGGKIDOGJK()
	{
		for (int num = PBNPHDDDOHB.Count - 1; num >= 0; num--)
		{
			PBNPHDDDOHB.get_Item(num).MHEEICBDOEE();
		}
		PBNPHDDDOHB.Clear();
		for (int num2 = AIDOPEPCGKL.Count - 1; num2 >= 0; num2--)
		{
			Object.Destroy(AIDOPEPCGKL.get_Item(num2));
		}
		AIDOPEPCGKL.Clear();
	}

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	[CompilerGenerated]
	private void LMMDDJMKNKC(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void HOEPIDNFMEC(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BGONNKLCOHL();
	}

	private void BGONNKLCOHL()
	{
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(JDELLKJPCJH).LBCILEGCOFH;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(num).PCILPNCKCPP;
		List<OGOOFJDBDJC> list = new List<OGOOFJDBDJC>();
		uint num2 = 0u;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			OGOOFJDBDJC dataById = LKPKEOCIFAI.BPJPOKANOEK.GetDataById(repeatedField[i]);
			if (dataById.PAPJDGEPNMB == 1)
			{
				list.Insert(0, dataById);
			}
			else
			{
				list.Add(dataById);
			}
			num2 += dataById.COABMBEAKKN;
		}
		uint num3 = Singleton<DKLFMKBIOFE>.Instance.BCIPMLHIBKD(JDELLKJPCJH);
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260113, num2 - num3, num2));
		for (int j = 0; j < list.Count; j++)
		{
			OGOOFJDBDJC oGOOFJDBDJC = list.get_Item(j);
			uint iHCHOJFOAAJ = oGOOFJDBDJC.IHCHOJFOAAJ;
			RectTransform rectTransform = Object.Instantiate(HJACHMMDFAL, HFGHFMJGDEH, worldPositionStays: true);
			AIDOPEPCGKL.Add(rectTransform.gameObject);
			uint num4 = Singleton<DKLFMKBIOFE>.Instance.OKIFAOFHIFC(JDELLKJPCJH, iHCHOJFOAAJ);
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(rectTransform, OCGOGGDCOFE: true);
			PBNPHDDDOHB.Add(mJHJCPICCOD);
			mJHJCPICCOD.EMEKLHGJJBL(oGOOFJDBDJC.PAPJDGEPNMB == 1);
			using (IEnumerator<KeyValuePair<uint, uint>> enumerator = oGOOFJDBDJC.IEJMHKIGCLA.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<uint, uint> current = enumerator.Current;
					uint key = current.Key;
					uint value = current.Value;
					mJHJCPICCOD.OEFDOBHINHI(key, (int)value, 0L);
					mJHJCPICCOD.OEHACFHOMIH(oGOOFJDBDJC.COABMBEAKKN - num4 == 0);
				}
			}
			rectTransform.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num").text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(270113), oGOOFJDBDJC.COABMBEAKKN - num4, oGOOFJDBDJC.COABMBEAKKN);
			rectTransform.gameObject.SetActive(value: true);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public IGLEJFNFCJF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			EAPEDGBEHOM eAPEDGBEHOM = (EAPEDGBEHOM)BLBAOLKJKLI.CEGOMBCLFEM;
			JDELLKJPCJH = eAPEDGBEHOM.HADLJHNHFNC;
			DFENLGALDEA = eAPEDGBEHOM.ONICPOLHFEP;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KKGGKIDOGJK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OJEBPCEDGBL();
		HJACHMMDFAL.gameObject.SetActive(value: false);
	}
}
