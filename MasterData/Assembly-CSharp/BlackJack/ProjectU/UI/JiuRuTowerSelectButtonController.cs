using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerSelectButtonController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public JiuruTowerType Type { get; set; }

	public event Action<JiuruTowerType> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void Init(JiuruTowerType _1, Action<JiuruTowerType> _1)
	{
		Type = _1;
		EventOnButtonClick = null;
		EventOnButtonClick += _1;
		m_stateCtrl.SetToUIStateExtra("Grey", true);
	}

	public void UpdateItem(JiuruTowerType _1)
	{
		if (JiuRuTowerUtil.CheckTowerTypeUnlock(Type))
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (Type == _1)
			{
				text = "Normal";
			}
			else
			{
				text = (JiuRuTowerUtil.CheckTowerOpen(Type) ? "Grey" : "Lcok");
			}
			stateCtrl.SetToUIStateExtra(text, false, false);
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Lcok");
		}
		ConfigDataJiuruTowerInfo towerInfoByTowerType = JiuRuTowerUtil.GetTowerInfoByTowerType(Type);
		if (towerInfoByTowerType == null)
		{
			Debug.LogError($"JiuRuTowerUIController.Update TowerType without TowerInfo Type:{Type.ToString()}");
			return;
		}
		m_nameText.text = ConfigDataUtils._0024MGb(towerInfoByTowerType.NameStrKey);
		int num = PlayerContext.GamePlayer._0024gAe(Type);
		m_levelValueText.SetActiveSafely(num > 0);
		m_levelValueText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LayerUnit), num);
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(Type);
		}
	}
}
