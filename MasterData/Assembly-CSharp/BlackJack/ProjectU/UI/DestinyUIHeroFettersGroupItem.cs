using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyUIHeroFettersGroupItem : UIControllerBase
{
	public Action<ConfigDataCharacterFettersGroupInfo> OnSelectToggle;

	public ConfigDataCharacterFettersGroupInfo m_Cfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.OnClick.AddListener(OnSelect);
	}

	public void Show(ConfigDataCharacterFettersGroupInfo _1)
	{
		m_Cfg = _1;
		m_txtName.text = ConfigDataUtils._0024MGb(m_Cfg.NameStrKey);
		UpdateView();
	}

	public void UpdateView()
	{
		if (m_Cfg == null)
		{
			return;
		}
		int count = m_Cfg.Characters.Count;
		int num = 0;
		for (int i = 0; i < m_Cfg.Characters.Count; i++)
		{
			if (PlayerContext.GamePlayer._0024qmD(m_Cfg.Characters.get_Item(i)) != null)
			{
				num++;
			}
		}
		m_txtValue.text = $"{num}/{count}";
	}

	public void SetSelect(bool _1)
	{
		m_uiState.SetToUIStateExtra(_1 ? "Select" : "Normal");
	}

	private void OnSelect()
	{
		if (OnSelectToggle != null)
		{
			OnSelectToggle(m_Cfg);
		}
	}
}
