using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonSkinItem : UIBaseNode
{
	protected class UIB_UIN_CommonSkinItem
	{
		public ExImage icon { get; protected set; }

		public ExText name { get; protected set; }

		public ExText type { get; protected set; }

		public ExImage typeBackground { get; protected set; }

		public GameObject typeView { get; protected set; }

		public GameObject usingView { get; protected set; }

		public Animation commonSkinItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("name", out var value2);
			name = value2;
			__binding.TryGetVariableValue<ExText>("type", out var value3);
			type = value3;
			__binding.TryGetVariableValue<ExImage>("typeBackground", out var value4);
			typeBackground = value4;
			__binding.TryGetVariableValue<GameObject>("typeView", out var value5);
			typeView = value5;
			__binding.TryGetVariableValue<GameObject>("usingView", out var value6);
			usingView = value6;
			__binding.TryGetVariableValue<Animation>("commonSkinItem", out var value7);
			commonSkinItem = value7;
		}
	}

	private const string CommonSkinItemInAnimationName = "CommonSkinItem_In";

	protected UIB_UIN_CommonSkinItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int skinId { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonSkinItem();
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
		ResetInAnimation();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ResetInAnimation();
	}

	public void PlayInAnimation()
	{
		AnimationState animationState = ui.commonSkinItem.get_Item("CommonSkinItem_In");
		if (animationState == null)
		{
			LogGame.LogError("CommonSkinItem缺少动画片段：CommonSkinItem_In");
			return;
		}
		ui.commonSkinItem.playAutomatically = false;
		animationState.wrapMode = WrapMode.Once;
		ui.commonSkinItem.Stop();
		ui.commonSkinItem.Rewind();
		ui.commonSkinItem.Play("CommonSkinItem_In");
	}

	private void ResetInAnimation()
	{
		if (!(ui?.commonSkinItem == null))
		{
			ui.commonSkinItem.Stop();
			ui.commonSkinItem.Rewind();
		}
	}

	public void Refresh(int skinId, bool isUsing = false)
	{
		this.skinId = skinId;
		int skinIdByGender = Singleton<SkinModule>.Instance.GetSkinIdByGender(skinId);
		CfgSkin cfgSkin = TableCenter.skin.Get(skinIdByGender);
		SetImageSprite(ui.icon, cfgSkin.PortraitIcon_fullPath);
		ui.name.text = cfgSkin.Name;
		ui.type.text = APICommon.GetSkinTypeName((int)cfgSkin.Type);
		SetImageSprite(ui.typeBackground, APICommon.GetSkinTypeBackgroundPath(cfgSkin.Type));
		ui.type.color = APICommon.GetSkinTypeTextColor(cfgSkin.Type);
		ui.usingView.SetActive(isUsing);
	}
}
