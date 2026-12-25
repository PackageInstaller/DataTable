using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupChampionCandidateUIController : UIControllerBase
{
	private int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headBgImage;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImage;

	[AutoBind("./JobDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_jobDummy;

	[AutoBind("./Level/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./BattleAsssit", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_battleAssist;

	[AutoBind("./CoverGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_coverGroup;

	public int ItemIndex
	{
		get
		{
			if (!(m_scrollItemCtrl != null))
			{
				return 0;
			}
			return m_scrollItemCtrl.ItemIndex;
		}
	}

	public event Action<int> EventOnClick;

	public void Init(Action<UIControllerBase> p1)
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
		}
		m_scrollItemCtrl.Init(this, p2: false);
		m_scrollItemCtrl.EventOnUIItemNeedFill = p1;
		m_button.OnClick.RemoveListener(OnButtonClick);
		m_button.OnClick.AddListener(OnButtonClick);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateItem(WuDaoCupChampionCandidateData p1)
	{
		if (p1 == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		m_charId = p1.CharId;
		WuDaoCupChampionSetUIController.UpdateActorVisual(m_charId, m_headImage, m_headBgImage, m_levelText);
		ActorSignCareerCtrl.SetInfo(m_charId, m_jobDummy);
		m_coverGroup.SetActiveSafely(p1.IsCurrent);
		UpdateBattleAssist();
	}

	private void UpdateBattleAssist()
	{
		if (m_battleAssist == null)
		{
			return;
		}
		m_battleAssist.SetActiveSafely(p2: false);
		if (!(GameStaticVar.gamePlayer._0024snD(m_charId) is StaticActor staticActor))
		{
			return;
		}
		List<int> list = staticActor._0024TKC();
		if (!list.IsNullOrEmpty())
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(list.get_Item(0));
			if (configDataBattleAssistInfo != null)
			{
				m_battleAssist.SetSpriteSafely(AssetUtility.GetSprite(configDataBattleAssistInfo.Icon));
				m_battleAssist.SetActiveSafely(p2: true);
			}
		}
	}

	private void OnButtonClick()
	{
		if (m_charId > 0 && EventOnClick != null)
		{
			EventOnClick(m_charId);
		}
	}
}
