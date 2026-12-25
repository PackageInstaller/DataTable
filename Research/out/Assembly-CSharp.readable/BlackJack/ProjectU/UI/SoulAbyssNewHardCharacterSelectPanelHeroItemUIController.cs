using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardCharacterSelectPanelHeroItemUIController : UIControllerBase
{
	private int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./GradeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./JobImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroCareerImage;

	[AutoBind("./JobImage/LLRJobEffect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_careerLLRObj;

	[AutoBind("./JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroSignImage;

	[AutoBind("./AvatarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./JobImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assistIcon;

	public int CharId => m_charId;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdateItem(int p1)
	{
		m_charId = p1;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(m_charId);
		if (staticActor != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charId);
			ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
			ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
			m_heroCareerImage.sprite = AssetUtility.GetSprite(configDataCareerInfo.NormalIconPath);
			m_heroSignImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalIconPath);
			m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(m_charId);
			m_levelText.SetTextSafely(staticActor._0024WgC());
			UIUtility.SetCircleRarityImgByCharId(m_charId, staticActor._0024aGC(), m_rarityImage);
			m_careerLLRObj.SetActiveSafely(CharacterUtil.IsURLCollectionChr(p1));
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(staticActor._0024TKC().GetValueSafely(0, 0));
			m_assistIcon.SetActiveSafely(configDataBattleAssistInfo != null);
			if (configDataBattleAssistInfo != null)
			{
				m_assistIcon.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
			}
		}
	}

	public void RefreshSelectState(bool p1)
	{
		m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Unselect");
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_charId);
		}
	}
}
