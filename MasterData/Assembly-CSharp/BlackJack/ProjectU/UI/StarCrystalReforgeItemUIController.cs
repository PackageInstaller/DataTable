using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalReforgeItemUIController : UIControllerBase
{
	public Action<int> EventOnClick;

	[AutoBind("./IconImageDi", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_background;

	[AutoBind("./IconImageDi/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_icon;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_selected;

	private Button m_button;

	public int CrystalId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button = m_background.gameObject.GetOrAddComponent<Button>();
		m_button.targetGraphic = m_background;
		m_background.raycastTarget = true;
		m_button.onClick.AddListener(OnClick);
	}

	public void SetData(int p1, bool p2)
	{
		CrystalId = p1;
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(p1);
		m_icon.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.Icon);
		m_background.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.RarityBg);
		SetSelected(p2);
	}

	public void SetSelected(bool p1)
	{
		m_selected.SetActiveSafely(p1);
	}

	public void SetInteractable(bool p1)
	{
		m_button.interactable = p1;
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(CrystalId);
		}
	}

	public override void Clear()
	{
		m_button.onClick.RemoveListener(OnClick);
		EventOnClick = null;
		base.Clear();
	}
}
