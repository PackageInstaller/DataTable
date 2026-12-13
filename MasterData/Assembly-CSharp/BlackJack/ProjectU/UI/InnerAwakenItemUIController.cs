using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerAwakenItemUIController : MonoBehaviour, IInnerUpgradeItemUIController
{
	public ButtonEx m_innerBtn;

	public List<CommonUIStateController> m_colorStateCtrls = new List<CommonUIStateController>();

	public List<CommonUIStateController> m_petalStateCtrls = new List<CommonUIStateController>();

	public List<InnerAwaken3CItemUIController> m_skillCtrls = new List<InnerAwaken3CItemUIController>();

	public CommonUIStateController m_activingStateCtrl;

	public CommonUIStateController m_centerStateCtrl;

	public CommonUIStateController m_skillStateCtrl;

	public CommonUIStateController m_selectCtrl;

	public Image m_progress;

	public Transform m_skill2Parent;

	public Transform m_skill3Parent;

	public GameObject m_3cSkillItemPrefab;

	public GameObject m_innerItemActiveEffect;

	private InnerPowerBranch m_selectBranch;

	private ConfigDataInnerPowerUnitInfo AwakenUnit
	{
		get
		{
			ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(m_charId);
			if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null)
			{
				return null;
			}
			return configDataInnerPowerInfo.AwakenUnit;
		}
	}

	private string linePath => "Group12";

	public ConfigDataInnerPowerUnitInfo InnerInfo { get; private set; }

	public int m_charId { get; private set; }

	public event Action<ENInnerPipeLineMaskType, object> EventOnItemClick;

	private void Awake()
	{
		m_activingStateCtrl = base.transform.Find("Item/Flower/OpenState").GetComponent<CommonUIStateController>();
		m_centerStateCtrl = base.transform.Find("Item/Flower/Centre").GetComponent<CommonUIStateController>();
		m_skillStateCtrl = base.transform.Find("Item/SkillGroup").GetComponent<CommonUIStateController>();
		m_colorStateCtrls.Add(base.transform.Find("Item/SkillGroup/2Items/Pattern").GetComponent<CommonUIStateController>());
		m_colorStateCtrls.Add(base.transform.Find("Item/SkillGroup/3Items/Pattern").GetComponent<CommonUIStateController>());
		m_colorStateCtrls.Add(base.transform.Find("Item/SkillGroup/NonePattern").GetComponent<CommonUIStateController>());
		m_colorStateCtrls.Add(base.transform.Find("Item/Circle").GetComponent<CommonUIStateController>());
		Transform transform = base.transform.Find("Item/Flower/Petals/Big");
		for (int i = 0; i < transform.childCount; i++)
		{
			m_petalStateCtrls.Add(transform.GetChild(i).GetChild(0).GetComponent<CommonUIStateController>());
		}
		m_skill2Parent = base.transform.Find("Item/SkillGroup/2Items");
		m_skill3Parent = base.transform.Find("Item/SkillGroup/3Items");
		base.transform.Find("Item/Circle").GetComponent<Button>().onClick.AddListener(OnClickAwakenBtn);
		m_selectCtrl = base.transform.Find("Item/Flower/Centre/SelectedState").GetComponent<CommonUIStateController>();
		m_progress = base.transform.Find("Item/Flower/Centre/ImageLight").GetComponent<Image>();
	}

	public void CloseUnitInfo()
	{
		for (int i = 0; i < m_skillCtrls.Count; i++)
		{
			m_skillCtrls.get_Item(i).Select(_1: false);
		}
		m_selectCtrl.SetToUIStateExtra("Normal");
	}

	public void OpenUnitInfo(int _1 = 0)
	{
		m_selectCtrl.SetToUIStateExtra((_1 == 0) ? "Selected" : "Normal");
		for (int i = 0; i < m_skillCtrls.Count; i++)
		{
			m_skillCtrls.get_Item(i).Select(m_skillCtrls.get_Item(i).m_orgSkillId == _1);
		}
	}

	public void GetActiveEffects(List<UIPlayingEffectInfo> _1, bool _1 = true)
	{
		_1?.Add(new UIPlayingEffectInfo(m_activingStateCtrl, "OpenAniColor", false, true));
	}

	public void GetOpenEffects(List<UIPlayingEffectInfo> _1, bool _1 = true)
	{
		if (_1 != null)
		{
			_1.Add(new UIPlayingEffectInfo(m_activingStateCtrl, "Openstay", false, true));
			_1.Add(new UIPlayingEffectInfo(m_centerStateCtrl, "UnLock", false, true));
		}
	}

	public void GetSkillActiveEffects(List<UIPlayingEffectInfo> _1, int _1, bool _1 = true)
	{
		foreach (InnerAwaken3CItemUIController skillCtrl in m_skillCtrls)
		{
			if (skillCtrl.m_orgSkillId == _1 && skillCtrl.gameObject.activeInHierarchy)
			{
				skillCtrl.GetActiveEffects(_1, _1);
				break;
			}
		}
	}

	public void GetSkillOpenEffects(List<UIPlayingEffectInfo> _1, int _1, bool _1 = true)
	{
		foreach (InnerAwaken3CItemUIController skillCtrl in m_skillCtrls)
		{
			if (skillCtrl.m_orgSkillId == _1 && skillCtrl.gameObject.activeInHierarchy)
			{
				skillCtrl.GetOpenEffects(_1, _1);
				break;
			}
		}
	}

	private bool IsLockUIState()
	{
		if (!m_activingStateCtrl.CheckCurrentUIState("Gray"))
		{
			return m_activingStateCtrl.CheckCurrentUIState("GrayBreathe");
		}
		return true;
	}

	public void UpdateView(int _1, ConfigDataInnerPowerUnitInfo _1, InnerPowerBranch _1)
	{
		m_charId = _1;
		m_selectBranch = _1;
		InnerPowerType innerPowerType = InnerPowerType.InnerPowerType_Unknow;
		innerPowerType = CharacterInnerUIUtil.GetInnerPowerType(m_charId, CharacterInnerUIUtil.GetMainLastUnit(m_charId));
		UpdateState(innerPowerType);
		UpdateSkills(innerPowerType);
	}

	private void UpdateState(InnerPowerType _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_charId);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		int _2 = 0;
		ConfigDataInnerPowerUnitInfo mainLastUnit = CharacterInnerUIUtil.GetMainLastUnit(m_charId);
		InnerPowerBranch innerPowerBranch = CharacterInnerUIUtil.GetInnerPowerBranch(m_charId, mainLastUnit);
		bool flag = CharacterInnerUIUtil.GetCurInnerLevel(m_charId, innerPowerBranch) >= CharacterInnerUIUtil.GetInnerLevel(m_charId, mainLastUnit);
		bool flag2 = staticActor != null && projectUPlayerContext.GamePlayer._0024PHD(m_charId, out _2);
		staticActor?._0024Yhd();
		m_progress.fillAmount = 1f;
		for (int i = 0; i < m_petalStateCtrls.Count; i++)
		{
			m_petalStateCtrls.get_Item(i).SetToUIStateExtra("Normal", true, false);
		}
		if (!flag)
		{
			m_activingStateCtrl.SetToUIStateExtra("Gray");
		}
		else if (!HaveOpenRefinedInfo())
		{
			if (staticActor != null && staticActor._0024zhd(out _2))
			{
				m_activingStateCtrl.SetToUIStateExtra("GrayBreathe");
			}
			else
			{
				m_activingStateCtrl.SetToUIStateExtra("Gray");
			}
		}
		else
		{
			if (flag2)
			{
				m_activingStateCtrl.SetToUIStateExtra("OpenBreathe");
			}
			else
			{
				m_activingStateCtrl.SetToUIStateExtra("Openstay");
			}
			int num = staticActor?._0024yhd().Point ?? 6;
			for (int j = 0; j < m_petalStateCtrls.Count; j++)
			{
				m_petalStateCtrls.get_Item(j).SetToUIStateExtra((j < num) ? "Light" : "Normal");
			}
			m_progress.fillAmount = ((staticActor == null) ? 1f : ((float)staticActor._0024EHd()));
			m_centerStateCtrl.SetToUIStateExtra((m_progress.fillAmount > 0f) ? "Uping" : "UnLock");
		}
		string text = ((!flag) ? "Gray" : PowerType2StateName(_1));
		((configDataInnerForceCharacterInfo?.ArcaneSkills.Count ?? 0) switch
		{
			2 => m_colorStateCtrls.get_Item(0), 
			0 => m_colorStateCtrls.get_Item(2), 
			_ => m_colorStateCtrls.get_Item(1), 
		}).SetToUIStateExtra(text);
		m_colorStateCtrls.get_Item(3).SetToUIStateExtra(text);
		CharacterInnerUIUtil.SetLineColor(transform, linePath, _1, flag);
	}

	private void UpdateSkills(InnerPowerType _1)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(m_charId);
		int num = configDataInnerForceCharacterInfo?.ArcaneSkills.Count ?? 0;
		m_skillStateCtrl.SetToUIStateExtra(num switch
		{
			3 => "Three", 
			2 => "Two", 
			_ => "None", 
		});
		switch (num)
		{
		case 2:
			if (m_skill2Parent.GetChild(1).childCount < 1)
			{
				for (int j = 1; j < m_skill2Parent.childCount; j++)
				{
					InnerAwaken3CItemUIController innerAwaken3CItemUIController2 = GameObjectUtility.CreateObject(m_3cSkillItemPrefab, m_skill2Parent.GetChild(j)).AddComponent<InnerAwaken3CItemUIController>();
					innerAwaken3CItemUIController2.EventOnItemClick += OnClickSkillBtn;
					innerAwaken3CItemUIController2.m_innerItemActiveEffect = m_innerItemActiveEffect;
					m_skillCtrls.Insert(j - 1, innerAwaken3CItemUIController2);
				}
			}
			m_skillCtrls.get_Item(0).UpdateView(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(0), _1);
			m_skillCtrls.get_Item(1).UpdateView(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(1), _1);
			break;
		case 3:
		{
			if (m_skill3Parent.GetChild(1).childCount < 1)
			{
				for (int i = 1; i < m_skill3Parent.childCount; i++)
				{
					InnerAwaken3CItemUIController innerAwaken3CItemUIController = GameObjectUtility.CreateObject(m_3cSkillItemPrefab, m_skill3Parent.GetChild(i)).AddComponent<InnerAwaken3CItemUIController>();
					innerAwaken3CItemUIController.EventOnItemClick += OnClickSkillBtn;
					innerAwaken3CItemUIController.m_innerItemActiveEffect = m_innerItemActiveEffect;
					m_skillCtrls.Add(innerAwaken3CItemUIController);
				}
			}
			int count = m_skillCtrls.Count;
			m_skillCtrls.get_Item(count - 3).UpdateView(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(0), _1);
			m_skillCtrls.get_Item(count - 2).UpdateView(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(1), _1);
			m_skillCtrls.get_Item(count - 1).UpdateView(m_charId, configDataInnerForceCharacterInfo.ArcaneSkills.get_Item(2), _1);
			break;
		}
		}
	}

	public static string PowerType2StateName(InnerPowerType _1)
	{
		string result = "White";
		switch (_1)
		{
		case InnerPowerType.InnerPowerType_Lie:
			result = "Red";
			break;
		case InnerPowerType.InnerPowerType_Hun:
			result = "Green";
			break;
		case InnerPowerType.InnerPowerType_Mo:
			result = "Blue";
			break;
		case InnerPowerType.InnerPowerType_Shen:
			result = "Yellow";
			break;
		}
		return result;
	}

	private void OnClickAwakenBtn()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(ENInnerPipeLineMaskType.ClickInnerUnit, AwakenUnit);
		}
	}

	private void OnClickSkillBtn(int _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(ENInnerPipeLineMaskType.ClickAwakenSkill, _1);
		}
	}

	private bool HaveOpenRefinedInfo()
	{
		IStaticActor staticActor = InnerFakeStaticActorHelper.GetStaticActor(m_charId);
		if (staticActor == null)
		{
			return true;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024Yhd();
		if (innerForceRefinedInfo != null)
		{
			return true;
		}
		CharacterInnerForceInfo characterInnerForceInfo = staticActor._0024yhd();
		if (characterInnerForceInfo == null)
		{
			return false;
		}
		foreach (KeyValuePair<PropertiesId, int> totalProperty in characterInnerForceInfo.TotalProperties)
		{
			if (totalProperty.Value > 0)
			{
				return true;
			}
		}
		return false;
	}
}
