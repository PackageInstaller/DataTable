using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryRewardHeroPanel : UIBaseNode
{
	protected class UIB_UIN_LotteryRewardHeroPanel
	{
		public GameObject starNode { get; protected set; }

		public ExImage imageElementType { get; protected set; }

		public ExImage imageClassType { get; protected set; }

		public ExImage imageQuality { get; protected set; }

		public ExText textCVActorName { get; protected set; }

		public ExText textEncounterCV { get; protected set; }

		public RectTransform heroRoot { get; protected set; }

		public ExText textHeroSubName { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("starNode", out var value);
			starNode = value;
			__binding.TryGetVariableValue<ExImage>("imageElementType", out var value2);
			imageElementType = value2;
			__binding.TryGetVariableValue<ExImage>("imageClassType", out var value3);
			imageClassType = value3;
			__binding.TryGetVariableValue<ExImage>("imageQuality", out var value4);
			imageQuality = value4;
			__binding.TryGetVariableValue<ExText>("textCVActorName", out var value5);
			textCVActorName = value5;
			__binding.TryGetVariableValue<ExText>("textEncounterCV", out var value6);
			textEncounterCV = value6;
			__binding.TryGetVariableValue<RectTransform>("heroRoot", out var value7);
			heroRoot = value7;
			__binding.TryGetVariableValue<ExText>("textHeroSubName", out var value8);
			textHeroSubName = value8;
		}
	}

	private ListScrollAdapter<DefaultListItem> _starList;

	private int _heroCid;

	private GameObject _heroPortrait;

	private UIEntityViewHelper _portraitHelper;

	protected UIB_UIN_LotteryRewardHeroPanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryRewardHeroPanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_starList = InitListScroll<DefaultListItem>(ui.starNode);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_heroCid = 0;
		_portraitHelper?.Put2Pool();
		_portraitHelper = null;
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

	public void Show(CfgLotteryCard cfgLotteryCard)
	{
		Show();
		if (_heroCid != cfgLotteryCard.HeroId)
		{
			_heroCid = cfgLotteryCard.HeroId;
			CfgHero cfgHero = TableCenter.hero.Get(cfgLotteryCard.HeroId);
			_starList.RefillCells(cfgHero.GetDefaultBigStar());
			SetImageSprite(ui.imageClassType, APIUIHeroInfo.GetHeroClassTypeIcon(cfgHero.HeroClass));
			SetImageSprite(ui.imageElementType, APIUIFormationPopup.GetHeroElementTypeIcon(cfgHero.HeroElementType));
			SetImageSprite(ui.imageQuality, APIUILotteryReward.GetHeroQualityBar(cfgHero.DefaultStar));
			CfgSoul cfgSoul = TableCenter.soul.Get(cfgHero.SoulId);
			ui.textCVActorName.text = cfgSoul.CVName;
			int skinIdByGender = Singleton<SkinModule>.Instance.GetSkinIdByGender(cfgHero.DefaultSkin);
			CfgSkin cfgSkin = TableCenter.skin.Get(skinIdByGender);
			string text = string.Empty;
			if (cfgSkin.UnlockCV != 0)
			{
				text = TableCenter.cv.Get(cfgSkin.UnlockCV).Text;
			}
			ui.textEncounterCV.text = text;
			RefreshHeroPortrait(cfgSkin);
			string text2 = cfgHero.Name;
			if (cfgSoul.DefaultHero == cfgHero.Id)
			{
				text2 = APIUILotteryReward.GetDefaultHeroSubName();
			}
			ui.textHeroSubName.text = text2;
		}
	}

	private void RefreshHeroPortrait(CfgSkin cfgSkin)
	{
		if (_portraitHelper == null)
		{
			_portraitHelper = UIEntityViewHelper.NewFromPool();
		}
		_portraitHelper.ShowModel(cfgSkin.MiniL2D_fullPath, ui.heroRoot);
	}
}
