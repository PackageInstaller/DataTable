using System;
using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

public class CellTestBattleScene : UIModule
{
	private const string BTN_MAP = "btn_map";

	private const string TXT_NAME = "txt_name";

	private LButton m_btnMap;

	private LTextMeshProUGUI m_txtName;

	private int m_idx = -1;

	private Action<int> m_cb;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnMap = bind.GetComponent<LButton>("btn_map");
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		m_btnMap.onClick.RemoveAllListeners();
		m_btnMap.onClick.AddListener(OnBtnClick);
	}

	public override void OnClose()
	{
		m_btnMap.onClick.RemoveAllListeners();
	}

	private void OnBtnClick()
	{
		m_cb?.Invoke(m_idx);
	}

	public void Init(int index, Action<int> func)
	{
		m_idx = index;
		m_cb = func;
	}

	public void SetText(string text)
	{
		m_txtName.text = text;
	}
}
