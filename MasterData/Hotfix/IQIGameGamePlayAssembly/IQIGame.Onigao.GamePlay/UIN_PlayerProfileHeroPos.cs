using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerProfileHeroPos : UIBaseNode
{
	protected class UIB_UIN_PlayerProfileHeroPos
	{
		public GameObject empty { get; protected set; }

		public GameObject commonHeroListCell { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("empty", out var value);
			empty = value;
			__binding.TryGetVariableValue<GameObject>("commonHeroListCell", out var value2);
			commonHeroListCell = value2;
		}
	}

	private UIN_CommonHeroBustCell _heroCell;

	protected UIB_UIN_PlayerProfileHeroPos ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerProfileHeroPos();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_heroCell = InitChildNode<UIN_CommonHeroBustCell>(ui.commonHeroListCell, showFollowParent: true);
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

	public void Show(HeroData heroData)
	{
		Show();
		ui.empty.SetActive(heroData == null);
		if (heroData != null)
		{
			_heroCell.Show(heroData);
		}
		else
		{
			_heroCell.Hide();
		}
	}

	public void Show(FormationHeroInfoPOD formationHero)
	{
		Show();
		ui.empty.SetActive(formationHero == null);
		if (formationHero != null)
		{
			_heroCell.Show(formationHero);
		}
		else
		{
			_heroCell.Hide();
		}
	}
}
