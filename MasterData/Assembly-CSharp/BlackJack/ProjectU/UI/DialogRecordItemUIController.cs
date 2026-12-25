using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DialogRecordItemUIController : UIControllerBase
{
	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_speechText;

	public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

	public void UpdateInfo(DialogRecordInfo p1)
	{
		m_name.text = p1.Name;
		string text = p1.Content;
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		m_speechText.text = text;
	}

	public void Init()
	{
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}
}
