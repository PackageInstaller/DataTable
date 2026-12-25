using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelBookCard : BaseTravelBookCard
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum;

	[AutoBind("./TextWan", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtEnd;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redpoint;

	protected override string ShowStateName => "Show1";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_txtName.text = string.Empty;
		m_txtNum.text = string.Empty;
		m_imgBook.sprite = null;
	}

	public void Inflate(int p1, int p2)
	{
		if (NoteVO == null)
		{
			Debug.LogError("TravelBookCard Inflate failed! NoteVO is null!");
			return;
		}
		m_txtName.text = NoteVO.GetLocName();
		SetTextProgress(p1, p2);
		m_imgBook.sprite = AssetUtility.GetSprite(NoteVO.BookImg);
		m_imgBook.SetAlpha((m_imgBook.sprite == null) ? 0.1f : 1f);
	}

	public void SetTextProgress(int p1, int p2)
	{
		m_txtNum.text = p1 + "/" + p2;
		m_txtNum.gameObject.SetActiveSafely(p2 <= 0 || p1 < p2);
		m_txtEnd.gameObject.SetActiveSafely(p2 > 0 && p1 >= p2);
	}

	public void SetRedPointActive(bool p1)
	{
		m_redpoint.SetActiveSafely(p1);
	}
}
