using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ReinforceFullScreenAnnounceUICtrl : UIControllerBase
{
	public Action ActionOnPlayEnd;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./HouYuanText/TextSkill", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_skillText;

	[AutoBind("./Hero/ImageMask/Hero01/EyesImg", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_heroEyesImg;

	[AutoBind("./HouYuan/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_reinforceHeroBgImg;

	[AutoBind("./HouYuan/ImageMask/Hero02/EyesImg", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_reinforceHeroEyesImg;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(int _1, ConfigDataSkillInfo _1)
	{
		UpdateActorView(_1);
		UpdateReinforceView(_1);
		BattleUITask.GetUITask().ShowOrHideBattleUI(false, true);
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, PlayEnd);
	}

	private void UpdateActorView(int _1)
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
		if (actor != null)
		{
			string eyesImage = actor.CharacterShowInfo.EyesImage;
			m_heroEyesImg.sprite = AssetUtility.GetSprite(eyesImage);
		}
	}

	private void UpdateReinforceView(ConfigDataSkillInfo _1)
	{
		SkillWrap reinforceSkillById = Singleton<BattleManager>.Instance.GetReinforceSkillById(_1.ID, BattleStaticVar.ActiveTeamControllerId);
		if (reinforceSkillById != null && reinforceSkillById.ReinforceItem != null)
		{
			PlayerTeamBattleFormationInfo.ReInforceItem reinforceItem = reinforceSkillById.ReinforceItem;
			ConfigDataCharacterShowInfo characterShowInfo = UIUtility.GetCharacterShowInfo(reinforceItem.m_charId, reinforceItem.m_skinId);
			m_reinforceHeroEyesImg.sprite = AssetUtility.GetSprite(characterShowInfo.EyesImage);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(reinforceItem.m_charId);
			m_reinforceHeroBgImg.sprite = AssetUtility.GetSprite(ReinforceHelper._0024Nvb(configDataCharacterInfo.ActorSign, 3, "NoTag/"));
			m_skillText.SetTextSafely(_1.Name);
		}
	}

	private void PlayEnd(bool _1)
	{
		if (_1)
		{
			BattleUITask.GetUITask().ShowOrHideBattleUI(true, false);
			this.SetActiveSafely(_1: false);
			if (ActionOnPlayEnd != null)
			{
				ActionOnPlayEnd();
			}
		}
	}
}
