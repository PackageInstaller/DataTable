using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace DarkSpace.UI;

public class DzEntranceMapGrid : MonoBehaviour
{
	private Transform KCMLBBKODFH;

	private Transform PPOMPBJKJLJ;

	private Transform HEDOHJHDPMH;

	private Button HOGCPJFEEEO;

	private Text BBLKJJJLFDD;

	private static readonly int HPFJHMHEOMB = Animator.StringToHash("Bool");

	public void MHCBHMHCEJC(string IMBDBDFDNLH)
	{
		BBLKJJJLFDD.text = IMBDBDFDNLH;
	}

	public void LOBBKLMIMOO(MAJLGBIHBLI DCNCKLOKFJM)
	{
		KCMLBBKODFH.gameObject.SetActive(MAJLGBIHBLI.Disabled == DCNCKLOKFJM);
		PPOMPBJKJLJ.gameObject.SetActive(MAJLGBIHBLI.Enabled == DCNCKLOKFJM || MAJLGBIHBLI.Quest == DCNCKLOKFJM || MAJLGBIHBLI.QuestFinish == DCNCKLOKFJM);
		HEDOHJHDPMH.gameObject.SetActive(MAJLGBIHBLI.Finish == DCNCKLOKFJM);
		HOGCPJFEEEO.transform.GetComponent<Animator>().SetBool(HPFJHMHEOMB, MAJLGBIHBLI.QuestFinish == DCNCKLOKFJM);
		HOGCPJFEEEO.interactable = MAJLGBIHBLI.Quest == DCNCKLOKFJM;
		HOGCPJFEEEO.enabled = MAJLGBIHBLI.Quest == DCNCKLOKFJM;
	}

	public DzEntranceMapGrid()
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

	public void LPGHBBNLIFA()
	{
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		KCMLBBKODFH = component.GMBACJEEACH<Transform>("Trans_Non");
		PPOMPBJKJLJ = component.GMBACJEEACH<Transform>("Trans_Active");
		HEDOHJHDPMH = component.GMBACJEEACH<Transform>("Trans_Complete");
		BBLKJJJLFDD = component.GMBACJEEACH<Text>("Text_NodeName");
		HOGCPJFEEEO = component.GMBACJEEACH<Button>("Btn_Click");
	}

	private void OnDestroy()
	{
		HOGCPJFEEEO.onClick.RemoveAllListeners();
	}
}
