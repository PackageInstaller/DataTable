using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidEventSelectButtonUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	public Action<int> actionOnClicked;

	private int m_id;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClicked);
	}

	public void UpdateView(int p1, MountainEventInfo p2)
	{
		m_id = p1;
		ConfigDataMountainEventTypeInfo configDataMountainEventTypeInfo = ConfigDataLoader.Instance.GetConfigDataMountainEventTypeInfo((int)p2.EventType);
		m_nameText.text = configDataMountainEventTypeInfo.Name.Replace("\\n", "\n");
		m_iconImage.sprite = AssetUtility.GetSprite(configDataMountainEventTypeInfo.IconPath);
		m_descText.text = configDataMountainEventTypeInfo.Desc.Replace("\\n", "\n");
	}

	private void OnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_id);
		}
	}
}
