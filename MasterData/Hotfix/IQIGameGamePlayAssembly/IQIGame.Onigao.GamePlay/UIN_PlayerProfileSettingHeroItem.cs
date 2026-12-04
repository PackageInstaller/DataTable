using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerProfileSettingHeroItem : UIBaseNode
{
	protected class UIB_UIN_PlayerProfileSettingHeroItem
	{
		public GameObject commonHeroListCell { get; protected set; }

		public GameObject tag_QuickPickNum { get; protected set; }

		public ExText text_PosNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonHeroListCell", out var value);
			commonHeroListCell = value;
			__binding.TryGetVariableValue<GameObject>("tag_QuickPickNum", out var value2);
			tag_QuickPickNum = value2;
			__binding.TryGetVariableValue<ExText>("text_PosNum", out var value3);
			text_PosNum = value3;
		}
	}

	private UIN_CommonHeroBustCell _heroHead;

	public HeroData heroData { get; private set; }

	protected UIB_UIN_PlayerProfileSettingHeroItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerProfileSettingHeroItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_heroHead = InitChildNode<UIN_CommonHeroBustCell>(ui.commonHeroListCell, showFollowParent: true);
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

	public void Show(HeroData heroData, int posInprofileShowHeroes = 0)
	{
		Show();
		_heroHead.Show(heroData);
		RefreshPosInProfile(posInprofileShowHeroes);
	}

	public void RefreshPosInProfile(int posInprofileShowHeroes)
	{
		ui.tag_QuickPickNum.SetActive(posInprofileShowHeroes > 0);
		ui.text_PosNum.text = posInprofileShowHeroes.ToString();
	}
}
