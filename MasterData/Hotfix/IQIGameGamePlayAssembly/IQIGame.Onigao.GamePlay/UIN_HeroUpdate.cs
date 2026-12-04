using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroUpdate : UIBaseNode
{
	protected class UIB_UIN_HeroUpdate
	{
		public GameObject levelUp { get; protected set; }

		public GameObject awake { get; protected set; }

		public ExButtonBack btnBack { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("levelUp", out var value);
			levelUp = value;
			__binding.TryGetVariableValue<GameObject>("awake", out var value2);
			awake = value2;
			__binding.TryGetVariableValue<ExButtonBack>("btnBack", out var value3);
			btnBack = value3;
		}
	}

	private UIN_HeroUpInfo heroLevelUp;

	private UIN_HeroUpAwake heroAwake;

	private HeroData heroData;

	protected UIB_UIN_HeroUpdate ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroUpdate();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		heroLevelUp = InitChildNode<UIN_HeroUpInfo>(ui.levelUp);
		heroAwake = InitChildNode<UIN_HeroUpAwake>(ui.awake);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		heroData = null;
	}

	protected override void OnDispose()
	{
		heroLevelUp = null;
		heroAwake = null;
	}

	private void OnClickBack()
	{
		((UIHeroInfo)belongWindow).NavigateTo(UIHeroInfoTabType.Overview);
	}

	protected override void AddUGUIListener()
	{
		ui.btnBack.onClick.AddListener(OnClickBack);
	}

	public void Show(HeroData data)
	{
		Show();
		heroData = data;
		ViewUp(heroData.isMaxLvCanAwaken);
	}

	public void ViewUp(bool isAwaken)
	{
		if (heroData != null)
		{
			if (isAwaken)
			{
				heroLevelUp.Hide();
				heroAwake.Show(heroData);
			}
			else
			{
				heroLevelUp.Show(heroData);
				heroAwake.Hide();
			}
		}
	}

	public void ViewDefault()
	{
		ViewUp(heroData.isMaxLvCanAwaken);
	}
}
