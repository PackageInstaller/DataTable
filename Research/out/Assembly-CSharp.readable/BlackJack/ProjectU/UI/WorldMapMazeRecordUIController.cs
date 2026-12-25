using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WorldMapMazeRecordUIController : UIControllerBase
{
	private GameObjectPool<WorldMapMazeRecordItemUIController> m_descObjectPool = new GameObjectPool<WorldMapMazeRecordItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGButton;

	[AutoBind("./LiftDescPanel/Viewport/Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group;

	[AutoBind("./LiftDescPanel/Viewport/Group/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public void UpdateView(int p1)
	{
		m_panelState.SetToUIStateExtra("Show");
		m_descObjectPool.Deactive();
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		if (configDataWorldMapInfo == null)
		{
			Debug.LogError("in WorldMapMazeRecordUIController updateView, get confWorldmap error !");
			return;
		}
		foreach (KeyValuePair<int, int> item in m_playerContext.GamePlayer._0024RED(configDataWorldMapInfo.GroupId))
		{
			bool p2 = false;
			m_descObjectPool.Allocate(out p2).ShowView(item.Key, item.Value);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bGButton.onClick.AddListener(OnCloseBtnCb);
		m_descObjectPool.Setup(m_descText.gameObject, m_group);
		m_descText.SetActiveSafely(p2: false);
	}

	private void OnCloseBtnCb()
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}
}
