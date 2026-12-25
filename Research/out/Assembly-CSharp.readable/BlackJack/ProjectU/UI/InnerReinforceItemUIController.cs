using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerReinforceItemUIController : MonoBehaviour, IInnerUpgradeItemUIController
{
	private int m_reinforceId;

	private CommonUIStateController m_mainUIState;

	public CommonUIStateController m_stateSelectCtrl;

	private ButtonEx m_clickBtn;

	private Image m_icon;

	public event Action<ENInnerPipeLineMaskType, object> EventOnItemClick;

	private void Awake()
	{
		m_mainUIState = transform.Find("Item").GetComponent<CommonUIStateController>();
		m_clickBtn = transform.Find("Item").GetComponent<ButtonEx>();
		m_icon = transform.Find("Item/IconImage").GetComponent<Image>();
		m_stateSelectCtrl = transform.Find("Item/SelectedState").GetComponent<CommonUIStateController>();
		m_clickBtn.onClick.AddListener(OnButtonClick);
	}

	public void UpdateView(int p1)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null || !staticActor._0024YHC())
		{
			this.SetActiveSafely(p2: false);
			return;
		}
		this.SetActiveSafely(p2: true);
		List<int> reInforceIds = staticActor._0024Qmd().ReInforceIds;
		m_reinforceId = reInforceIds.get_Item(0);
		int skillId = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(m_reinforceId).GetSkillId(staticActor._0024xgC(), p2: true);
		m_icon.sprite = AssetUtility.GetSprite(SkillUIInfo._0024HTb(skillId, SkillTypeEnum.PositiveSkill));
		string p2 = ((!staticActor._0024aiC().Any()) ? "Gray" : InnerAwakenItemUIController.PowerType2StateName(CharacterInnerUIUtil.GetInnerPowerType(p1, InnerPowerBranch.InnerPowerBranch_Main)));
		m_mainUIState.SetToUIStateExtra(p2);
	}

	public void CloseUnitInfo()
	{
		m_stateSelectCtrl.SetToUIStateExtra("Normal");
	}

	public void OpenUnitInfo(int p1 = 0)
	{
		m_stateSelectCtrl.SetToUIStateExtra("Selected");
	}

	public void GetActiveEffects(List<UIPlayingEffectInfo> p1, bool p2 = true)
	{
	}

	public void GetOpenEffects(List<UIPlayingEffectInfo> p1, bool p2 = true)
	{
	}

	private void OnButtonClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(ENInnerPipeLineMaskType.ClickReinforce, m_reinforceId);
		}
	}
}
