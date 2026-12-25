using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterUniqueSkillUIController : UIControllerBase
{
	private StaticActor m_characterInfo;

	private GameObjectPool<CharacterSkillItemUIController> m_detailItemPool = new GameObjectPool<CharacterSkillItemUIController>();

	private CommonSkillDescUIControllder m_skillDescCtrl;

	private CharacterSkillItemUIController m_curSkillItemCtrl;

	private Color m_costColor = Color.clear;

	[AutoBind("./EnergyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_enengyValueText;

	[AutoBind("./SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroupObj;

	[AutoBind("./SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescDummy;

	[AutoBind("./ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_restButton;

	[AutoBind("./ResetCostGroup/CostValue", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_restCostValueText;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<int> EventResetSkill;

	public event Action<int, bool, int> EventLearnSkill;

	public void UpdateView(StaticActor p1)
	{
		m_characterInfo = p1;
		m_curSkillItemCtrl = null;
		m_skillDescCtrl.SetActiveSafely(p2: false);
		ShowList();
		ShowRestCost();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_restButton.onClick.AddListener(ResetSkillCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath));
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
		gameObject.transform.SetParent(m_skillDescDummy.transform, worldPositionStays: false);
		m_skillDescCtrl.SetActiveSafely(p2: false);
		m_skillDescCtrl.EventOnClose += CloseSkillDesc;
		m_skillDescCtrl.EventOnLearnSkill += LearnSkillCb;
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		m_detailItemPool.Setup(asset, m_skillGroupObj.gameObject);
	}

	private void ShowList()
	{
	}

	private void OnSkillItemClick(CharacterSkillItemUIController p1)
	{
	}

	private void CloseSkillDesc()
	{
		m_skillDescCtrl.gameObject.SetActive(value: false);
	}

	private void LearnSkillCb()
	{
		if (m_curSkillItemCtrl == null)
		{
			Debug.LogError("in LearnSkillCb ,it is Error !");
		}
		else if (EventLearnSkill != null)
		{
			EventLearnSkill(m_characterInfo._0024IJC(), m_curSkillItemCtrl.SkillType == SkillTypeEnum.PositiveSkill, m_curSkillItemCtrl.SkillId);
		}
	}

	private void ShowRestCost()
	{
		m_restCostValueText.text = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ResetSkillCurrencyCount).ToString();
		if (m_costColor == Color.clear)
		{
			m_costColor = m_restCostValueText.color;
		}
		if (!GameStaticVar.gamePlayer._0024RkD(CurrencyType.CurrencyType_Gold, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ResetSkillCurrencyCount)))
		{
			m_restCostValueText.color = Color.red;
		}
		else
		{
			m_restCostValueText.color = m_costColor;
		}
	}

	private void ResetSkillCb()
	{
		if (EventResetSkill != null)
		{
			EventResetSkill(m_characterInfo._0024IJC());
		}
	}
}
