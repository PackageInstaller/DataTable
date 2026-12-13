using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelSetHeroUICtrl : ScrollItemBaseUIController
{
	public enum State
	{
		Normal,
		Select,
		Blank
	}

	public Action<int> ActionOnClick;

	private State m_state;

	private int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lvlText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.onClick.AddListener(OnClick);
	}

	public void UpdateView(TravelHomeBuilding _1, int _1, State _1)
	{
		m_state = _1;
		m_charId = _1;
		if (m_state != State.Blank)
		{
			UIUtility.SetHeadIcon(m_charImage, _1);
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
			if (staticActor == null)
			{
				UIUtility.SetCircleRarityImg((int)ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).Rarity, m_rarityImage);
			}
			else
			{
				staticActor._0024IbC();
			}
			HomeTravelCharacterInfo characterInfo = _1.GetCharacterInfo(_1);
			m_lvlText.text = characterInfo.Level.ToString();
		}
		m_mainStateCtrl.SetToUIStateExtra((_1 == State.Blank) ? "Add" : "Normal");
	}

	private void OnClick()
	{
		if (m_state != State.Blank && ActionOnClick != null)
		{
			ActionOnClick(m_charId);
		}
	}
}
