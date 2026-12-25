using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FestivalWordItemBaseUIController : UIControllerBase
{
	public int m_wordId;

	public int m_count;

	public bool m_isGet;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./FontTextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fontTextGrey;

	[AutoBind("./FontText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fontText;

	public bool IsShow { get; set; }

	public void ShowItem(bool p1, int p2, int p3)
	{
		m_isGet = p1;
		m_wordId = p2;
		m_count = p3;
		IsShow = true;
		ShowInternal();
	}

	public virtual void Hide()
	{
		IsShow = false;
		gameObject.SetActiveSafely(p2: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected virtual void ShowInternal()
	{
		UpdateState();
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(m_wordId);
		m_fontText.text = configDataWordsAuspiciousInfo.Word;
		m_fontTextGrey.text = configDataWordsAuspiciousInfo.Word;
	}

	protected virtual void UpdateState()
	{
		m_panelState.SetToUIStateExtra(m_isGet ? "Normal" : "Grey");
	}
}
