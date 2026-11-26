using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePetTrainPlanSelect : UIModule
{
	protected const string CELL_TRAIN_OPTION_RT1 = "cellTrainOptionRT1";

	protected const string CELL_TRAIN_OPTION_RT2 = "cellTrainOptionRT2";

	protected const string CELL_TRAIN_OPTION_RT3 = "cellTrainOptionRT3";

	protected const string CELL_TRAIN_OPTION_RT4 = "cellTrainOptionRT4";

	protected const string CELL_TRAIN_OPTION_RT5 = "cellTrainOptionRT5";

	protected const string CELL_TRAIN_OPTION_RT6 = "cellTrainOptionRT6";

	protected RectTransform m_cellTrainOptionRT1;

	protected RectTransform m_cellTrainOptionRT2;

	protected RectTransform m_cellTrainOptionRT3;

	protected RectTransform m_cellTrainOptionRT4;

	protected RectTransform m_cellTrainOptionRT5;

	protected RectTransform m_cellTrainOptionRT6;

	private const int ATTR_COUNT = 6;

	private const int ATTR_MAX_TYPE_FALLBACK = 9;

	private PetData m_trainPet;

	private PetData m_partnerPet;

	private int m_trainPetRare;

	private int m_selectedOption = -1;

	private int m_trainableCount;

	private readonly CellPetTrainOption[] m_options = new CellPetTrainOption[6];

	private readonly Action<bool>[] m_reddotCallbacks = new Action<bool>[6];

	private ulong m_reddotTrainGuid;

	private readonly uint[] m_slotAttrIds = new uint[6];

	private Action m_onPlanChanged;

	private UIMousePositionAnimatorDriver m_mousePosDriver;

	public int SelectedAttrIndex => m_selectedOption;

	public uint SelectedAttrId
	{
		get
		{
			if (m_selectedOption < 0 || m_selectedOption >= 6)
			{
				return 0u;
			}
			return m_slotAttrIds[m_selectedOption];
		}
	}

	public bool IsSelectedAttrTrainable
	{
		get
		{
			if (m_selectedOption >= 0 && m_selectedOption < 6)
			{
				return m_options[m_selectedOption].State != EPetTrainOptionState.Disabled;
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellTrainOptionRT1 = bind.GetComponent<RectTransform>("cellTrainOptionRT1");
		m_cellTrainOptionRT2 = bind.GetComponent<RectTransform>("cellTrainOptionRT2");
		m_cellTrainOptionRT3 = bind.GetComponent<RectTransform>("cellTrainOptionRT3");
		m_cellTrainOptionRT4 = bind.GetComponent<RectTransform>("cellTrainOptionRT4");
		m_cellTrainOptionRT5 = bind.GetComponent<RectTransform>("cellTrainOptionRT5");
		m_cellTrainOptionRT6 = bind.GetComponent<RectTransform>("cellTrainOptionRT6");
	}

	public void SetOnPlanChanged(Action callback)
	{
		m_onPlanChanged = callback;
	}

	public void ClearSelection()
	{
		if (m_selectedOption >= 0)
		{
			m_selectedOption = -1;
			for (int i = 0; i < 6; i++)
			{
				m_options[i]?.SetSelected(selected: false);
			}
			m_mousePosDriver?.RestoreDefaultOutsideBlend();
			m_onPlanChanged?.Invoke();
		}
	}

	public override void Created()
	{
		RectTransform[] array = new RectTransform[6] { m_cellTrainOptionRT1, m_cellTrainOptionRT2, m_cellTrainOptionRT3, m_cellTrainOptionRT4, m_cellTrainOptionRT5, m_cellTrainOptionRT6 };
		ResolveMousePosDriver();
		BuildSlotAttrOrder();
		for (int i = 0; i < 6; i++)
		{
			m_options[i] = UIEntityRegistry.CreateAndAddEntity<CellPetTrainOption, GameObject>(array[i].gameObject, this);
			m_options[i].Init(i, OnOptionClick, m_mousePosDriver);
			m_reddotCallbacks[i] = m_options[i].SetReddotActive;
			m_options[i].SetReddotActive(active: false);
		}
	}

	private void ResolveMousePosDriver()
	{
		m_mousePosDriver = gameObject.GetComponentInParent<UIMousePositionAnimatorDriver>();
		if (m_mousePosDriver == null)
		{
			m_mousePosDriver = gameObject.transform.root.GetComponentInChildren<UIMousePositionAnimatorDriver>(includeInactive: true);
		}
	}

	private void BuildSlotAttrOrder()
	{
		List<TDPetLearningenum> allEnum = TDPetLearningenumTable.GetAllEnum(needSort: true);
		for (int i = 0; i < 6; i++)
		{
			if (allEnum != null && i < allEnum.Count)
			{
				m_slotAttrIds[i] = (uint)TDPetLearningenumTable.GetEnumNum(allEnum.get_Item(i));
			}
			else
			{
				m_slotAttrIds[i] = 0u;
			}
		}
	}

	private static bool TryGetComprehensionLevel(PetData pet, uint attrId, out int level)
	{
		level = 0;
		if (pet == null || pet.comprehension == null)
		{
			return false;
		}
		for (int i = 0; i < pet.comprehension.Count; i++)
		{
			if (pet.comprehension.get_Item(i).attrId == attrId)
			{
				level = (int)pet.comprehension.get_Item(i).level;
				return true;
			}
		}
		return false;
	}

	private static int GetMaxAttrType(uint attrEnumId)
	{
		TDPetLearningenum tplByEnumId = TDPetLearningenumTable.GetTplByEnumId((int)attrEnumId);
		if (tplByEnumId.rowOffset == 0)
		{
			return 9;
		}
		int id = tplByEnumId.id;
		int num = 0;
		foreach (KeyValuePair<int, TDPetLearningtalent> item in TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance())
		{
			if (item.Value.enumId == id && item.Value.type > num)
			{
				num = item.Value.type;
			}
		}
		if (num <= 0)
		{
			return 9;
		}
		return num;
	}

	private bool IsSlotAtMaxLevel(int slotIndex)
	{
		if (m_trainPet == null || slotIndex < 0 || slotIndex >= 6)
		{
			return false;
		}
		uint num = m_slotAttrIds[slotIndex];
		if (num == 0 || !TryGetComprehensionLevel(m_trainPet, num, out var level))
		{
			return false;
		}
		return level >= GetMaxAttrType(num);
	}

	public override void Destroy()
	{
		UnregisterReddots();
		for (int i = 0; i < 6; i++)
		{
			if (m_options[i] != null)
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(m_options[i]);
				m_options[i].Destroy();
				m_options[i] = null;
			}
			m_reddotCallbacks[i] = null;
		}
		base.Destroy();
	}

	public void SetPets(PetData trainPet, PetData partnerPet)
	{
		int selectedOption = m_selectedOption;
		m_trainPet = trainPet;
		m_partnerPet = partnerPet;
		m_trainPetRare = GetPetRare(trainPet);
		RefreshAttrInfo();
		RefreshOptions();
		RefreshReddots();
		if (selectedOption >= 0 && selectedOption < 6 && m_options[selectedOption].State != EPetTrainOptionState.Disabled)
		{
			m_selectedOption = selectedOption;
			RefreshSelectedState();
		}
		else
		{
			AutoSelectDefault();
		}
	}

	public void SetTrainPet(PetData trainPet)
	{
		m_trainPet = trainPet;
		m_partnerPet = null;
		m_trainPetRare = GetPetRare(trainPet);
		m_trainableCount = 0;
		RefreshAttrInfo();
		RefreshOptions();
		RefreshReddots();
		RefreshSelectedState();
	}

	public void ClearPartnerPetState()
	{
		m_partnerPet = null;
		RefreshOptions();
		RefreshReddots();
		RefreshSelectedState();
	}

	private void RefreshReddots()
	{
		ulong num = m_trainPet?.guid ?? 0;
		if (m_reddotTrainGuid == num)
		{
			return;
		}
		UnregisterReddots();
		m_reddotTrainGuid = num;
		if (num == 0L)
		{
			return;
		}
		for (int i = 0; i < 6; i++)
		{
			uint num2 = m_slotAttrIds[i];
			if (num2 != 0 && m_options[i] != null)
			{
				LuaShitManager.L_PetStore.DoAction("registerPetTrainAttrReddot", m_options[i].gameObject, num, num2, m_reddotCallbacks[i]);
			}
		}
	}

	public void RefreshReddotByBagChange()
	{
		RefreshReddots();
	}

	private void UnregisterReddots()
	{
		for (int i = 0; i < 6; i++)
		{
			if (m_options[i] != null)
			{
				if (m_reddotTrainGuid != 0L && m_slotAttrIds[i] != 0)
				{
					LuaShitManager.L_PetStore.DoAction("unregisterPetTrainAttrReddot", m_options[i].gameObject, m_reddotTrainGuid, m_slotAttrIds[i]);
				}
				m_options[i].SetReddotActive(active: false);
			}
		}
		m_reddotTrainGuid = 0uL;
	}

	private int GetPetRare(PetData pet)
	{
		if (pet == null)
		{
			return 0;
		}
		return TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId).petrare;
	}

	private void RefreshAttrInfo()
	{
		for (int i = 0; i < 6; i++)
		{
			uint num = m_slotAttrIds[i];
			if (num != 0)
			{
				TDPetLearningenum dataByEnumId = TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetDataByEnumId((int)num);
				string[] newIcon = dataByEnumId.newIcon;
				string iconPath = ((newIcon != null && newIcon.Length != 0) ? newIcon[0] : string.Empty);
				string attrName = dataByEnumId.name.ToString();
				m_options[i].SetAttrInfo(iconPath, attrName);
			}
		}
		SetRecommondOption();
	}

	private void RefreshOptions()
	{
		bool flag = m_partnerPet != null;
		m_trainableCount = 0;
		for (int i = 0; i < 6; i++)
		{
			CellPetTrainOption cellPetTrainOption = m_options[i];
			bool flag2 = IsSlotAtMaxLevel(i);
			cellPetTrainOption.SetMax(flag2);
			if (flag2)
			{
				cellPetTrainOption.SetState(EPetTrainOptionState.Disabled);
				continue;
			}
			if (!flag)
			{
				cellPetTrainOption.ClearState();
				continue;
			}
			EPetTrainOptionState optionState = GetOptionState(i, out var percent);
			if (optionState != EPetTrainOptionState.Disabled)
			{
				m_trainableCount++;
			}
			switch (optionState)
			{
			case EPetTrainOptionState.Trainable:
			{
				string probabilityTip = GetProbabilityTip(percent, out var _);
				cellPetTrainOption.SetState(optionState, probabilityTip, percent);
				break;
			}
			case EPetTrainOptionState.Guaranteed:
				cellPetTrainOption.SetState(optionState, TDWordsTable.GetValue("ui_pet_train_result_2"));
				break;
			default:
				cellPetTrainOption.SetState(optionState);
				break;
			}
		}
		if (m_selectedOption >= 0 && IsSlotAtMaxLevel(m_selectedOption))
		{
			m_selectedOption = -1;
		}
	}

	private EPetTrainOptionState GetOptionState(int slotIndex, out int percent)
	{
		percent = 0;
		if (m_trainPet == null || m_partnerPet == null)
		{
			return EPetTrainOptionState.Disabled;
		}
		if (slotIndex < 0 || slotIndex >= 6 || m_slotAttrIds[slotIndex] == 0)
		{
			return EPetTrainOptionState.Disabled;
		}
		uint num = m_slotAttrIds[slotIndex];
		if (!TryGetComprehensionLevel(m_trainPet, num, out var level) || !TryGetComprehensionLevel(m_partnerPet, num, out var level2))
		{
			return EPetTrainOptionState.Disabled;
		}
		if (level >= GetMaxAttrType(num))
		{
			return EPetTrainOptionState.Disabled;
		}
		if (level2 <= level)
		{
			return EPetTrainOptionState.Disabled;
		}
		List<int> trainWeight = GetTrainWeight(level);
		if (trainWeight == null)
		{
			return EPetTrainOptionState.Disabled;
		}
		int num2 = SumWeight(trainWeight, level, level2);
		int weight = GetWeight(trainWeight, level);
		if (num2 <= 0)
		{
			return EPetTrainOptionState.Disabled;
		}
		if (weight <= 0)
		{
			return EPetTrainOptionState.Guaranteed;
		}
		percent = Mathf.RoundToInt((float)(num2 - weight) * 100f / (float)num2);
		return EPetTrainOptionState.Trainable;
	}

	private List<int> GetTrainWeight(int curLevel)
	{
		foreach (KeyValuePair<int, TDPetTrain> item in TDBaseTable<TDPetTrainTable, TDPetTrain, int>.GetInstance())
		{
			TDPetTrain value = item.Value;
			if (value.petrare == m_trainPetRare && value.starsoulgroupid == curLevel)
			{
				return value.weight;
			}
		}
		return null;
	}

	private int GetWeight(List<int> weight, int level)
	{
		int num = level - 1;
		if (weight == null || num < 0 || num >= weight.Count)
		{
			return 0;
		}
		return weight.get_Item(num);
	}

	private int SumWeight(List<int> weight, int fromLevel, int toLevel)
	{
		int num = 0;
		for (int i = fromLevel; i <= toLevel; i++)
		{
			num += GetWeight(weight, i);
		}
		return num;
	}

	private string GetProbabilityTip(int percent, out int probabilityMax)
	{
		foreach (KeyValuePair<int, TDPetTrainTips> item in TDBaseTable<TDPetTrainTipsTable, TDPetTrainTips, int>.GetInstance())
		{
			TDPetTrainTips value = item.Value;
			if (percent >= value.probabilityMin && percent <= value.probabilityMax)
			{
				probabilityMax = value.probabilityMax;
				return value.probabilityTip.ToString();
			}
		}
		probabilityMax = 100;
		return string.Empty;
	}

	private void AutoSelectDefault()
	{
		m_selectedOption = -1;
		if (m_trainPet == null || m_partnerPet == null)
		{
			RefreshSelectedState();
			return;
		}
		if (m_trainableCount == 1)
		{
			for (int i = 0; i < 6; i++)
			{
				if (m_options[i].State != EPetTrainOptionState.Disabled)
				{
					m_selectedOption = i;
					break;
				}
			}
		}
		RefreshSelectedState();
	}

	private void RefreshSelectedState()
	{
		for (int i = 0; i < 6; i++)
		{
			m_options[i].SetSelected(m_selectedOption == i);
		}
		if (m_selectedOption < 0)
		{
			m_mousePosDriver?.RestoreDefaultOutsideBlend();
		}
	}

	private void OnOptionClick(int optionIndex)
	{
		if (optionIndex >= 0 && optionIndex < 6)
		{
			if (m_selectedOption == optionIndex)
			{
				m_selectedOption = -1;
				RefreshSelectedState();
				m_onPlanChanged?.Invoke();
			}
			else if (IsSlotAtMaxLevel(optionIndex))
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_pet_train_max_attr_selected"));
			}
			else
			{
				m_selectedOption = optionIndex;
				RefreshSelectedState();
				m_onPlanChanged?.Invoke();
			}
		}
	}

	public void SetRecommondOption()
	{
		if (m_trainPet == null)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_trainPet.configId);
		if (!(data == null))
		{
			for (int i = 0; i < 6; i++)
			{
				m_options[i].SetRecommond(data.attrRecommend.Contains((int)m_slotAttrIds[i]));
			}
		}
	}
}
