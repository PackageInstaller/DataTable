using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIPetHatchEnd : UIBaseWindow
{
	protected class UIB_UIPetHatchEnd
	{
		public GameObject topLeftBack { get; protected set; }

		public ExLoopVerticalScrollRect petWarehouse { get; protected set; }

		public RawImage petImage { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textType { get; protected set; }

		public ExText skillName { get; protected set; }

		public ExHrefText skillDes { get; protected set; }

		public GameObject commonPetAttribute { get; protected set; }

		public ExButton btnLock { get; protected set; }

		public ExText textLock { get; protected set; }

		public ExButton btnFree { get; protected set; }

		public GameObject free { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("petWarehouse", out var value2);
			petWarehouse = value2;
			__binding.TryGetVariableValue<RawImage>("petImage", out var value3);
			petImage = value3;
			__binding.TryGetVariableValue<ExText>("textName", out var value4);
			textName = value4;
			__binding.TryGetVariableValue<ExText>("textType", out var value5);
			textType = value5;
			__binding.TryGetVariableValue<ExText>("skillName", out var value6);
			skillName = value6;
			__binding.TryGetVariableValue<ExHrefText>("skillDes", out var value7);
			skillDes = value7;
			__binding.TryGetVariableValue<GameObject>("commonPetAttribute", out var value8);
			commonPetAttribute = value8;
			__binding.TryGetVariableValue<ExButton>("btnLock", out var value9);
			btnLock = value9;
			__binding.TryGetVariableValue<ExText>("textLock", out var value10);
			textLock = value10;
			__binding.TryGetVariableValue<ExButton>("btnFree", out var value11);
			btnFree = value11;
			__binding.TryGetVariableValue<GameObject>("free", out var value12);
			free = value12;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPetHatchEnd",
		layer = EUILayer.Pop
	};

	private readonly List<Pet> _petList = new List<Pet>();

	private readonly List<Pet> _freePets = new List<Pet>(1);

	private Pet _pet;

	private int _selectedIndex;

	private LoopScrollAdapter<UIN_CommonRedDotPet> _pets;

	private ListScrollAdapter<UIN_CommonPetTipsBaseAttribute> _baseAttrs;

	private UIN_PetFree _petFree;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPetHatchEnd ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetHatchEnd();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_pets = InitLoopScroll<UIN_CommonRedDotPet>(ui.petWarehouse, OnPetChanged);
		_pets.InitSelector(UnitSelectType.ByExToggle, OnPetSelected);
		_baseAttrs = InitListScroll<UIN_CommonPetTipsBaseAttribute>(ui.commonPetAttribute, OnBaseAttrChanged);
		_petFree = InitChildNode<UIN_PetFree>(ui.free);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		SetData(data as UD_PetHatchEnd);
	}

	protected override void OnHide()
	{
		_pet = null;
		_petList.Clear();
		_freePets.Clear();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnLock.onClick.AddListener(OnClickLock);
		ui.btnFree.onClick.AddListener(OnClickFree);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void SetData(UD_PetHatchEnd data)
	{
		_petList.Clear();
		foreach (long petId in data.petIds)
		{
			if (GameDataCenter.PlayerData.pet.TryGetValue(petId, out var outPet))
			{
				_petList.Add(outPet);
			}
		}
		_petList.Sort((Pet a, Pet b) => a.createTime.CompareTo(b.createTime));
		_selectedIndex = 0;
		_pets.RefillCells(_petList.Count);
		if (_petList.Count == 0)
		{
			Close();
		}
	}

	private void OnPetChanged(UIN_CommonRedDotPet item, int index)
	{
		item.Show(_petList.get_Item(index), checkRedDot: true);
	}

	private void OnPetSelected(int index, UIN_CommonRedDotPet item, bool isOn)
	{
		if (isOn)
		{
			_selectedIndex = index;
			_pet = _petList.get_Item(index);
			ShowView();
		}
	}

	private void ShowView()
	{
		SetRawImageTexture(ui.petImage, _pet.cfgData.PetBodyImage_fullPath);
		ui.textName.text = _pet.GetName();
		ui.textType.text = _pet.cfgData.TypeName;
		ui.textLock.text = (_pet.isLock ? "解锁" : "锁定");
		ShowBaseAttrs();
		ShowSkill();
	}

	private void ShowBaseAttrs()
	{
		_baseAttrs.RefillCells(_pet.randomAttr.Count);
	}

	private void ShowSkill()
	{
		SkillBaseData skillData = _pet.skillData;
		CfgSkill cfgData = skillData.cfgData;
		ui.skillName.text = cfgData.Name;
		ui.skillDes.text = skillData.cfgLv.EffectText;
	}

	private void OnBaseAttrChanged(UIN_CommonPetTipsBaseAttribute item, int index)
	{
		item.Show(_pet.randomAttr.get_Item(index), index);
	}

	private void OnClickLock()
	{
		ChangeLockState().Forget();
	}

	private async UniTaskVoid ChangeLockState()
	{
		Pet pet = _pet;
		bool isLock = !pet.isLock;
		if ((await PetModule.NetCore.CS_lock(pet.id, isLock)).IsSuccess)
		{
			pet.UpdataLockState(isLock);
			NoticeModule.ShowNotice(isLock ? APIUIPet.NoticeCid_PetLock : APIUIPet.NoticeCid_PetUnLock).Forget();
			MsgDispatcher.Broadcast(MsgEventType.PetCurrentChange, pet.id);
			RemoveHandledPet(pet);
		}
	}

	private void OnClickFree()
	{
		Pet pet = _pet;
		if (pet.isLock)
		{
			NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetCantFree).Forget();
			return;
		}
		if (pet.currWearer != null)
		{
			NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetCantFreeWorn).Forget();
			return;
		}
		_freePets.Clear();
		_freePets.Add(pet);
		_petFree.Show(_freePets, () =>
		{
			RemoveHandledPet(pet);
		});
	}

	private void RemoveHandledPet(Pet pet)
	{
		int num = _petList.IndexOf(pet);
		if (num >= 0)
		{
			_petList.RemoveAt(num);
			_pet = null;
			if (_petList.Count == 0)
			{
				Close();
				return;
			}
			_selectedIndex = Mathf.Clamp(num, 0, _petList.Count - 1);
			_pets.RefillCells(_petList.Count, _selectedIndex);
		}
	}
}
