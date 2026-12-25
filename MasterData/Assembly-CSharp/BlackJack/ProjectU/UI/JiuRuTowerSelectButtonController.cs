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

	public void Init(JiuruTowerType p1, Action<JiuruTowerType> p2)
	{
		Type = p1;
		EventOnButtonClick = null;
		EventOnButtonClick += p2;
		m_stateCtrl.SetToUIStateExtra("Grey", p2: true);
	}

	public void UpdateItem(JiuruTowerType p1)
	{
		if (JiuRuTowerUtil.CheckTowerTypeUnlock(Type))
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string p2;
			if (Type == p1)
			{
				p2 = "Normal";
			}
			else
			{
				p2 = (JiuRuTowerUtil.CheckTowerOpen(Type) ? "Grey" : "Lcok");
			}
			stateCtrl.SetToUIStateExtra(p2, p2: false, p3: false);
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
		m_nameText.text = ConfigDataUtils._0024Shb(towerInfoByTowerType.NameStrKey);
		int num = PlayerContext.GamePlayer._0024iBe(Type);
		m_levelValueText.SetActiveSafely(num > 0);
		m_levelValueText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LayerUnit), num);
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(Type);
		}
	}
}
