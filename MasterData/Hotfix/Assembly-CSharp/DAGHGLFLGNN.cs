using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class DAGHGLFLGNN
{
	private Text DOONFACFHGL;

	private Button BHONPNNEIML;

	private const string FMBBPDFFBOA = "UICommonFramework/UICommonHintItem.prefab";

	private Action BBOLIGLOAOC;

	private GameObject LLJMDMEOLKJ;

	public void BNMIMODLHDJ()
	{
		LLJMDMEOLKJ.SetActive(value: false);
		BBOLIGLOAOC?.Invoke();
		BBOLIGLOAOC = null;
	}

	public void FJCKNDEFDKB(string FCMKJABEDAA, Action JJKNCOLEFOO)
	{
		BBOLIGLOAOC = JJKNCOLEFOO;
		DOONFACFHGL.text = FCMKJABEDAA;
		LLJMDMEOLKJ.SetActive(value: true);
	}

	public DAGHGLFLGNN()
	{
		GameObject original = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/UICommonHintItem.prefab");
		LLJMDMEOLKJ = UnityEngine.Object.Instantiate(original, PDOCNHDPILG.NPPKNPJMJNP.transform);
		BHONPNNEIML = LLJMDMEOLKJ.transform.Find("Btn_Background").GetComponent<Button>();
		DOONFACFHGL = LLJMDMEOLKJ.transform.Find("Hint/Text_Hint").GetComponent<Text>();
		BHONPNNEIML.onClick.AddListener(BNMIMODLHDJ);
	}
}
