using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonRedDotPet : UIBaseNode
{
	protected class UIB_UIN_CommonRedDotPet
	{
		public ExImage imageIcon { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject tagWearedState { get; protected set; }

		public GameObject tagWearHero { get; protected set; }

		public ExImage iconWear { get; protected set; }

		public GameObject select { get; protected set; }

		public GameObject tagLock { get; protected set; }

		public ExButton btnTip { get; protected set; }

		public GameObject redDot { get; protected set; }

		public GameObject tagRelease { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageIcon", out var value);
			imageIcon = value;
			__binding.TryGetVariableValue<ExText>("textLv", out var value2);
			textLv = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<GameObject>("tagWearedState", out var value4);
			tagWearedState = value4;
			__binding.TryGetVariableValue<GameObject>("tagWearHero", out var value5);
			tagWearHero = value5;
			__binding.TryGetVariableValue<ExImage>("iconWear", out var value6);
			iconWear = value6;
			__binding.TryGetVariableValue<GameObject>("select", out var value7);
			select = value7;
			__binding.TryGetVariableValue<GameObject>("tagLock", out var value8);
			tagLock = value8;
			__binding.TryGetVariableValue<ExButton>("btnTip", out var value9);
			btnTip = value9;
			__binding.TryGetVariableValue<GameObject>("redDot", out var value10);
			redDot = value10;
			__binding.TryGetVariableValue<GameObject>("tagRelease", out var value11);
			tagRelease = value11;
		}
	}

	private Pet pet;

	private HeroData masterHero;

	protected UIB_UIN_CommonRedDotPet ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonRedDotPet();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnTip.AddClickEvent(OnClickBtnTip);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(Pet pet, HeroData wearer = null)
	{
		SetData(pet, wearer);
		if (pet == null)
		{
			Hide();
			return;
		}
		Show();
		ShowIcon();
		ShowName();
		ShowLv();
		ShowWearState();
		ShowLock();
		ShowRelease(pet.isReleaseSelected);
	}

	public void Show(Pet pet, bool checkRedDot)
	{
		Show(pet);
		if (checkRedDot)
		{
			int petExpItemCid = TableCenter.global.PetExpItemCid;
			CfgPetLevel cfgLevel = pet.cfgLevel;
			CfgPetLevel cfgMaxLevel = pet.cfgMaxLevel;
			if (cfgLevel != cfgMaxLevel)
			{
				int num = cfgLevel.NextEXP - pet.exp;
				int num2 = Singleton<ItemModule>.Instance.GetNum(petExpItemCid);
				ui.redDot.SetActive(num2 >= num);
			}
			else
			{
				ui.redDot.SetActive(value: false);
			}
		}
	}

	private void SetData(Pet pet, HeroData wearer)
	{
		this.pet = pet;
		masterHero = wearer;
	}

	private void ClearData()
	{
		pet = null;
		masterHero = null;
	}

	private void ShowIcon()
	{
		CfgPet cfgData = pet.cfgData;
		SetImageSprite(ui.imageIcon, cfgData.Icon_fullPath);
	}

	private void ShowName()
	{
		string name = pet.GetName();
		ui.textName.text = name;
	}

	private void ShowLv()
	{
		ui.textLv.text = pet.level.ToString("00");
	}

	private void ShowLock()
	{
		ui.tagLock.SetActive(pet.isLock);
	}

	public void ShowRelease(bool markRelease)
	{
		ui.tagRelease.SetActive(markRelease);
	}

	private void ShowWearState()
	{
		HeroData currWearer = pet.currWearer;
		bool flag = currWearer != null;
		bool flag2 = false;
		bool flag3 = false;
		if (flag)
		{
			flag3 = currWearer == masterHero;
			flag2 = !flag3;
		}
		if (flag2)
		{
			ShowOtherHero(currWearer);
		}
		SetOtherWearerActive(flag2);
		SetCurrWearerActive(flag3);
	}

	private void ShowOtherHero(HeroData otherWearer)
	{
		SetImageSprite(ui.iconWear, otherWearer.cfgSkin.HeadIcon_fullPath);
	}

	public void SetOtherWearerActive(bool isActive)
	{
		ui.tagWearHero.SetActive(isActive);
	}

	public void SetCurrWearerActive(bool isActive)
	{
		ui.tagWearedState.SetActive(isActive);
	}

	public void SetSelected(bool selected)
	{
		ui.select.SetActive(selected);
	}

	private void OnClickBtnTip()
	{
		UD_PetTip uData = UD_PetTip.Create(pet, masterHero);
		OpenUI<UIPetTip>(uData);
	}
}
