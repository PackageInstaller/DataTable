using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonFormationPos : UIBaseNode
{
	protected class UIB_UIN_CommonFormationPos
	{
		public GameObject empty { get; protected set; }

		public GameObject commonHeroHead { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("empty", out var value);
			empty = value;
			__binding.TryGetVariableValue<GameObject>("commonHeroHead", out var value2);
			commonHeroHead = value2;
		}
	}

	private UIN_CommonHeroHead _commonHeroHead;

	protected UIB_UIN_CommonFormationPos ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonFormationPos();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_commonHeroHead = InitChildNode<UIN_CommonHeroHead>(ui.commonHeroHead);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(FormationHeroData formationHeroData)
	{
		HeroData heroData = formationHeroData?.heroData;
		if (heroData == null)
		{
			_commonHeroHead.Hide();
		}
		else
		{
			_commonHeroHead.Show(heroData);
			_commonHeroHead.EnabledToggle(top: false);
		}
		Show();
	}
}
