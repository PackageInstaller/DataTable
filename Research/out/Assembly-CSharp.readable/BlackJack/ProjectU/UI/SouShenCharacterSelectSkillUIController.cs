using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCharacterSelectSkillUIController : UIControllerBase
{
	private List<int> m_3cPositiveSkill = new List<int>();

	private List<int> m_3cPassitiveSkill = new List<int>();

	private List<int> m_allSkills = new List<int>();

	private List<int> m_passitiveSkill = new List<int>();

	private List<int> m_selectedActiveSkills = new List<int>();

	private List<int> m_selectedPassiveSkill = new List<int>();

	private int m_groupId;

	private int m_cardId;

	private SouShenCharacterCard m_characterInfo;

	private int m_curEquipt3cSkill;

	private GameObjectPool<SouShenCardDetailSkillUIController> m_detailItemPool = new GameObjectPool<SouShenCardDetailSkillUIController>();

	private GameObjectPool<SouShenCardDetailSkillUIController> m_hasSkillItemPool = new GameObjectPool<SouShenCardDetailSkillUIController>();

	private GameObjectPoolIns m_pointPoolIns = new GameObjectPoolIns();

	private SouShenCardDetailSkillUIController m_curSkillItemCtrl;

	private SouShenCardSkillDetailUIController m_skillDescCtrl;

	private bool m_isPlayShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/CarrySkillGroup/FeeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./Detail/CarrySkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillGroup;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listScrollRect;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView/Viewport/PointGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_listScrollPointContent;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView/Viewport/PointGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_listScrollPointItem;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView/Viewport/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_scrollContentTra;

	[AutoBind("./Detail/SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_skillDescDummy;

	[AutoBind("./Detail/HaveSkillGroup/LevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmBtn;

	[AutoBind("./Detail/CarrySkillGroup/TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillCostDescButton;

	[AutoBind("./Detail/Skill01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillObj;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public void UpdateCharacterView(int p1, int p2, SouShenCharacterCard p3)
	{
		m_cardId = p2;
		m_groupId = p1;
		m_characterInfo = p3;
		if (m_characterInfo == null)
		{
			Debug.LogError("in SouShenCharacterSelectSkillUIController, m_characterInfo is null !");
			return;
		}
		m_allSkills.Clear();
		m_passitiveSkill.Clear();
		UpdateActorSkillList();
		m_isPlayShow = true;
		m_curSkillItemCtrl = null;
		m_curEquipt3cSkill = 0;
		m_skillDescCtrl.gameObject.SetActive(value: false);
		UpdateSkillGroup();
		UpdateSkillList();
		UpdatePointImage();
		UpdateSkillCost();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_detailItemPool.Setup(m_skillObj, m_scrollContentTra.gameObject);
		m_hasSkillItemPool.Setup(m_skillObj, m_skillGroup.gameObject);
		m_skillObj.SetActiveSafely(p2: false);
		SetButtonClickListener("m_quitBtn", OnQuitCb);
		SetButtonClickListener("m_confirmBtn", OnQuitCb);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodSkillDescUIPrefab.prefab"));
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSkillDetailUIController>(gameObject);
		gameObject.transform.SetParent(m_skillDescDummy.transform, worldPositionStays: false);
		m_skillDescCtrl.SetActiveSafely(p2: false);
		m_skillDescCtrl.EventOnClose += CloseSkillDesc;
		m_skillDescCtrl.EventOnEquiptOrRemoveSkill += OnEquiptOrPutoffCb;
		m_pointPoolIns.Setup(m_listScrollPointItem, m_listScrollPointContent.gameObject);
		m_listScrollPointContent.SetActiveSafely(p2: true);
		m_listScrollRect.onValueChanged.AddListener((Vector2 p1) =>
		{
			RectTransform component = m_listScrollPointContent.GetComponent<RectTransform>();
			RectTransform component2 = m_scrollContentTra.GetComponent<RectTransform>();
			component.anchoredPosition = component2.anchoredPosition;
		});
	}

	private void UpdateSkillGroup()
	{
		m_hasSkillItemPool.Deactive();
		foreach (int selectedActiveSkill in m_selectedActiveSkills)
		{
			SouShenCardDetailSkillUIController souShenCardDetailSkillUIController = m_hasSkillItemPool.Allocate(out var p);
			if (p)
			{
				souShenCardDetailSkillUIController.Init();
				souShenCardDetailSkillUIController.EventOnSkillItemClick = (Action<SouShenCardDetailSkillUIController>)Delegate.Combine(souShenCardDetailSkillUIController.EventOnSkillItemClick, new Action<SouShenCardDetailSkillUIController>(OnSkillItemClick));
			}
			souShenCardDetailSkillUIController.UpdateItem(selectedActiveSkill, SkillTypeEnum.PositiveSkill);
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(selectedActiveSkill))
			{
				m_curEquipt3cSkill = selectedActiveSkill;
			}
		}
		foreach (int item in m_selectedPassiveSkill)
		{
			SouShenCardDetailSkillUIController souShenCardDetailSkillUIController2 = m_hasSkillItemPool.Allocate(out var p2);
			if (p2)
			{
				souShenCardDetailSkillUIController2.Init();
				souShenCardDetailSkillUIController2.EventOnSkillItemClick = (Action<SouShenCardDetailSkillUIController>)Delegate.Combine(souShenCardDetailSkillUIController2.EventOnSkillItemClick, new Action<SouShenCardDetailSkillUIController>(OnSkillItemClick));
			}
			souShenCardDetailSkillUIController2.UpdateItem(item, SkillTypeEnum.PassiveSkill);
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
			{
				m_curEquipt3cSkill = item;
			}
		}
		int num = 3 - Enumerable.Count(m_selectedActiveSkills);
		num -= Enumerable.Count(m_selectedPassiveSkill);
		if (num <= 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			SouShenCardDetailSkillUIController souShenCardDetailSkillUIController3 = m_hasSkillItemPool.Allocate(out var p3);
			if (p3)
			{
				souShenCardDetailSkillUIController3.Init();
				souShenCardDetailSkillUIController3.EventOnSkillItemClick = (Action<SouShenCardDetailSkillUIController>)Delegate.Combine(souShenCardDetailSkillUIController3.EventOnSkillItemClick, new Action<SouShenCardDetailSkillUIController>(OnSkillItemClick));
			}
			souShenCardDetailSkillUIController3.UpdateItem(0, SkillTypeEnum.PositiveSkill);
			souShenCardDetailSkillUIController3.SetCostGroupActive(p1: false);
		}
	}

	private void UpdateSkillList()
	{
		m_detailItemPool.Deactive();
		m_3cPositiveSkill.Clear();
		m_3cPassitiveSkill.Clear();
		foreach (int allSkill in m_allSkills)
		{
			if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(allSkill).SkillPointsCost == 3)
			{
				m_3cPositiveSkill.Add(allSkill);
			}
		}
		m_3cPositiveSkill.Sort(SortSkill);
		foreach (int item in m_passitiveSkill)
		{
			if (ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(item).SkillPointsCost == 3)
			{
				m_3cPassitiveSkill.Add(item);
			}
		}
		m_3cPassitiveSkill.Sort(SortSkill);
		foreach (int item2 in m_3cPositiveSkill)
		{
			ShowItemSkill(item2, SkillTypeEnum.PositiveSkill);
		}
		foreach (int item3 in m_3cPassitiveSkill)
		{
			ShowItemSkill(item3, SkillTypeEnum.PassiveSkill);
		}
		foreach (int allSkill2 in m_allSkills)
		{
			if (!m_3cPositiveSkill.Contains(allSkill2))
			{
				ShowItemSkill(allSkill2, SkillTypeEnum.PositiveSkill);
			}
		}
		foreach (int item4 in m_passitiveSkill)
		{
			if (!m_3cPassitiveSkill.Contains(item4))
			{
				ShowItemSkill(item4, SkillTypeEnum.PassiveSkill);
			}
		}
		ShowLeftBg();
	}

	private int SortSkill(int p1, int p2)
	{
		return p1 - p2;
	}

	private void ShowItemSkill(int p1, SkillTypeEnum p2)
	{
		SouShenCardDetailSkillUIController souShenCardDetailSkillUIController = m_detailItemPool.Allocate(out var p3);
		if (p3)
		{
			souShenCardDetailSkillUIController.Init();
			souShenCardDetailSkillUIController.EventOnSkillItemClick = (Action<SouShenCardDetailSkillUIController>)Delegate.Combine(souShenCardDetailSkillUIController.EventOnSkillItemClick, new Action<SouShenCardDetailSkillUIController>(OnSkillItemClick));
		}
		int p4 = 0;
		bool flag = !CheckSkillConflictLocal(m_characterInfo._0024RdD(), p1, out p4);
		bool flag2 = m_selectedActiveSkills.Contains(p1) || m_selectedPassiveSkill.Contains(p1);
		SkillStatus p5 = ((!(flag | flag2)) ? SkillStatus.Unlocked : SkillStatus.Learned);
		souShenCardDetailSkillUIController.UpdateItem(p1, p2, p5);
		souShenCardDetailSkillUIController.SetCheckImgActive(flag2);
		souShenCardDetailSkillUIController.SetCostGroupActive(p1: true);
	}

	private void UpdateActorSkillList()
	{
		if (m_allSkills.Count == 0 || m_passitiveSkill.Count == 0)
		{
			m_allSkills.Clear();
			m_allSkills.AddRange(m_characterInfo.AllActiveSkillIds);
			m_passitiveSkill.Clear();
			m_passitiveSkill.AddRange(m_characterInfo.AllPassiveSkillIds);
			m_selectedActiveSkills.Clear();
			m_selectedPassiveSkill.Clear();
			m_selectedActiveSkills.AddRange(m_characterInfo.ActiveSkillIds);
			m_selectedPassiveSkill.AddRange(m_characterInfo.PassiveSkillIds);
		}
	}

	private void ShowLeftBg()
	{
		int num = Enumerable.Count(m_allSkills) + Enumerable.Count(m_passitiveSkill);
		int num2 = ((num < 9) ? 9 : num);
		int num3 = num2 % 3;
		int num4 = num2 / 3;
		int num5 = ((num3 == 0) ? (num4 * 3) : ((num4 + 1) * 3)) - num;
		if (num5 <= 0)
		{
			return;
		}
		for (int i = 0; i < num5; i++)
		{
			SouShenCardDetailSkillUIController souShenCardDetailSkillUIController = m_detailItemPool.Allocate(out var p);
			if (p)
			{
				souShenCardDetailSkillUIController.Init();
				souShenCardDetailSkillUIController.EventOnSkillItemClick = (Action<SouShenCardDetailSkillUIController>)Delegate.Combine(souShenCardDetailSkillUIController.EventOnSkillItemClick, new Action<SouShenCardDetailSkillUIController>(OnSkillItemClick));
			}
			souShenCardDetailSkillUIController.UpdateItem(0, SkillTypeEnum.PositiveSkill, SkillStatus.Learned, p4: false);
		}
	}

	private void UpdatePointImage()
	{
		m_pointPoolIns.Deactive();
		int num = ((Enumerable.Count(m_allSkills) + Enumerable.Count(m_passitiveSkill) <= 9) ? 12 : 15);
		for (int i = 0; i < num; i++)
		{
			m_pointPoolIns.Allocate(out var _);
		}
	}

	private void UpdateSkillCost()
	{
		m_costText.text = (m_characterInfo._0024SdD() / 100).ToString();
	}

	private void OnSkillItemClick(SouShenCardDetailSkillUIController p1)
	{
		if (m_skillDescCtrl == null || p1.SkillId <= 0)
		{
			Debug.LogError("in OnSkillItemClick,  m_skillDescCtrl is null ");
			return;
		}
		if (m_curSkillItemCtrl != null)
		{
			m_curSkillItemCtrl.SetSelectActive(p1: false);
			m_curSkillItemCtrl.SetCostGroupActive(p1: true);
		}
		p1.SetSelectActive(p1: true);
		p1.SetCostGroupActive(p1: true);
		m_curSkillItemCtrl = p1;
		m_skillDescCtrl.ShowSkillDesc(p1.SkillId, p1.SkillType);
		bool p2 = IsInSelect(p1.SkillId, p1.SkillType);
		m_skillDescCtrl.ShowEquiptBtnGroup(p2);
	}

	private void CloseSkillDesc()
	{
		m_skillDescCtrl.SetActiveSafely(p2: false);
	}

	private void OnQuitCb(UIControllerBase p1)
	{
		m_isPlayShow = false;
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnEquiptOrPutoffCb()
	{
		if (m_curSkillItemCtrl == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChooseOneShill);
			return;
		}
		int p = m_characterInfo._0024RdD();
		int skillId = m_curSkillItemCtrl.SkillId;
		SkillTypeEnum skillType = m_curSkillItemCtrl.SkillType;
		bool flag = IsInSelect(skillId, skillType);
		OnSkillSelect(p, skillId, skillType, !flag);
	}

	private bool CanSelectSkill(int p1, SkillTypeEnum p2, bool p3)
	{
		if (!GameStaticVar.gamePlayer._0024iFe(m_groupId, m_characterInfo._0024RdD(), p1, p2 == SkillTypeEnum.PositiveSkill, p3, out var p4))
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
			return false;
		}
		return true;
	}

	private bool CanSelectSkillLocal(bool p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (p3)
		{
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(m_cardId);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
			if (configDataSouShenCharacterCardInfo == null || configDataSouShenCardInfo == null)
			{
				p4 = 13811;
				return false;
			}
			if (!m_allSkills.Contains(p2) && !m_passitiveSkill.Contains(p2))
			{
				p4 = 13822;
				return false;
			}
			if (CheckSkillConflictLocal(m_characterInfo._0024RdD(), p2, out p4))
			{
				return false;
			}
			int num = m_characterInfo.ActiveSkillIds.Count + m_characterInfo.PassiveSkillIds.Count;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
			if (num >= configDataConfigableConstInt)
			{
				p4 = 13823;
				return false;
			}
			int num2 = 0;
			if (p1)
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
				if (configDataSkillInfo != null)
				{
					num2 = configDataSkillInfo.SkillPointsCost;
				}
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p2);
				if (configDataPassiveSkillInfo != null)
				{
					num2 = configDataPassiveSkillInfo.SkillPointsCost;
				}
			}
			if ((configDataSouShenCardInfo.InitCost + (m_characterInfo._0024gkB() + num2) * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost) / 100 > ConfigDataSouShenConstInfo.ConstValue.CardGroupCostMax)
			{
				p4 = 13823;
				return false;
			}
		}
		else
		{
			List<int> list = ((!p1) ? m_characterInfo.PassiveSkillIds : m_characterInfo.ActiveSkillIds);
			if (!list.Contains(p2))
			{
				p4 = 13824;
				return false;
			}
		}
		return true;
	}

	public bool CheckSkillConflictLocal(int p1, int p2, out int p3)
	{
		List<int> list = new List<int>();
		list.AddRange(m_selectedPassiveSkill);
		list.AddRange(m_selectedActiveSkills);
		p3 = 0;
		if (list.Count == 0)
		{
			return false;
		}
		p3 = 0;
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(p1, p2);
		if (innerForceArcaneSkillConf == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p2))
		{
			if (list.Contains(innerForceArcaneSkillConf.OriginalSkillId))
			{
				p3 = 11114;
				return true;
			}
		}
		else if (list.Contains(innerForceArcaneSkillConf.Skill1) || list.Contains(innerForceArcaneSkillConf.Skill2))
		{
			p3 = 11116;
			return true;
		}
		return false;
	}

	private void OnSkillSelect(int p1, int p2, SkillTypeEnum p3, bool p4)
	{
		if (m_groupId != 0)
		{
			if (CanSelectSkill(p2, p3, p4))
			{
				bool p5 = p3 == SkillTypeEnum.PositiveSkill;
				if (p4)
				{
					StartEquipSkillNetTask(p1, p2, p5);
				}
				else
				{
					StartUnequipSkillNetTask(p1, p2, p5);
				}
			}
			return;
		}
		int p6 = 0;
		if (!CanSelectSkillLocal(p3 == SkillTypeEnum.PositiveSkill, p2, p4, out p6))
		{
			CommonUtility.ShowErrorCodeStringInfo(p6);
			return;
		}
		List<int> list = new List<int>();
		list.AddRange(m_selectedPassiveSkill);
		list.AddRange(m_selectedActiveSkills);
		if (p4)
		{
			list.Add(p2);
		}
		else
		{
			list.Remove(p2);
		}
		Singleton<SouShenLocalDataManager>.Instance.SaveLocalCharCardSkill(m_cardId, list);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(m_characterInfo._0024RdD());
		if (staticActor != null)
		{
			m_characterInfo._0024EkB(staticActor, list);
		}
		UpdateCharacterView(m_groupId, m_cardId, m_characterInfo);
	}

	private void StartEquipSkillNetTask(int p1, int p2, bool p3)
	{
		SouShenEquipSkillNetTask souShenEquipSkillNetTask = new SouShenEquipSkillNetTask(m_groupId, p1, p2, p3, p5: true);
		souShenEquipSkillNetTask.EventOnStop += (Task task) =>
		{
			SouShenEquipSkillNetTask souShenEquipSkillNetTask2 = task as SouShenEquipSkillNetTask;
			if (souShenEquipSkillNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenEquipSkillNetTask2.Result);
			}
			else
			{
				GameStaticVar.gamePlayer._0024NcD(m_groupId, m_cardId);
				m_characterInfo = GameStaticVar.gamePlayer._0024ncD(m_groupId, m_cardId);
				UpdateCharacterView(m_groupId, m_cardId, m_characterInfo);
			}
		};
		souShenEquipSkillNetTask.Start();
	}

	private void StartUnequipSkillNetTask(int p1, int p2, bool p3)
	{
		SouShenEquipSkillNetTask souShenEquipSkillNetTask = new SouShenEquipSkillNetTask(m_groupId, p1, p2, p3, p5: false);
		souShenEquipSkillNetTask.EventOnStop += (Task task) =>
		{
			SouShenEquipSkillNetTask souShenEquipSkillNetTask2 = task as SouShenEquipSkillNetTask;
			if (souShenEquipSkillNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenEquipSkillNetTask2.Result);
			}
			else
			{
				GameStaticVar.gamePlayer._0024NcD(m_groupId, m_cardId);
				m_characterInfo = GameStaticVar.gamePlayer._0024ncD(m_groupId, m_cardId);
				UpdateCharacterView(m_groupId, m_cardId, m_characterInfo);
			}
		};
		souShenEquipSkillNetTask.Start();
	}

	private bool IsInSelect(int p1, SkillTypeEnum p2)
	{
		bool result = false;
		switch (p2)
		{
		case SkillTypeEnum.PassiveSkill:
			result = m_selectedPassiveSkill.Contains(p1);
			break;
		case SkillTypeEnum.PositiveSkill:
			result = m_selectedActiveSkills.Contains(p1);
			break;
		}
		return result;
	}
}
