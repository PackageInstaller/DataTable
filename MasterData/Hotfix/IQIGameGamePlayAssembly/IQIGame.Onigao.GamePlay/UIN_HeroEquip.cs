using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroEquip : UIBaseNode
{
	protected class UIB_UIN_HeroEquip
	{
		public GameObject equipCell { get; protected set; }

		public GameObject wearEquipsInfo { get; protected set; }

		public GameObject petCell { get; protected set; }

		public GameObject wearPetInfo { get; protected set; }

		public GameObject emptyPet { get; protected set; }

		public ExButton btnClear { get; protected set; }

		public GameObject selectedEquip { get; protected set; }

		public GameObject selectedPet { get; protected set; }

		public ExButton btnSetPet { get; protected set; }

		public GameObject petLock { get; protected set; }

		public ExButtonBack btnBack { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("equipCell", out var value);
			equipCell = value;
			__binding.TryGetVariableValue<GameObject>("wearEquipsInfo", out var value2);
			wearEquipsInfo = value2;
			__binding.TryGetVariableValue<GameObject>("petCell", out var value3);
			petCell = value3;
			__binding.TryGetVariableValue<GameObject>("wearPetInfo", out var value4);
			wearPetInfo = value4;
			__binding.TryGetVariableValue<GameObject>("emptyPet", out var value5);
			emptyPet = value5;
			__binding.TryGetVariableValue<ExButton>("btnClear", out var value6);
			btnClear = value6;
			__binding.TryGetVariableValue<GameObject>("selectedEquip", out var value7);
			selectedEquip = value7;
			__binding.TryGetVariableValue<GameObject>("selectedPet", out var value8);
			selectedPet = value8;
			__binding.TryGetVariableValue<ExButton>("btnSetPet", out var value9);
			btnSetPet = value9;
			__binding.TryGetVariableValue<GameObject>("petLock", out var value10);
			petLock = value10;
			__binding.TryGetVariableValue<ExButtonBack>("btnBack", out var value11);
			btnBack = value11;
		}
	}

	private UIN_HeroEquipCell _equipCell;

	private UIN_HeroEquipWearEquipsInfo wearsEquipsInfo;

	private UIN_HeroEquipPetCell petSlot;

	private UIN_HeroEquipSelectedInfo equipSelectedInfo;

	private UIN_HeroEquipWearPetInfo wearPetInfo;

	private UIN_HeroEquipSelectedPetInfo petSelectedInfo;

	private HeroData heroData;

	private int indexEquipColumn;

	protected UIB_UIN_HeroEquip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroEquip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_equipCell = InitChildNode<UIN_HeroEquipCell>(ui.equipCell);
		_equipCell.onClickEquip = OnEquipClick;
		equipSelectedInfo = InitChildNode<UIN_HeroEquipSelectedInfo>(ui.selectedEquip);
		equipSelectedInfo.Hide();
		wearsEquipsInfo = InitChildNode<UIN_HeroEquipWearEquipsInfo>(ui.wearEquipsInfo);
		petSlot = InitChildNode<UIN_HeroEquipPetCell>(ui.petCell);
		petSelectedInfo = InitChildNode<UIN_HeroEquipSelectedPetInfo>(ui.selectedPet);
		wearPetInfo = InitChildNode<UIN_HeroEquipWearPetInfo>(ui.wearPetInfo);
		ui.btnSetPet.AddClickEvent(OnSetPetClick);
	}

	private void OnClickBack()
	{
		((UIHeroInfo)belongWindow).NavigateTo(UIHeroInfoTabType.Overview);
	}

	private void OnSetPetClick()
	{
		petSelectedInfo.Show(heroData);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		HideEquipSelectedInfo();
		HidePetSelectedInfo();
		ClearData();
	}

	protected override void AddUGUIListener()
	{
		ui.btnClear.onClick.AddListener(OnClickClear);
		ui.btnBack.onClick.AddListener(OnClickBack);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickClear()
	{
		if (!heroData.IsWearEquip() && !heroData.IsWearPet())
		{
			NoticeModule.ShowNoticeNoCall(APIUIHeroInfo.NoticeCid_TakeOffAllWhenNoWears);
		}
		else
		{
			NoticeModule.ShowNotice(APIUIHeroInfo.NoticeCid_TakeOffAllEquipsAndPets, CallSureClear);
		}
	}

	private void CallSureClear()
	{
		SendClearHeroWearEquipsAndPet().Forget();
	}

	private async UniTaskVoid SendClearHeroWearEquipsAndPet()
	{
		if (await Singleton<HeroModule>.Instance.SendClearHeroWearEquipsAndPet(heroData.cid) && isActive)
		{
			ShowAll();
		}
	}

	public void Show(HeroData data, int indexEquipColumn)
	{
		Show();
		SetData(data, indexEquipColumn);
		ShowAll();
	}

	private void ClearData()
	{
		SetData(null, 0);
	}

	private void SetData(HeroData data, int indexEquipColumn)
	{
		heroData = data;
	}

	private void ShowAll()
	{
		_equipCell.Show(heroData, indexEquipColumn);
		ShowWearEquipsInfo();
		ShowHeroPet();
	}

	private void ShowWearEquipsInfo()
	{
		wearsEquipsInfo.Show(heroData);
	}

	private void OnEquipClick()
	{
		ShowEquipSelectedInfo(0, -1L);
	}

	private void ShowEquipSelectedInfo(int index, long selectedEquipId)
	{
		int num = APIUIHeroInfo.LimitLvUnlockHeroEquipColumns.get_Item(index);
		if (heroData.level < num)
		{
			NoticeModule.ShowNoticeNoCall(APIUIHeroInfo.NoticeCid_UnlockByHeroLevel, num.ToString());
			HideEquipSelectedInfo();
		}
		else
		{
			HidePetSelectedInfo();
			equipSelectedInfo.Show(heroData, 1, selectedEquipId);
		}
	}

	private void HideEquipSelectedInfo()
	{
		equipSelectedInfo?.Hide();
	}

	private void ShowHeroPet()
	{
		int limitLvUnlockHeroPetColumn = APIUIHeroInfo.LimitLvUnlockHeroPetColumn;
		if (heroData.level < limitLvUnlockHeroPetColumn || !Singleton<FunctionModule>.Instance.CheckIsOpen(10013))
		{
			ui.emptyPet.SetActive(value: true);
			ui.petLock.SetActive(value: true);
			ui.btnSetPet.SetActive(isActive: false);
			wearPetInfo.Hide();
			petSlot.Hide();
			return;
		}
		GameDataCenter.PlayerData.pet.TryGetValue(heroData.petId, out var outPet);
		if (outPet == null)
		{
			wearPetInfo.Hide();
			petSlot.Hide();
			ui.emptyPet.SetActive(value: true);
			ui.petLock.SetActive(value: false);
			ui.btnSetPet.SetActive(isActive: true);
		}
		else
		{
			ui.emptyPet.SetActive(value: false);
			ui.petLock.SetActive(value: false);
			ui.btnSetPet.SetActive(isActive: false);
			ShowHeroPetCell(outPet);
			ShowHeroPetSkillAndAttributes(outPet);
		}
	}

	private void ShowHeroPetCell(Pet pet)
	{
		petSlot.Show(pet, OnClickPet, heroData.level);
	}

	private void OnClickPet()
	{
		ShowPetSelectInfo();
	}

	private void ShowPetSelectInfo()
	{
		int limitLvUnlockHeroPetColumn = APIUIHeroInfo.LimitLvUnlockHeroPetColumn;
		if (heroData.level < limitLvUnlockHeroPetColumn)
		{
			NoticeModule.ShowNoticeNoCall(APIUIHeroInfo.NoticeCid_UnlockByHeroLevel, limitLvUnlockHeroPetColumn.ToString());
			return;
		}
		HideEquipSelectedInfo();
		petSelectedInfo.Show(heroData);
	}

	private void HidePetSelectedInfo()
	{
		petSelectedInfo?.Hide();
	}

	private void ShowHeroPetSkillAndAttributes(Pet pet)
	{
		wearPetInfo.Show(pet, heroData);
	}

	public void RefreshCurrEquipView(ItemEquipmentData itemEquipmentData)
	{
		_equipCell.RefreshEquipItem(itemEquipmentData);
		ShowWearEquipsInfo();
	}

	public void RefreshPetWhenCloseSelectedPanel()
	{
		ShowHeroPet();
	}

	public void RefreshEquipWhenCloseSelectedPanel()
	{
		_equipCell.Show(heroData, indexEquipColumn);
		ShowWearEquipsInfo();
	}

	public void RefreshPet()
	{
		ShowHeroPet();
	}
}
