using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_FormationQuickPickCell : UIBaseNode
{
	protected class UIB_UIN_FormationQuickPickCell
	{
		public GameObject commonHeroHead { get; protected set; }

		public GameObject orderNode { get; protected set; }

		public ExText txtOrder { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonHeroHead", out var value);
			commonHeroHead = value;
			__binding.TryGetVariableValue<GameObject>("orderNode", out var value2);
			orderNode = value2;
			__binding.TryGetVariableValue<ExText>("txtOrder", out var value3);
			txtOrder = value3;
		}
	}

	private UIN_CommonHeroBustCell _heroHead;

	protected UIB_UIN_FormationQuickPickCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public HeroData heroData { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_FormationQuickPickCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_heroHead = InitChildNode<UIN_CommonHeroBustCell>(ui.commonHeroHead, showFollowParent: true);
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

	public void Show(HeroData heroData, bool isInTeam, int teamIndex)
	{
		Show();
		this.heroData = heroData;
		SetTeamIndex(teamIndex);
		_heroHead.Show(heroData, isInTeam ? FormationPositionType.InFormation : FormationPositionType.None);
	}

	public void SetTeamIndex(int teamIndex)
	{
		ui.orderNode.SetActive(teamIndex != -1);
		ui.txtOrder.text = (teamIndex + 1).ToString();
	}
}
