using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_FormationPet : UIBaseNode
{
	protected class UIB_UIN_FormationPet
	{
		public ExRawImage Icon { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExText textName { get; protected set; }

		public ExImage imgType { get; protected set; }

		public ExText textType { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExRawImage>("Icon", out var value);
			Icon = value;
			__binding.TryGetVariableValue<ExText>("textLv", out var value2);
			textLv = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExImage>("imgType", out var value4);
			imgType = value4;
			__binding.TryGetVariableValue<ExText>("textType", out var value5);
			textType = value5;
		}
	}

	protected UIB_UIN_FormationPet ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public Pet pet { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_FormationPet();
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
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(Pet pet)
	{
		Show();
		this.pet = pet;
		ui.textLv.text = pet.level.ToString();
		ui.textName.text = pet.GetName();
		CfgPet cfgData = this.pet.cfgData;
		SetRawImageTexture(ui.Icon, cfgData.PetHalfBodyImage_fullPath);
		SetImageSprite(ui.imgType, APIUIPet.GetPetTypeBgBig(cfgData.Type));
		ui.textType.text = cfgData.TypeName;
	}
}
