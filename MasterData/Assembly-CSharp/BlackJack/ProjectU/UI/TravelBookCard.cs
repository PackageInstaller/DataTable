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

	public void Inflate(int _1, int _1)
	{
		if (NoteVO == null)
		{
			Debug.LogError("TravelBookCard Inflate failed! NoteVO is null!");
			return;
		}
		m_txtName.text = NoteVO.GetLocName();
		SetTextProgress(_1, _1);
		m_imgBook.sprite = AssetUtility.GetSprite(NoteVO.BookImg);
		m_imgBook.SetAlpha((m_imgBook.sprite == null) ? 0.1f : 1f);
	}

	public void SetTextProgress(int _1, int _1)
	{
		m_txtNum.text = _1 + "/" + _1;
		m_txtNum.gameObject.SetActiveSafely(_1 <= 0 || _1 < _1);
		m_txtEnd.gameObject.SetActiveSafely(_1 > 0 && _1 >= _1);
	}

	public void SetRedPointActive(bool _1)
	{
		m_redpoint.SetActiveSafely(_1);
	}
}
