using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroCellInFormationOfQuickPick : UIBaseNode
{
	protected class UIB_UIN_HeroCellInFormationOfQuickPick
	{
		public ExImage imgIcon { get; protected set; }

		public ExImage elementTypeIcon { get; protected set; }

		public ExImage classTypeIcon { get; protected set; }

		public ExText textLevel { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject emptyNode { get; protected set; }

		public GameObject infoRoot { get; protected set; }

		public ExButton btnRemove { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imgIcon", out var value);
			imgIcon = value;
			__binding.TryGetVariableValue<ExImage>("elementTypeIcon", out var value2);
			elementTypeIcon = value2;
			__binding.TryGetVariableValue<ExImage>("classTypeIcon", out var value3);
			classTypeIcon = value3;
			__binding.TryGetVariableValue<ExText>("textLevel", out var value4);
			textLevel = value4;
			__binding.TryGetVariableValue<ExText>("textName", out var value5);
			textName = value5;
			__binding.TryGetVariableValue<GameObject>("emptyNode", out var value6);
			emptyNode = value6;
			__binding.TryGetVariableValue<GameObject>("infoRoot", out var value7);
			infoRoot = value7;
			__binding.TryGetVariableValue<ExButton>("btnRemove", out var value8);
			btnRemove = value8;
		}
	}

	private HeroData _heroData;

	private Action<HeroData> _onRemove;

	protected UIB_UIN_HeroCellInFormationOfQuickPick ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroCellInFormationOfQuickPick();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnRemove.AddClickEvent(OnRemoveClicked);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_heroData = null;
		_onRemove = null;
	}

	public void Show(HeroData heroData, Action<HeroData> onRemove)
	{
		_heroData = heroData;
		_onRemove = onRemove;
		ui.infoRoot.SetActive(heroData != null);
		ui.emptyNode.SetActive(heroData == null);
		if (heroData != null)
		{
			SetImageSprite(ui.imgIcon, heroData.cfgSkin.LittleStoryHeadIcon_fullPath);
			SetImageSprite(ui.elementTypeIcon, APIUIFormationPopup.GetHeroElementTypeIcon(heroData.cfgData.HeroElementType));
			SetImageSprite(ui.classTypeIcon, APIUIHeroInfo.GetHeroClassTypeIcon(heroData.cfgData.HeroClass));
			ui.textName.text = Singleton<HeroModule>.Instance.GetHeroName(heroData);
			ui.textLevel.text = APIUIFormation.GetHeroLvText(heroData.level);
		}
	}

	private void OnRemoveClicked()
	{
		if (_heroData != null)
		{
			_onRemove?.Invoke(_heroData);
		}
	}
}
