using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MultiDropViewCtrl : UIControllerBase
{
	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtNum;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public MultiDropViewCtrl SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		return this;
	}

	public MultiDropViewCtrl SetNumText(int _1)
	{
		string chineseNumbers = UIUtility.GetChineseNumbers(_1);
		m_txtNum.GetComponent<Text>().SetTextSafely(chineseNumbers);
		return this;
	}
}
