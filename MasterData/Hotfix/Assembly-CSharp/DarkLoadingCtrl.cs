using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DarkLoadingCtrl : MonoBehaviour
{
	private Text DMKMEKILHIK;

	private LuaBindingNew LGCJDLBODHF;

	private LuaBindingNew BADMJNNPHCA;

	private void JCPLDGFAJLM(bool IDJOLHPECMD, string EFBNCCHMFCE, uint JIIPEPEMJPO)
	{
		LGCJDLBODHF.gameObject.SetActive(value: true);
		BADMJNNPHCA.gameObject.SetActive(value: false);
		(LGCJDLBODHF.JOKJKBCBJAG("mTrans_TextMap") as RectTransform).gameObject.SetActive(IDJOLHPECMD);
		(LGCJDLBODHF.JOKJKBCBJAG("mText_Map") as Text).text = EFBNCCHMFCE;
		Text obj = LGCJDLBODHF.JOKJKBCBJAG("mText_Description") as Text;
		int result = 0;
		IDEBGNEEBJG dataById = LKPKEOCIFAI.EIOILHOGMOE.GetDataById(JIIPEPEMJPO, ignoreEmpty: true);
		if (dataById == null)
		{
			Debug.LogError($"not dzloading tips config , questId: {JIIPEPEMJPO}, use default show");
			string[] array = LKPKEOCIFAI.FNDKCHDODEH.JNEFEOCJDKF.Split(FOLNGIKNDAM.BMJKGGMKMKC)[0].Split(FOLNGIKNDAM.DLOCGCPIOLD);
			int num = UnityEngine.Random.Range(0, array.Length);
			int.TryParse(array[num], out result);
		}
		else
		{
			int index = UnityEngine.Random.Range(0, dataById.KOFNEEGPHLN.Length);
			result = (int)dataById.KOFNEEGPHLN[index];
		}
		obj.text = HOMJKCMHFCE.OEFJKLGKDEC(result);
	}

	private void JMMOBAMJCGG(bool IDJOLHPECMD, string EFBNCCHMFCE)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if ((int)/*Error near IL_0092: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0097: Stack underflow*/ > /*Error near IL_0097: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0098: Stack underflow*// /*Error near IL_0098: Stack underflow*/;
		_ = 4;
		/*Error near IL_0099: Unknown opcode: 0xAD*/;
	}

	public DarkLoadingCtrl()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void JIKMOEPKGOO(bool IDJOLHPECMD, string EFBNCCHMFCE)
	{
		LGCJDLBODHF.gameObject.SetActive(value: false);
		BADMJNNPHCA.gameObject.SetActive(value: true);
		(BADMJNNPHCA.JOKJKBCBJAG("mText_Map") as Text).text = EFBNCCHMFCE;
		Text text = BADMJNNPHCA.JOKJKBCBJAG("mText_Description") as Text;
		string[] array = LKPKEOCIFAI.FNDKCHDODEH.JNEFEOCJDKF.Split(FOLNGIKNDAM.BMJKGGMKMKC)[0].Split(FOLNGIKNDAM.DLOCGCPIOLD);
		int num = UnityEngine.Random.Range(0, array.Length);
		if (int.TryParse(array[num], out var result))
		{
			text.text = HOMJKCMHFCE.OEFJKLGKDEC(result);
		}
	}

	public void DOEDDNGMEDE(NODFEJPDEFA JFBHGJJLGGF, uint JIIPEPEMJPO, uint AGKADOCAFLD)
	{
		if (JFBHGJJLGGF == NODFEJPDEFA.DzExplore)
		{
			GKOGOPKKGDD dataById = LKPKEOCIFAI.DJGMLLJFHMD.GetDataById(JIIPEPEMJPO);
			Transform transform = BADMJNNPHCA.JOKJKBCBJAG("mTran_MapRoot") as Transform;
			if (dataById.CIHCCAJCJCH == 1)
			{
				transform.gameObject.SetActive(value: false);
				return;
			}
			transform.gameObject.SetActive(value: true);
			int num = 0;
			if (AGKADOCAFLD == dataById.KMCDNGDMNHO)
			{
				num = 1;
			}
			else if (AGKADOCAFLD == dataById.PDAFKFDDGMI)
			{
				num = 2;
			}
			else if (AGKADOCAFLD == dataById.LEIOGCNAAGJ)
			{
				num = 3;
			}
			Animator animator = BADMJNNPHCA.JOKJKBCBJAG("mAni_Map1") as Animator;
			Animator animator2 = BADMJNNPHCA.JOKJKBCBJAG("mAni_Map2") as Animator;
			Animator obj = BADMJNNPHCA.JOKJKBCBJAG("mAni_Map3") as Animator;
			animator.SetBool("Bool", num == 1);
			animator2.SetBool("Bool", num == 2);
			obj.SetBool("Bool", num == 3);
		}
		else
		{
			_ = 2;
		}
	}

	public void PHAPPIBPKED(int CJKIMHCCNEJ)
	{
		DMKMEKILHIK.text = $"{Math.Min(CJKIMHCCNEJ, 99)}%";
	}

	public void KMPDMDLHNEK(bool IDJOLHPECMD, string EFBNCCHMFCE, PKEIDBJMCGH JAJMEIBNDNP)
	{
		switch (JAJMEIBNDNP.OJAABOLCFIE)
		{
		case NODFEJPDEFA.DzCar:
			JCPLDGFAJLM(IDJOLHPECMD, EFBNCCHMFCE, JAJMEIBNDNP.NIGNAOPNOIE);
			break;
		case NODFEJPDEFA.DzExplore:
			JIKMOEPKGOO(IDJOLHPECMD, EFBNCCHMFCE);
			break;
		case NODFEJPDEFA.DzInfinity:
			JMMOBAMJCGG(IDJOLHPECMD, EFBNCCHMFCE);
			break;
		default:
			HPOEFMHMLNI(IDJOLHPECMD, EFBNCCHMFCE);
			break;
		}
	}

	private void Awake()
	{
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		DMKMEKILHIK = component.JOKJKBCBJAG("mText_Precent") as Text;
		DMKMEKILHIK.text = "0%";
		LGCJDLBODHF = component.JOKJKBCBJAG("mBind_Normal") as LuaBindingNew;
		BADMJNNPHCA = component.JOKJKBCBJAG("mBInd_Explore") as LuaBindingNew;
	}

	private void HPOEFMHMLNI(bool IDJOLHPECMD, string EFBNCCHMFCE)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if ((int)/*Error near IL_0092: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0097: Stack underflow*/ > /*Error near IL_0097: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0098: Stack underflow*// /*Error near IL_0098: Stack underflow*/;
		_ = 4;
		/*Error near IL_0099: Unknown opcode: 0xAD*/;
	}
}
