using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GirlSoulItem : UIBaseNode
{
	protected class UIB_UIN_GirlSoulItem
	{
		public GameObject chooseFrame { get; protected set; }

		public ExImage favorabilityBg { get; protected set; }

		public ExText favorTxt { get; protected set; }

		public ExImage image { get; protected set; }

		public ExImage avatarBg { get; protected set; }

		public ExText soulName { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("chooseFrame", out var value);
			chooseFrame = value;
			__binding.TryGetVariableValue<ExImage>("favorabilityBg", out var value2);
			favorabilityBg = value2;
			__binding.TryGetVariableValue<ExText>("favorTxt", out var value3);
			favorTxt = value3;
			__binding.TryGetVariableValue<ExImage>("image", out var value4);
			image = value4;
			__binding.TryGetVariableValue<ExImage>("avatarBg", out var value5);
			avatarBg = value5;
			__binding.TryGetVariableValue<ExText>("soulName", out var value6);
			soulName = value6;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value7);
			dynamicRedDot = value7;
		}
	}

	private SoulData _soul;

	private bool _isSelected;

	protected UIB_UIN_GirlSoulItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GirlSoulItem();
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
		ui.dynamicRedDot.RemoveSelf();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_isSelected = false;
	}

	public void Refresh(SoulData soul)
	{
		_soul = soul;
		if (soul == null)
		{
			Clear();
			return;
		}
		int num = soul.skinCid;
		if (num <= 0)
		{
			num = soul.cfgSoul.DefaultSkin;
		}
		int skinIdByGender = Singleton<SkinModule>.Instance.GetSkinIdByGender(num);
		CfgSkin cfgSkin = TableCenter.skin.Get(skinIdByGender);
		if (cfgSkin != null && !string.IsNullOrEmpty(cfgSkin.LittleStoryHeadIcon))
		{
			ui.image.enabled = true;
			SetImageSprite(ui.image, cfgSkin.LittleStoryHeadIcon_fullPath);
		}
		else
		{
			SetImageSprite(ui.image, null);
			ui.image.enabled = false;
		}
		ui.soulName.text = soul.cfgSoul?.Name ?? string.Empty;
		ui.favorTxt.text = Mathf.Max(1, soul.favorLv).ToString();
		ui.favorabilityBg.enabled = true;
		SetImageSprite(ui.favorabilityBg, APIUIGirl.GetSoulItemFavorBg(soul.favorLv));
		SetSelected(_isSelected);
		ui.dynamicRedDot.Refresh(RedDotId.GirlSoul, soul.cid);
	}

	public void SetSelected(bool isSelected)
	{
		_isSelected = isSelected;
		ui.chooseFrame.SetActive(isSelected);
	}

	public void Clear()
	{
		_soul = null;
		ui.soulName.text = string.Empty;
		ui.favorTxt.text = string.Empty;
		ui.image.enabled = false;
		SetImageSprite(ui.favorabilityBg, null);
		ui.favorabilityBg.enabled = false;
		ui.chooseFrame.SetActive(value: false);
		ui.dynamicRedDot.RemoveSelf();
	}
}
