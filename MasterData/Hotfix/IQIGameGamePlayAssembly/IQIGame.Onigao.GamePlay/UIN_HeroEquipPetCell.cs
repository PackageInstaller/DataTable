using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroEquipPetCell : UIBaseNode
{
	protected class UIB_UIN_HeroEquipPetCell
	{
		public GameObject details { get; protected set; }

		public Image petIcon { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textNum { get; protected set; }

		public ExImage imageType { get; protected set; }

		public ExText textType { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("details", out var value);
			details = value;
			__binding.TryGetVariableValue<Image>("petIcon", out var value2);
			petIcon = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExText>("textNum", out var value4);
			textNum = value4;
			__binding.TryGetVariableValue<ExImage>("imageType", out var value5);
			imageType = value5;
			__binding.TryGetVariableValue<ExText>("textType", out var value6);
			textType = value6;
		}
	}

	private Pet petData;

	private Action callOnClick;

	protected UIB_UIN_HeroEquipPetCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroEquipPetCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		gameObject.GetOrAddComponent<ExButton>().onClick.AddListener(OnClickSelf);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearData();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickSelf()
	{
		callOnClick?.Invoke();
	}

	public void Show(Pet pet, Action funcClickPet, int heroLevel)
	{
		SetData(pet, funcClickPet);
		Show();
		ShowPet();
	}

	private void SetData(Pet pet, Action funcClickPet)
	{
		petData = pet;
		callOnClick = funcClickPet;
	}

	private void ClearData()
	{
		callOnClick = null;
		petData = null;
	}

	private void ShowPet()
	{
		bool flag = petData != null;
		if (flag)
		{
			CfgPet cfgData = petData.cfgData;
			SetImageSprite(ui.petIcon, cfgData.Icon_fullPath);
			ui.textName.text = petData.GetName();
			ui.textNum.text = petData.level.ToString("00");
			ui.textType.text = cfgData.TypeName;
			SetImageSprite(ui.imageType, APIUIPet.GetPetTypeBgBig(cfgData.Type));
		}
		ui.details.SetActive(flag);
	}
}
