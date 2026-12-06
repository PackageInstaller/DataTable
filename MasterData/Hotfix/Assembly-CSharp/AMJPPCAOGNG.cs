using UnityEngine;
using UnityEngine.UI;

public class AMJPPCAOGNG : DBOOHNKJMPC
{
	public Text ACFOOOIEFCO;

	public Animator EOBHELMIIEL;

	public AMJPPCAOGNG(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void BECGLGNGOJH()
	{
		ACFOOOIEFCO = GLBFMEOGCKC.Find("Root/Text_Hint").GetComponent<Text>();
		EOBHELMIIEL = GLBFMEOGCKC.Find("Root").GetComponent<Animator>();
	}

	public override void GCOIBHGFMOC()
	{
		ACFOOOIEFCO = null;
	}
}
